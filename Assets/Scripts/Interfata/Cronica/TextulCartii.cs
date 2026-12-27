using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The words of the book, read from Resources/Cartea/&lt;language&gt;: 0_carte.txt has the book's own (its title, "Cuprins"),
    /// every other file is a chapter, in the order of the names, so a chapter or a part is added without any code (how a file
    /// is written stands at the top of 0_carte.txt).
    /// </summary>
    public class TextulCartii
    {
        public class Parte
        {
            public string titlu = "";
            public readonly List<string> paragrafe = new List<string>();
        }

        public class Capitol
        {
            public string titlu = "", subtitlu = "";
            public readonly List<Parte> parti = new List<Parte>();
        }

        public string titlu = "Cronica Aldariei", cuprins = "Cuprins", parte = "Partea", nescris = "Se scrie încă.", harta = "Harta Aldenorului", hartaScurt = "Harta";
        public readonly List<Capitol> capitole = new List<Capitol>();

        /// <summary>The book in that language ("ro", "en"); a language without chapters gets the Romanian ones.</summary>
        public static TextulCartii Citeste(string limba)
        {
            var t = new TextulCartii();
            var fisiere = Resources.LoadAll<TextAsset>("Cartea/" + limba).OrderBy(f => f.name, System.StringComparer.Ordinal).ToList();
            if (limba != "ro" && fisiere.Count < 2) return Citeste("ro");
            foreach (var f in fisiere)
                if (f.name.StartsWith("0_")) t.Cuvintele(f.text);
                else t.capitole.Add(Capitolul(f.text));
            return t;
        }

        static IEnumerable<string> Randuri(string text) => text.Replace("\r", "").Split('\n').Where(r => !r.StartsWith("#")).Select(r => r.Trim());

        static bool Cheie(string rand, string cheie, out string valoare)
        {
            bool da = rand.StartsWith(cheie + "=");
            valoare = da ? rand.Substring(cheie.Length + 1).Trim() : null;
            return da;
        }

        void Cuvintele(string text)
        {
            foreach (var r in Randuri(text))
                if (Cheie(r, "titlu", out var v)) titlu = v;
                else if (Cheie(r, "cuprins", out v)) cuprins = v;
                else if (Cheie(r, "parte", out v)) parte = v;
                else if (Cheie(r, "nescris", out v)) nescris = v;
                else if (Cheie(r, "harta", out v)) harta = v;
                else if (Cheie(r, "harta_scurt", out v)) hartaScurt = v;
        }

        static Capitol Capitolul(string text)
        {
            var c = new Capitol();
            Parte p = null;
            var acum = new StringBuilder();
            void Gata()
            {
                if (acum.Length > 0) p?.paragrafe.Add(acum.ToString());
                acum.Clear();
            }
            foreach (var r in Randuri(text))
            {
                if (Cheie(r, "parte", out var v))
                {
                    Gata();
                    c.parti.Add(p = new Parte { titlu = v });
                }
                else if (p == null && Cheie(r, "titlu", out v)) c.titlu = v;
                else if (p == null && Cheie(r, "subtitlu", out v)) c.subtitlu = v;
                else if (r == "") Gata();
                else acum.Append(acum.Length > 0 ? " " : "").Append(r);   // (a paragraph may be broken on more rows in the file)
            }
            Gata();
            return c;
        }

        // ---------------------------------------------------------------- the words cut at the end of a row

        const string k_Vocale = "aeiouăâîAEIOUĂÂÎ";

        /// <summary>The text with soft hyphens in its long words, so that the justified rows have no holes: between a vowel and
        /// "consonant + vowel", and in the middle of two consonants, but for those that belong together (Romanian's own rules, only
        /// the sure ones). *so* is in italics.</summary>
        public static string Pregatit(string s)
        {
            var b = new StringBuilder(s.Length + 64);
            bool cursiv = false;
            for (int i = 0; i < s.Length;)
            {
                if (s[i] == '*')
                {
                    b.Append(cursiv ? "</i>" : "<i>");
                    cursiv = !cursiv;
                    i++;
                    continue;
                }
                int j = i;
                while (j < s.Length && char.IsLetter(s[j])) j++;
                if (j == i)
                {
                    b.Append(s[i++]);
                    continue;
                }
                Despartit(b, s, i, j);
                i = j;
            }
            return b.ToString();
        }

        static bool Vocala(char c) => k_Vocale.IndexOf(c) >= 0;

        static void Despartit(StringBuilder b, string s, int de, int la)
        {
            for (int i = de; i < la; i++)
            {
                // a cut before s[i]: at least three letters on each side, a vowel at the end of what stays and one in what goes on
                if (la - de >= 7 && i - de >= 3 && la - i >= 3 && !Vocala(s[i]) && Vocala(s[i + 1]))
                {
                    char a = char.ToLower(s[i - 1]), c = char.ToLower(s[i]);
                    bool dupaVocala = Vocala(a);
                    bool dupaConsoana = !dupaVocala && Vocala(s[i - 2]) && c != 'l' && c != 'r' && c != 'h' && !(a == 'c' && c == 't');
                    if (dupaVocala || dupaConsoana) b.Append('\u00AD');
                }
                b.Append(s[i]);
            }
        }
    }
}
