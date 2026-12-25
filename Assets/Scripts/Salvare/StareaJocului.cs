using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor
{
    /// <summary>
    /// The state of the game, whole: gathered from the static fields marked [Salvat] into a tree (<see cref="Json"/>), and
    /// put back into them. What a marked field may hold, however nested: numbers, texts, enums (by name), tuples, arrays,
    /// List, HashSet, Queue, Dictionary (its keys texts, enums or whole numbers), the game's own plain classes and structs
    /// (field by field, the private ones too), and, by their names, the fighters' sheets and their abilities. An object
    /// held in two places is one object again after reading. Anything else (a picture, something of the scene) is
    /// refused, and the check says where.
    /// A file older or newer than the code is no fault: what the file doesn't have stays as in a new game, what the game
    /// no longer has is passed over, a fighter or an ability that is gone is left out.
    /// </summary>
    public static class StareaJocului
    {
        const BindingFlags k_Statice = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        const BindingFlags k_AleLui = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        /// <summary>The marks of an object held in more places: its number, and every place after the first.</summary>
        const string k_Numar = "#", k_Acelasi = "@";

        /// <summary>The sheets in which people and abilities are found by name (a check outside Unity brings its own).</summary>
        public static Func<ListaLuptatori> Fise = ListaLuptatori.Incarca;

        // ---------------------------------------------------------------- the marked fields

        static IEnumerable<Type> Tipuri() =>
            typeof(StareaJocului).Assembly.GetTypes().Where(t => t.Namespace != null && t.Namespace.StartsWith("FangsHonor") && !t.Name.Contains("<"));

        /// <summary>A field's name; of a property's own field, the property's.</summary>
        static string Numele(FieldInfo f) => f.Name[0] == '<' ? f.Name.Substring(1, f.Name.IndexOf('>') - 1) : f.Name;

        /// <summary>The marked fields by their names in the file ("Grupul.Monede"), in its order (looked up once).</summary>
        public static IReadOnlyList<(string cheie, FieldInfo camp)> Campuri => k_Campuri.Value;

        static readonly Lazy<List<(string cheie, FieldInfo camp)>> k_Campuri = new Lazy<List<(string, FieldInfo)>>(() =>
            Tipuri().SelectMany(t => t.GetFields(k_Statice)).Where(f => f.IsDefined(typeof(SalvatAttribute), false))
                    .Select(f => (cheie: f.GetCustomAttribute<SalvatAttribute>().nume ?? f.DeclaringType.Name + "." + Numele(f), f))
                    .OrderBy(x => x.cheie, StringComparer.Ordinal).ToList());

        // ---------------------------------------------------------------- the whole state

        /// <summary>The state now, as a tree. What can't be written is left out and named in <paramref name="necazuri"/>.</summary>
        public static Dictionary<string, object> Aduna(List<string> necazuri)
        {
            var stare = new Dictionary<string, object>();
            var s = new Scriitor();
            foreach (var (cheie, camp) in Campuri)
                try { stare[cheie] = s.Nod(camp.GetValue(null), camp.FieldType); }
                catch (Exception e) { necazuri.Add($"{cheie}: {Cauza(e)}"); }
            return stare;
        }

        /// <summary>Puts a state back over that of a new game (Joc.DeLaInceput, called before it). What can't be read
        /// stays as in a new game and is named in <paramref name="necazuri"/>.</summary>
        public static void Pune(Dictionary<string, object> stare, List<string> necazuri)
        {
            var c = new Cititor(stare, necazuri);
            foreach (var (cheie, camp) in Campuri)
            {
                if (!stare.TryGetValue(cheie, out var nod)) continue;
                try
                {
                    var v = c.Valoare(nod, camp.FieldType, camp.GetValue(null), cheie);
                    if (!camp.IsInitOnly) camp.SetValue(null, v);   // (a readonly collection was filled where it is)
                }
                catch (Exception e) { necazuri.Add($"{cheie}: {Cauza(e)}"); }
            }
            foreach (var m in Tipuri().OrderBy(t => t.FullName, StringComparer.Ordinal).SelectMany(t => t.GetMethods(k_Statice)))
                if (m.IsDefined(typeof(DupaIncarcareAttribute), false))
                    try { m.Invoke(null, null); }
                    catch (Exception e) { necazuri.Add($"{m.DeclaringType.Name}.{m.Name}: {Cauza(e)}"); }
        }

        static string Cauza(Exception e) => (e is TargetInvocationException && e.InnerException != null ? e.InnerException : e).Message;

        // ---------------------------------------------------------------- the check of the marks

        /// <summary>What is wrong with the marks: statics that say neither [Salvat] nor [Uitat] (of those that could be
        /// state: <see cref="Scutit"/>), marked ones that can't be written or put back, two with one name. Empty = all
        /// is well.</summary>
        public static List<string> Nemarcate()
        {
            var l = new List<string>();
            foreach (var t in Tipuri())
            {
                foreach (var f in t.GetFields(k_AleLui))
                    if (f.IsDefined(typeof(SalvatAttribute), false)) l.Add($"{t.Name}.{Numele(f)}: [Salvat], but only the statics are saved");
                foreach (var f in t.GetFields(k_Statice))
                {
                    bool salvat = f.IsDefined(typeof(SalvatAttribute), false), uitat = f.IsDefined(typeof(UitatAttribute), false);
                    string deCe = salvat && uitat ? "both [Salvat] and [Uitat]"
                                : salvat ? (f.IsLiteral || (f.IsInitOnly && !EsteDictionar(f.FieldType) && !EsteLista(f.FieldType))
                                            ? "[Salvat], but it is readonly and can't be put back" : DeCeNu(f.FieldType, new HashSet<Type>()))
                                : uitat || Scutit(f) ? null : "neither [Salvat] nor [Uitat]";
                    if (deCe != null) l.Add($"{t.Name}.{Numele(f)}: {deCe}");
                }
            }
            l.AddRange(Campuri.GroupBy(x => x.cheie).Where(g => g.Count() > 1).Select(g => $"{g.Key}: the name of {g.Count()} fields"));
            return l;
        }

        /// <summary>A static that can't be the journey's state, by its kind alone, and needs no mark: what never changes
        /// (const; readonly numbers, texts and patterns; a readonly k_, or a readonly array that is no s_), whoever listens
        /// (a delegate is set again by its own class), and Unity's objects, one or a handful: pictures, sounds, components.</summary>
        static bool Scutit(FieldInfo f)
        {
            var t = f.FieldType;
            if (f.IsLiteral || typeof(Delegate).IsAssignableFrom(t) || AleLuiUnity(t)) return true;
            if (t.IsGenericType && t.GetGenericArguments().Any(AleLuiUnity)) return true;
            return f.IsInitOnly && (f.Name.StartsWith("k_") || (t.IsArray && !f.Name.StartsWith("s_")) || t.IsPrimitive || t.IsEnum || t == typeof(string)
                                    || t == typeof(Regex) || (t.IsValueType && t.Namespace == "UnityEngine"));
        }

        // an object of the scene or a file of the disk (the game's own data files, not: a reference to one may be state)
        static bool AleLuiUnity(Type t) =>
            typeof(UnityEngine.Object).IsAssignableFrom(t) && !(typeof(ScriptableObject).IsAssignableFrom(t) && t.Assembly == typeof(StareaJocului).Assembly);

        // why the values of a type can't be written (null = they can)
        static string DeCeNu(Type t, HashSet<Type> vazute)
        {
            t = Nullable.GetUnderlyingType(t) ?? t;
            if (t.IsPrimitive || t.IsEnum || t == typeof(string) || DupaNume(t) || !vazute.Add(t)) return null;
            if (t.IsArray) return DeCeNu(t.GetElementType(), vazute);
            if (EsteLista(t)) return DeCeNu(t.GetGenericArguments()[0], vazute);
            if (EsteDictionar(t))
            {
                var k = t.GetGenericArguments();
                return k[0] == typeof(string) || k[0] == typeof(int) || k[0].IsEnum ? DeCeNu(k[1], vazute) : $"[Salvat], but its keys are of the type {k[0].Name}";
            }
            if (!CuCampuri(t)) return $"[Salvat], but a save doesn't know the type {t.Name}";
            foreach (var f in CampurileLui(t))
                if (DeCeNu(f.FieldType, vazute) is string deCe) return $"{deCe} ({t.Name}.{Numele(f)})";
            return null;
        }

        // ---------------------------------------------------------------- the kinds of values

        static bool Generic(Type t, params Type[] care) => t.IsGenericType && care.Contains(t.GetGenericTypeDefinition());
        static bool EsteDictionar(Type t) => Generic(t, typeof(Dictionary<,>));
        static bool EsteLista(Type t) => Generic(t, typeof(List<>), typeof(HashSet<>), typeof(Queue<>));
        static bool EsteTuplu(Type t) => t.IsValueType && typeof(ITuple).IsAssignableFrom(t);
        static bool DupaNume(Type t) => t == typeof(FisaLuptator) || t == typeof(Abilitate);

        // a struct, or a plain class of the game's own
        static bool CuCampuri(Type t) =>
            t.IsValueType || (t.IsClass && !t.IsAbstract && t.Assembly == typeof(StareaJocului).Assembly
                              && !typeof(UnityEngine.Object).IsAssignableFrom(t) && !typeof(Delegate).IsAssignableFrom(t));

        static IEnumerable<FieldInfo> CampurileLui(Type t)
        {
            for (; t != null && t != typeof(object) && t != typeof(ValueType); t = t.BaseType)
                foreach (var f in t.GetFields(k_AleLui))
                    if (!f.IsNotSerialized) yield return f;
        }

        static NotSupportedException Necunoscut(Type t) => new NotSupportedException($"a save doesn't know the type {t.Name}");

        // ---------------------------------------------------------------- writing

        class Scriitor
        {
            // the objects of our classes met so far, and the node each was written as
            readonly Dictionary<object, Dictionary<string, object>> m_Scrise = new Dictionary<object, Dictionary<string, object>>(new Acelasi());
            int m_Numere;

            public object Nod(object v, Type t)
            {
                t = Nullable.GetUnderlyingType(t) ?? t;
                if (v == null || t.IsPrimitive || t == typeof(string)) return v is char c ? c.ToString() : v;
                if (t.IsEnum) return v.ToString();
                if (DupaNume(t)) return NumeleLui((UnityEngine.Object)v);
                if (v is Vector2 p) return new List<object> { p.x, p.y };
                if (v.GetType() != t) throw new NotSupportedException($"a {v.GetType().Name} where the field says {t.Name}");
                if (EsteTuplu(t)) return t.GetFields().Select(f => Nod(f.GetValue(v), f.FieldType)).ToList();
                if (t.IsArray || EsteLista(t))
                {
                    var tip = t.IsArray ? t.GetElementType() : t.GetGenericArguments()[0];
                    return ((IEnumerable)v).Cast<object>().Select(x => Nod(x, tip)).ToList();
                }
                if (EsteDictionar(t))
                {
                    var d = new Dictionary<string, object>();
                    foreach (DictionaryEntry kv in (IDictionary)v)
                        d[Convert.ToString(kv.Key, CultureInfo.InvariantCulture)] = Nod(kv.Value, t.GetGenericArguments()[1]);
                    return d;
                }
                if (!CuCampuri(t)) throw Necunoscut(t);
                if (!t.IsValueType && m_Scrise.TryGetValue(v, out var deja))
                {
                    // met before: it stands whole at its first place, here only its number
                    if (!deja.TryGetValue(k_Numar, out var nr)) deja[k_Numar] = nr = ++m_Numere;
                    return new Dictionary<string, object> { [k_Acelasi] = nr };
                }
                var nod = new Dictionary<string, object>();
                if (!t.IsValueType) m_Scrise[v] = nod;
                foreach (var f in CampurileLui(t)) nod[Numele(f)] = Nod(f.GetValue(v), f.FieldType);
                return nod;
            }

            class Acelasi : IEqualityComparer<object>
            {
                bool IEqualityComparer<object>.Equals(object a, object b) => ReferenceEquals(a, b);
                int IEqualityComparer<object>.GetHashCode(object o) => RuntimeHelpers.GetHashCode(o);
            }
        }

        // ---------------------------------------------------------------- reading

        class Cititor
        {
            readonly List<string> m_Necazuri;

            // the objects held in more places, by their numbers: their nodes, and those already made
            readonly Dictionary<int, Dictionary<string, object>> m_Noduri = new Dictionary<int, Dictionary<string, object>>();
            readonly Dictionary<int, object> m_Facute = new Dictionary<int, object>();

            public Cititor(object tot, List<string> necazuri)
            {
                m_Necazuri = necazuri;
                Numerotate(tot);
            }

            // (found before anything is read: one may be named before the place where it stands whole)
            void Numerotate(object nod)
            {
                if (nod is List<object> l) l.ForEach(Numerotate);
                if (!(nod is Dictionary<string, object> d)) return;
                if (d.TryGetValue(k_Numar, out var nr)) m_Noduri[Intreg(nr)] = d;
                foreach (var x in d.Values) Numerotate(x);
            }

            static int Intreg(object nod) => Convert.ToInt32(nod, CultureInfo.InvariantCulture);
            static float Real(object nod) => Convert.ToSingle(nod, CultureInfo.InvariantCulture);

            /// <summary>The value a node stands for; a collection already there (<paramref name="existent"/>) is filled
            /// where it is.</summary>
            public object Valoare(object nod, Type t, object existent, string unde)
            {
                var subNull = Nullable.GetUnderlyingType(t);
                if (nod == null) return !t.IsValueType || subNull != null ? (object)null : throw new FormatException($"nothing where a {t.Name} should be");
                t = subNull ?? t;
                if (t == typeof(string)) return (string)nod;
                if (t == typeof(char)) return ((string)nod)[0];
                if (t.IsEnum) return Enum.Parse(t, (string)nod);
                if (t.IsPrimitive) return Convert.ChangeType(nod, t, CultureInfo.InvariantCulture);
                if (DupaNume(t)) return CuNumele((string)nod, t);
                if (t == typeof(Vector2)) return nod is List<object> xy ? new Vector2(Real(xy[0]), Real(xy[1])) : throw new FormatException("not a point");
                if (EsteTuplu(t))
                {
                    var l = (List<object>)nod;
                    var tuplu = Activator.CreateInstance(t);
                    var c = t.GetFields();
                    for (int i = 0; i < c.Length && i < l.Count; i++) c[i].SetValue(tuplu, Valoare(l[i], c[i].FieldType, null, $"{unde}[{i}]"));
                    return tuplu;
                }
                if (t.IsArray)
                {
                    var l = Bucati((List<object>)nod, t.GetElementType(), unde);
                    var a = Array.CreateInstance(t.GetElementType(), l.Count);
                    for (int i = 0; i < l.Count; i++) a.SetValue(l[i], i);
                    return a;
                }
                if (EsteLista(t))
                {
                    var bucati = Bucati((List<object>)nod, t.GetGenericArguments()[0], unde);
                    var l = existent ?? Activator.CreateInstance(t);
                    t.GetMethod("Clear").Invoke(l, null);
                    var pune = t.GetMethod(Generic(t, typeof(Queue<>)) ? "Enqueue" : "Add");
                    foreach (var x in bucati) pune.Invoke(l, new[] { x });
                    return l;
                }
                if (EsteDictionar(t))
                {
                    var tip = t.GetGenericArguments();
                    var intrari = (Dictionary<string, object>)nod;
                    var d = (IDictionary)(existent ?? Activator.CreateInstance(t));
                    d.Clear();
                    foreach (var kv in intrari)
                        Incearca($"{unde}.{kv.Key}", aici => d[Cheie(kv.Key, tip[0])] = Valoare(kv.Value, tip[1], null, aici));
                    return d;
                }
                return CuCampuri(t) ? Obiect((Dictionary<string, object>)nod, t, unde) : throw Necunoscut(t);
            }

            object Obiect(Dictionary<string, object> nod, Type t, string unde)
            {
                int nr = nod.TryGetValue(k_Acelasi, out var n) || nod.TryGetValue(k_Numar, out n) ? Intreg(n) : 0;
                if (nr != 0)
                {
                    if (m_Facute.TryGetValue(nr, out var deja)) return deja;
                    nod = m_Noduri[nr];
                }
                object o = t.IsValueType || t.GetConstructor(k_AleLui, null, Type.EmptyTypes, null) != null
                    ? Activator.CreateInstance(t, true) : FormatterServices.GetUninitializedObject(t);
                if (nr != 0) m_Facute[nr] = o;
                // a field the file doesn't have stays as the class makes it
                foreach (var f in CampurileLui(t))
                    if (nod.TryGetValue(Numele(f), out var v))
                        Incearca($"{unde}.{Numele(f)}", aici => f.SetValue(o, Valoare(v, f.FieldType, f.GetValue(o), aici)));
                (o as ICitit)?.Citit();
                return o;
            }

            // the items that can be read: one that can't is left out, the others stay
            List<object> Bucati(List<object> noduri, Type t, string unde)
            {
                var l = new List<object>();
                foreach (var nod in noduri) Incearca($"{unde}[{l.Count}]", aici => l.Add(Valoare(nod, t, null, aici)));
                return l;
            }

            void Incearca(string unde, Action<string> ce)
            {
                try { ce(unde); }
                catch (Exception e) { m_Necazuri.Add($"{unde}: {Cauza(e)}"); }
            }

            static object Cheie(string s, Type t) => t.IsEnum ? Enum.Parse(t, s) : t == typeof(int) ? int.Parse(s, CultureInfo.InvariantCulture) : (object)s;
        }

        // ---------------------------------------------------------------- the sheets, by name

        static IEnumerable<FisaLuptator> ToateFisele()
        {
            var l = Fise();
            return l == null ? Enumerable.Empty<FisaLuptator>() : l.aliati.Concat(l.inamici).Where(f => f != null);
        }

        // a sheet: its fighter's name; an ability: the first fighter who has it, and its own name ("Vale/Tăietura largă")
        static string NumeleLui(UnityEngine.Object o)
        {
            if (o is FisaLuptator f) return f.nume;
            var a = (Abilitate)o;
            var al = ToateFisele().FirstOrDefault(x => x.abilitati.Contains(a));
            return al != null ? $"{al.nume}/{a.nume}" : throw new KeyNotFoundException($"nobody has the ability {a.nume}");
        }

        static UnityEngine.Object CuNumele(string nume, Type t)
        {
            var b = nume.Split('/');
            var f = ToateFisele().FirstOrDefault(x => x.nume == b[0]);
            if (f != null && t == typeof(FisaLuptator)) return f;
            var a = f != null && b.Length > 1 ? f.abilitati.FirstOrDefault(x => x != null && x.nume == b[1]) : null;
            return a != null ? a : throw new KeyNotFoundException($"{nume} is no longer in the game");
        }
    }
}
