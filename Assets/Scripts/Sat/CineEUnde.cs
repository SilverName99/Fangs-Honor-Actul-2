using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Who is where in the village and until when: those really placed in the views at that hour, behind the doors that are
    /// open, with the words the program has for them ("Agnes e la tejghea"). One reckoning for the card under the mouse, the
    /// empty rooms, the whole village at once and the day's page, so that they never tell different things; the signs over
    /// people (SemneMisiuni) look at the same hours.
    /// </summary>
    public static class CineEUnde
    {
        public class Om
        {
            public string cine, nume;
            /// <summary>What he does there, in the program's words, after his name ("la tejghea"), and the whole row ("Agnes e la
            /// tejghea"); empty = the program says nothing of him.</summary>
            public string face = "", rand = "";
            /// <summary>The hour one gets to him, the one until which he stays, and in how many hours from now he comes (0: he is
            /// there).</summary>
            public float ora, pana, peste;
            public TintaSat tinta;
            public VedereSat vedere;
        }

        // ---------------------------------------------------------------- hours

        /// <summary>To the minute, as the clock writes it. The hours since the first day are one float: minutes added one by one
        /// may end a few seconds before the whole hour, the more so the later it is in the journey.</summary>
        public static float LaMinut(float ore) => Mathf.Round(ore * 60f) / 60f;

        /// <summary>The hour it is, or the one the clock is running to (the minutes of the way just walked).</summary>
        public static float Acum => Mathf.Repeat(LaMinut(TimpSat.Momentul != null ? TimpSat.Momentul.OraTotalaTinta : TimpSat.Ora), 24f);

        /// <summary>"10:15", to the minute.</summary>
        public static string Ceas(float ora)
        {
            int m = Mathf.RoundToInt(Mathf.Repeat(ora, 24f) * 60f) % (24 * 60);
            return $"{m / 60:00}:{m % 60:00}";
        }

        /// <summary>"până la 20:00".</summary>
        public static string Pana(float ora)
        {
            string c = Ceas(ora);
            return c == "00:00" ? "până la miezul nopții" : "până la " + c;
        }

        /// <summary>"4 ore", "o oră", "o oră și jumătate".</summary>
        public static string Ore(float ore)
        {
            int m = Mathf.RoundToInt(ore * 60f);
            if (m < 60) return HartaSectorului.Cate(m, "minut", "minute");
            string s = m / 60 == 1 ? "o oră" : HartaSectorului.Cate(m / 60, "oră", "ore");
            return m % 60 == 0 ? s : m % 60 == 30 ? s + " și jumătate" : $"{s} și {HartaSectorului.Cate(m % 60, "minut", "minute")}";
        }

        // ---------------------------------------------------------------- places

        public static string Loc(TintaSat t) => string.IsNullOrEmpty(t.loc) ? t.name : t.loc;

        public static VedereSat Vedere(TintaSat t) =>
            t == null || string.IsNullOrEmpty(t.vedere) || SatNavigare.Instanta == null ? null : SatNavigare.Instanta.Gaseste(t.vedere);

        /// <summary>It leads back to where one came from (Marginea satului has a way to the village's map).</summary>
        public static bool EInapoi(TintaSat t)
        {
            var nav = SatNavigare.Instanta;
            var spre = Vedere(t);
            if (spre == null) return false;
            for (var x = nav.Curenta; x != null; x = string.IsNullOrEmpty(x.parinte) ? null : nav.Gaseste(x.parinte))
                if (x == spre) return true;
            return false;
        }

        /// <summary>How many hours the way a click on a target opens takes (0: it is no way, or the way back, or shut).</summary>
        public static float Drumul(TintaSat t)
        {
            var v = Vedere(t);
            return v == null || EInapoi(t) || t.blocat?.Invoke() != null ? 0f : v.minute / 60f;
        }

        /// <summary>The row of the program that keeps a door shut at an hour (null: it is open).</summary>
        public static ProgramSat.Intrare Incuiat(TintaSat t, float ora)
        {
            if (ProgramSat.Al == null) return null;
            foreach (var b in t.blocaje)
                foreach (var i in ProgramSat.Al.Randuri(b.loc, ora))
                    if (i.text == b.cand) return i;
            return null;
        }

        static TintaSat[] Tinte(VedereSat v) => v.GetComponentsInChildren<TintaSat>(true);

        // the targets behind a door and behind all the ones further in, with the hour one gets to each and the program's
        // places on the way there; a shut door is not passed
        static IEnumerable<(TintaSat t, VedereSat v, float ora, List<string> locuri)> Inauntru(VedereSat v, float ora, List<string> locuri, bool siIncuiate, int adanc = 0)
        {
            foreach (var t in Tinte(v))
            {
                var l = locuri.Append(Loc(t)).ToList();
                yield return (t, v, ora, l);
                var spre = Vedere(t);
                if (spre == null || spre.parinte != v.id || adanc > 4 || !siIncuiate && Incuiat(t, ora) != null) continue;
                foreach (var x in Inauntru(spre, ora + spre.minute / 60f, l, siIncuiate, adanc + 1)) yield return x;
            }
        }

        /// <summary>Everyone one can speak with where a target leads, and further in, at the hour one gets there.</summary>
        public static List<Om> Acolo(TintaSat t, float ora)
        {
            var v = Vedere(t);
            return v == null ? new List<Om>() : In(v, ora + v.minute / 60f, Loc(t));
        }

        /// <summary>The same for a view (<paramref name="loc"/>: its place in the program).</summary>
        public static List<Om> In(VedereSat v, float ora, string loc = null)
        {
            var l = new List<Om>();
            foreach (var (t, vt, o, locuri) in Inauntru(v, ora, loc != null ? new List<string> { loc } : new List<string>(), false))
            {
                var p = t.GetComponent<PersonajSat>();
                if (p == null || !string.IsNullOrEmpty(t.vedere) || !PovesteaSat.EOm(t.discutie) || !p.AiciLa(Mathf.Repeat(o, 24f)) || l.Any(x => x.cine == t.discutie)) continue;
                l.Add(Fa(t, p, vt, Mathf.Repeat(o, 24f), locuri));
            }
            return l;
        }

        static Om Fa(TintaSat t, PersonajSat p, VedereSat v, float ora, List<string> locuri)
        {
            var om = new Om { cine = t.discutie, nume = t.nume, tinta = t, vedere = v, ora = ora, pana = PanaCand(t, v, ora) };
            if (ProgramSat.Al == null) return om;
            foreach (var loc in locuri)
                foreach (var i in ProgramSat.Al.Randuri(loc, ora))
                    if (Despre(i.text, t.nume, out var face))
                    {
                        om.face = face;
                        om.rand = i.text.TrimEnd('.');
                        om.pana = Sfarsitul(i);
                        return om;
                    }
            return om;
        }

        /// <summary>Until what hour someone stays in his view, all his pictures there taken together (Roderick has one for the
        /// afternoon and one for the evening).</summary>
        public static float PanaCand(TintaSat t, VedereSat v, float ora)
        {
            var toti = Tinte(v).Where(x => x.discutie == t.discutie).Select(x => x.GetComponent<PersonajSat>()).Where(x => x != null).ToList();
            float o = Mathf.Repeat(ora, 24f);
            for (int k = 0; k < 6; k++)
            {
                var p = toti.FirstOrDefault(x => x.AiciLa(o));
                if (p == null) break;
                o = Mathf.Repeat(p.pana, 24f);
            }
            return o;
        }

        /// <summary>Until when what a row of the program says holds, the rows that say the same right after it taken in (the
        /// evening Odo waits with the horse has a row of its own).</summary>
        public static float Sfarsitul(ProgramSat.Intrare i)
        {
            float pana = i.pana;
            for (int k = 0; k < 6; k++)
            {
                var dupa = ProgramSat.Al.Randuri(i.loc, Mathf.Repeat(pana, 24f))
                                        .FirstOrDefault(x => x != i && x.text == i.text && Mathf.Abs(Mathf.DeltaAngle(x.de * 15f, pana * 15f)) < 0.1f);
                if (dupa == null) break;
                pana = dupa.pana;
            }
            return pana;
        }

        // a row of the program about someone: what follows his name, as it is said beside it ("e la tejghea" → "la tejghea";
        // "și Ember sunt în tabără" → "cu Ember, în tabără")
        static bool Despre(string text, string nume, out string face)
        {
            face = null;
            if (!text.StartsWith(nume + " ")) return false;
            face = Regex.Replace(text.Substring(nume.Length + 1), @"^și (\p{L}+) sunt ", "cu $1, ");
            face = Regex.Replace(face, "^e ", "").TrimEnd('.');
            return true;
        }

        /// <summary>The rows of the program about a place that say something of nobody one can speak with there ("Miriam
        /// doarme", "Taverna e închisă"), each with until when.</summary>
        public static List<string> Randuri(TintaSat t, float ora, List<Om> acolo)
        {
            var l = new List<string>();
            if (ProgramSat.Al == null) return l;
            foreach (var i in ProgramSat.Al.Randuri(Loc(t), Mathf.Repeat(ora, 24f)))
            {
                if (acolo.Any(x => Despre(i.text, x.nume, out _))) continue;
                // (not of a description, nor of what holds all day)
                bool tot = Mathf.Abs(i.pana - i.de) > 23.9f || i.text.EndsWith(".") || i.text.Contains(",");
                l.Add(tot ? i.text.TrimEnd('.') + "." : $"{i.text}, {Pana(Sfarsitul(i))}.");
            }
            return l;
        }

        /// <summary>The first one to come to a place where nobody is now (within a day; null: nobody ever does).</summary>
        public static Om Urmatorul(TintaSat t, float ora)
        {
            var v = Vedere(t);
            return v == null ? null : Urmatorul(v, ora + v.minute / 60f, Loc(t));
        }

        public static Om Urmatorul(VedereSat v, float ora, string loc = null)
        {
            Om ales = null;
            foreach (var (t, vt, o, locuri) in Inauntru(v, ora, loc != null ? new List<string> { loc } : new List<string>(), true))
            {
                var p = t.GetComponent<PersonajSat>();
                if (p == null || !string.IsNullOrEmpty(t.vedere) || !PovesteaSat.EOm(t.discutie) || !Povestea.Indeplinite(p.cere)) continue;
                float peste = Mathf.Repeat(p.de - o, 24f) + (o - ora);   // (when he comes, not when one would see him)
                if (ales != null && ales.peste <= peste) continue;
                ales = Fa(t, p, vt, Mathf.Repeat(p.de, 24f), locuri);
                ales.peste = peste;
            }
            return ales;
        }

        /// <summary>Whether somebody is there at this very hour, the way not counted (Bram at ten to twelve: he goes to eat before one
        /// gets there).</summary>
        public static bool CinevaAcum(TintaSat t, float ora) => Vedere(t) is VedereSat v && In(v, ora, Loc(t)).Count > 0;

        /// <summary>"Bram vine la 14:00", "Bram vine mâine, la 06:00".</summary>
        public static string Vine(Om om, float ora)
        {
            float cand = Mathf.Repeat(ora, 24f) + om.peste;
            return $"{om.nume} vine {(cand >= 24f && Mathf.Repeat(ora, 24f) >= 5f ? "mâine, " : "")}la {Ceas(cand)}";
        }

        /// <summary>Where someone is now, anywhere in the village (null: nowhere one can speak with him).</summary>
        public static Om UndeE(string cine, float ora)
        {
            var nav = SatNavigare.Instanta;
            if (nav == null) return null;
            foreach (var v in nav.vederi)
                foreach (var t in Tinte(v))
                {
                    if (t.discutie != cine) continue;
                    var p = t.GetComponent<PersonajSat>();
                    if (p == null || !p.AiciLa(Mathf.Repeat(ora, 24f))) continue;
                    // the program's rows are of the door that leads to him, or of the zone the door is in
                    return Fa(t, p, v, Mathf.Repeat(ora, 24f), Usi(v).Concat(Usi(nav.Gaseste(v.parinte))).Select(Loc).ToList());
                }
            return null;
        }

        // the doors and the ways that lead into a view, from its parent
        static IEnumerable<TintaSat> Usi(VedereSat v)
        {
            var par = v != null && !string.IsNullOrEmpty(v.parinte) ? SatNavigare.Instanta.Gaseste(v.parinte) : null;
            return par != null ? Tinte(par).Where(t => t.vedere == v.id) : Enumerable.Empty<TintaSat>();
        }

        /// <summary>What an empty place says (null: somebody or something is here to be pressed, or behind a door in it, or
        /// nobody ever is): that nobody is in, and of the one who comes next, where he is now or when he comes, if Vale would
        /// know.</summary>
        public static string CameraGoala(VedereSat v, float ora)
        {
            var aici = Tinte(v).Where(t => string.IsNullOrEmpty(t.vedere)).ToList();
            if (!aici.Any(t => t.GetComponent<PersonajSat>() != null)) return null;
            if (aici.Any(t => t.GetComponent<PersonajSat>() == null)) return null;   // (something else to press)
            if (In(v, ora).Count > 0) return null;
            // (someone asleep on a bench is somebody, though he can't be spoken with)
            if (v.GetComponentsInChildren<PersonajSat>(true).Any(p => p.AiciLa(ora) && p.GetComponent<TintaSat>() == null)) return null;
            const string s = "Nimeni aici la ora asta.";
            var vine = Urmatorul(v, ora);
            if (vine == null)   // nobody comes back: what the program says of the place („E gol: Kaia a plecat la Străjeri”)
            {
                const string gol = "E gol: ";
                var r = ProgramSat.Al != null ? ProgramSat.Al.Randuri(v.id, ora).FirstOrDefault(i => i.text.StartsWith(gol)) : null;
                return r != null ? r.text.Substring(gol.Length) + "." : s;
            }
            if (!Cunoscut(vine.cine, v)) return s;
            var acum = UndeE(vine.cine, ora);
            return acum != null && acum.vedere != v && acum.rand != "" ? $"{s}\n{acum.rand}, {Pana(acum.pana)} ({acum.vedere.nume})." : $"{s}\n{Vine(vine, ora)}.";
        }

        /// <summary>Everyone in Baum is an old neighbour; elsewhere Vale knows only whom he has spoken with.</summary>
        public static bool Cunoscut(string cine, VedereSat v)
        {
            if (Povestea.Are(SemnVazut + cine)) return true;
            for (var x = v; x != null; x = string.IsNullOrEmpty(x.parinte) ? null : SatNavigare.Instanta.Gaseste(x.parinte))
                if (x.id == "harta") return true;
            return false;
        }

        /// <summary>With the id of a talk: Vale has opened it once (kept with the story's signs).</summary>
        public const string SemnVazut = "vazut:";

        // ---------------------------------------------------------------- what they have to give

        // (all of it at the hour one gets there: at ten to six the mill, a quarter of an hour away, has no more work)

        /// <summary>The hours of a talk's condition ("6-11") take in an hour.</summary>
        public static bool Intre(string ore, float ora)
        {
            var o = ore.Split('-');
            var c = System.Globalization.CultureInfo.InvariantCulture;
            var n = System.Globalization.NumberStyles.Float;
            return o.Length != 2 || !float.TryParse(o[0], n, c, out float a) || !float.TryParse(o[1], n, c, out float b) || TimpSat.Intre(Mathf.Repeat(ora, 24f), a, b);
        }

        // what a talk or an option asks holds at an hour: its hours then, the rest as it is now
        static bool Tine(string cere, float ora) =>
            string.IsNullOrEmpty(cere) || cere.Split(';').Select(b => b.Trim()).All(b => b.StartsWith("ora=") ? Intre(b.Substring(4), ora) : Povestea.Indeplinite(b));

        static bool Tine(Calatoria.Optiune o, float ora) => (string.IsNullOrEmpty(o.cine) || Grupul.InGrup(o.cine)) && Tine(o.cere, ora);

        /// <summary>What someone sells at an hour, with its price ("pâine 2 · carne friptă 3"), and a bed at the inn.</summary>
        public static string Vinde(string cine, float ora)
        {
            var p = PovesteaSat.Instanta;
            if (p == null || string.IsNullOrEmpty(cine)) return "";
            var l = p.MarfaLui(cine).Where(m => m.pret > 0).Select(m => $"{Mic(Rucsacul.Nume(m.id))} {m.pret}").ToList();
            var d = p.discutii.FirstOrDefault(x => x.cine == cine && Tine(x.cere, ora));
            if (d != null)
                foreach (var o in d.optiuni)
                    if (Tine(o, ora) && Efecte(o.efecte).Any(e => e.cheie is "somn" or "seara"))
                        l.Add(Numar(o.efecte, "monede") < 0f ? $"pat {-Numar(o.efecte, "monede")}" : "pat");
            return string.Join(" · ", l.Select(x => x.Replace(' ', '\u00A0')));
        }

        /// <summary>The hours of the work someone or something has for Vale at an hour (4 and 2 at Issem's).</summary>
        public static List<float> OreDeLucru(string cine, float ora)
        {
            var p = PovesteaSat.Instanta;
            var l = new List<float>();
            if (p == null || string.IsNullOrEmpty(cine)) return l;
            foreach (var m in p.meniuri)
                if (m.cine == cine && Tine(m.cere, ora))
                {
                    float o = OreleRamurii(m);
                    if (o > 0f) l.Add(o);
                }
            var d = p.discutii.FirstOrDefault(x => x.cine == cine && Tine(x.cere, ora));
            if (d != null)
                foreach (var o in d.optiuni)
                    if (Tine(o, ora) && Numar(o.efecte, "ore") > 0f) l.Add(Numar(o.efecte, "ore"));
            return l;
        }

        /// <summary>"până la 14:15", "până mâine, la 07:00": when something begun at an hour is over.</summary>
        public static string PanaLa(float ora, float ore)
        {
            string c = Ceas(ora + ore);
            return c == "00:00" ? "până la miezul nopții" : $"până {(Mathf.Repeat(ora, 24f) + ore >= 24f ? "mâine, " : "")}la {c}";
        }

        /// <summary>How long a choice begun at an hour takes, with the lines it leads to: the hours of work, a bench until an
        /// hour, a bed until the morning (or an evening that ends in it), Roderick's lesson.</summary>
        public static float Dureaza(string efecte, string ramura, float ora)
        {
            var r = string.IsNullOrEmpty(ramura) ? null : PovesteaSat.Instanta.RamuraCu(ramura);
            float ore = 0f;
            foreach (var bucata in r == null ? new[] { efecte } : r.replici.Select(x => x.efecte).Prepend(efecte))
                foreach (var (k, v) in Efecte(bucata))
                    ore += k switch
                    {
                        "ore" => Numarul(v),
                        "asteapta" => Mathf.Repeat(Numarul(v) - ora - ore, 24f),
                        "somn" or "seara" => 24f - Mathf.Repeat(ora + ore - 7f, 24f),   // (at seven sharp: until tomorrow's)
                        "lectie" => LectiaLuiRoderick.Ore,
                        _ => 0f,
                    };
            return ore;
        }

        /// <summary>How many hours pass after a choice of someone's menu: its own effect, or one of the lines it leads to.</summary>
        public static float OreleRamurii(PovesteaSat.Meniu m)
        {
            float o = Numar(m.efecte, "ore");
            var r = PovesteaSat.Instanta.RamuraCu(m.ramura);
            if (r != null) o += r.replici.Sum(x => Numar(x.efecte, "ore"));
            return o;
        }

        /// <summary>Whether a thing to press (no person: the mill's work, the tracks in the forest) has something to be done
        /// at an hour, not only words.</summary>
        public static bool AreTreaba(string discutie, float ora)
        {
            var p = PovesteaSat.Instanta;
            if (p == null || string.IsNullOrEmpty(discutie)) return false;
            if (discutie.StartsWith("@")) return true;
            var st = p.starturi.FirstOrDefault(x => x.cine == discutie && Tine(x.cere, ora));
            var r = st != null && st.ramuri.Count > 0 ? p.RamuraCu(st.ramuri[0]) : null;
            if (r != null)
                return r.alegeri.Count > 0 || !r.sfarsit && p.meniuri.Any(m => m.cine == discutie && Tine(m.cere, ora));
            var d = p.discutii.FirstOrDefault(x => x.cine == discutie && Tine(x.cere, ora));
            return d != null && d.optiuni.Any(o => Tine(o, ora) && !string.IsNullOrEmpty(o.efecte));
        }

        /// <summary>The things to press where a target leads that have something to be done when one gets there, with that
        /// hour.</summary>
        public static List<(TintaSat tinta, float ora)> Treburi(TintaSat t, float ora)
        {
            var v = Vedere(t);
            var l = new List<(TintaSat, float)>();
            if (v == null) return l;
            foreach (var (x, _, o, _) in Inauntru(v, ora + v.minute / 60f, new List<string>(), false))
                if (string.IsNullOrEmpty(x.vedere) && x.GetComponent<PersonajSat>() == null && AreTreaba(x.discutie, o)) l.Add((x, o));
            return l;
        }

        /// <summary>The effects of a line or of a choice ("monede=-3;obiect=paine:+1").</summary>
        public static IEnumerable<(string cheie, string val)> Efecte(string efecte)
        {
            if (string.IsNullOrEmpty(efecte)) yield break;
            foreach (var b in efecte.Split(';'))
            {
                int eq = b.IndexOf('=');
                yield return eq < 0 ? (b.Trim(), "") : (b.Substring(0, eq).Trim(), b.Substring(eq + 1).Trim());
            }
        }

        public static float Numar(string efecte, string cheie)
        {
            float s = 0f;
            foreach (var (k, v) in Efecte(efecte)) if (k == cheie) s += Numarul(v);
            return s;
        }

        static float Numarul(string v) =>
            float.TryParse(v.TrimStart('+'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n : 0f;

        static string Mic(string s) => string.IsNullOrEmpty(s) ? s : char.ToLowerInvariant(s[0]) + s.Substring(1);
    }
}
