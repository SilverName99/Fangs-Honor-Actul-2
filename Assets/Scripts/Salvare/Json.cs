using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace FangsHonor
{
    /// <summary>
    /// Plain JSON, as much as the saves need, written and read by hand (Unity's own knows no dictionaries). A tree is made
    /// of Dictionary&lt;string, object&gt;, List&lt;object&gt;, string, bool, numbers and null. Read back, every number is
    /// a double; a float is written with as few figures as give the same float again.
    /// </summary>
    public static class Json
    {
        // ---------------------------------------------------------------- writing

        public static string Scrie(object nod)
        {
            var s = new StringBuilder();
            Scrie(s, nod, 0);
            return s.Append('\n').ToString();
        }

        static void Scrie(StringBuilder s, object v, int adanc)
        {
            switch (v)
            {
                case null: s.Append("null"); break;
                case bool b: s.Append(b ? "true" : "false"); break;
                case string t: Text(s, t); break;
                case float f: s.Append(Numar(f)); break;
                case double d: s.Append(Numar(d)); break;
                case Dictionary<string, object> o:
                    if (o.Count == 0) { s.Append("{}"); break; }
                    s.Append('{');
                    bool primul = true;
                    foreach (var kv in o)
                    {
                        s.Append(primul ? "\n" : ",\n").Append(' ', 2 * adanc + 2);
                        primul = false;
                        Text(s, kv.Key);
                        s.Append(": ");
                        Scrie(s, kv.Value, adanc + 1);
                    }
                    s.Append('\n').Append(' ', 2 * adanc).Append('}');
                    break;
                case List<object> l:
                    // a list with no objects in it stays on its line (a way's points, the signs)
                    bool pePagina = l.Any(CuObiecte);
                    s.Append('[');
                    for (int i = 0; i < l.Count; i++)
                    {
                        if (pePagina) s.Append(i == 0 ? "\n" : ",\n").Append(' ', 2 * adanc + 2);
                        else if (i > 0) s.Append(", ");
                        Scrie(s, l[i], adanc + 1);
                    }
                    if (pePagina) s.Append('\n').Append(' ', 2 * adanc);
                    s.Append(']');
                    break;
                default: s.Append(Convert.ToString(v, CultureInfo.InvariantCulture)); break;   // the whole numbers
            }
        }

        static bool CuObiecte(object v) => v is Dictionary<string, object> || (v is List<object> l && l.Any(CuObiecte));

        // (JSON has no "not a number": such a one goes as a text, which the reader of numbers takes too)
        static string Numar(float f)
        {
            if (float.IsNaN(f) || float.IsInfinity(f)) return "\"" + f.ToString(CultureInfo.InvariantCulture) + "\"";
            string s = f.ToString("R", CultureInfo.InvariantCulture);
            return (float)double.Parse(s, CultureInfo.InvariantCulture) == f ? s : f.ToString("G9", CultureInfo.InvariantCulture);
        }

        static string Numar(double d) =>
            double.IsNaN(d) || double.IsInfinity(d) ? "\"" + d.ToString(CultureInfo.InvariantCulture) + "\"" : d.ToString("R", CultureInfo.InvariantCulture);

        static void Text(StringBuilder s, string t)
        {
            s.Append('"');
            foreach (char c in t)
                switch (c)
                {
                    case '"': s.Append("\\\""); break;
                    case '\\': s.Append("\\\\"); break;
                    case '\n': s.Append("\\n"); break;
                    case '\r': s.Append("\\r"); break;
                    case '\t': s.Append("\\t"); break;
                    default:
                        if (c < ' ') s.Append("\\u").Append(((int)c).ToString("x4"));
                        else s.Append(c);
                        break;
                }
            s.Append('"');
        }

        // ---------------------------------------------------------------- reading

        /// <summary>The tree of a text. Throws FormatException when it is not whole, sound JSON.</summary>
        public static object Citeste(string text)
        {
            int i = 0;
            var v = Valoare(text ?? "", ref i, 0);
            Spatii(text, ref i);
            if (i < text.Length) throw Gresit(text, i);
            return v;
        }

        static FormatException Gresit(string s, int i) =>
            new FormatException(i >= s.Length ? "the file ends too early" : $"line {s.Take(i).Count(c => c == '\n') + 1}: '{s[i]}' is not expected there");

        static void Spatii(string s, ref int i)
        {
            while (i < s.Length && (s[i] == ' ' || s[i] == '\n' || s[i] == '\r' || s[i] == '\t')) i++;
        }

        static char Urmatorul(string s, ref int i)
        {
            Spatii(s, ref i);
            return i < s.Length ? s[i] : throw Gresit(s, i);
        }

        static void Trebuie(string s, ref int i, string ce)
        {
            if (string.CompareOrdinal(s, i, ce, 0, ce.Length) != 0) throw Gresit(s, i);
            i += ce.Length;
        }

        static object Valoare(string s, ref int i, int adanc)
        {
            char c = Urmatorul(s, ref i);
            if (adanc > 64) throw Gresit(s, i);   // no save is that deep: garbage
            switch (c)
            {
                case '{':
                {
                    var o = new Dictionary<string, object>();
                    i++;
                    if (Urmatorul(s, ref i) == '}') { i++; return o; }
                    while (true)
                    {
                        Urmatorul(s, ref i);
                        string cheie = Text(s, ref i);
                        Urmatorul(s, ref i);
                        Trebuie(s, ref i, ":");
                        o[cheie] = Valoare(s, ref i, adanc + 1);
                        if (Urmatorul(s, ref i) == '}') { i++; return o; }
                        Trebuie(s, ref i, ",");
                    }
                }
                case '[':
                {
                    var l = new List<object>();
                    i++;
                    if (Urmatorul(s, ref i) == ']') { i++; return l; }
                    while (true)
                    {
                        l.Add(Valoare(s, ref i, adanc + 1));
                        if (Urmatorul(s, ref i) == ']') { i++; return l; }
                        Trebuie(s, ref i, ",");
                    }
                }
                case '"': return Text(s, ref i);
                case 't': Trebuie(s, ref i, "true"); return true;
                case 'f': Trebuie(s, ref i, "false"); return false;
                case 'n': Trebuie(s, ref i, "null"); return null;
                default:
                    int de = i;
                    while (i < s.Length && (char.IsDigit(s[i]) || "+-.eE".IndexOf(s[i]) >= 0)) i++;
                    if (i > de && double.TryParse(s.Substring(de, i - de), NumberStyles.Float, CultureInfo.InvariantCulture, out double d)) return d;
                    throw Gresit(s, de);
            }
        }

        static string Text(string s, ref int i)
        {
            Trebuie(s, ref i, "\"");
            var t = new StringBuilder();
            while (true)
            {
                if (i >= s.Length || s[i] < ' ') throw Gresit(s, i);
                char c = s[i++];
                if (c == '"') return t.ToString();
                if (c != '\\') { t.Append(c); continue; }
                if (i >= s.Length) throw Gresit(s, i);
                char e = s[i++];
                switch (e)
                {
                    case 'n': t.Append('\n'); break;
                    case 'r': t.Append('\r'); break;
                    case 't': t.Append('\t'); break;
                    case 'b': t.Append('\b'); break;
                    case 'f': t.Append('\f'); break;
                    case '"': case '\\': case '/': t.Append(e); break;
                    case 'u':
                        if (i + 4 > s.Length || !ushort.TryParse(s.Substring(i, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out ushort u)) throw Gresit(s, i);
                        t.Append((char)u);
                        i += 4;
                        break;
                    default: throw Gresit(s, i - 1);
                }
            }
        }

        // ---------------------------------------------------------------- comparing (the checks)

        /// <summary>Where two trees differ, each place in words ("Grupul.s_Membri[0].viata: 22 / 3"); none = the same.</summary>
        public static List<string> Diferente(object a, object b)
        {
            var l = new List<string>();
            Compara(a, b, "", l);
            return l;
        }

        static void Compara(object a, object b, string unde, List<string> l)
        {
            if (a is Dictionary<string, object> da && b is Dictionary<string, object> db)
                foreach (var k in da.Keys.Union(db.Keys))
                {
                    string aici = unde == "" ? k : unde + "." + k;
                    if (!da.TryGetValue(k, out var va)) l.Add($"{aici}: (nothing) / {PeScurt(db[k])}");
                    else if (!db.TryGetValue(k, out var vb)) l.Add($"{aici}: {PeScurt(va)} / (nothing)");
                    else Compara(va, vb, aici, l);
                }
            else if (a is List<object> la && b is List<object> lb && la.Count == lb.Count)
                for (int i = 0; i < la.Count; i++) Compara(la[i], lb[i], $"{unde}[{i}]", l);
            else if (Scrie(a) != Scrie(b)) l.Add($"{unde}: {PeScurt(a)} / {PeScurt(b)}");
        }

        static string PeScurt(object v)
        {
            string s = string.Join(" ", Scrie(v).Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
            return s.Length <= 90 ? s : s.Substring(0, 90) + "...";
        }
    }
}
