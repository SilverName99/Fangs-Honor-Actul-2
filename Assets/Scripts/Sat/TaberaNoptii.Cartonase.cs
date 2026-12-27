using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    // The evening on the tray, in three parts: who is the one chosen, with his health now and in the morning; the question,
    // with his five chores on cards, his own two marked by the gold diamond; the night in short, and "Dormi". On a card
    // stands what the chore brings if he does it, by the rules (SocotealaNoptii.Vorbe.cs); the long words come when the mouse
    // rests on it. The measures are the design's own (deseneaza.py: stanga, treburile, cartonas, dreapta).
    public partial class TaberaNoptii
    {
        const float k_XCine = 40f, k_LatCine = 330f, k_DFata = 118f;                                     // who he is
        const float k_XCarti = 418f, k_YCarti = 822f, k_LatCarte = 184f, k_InaltCarte = 232f, k_Gol = 12f, k_GolGrup = 34f;   // the cards; the wider gap before his own
        const float k_XNoapte = 1480f, k_LatNoapte = 400f, k_YRand = 827f, k_Rand = 36f;                 // the night in short

        static Color LuminaAles => Tava.Rgb(255, 190, 84);
        static Color MargineAur => Tava.Rgb(255, 214, 130);

        // ---------------------------------------------------------------- who he is

        void CineE(RectTransform p, SocotealaNoptii s)
        {
            if (m_Ales == null) return;
            var m = m_Ales;
            var om = s.oameni[m];
            Fata(p, m, k_XCine, 780f, k_DFata);
            float x = k_XCine + k_DFata + 20f, lat = k_XCine + k_LatCine - x;
            m_T.Rand(p, m.fisa.nume, m_T.titlu, 36f, Tava.Aur, x, 797f, 0f, lat);
            BaraSchimbata(p, m, m.viata, om.viata, x + 2f, 822f, lat - 4f, 13f);
            m_T.Rand(p, $"{m.viata} din {m.ViataMax} viață", m_T.fb, 22f, m.viata * 4 < m.ViataMax ? Rosu : Tava.Crem, x, 861f, 0f, lat);
            Color c = om.viata > m.viata ? Verde : om.viata < m.viata ? Rosu : Tava.Crem;
            m_T.Rand(p, $"dimineață: <color=#{Tava.Hex(c)}>{om.viata}</color>", m_T.fb, 22f, Tava.CremStins, x, 890f, 0f, lat);

            var (text, rau) = CumE(m, s);
            m_T.Rand(p, text, rau ? m_T.fb : m_T.fi, 21f, rau ? Rosu : Tava.CremStins, k_XCine, 932f, 0f, k_LatCine);
            Linie(p, k_XCine, 966f, k_LatCine, 1f, Tava.Rgb(104, 74, 40));
            m_T.Rand(p, "Pentru toți deodată", m_T.f, 20f, Tava.CremStins, k_XCine, 984f);
            ButonLinistit(p, "Ca aseară", k_XCine, 1003f, 140f, 46f, s_Aseara.Count > 0 ? () => DaTuturor(true) : (Action)null, "Fiecare face ce a făcut noaptea trecută.");
            ButonLinistit(p, "Împarte singur", k_XCine + 152f, 1003f, k_LatCine - 152f, 46f, () => DaTuturor(false), "Treburile, după nevoi: rănile, rațiile, lemnele, straja.");
            if (m.fisa.nume != "Vale") PeFata(p, m, s);
        }

        // over his face and his name, when the mouse rests there: what he would like tonight, how much he trusts Vale, the word given
        void PeFata(RectTransform p, Grupul.Membru m, SocotealaNoptii s)
        {
            var c = GrupulPeDrum.CuvantulDat(m.fisa.nume);
            // (Elian asks for the wounded, and Bram for the dented armour, when there are any)
            bool cere = c != null && (c.id == "elian" ? m_Membri.Any(x => x.viata < x.ViataMax || x.noptiRanaGrea > 0) : c.id != "bram" || m_Membri.Any(x => x.armura < x.ArmuraMax));
            var l = new List<string>();
            if (cere) l.Add($"<i>„{c.seara}”</i>");
            l.Add(Grupul.LaPlafon(m.fisa.nume) ? GrupulPeDrum.RandPlafon(m.fisa.nume) : GrupulPeDrum.RandIncredere(m.fisa.nume) + ".");
            if (c != null) l.Add(CumETinut(c, s));
            var z = Ui.Imagine("Pe fata", p, null, Color.clear);
            Tava.La(z.rectTransform, k_XCine, 776f, k_LatCine, 126f);
            var lm = LaMouse.Pe(z.gameObject);
            lm.intra += () => Explica(m.fisa.nume, string.Join("\n", l));
            lm.iese += FaraExplicatie;
        }

        // the word given to him, and how it stands
        string CumETinut(GrupulPeDrum.Cuvant c, SocotealaNoptii s) => $"Cuvântul dat: „{c.vorba}” "
            + (GrupulPeDrum.Calcat(c) ? "L-ai călcat." : GrupulPeDrum.Spus(c) ? "L-ai ținut." : Calcate(s).Contains(c) ? $"Îl calci în seara asta: {c.deCe}." : "Îl ții.");

        // what weighs on him now, the worst first; then the word given to him; with nothing, where to click next
        (string text, bool rau) CumE(Grupul.Membru m, SocotealaNoptii s)
        {
            bool doi = m.fisa.nume.Contains(" și ");
            if (s.flamanzi.Contains(m)) return ($"Se culcă {(doi ? "flămânzi" : "flămând" + SocotealaNoptii.A(m))}: −{TreburiTabara.Flamand} viață.", true);
            if (m.noptiOtrava > 0) return ($"Otrava îi ia {TreburiTabara.RanaUrataPeNoapte} viață pe noapte.", true);
            if (m.noptiSangerare > 0) return ($"Rana îi ia {TreburiTabara.RanaUrataPeNoapte} viață pe noapte.", true);
            if (m.noptiRanaGrea > 0 && s.oameni[m].alifie) return ($"Alifia {(doi ? "le" : "îi")} închide rana grea.", false);
            if (m.noptiRanaGrea > 0) return s.oameni[m].inchisa ? (m_Treburi[m] == Treaba.Oblojirea ? "Își închide și rana lui." : $"Elian {(doi ? "le" : "îi")} închide rana grea.", false) : ($"Rană grea: {(doi ? "țintesc" : "țintește")} mai prost.", true);
            if (m.obosit) return (doi ? "Sunt obosiți: țintesc mai prost." : $"E obosit{SocotealaNoptii.A(m)}: țintește mai prost.", true);
            if (GrupulPeDrum.CuvantulDat(m.fisa.nume) is { } c && GrupulPeDrum.DeTinut(c)) return Calcate(s).Contains(c) ? (DeCe(c), true) : ($"„{c.vorba}”", false);
            return m_LaRand.Count > 1 ? ("Alege pe altcineva la foc.", false) : ("", false);
        }

        static string DeCe(GrupulPeDrum.Cuvant c) => char.ToUpper(c.deCe[0]) + c.deCe.Substring(1) + ".";

        // his face, cut round, in the light of the one chosen
        void Fata(RectTransform p, Grupul.Membru m, float x, float y, float d, bool ales = true)
        {
            if (ales) Tava.Contur(p, "Tabara/lumina_fata", new Rect(x, y, d, d), LuminaAles);
            var fond = Ui.Imagine("Fata " + Numele(m), p, m_Forme.disc, Tava.Rgb(92, 60, 34));
            fond.raycastTarget = false;
            Tava.La(fond.rectTransform, x, y, d, d);
            fond.gameObject.AddComponent<Mask>();
            var chip = Ui.Imagine("Chip", fond.transform, m.fisa.fata);
            chip.raycastTarget = false;
            Ui.Umple(chip.rectTransform);
            float rama = 2f / k_DFata * d;
            Tava.Pune(p, "Tabara/inel_fata", x - rama, y - rama, d + 2f * rama, d + 2f * rama, ales ? MargineAur : Tava.Rgb(160, 116, 62));
        }

        // the bar of his health, and over it the part that changes until the morning: gained in green, lost in dark red
        static void BaraSchimbata(RectTransform p, Grupul.Membru m, int acum, int apoi, float x, float y, float w, float h)
        {
            float unul = w / Mathf.Max(1, m.ViataMax);
            Tava.Bara(p, x, y, w, h, acum * unul / w);
            if (acum == apoi) return;
            var c = Ui.Imagine("Schimbarea", p, null, apoi > acum ? Tava.Rgb(150, 186, 96) : Tava.Rgb(110, 60, 40));
            c.raycastTarget = false;
            Tava.La(c.rectTransform, x + Mathf.Min(acum, apoi) * unul, y, Mathf.Abs(apoi - acum) * unul, h);
        }

        static void Linie(RectTransform p, float x, float y, float w, float h, Color c)
        {
            var l = Ui.Imagine("Linie", p, null, c);
            l.raycastTarget = false;
            Tava.La(l.rectTransform, x, y, w, h);
        }

        // a quiet button: only its edge and its words
        RectTransform ButonLinistit(RectTransform p, string text, float x, float y, float w, float h, Action clic, string fisa = null)
        {
            bool poate = clic != null;
            var b = Ui.Nou("Buton " + text, p);
            Ui.Pune(b, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(w, h), new Vector2(x + w / 2f, -y - h / 2f));
            var fond = Tava.Pune(b, "Tabara/buton", 0f, 0f, w, h, new Color(1f, 1f, 1f, poate ? 1f : 0.45f), true);
            fond.raycastTarget = true;
            m_T.Rand(b, text, m_T.f, 21f, poate ? Tava.CremStins : Tava.Rgb(128, 108, 82), w / 2f, h / 2f - 1f, 0.5f, w - 16f);
            var rama = Tava.Pune(b, "loc_rama", 0f, 0f, w, h, new Color(1f, 0.84f, 0.51f, 0.5f), true);
            rama.enabled = false;
            var lm = LaMouse.Buton(b.gameObject, poate ? 1.03f : 1f);
            lm.intra = () => { rama.enabled = poate; if (fisa != null) Explica(text, poate ? fisa : "Nu e încă nicio noapte de repetat."); };
            lm.iese = () => { rama.enabled = false; FaraExplicatie(); };
            lm.clic = clic;
            return b;
        }

        // ---------------------------------------------------------------- his five chores

        void Treburile(RectTransform p)
        {
            if (m_Ales == null) return;
            Desparte(p, 394f);
            m_T.Rand(p, $"Ce face {Numele(m_Ales)} în seara asta?", m_T.titlu, 28f, Tava.Aur, k_XCarti, 790f);
            var l = TreburiTabara.Pentru(m_Ales);
            float x = k_XCarti;
            for (int i = 0; i < l.Count; i++)
            {
                bool aLui = TreburiTabara.Toate[l[i]].abilitate;
                if (aLui && (i == 0 || !TreburiTabara.Toate[l[i - 1]].abilitate))
                {
                    if (i > 0) x += k_GolGrup - k_Gol;
                    AleLui(p, x, (l.Count - i) * (k_LatCarte + k_Gol) - k_Gol);
                }
                Cartonasul(p, l[i], x, aLui);
                x += k_LatCarte + k_Gol;
            }
        }

        // over his own two: whose they are, between two thin lines
        void AleLui(RectTransform p, float x, float lat)
        {
            string nume = Numele(m_Ales);
            var t = m_T.Rand(p, "doar " + (nume == "Kaia" ? "ale Kaiei" : nume == "Tessa" ? "ale Tessei" : "ale lui " + nume), m_T.fi, 22f, Tava.CremStins, x + lat / 2f, 792f, 0.5f);
            float l = (lat - Tava.Lat(t)) / 2f - 12f - 4f;
            Linie(p, x + 4f, 793f, l, 1.5f, Tava.Rgb(150, 108, 58));
            Linie(p, x + lat - 4f - l, 793f, l, 1.5f, Tava.Rgb(150, 108, 58));
        }

        void Cartonasul(RectTransform p, Treaba t, float x, bool aLui)
        {
            var info = TreburiTabara.Toate[t];
            bool ales = m_Treburi[m_Ales] == t;
            string nu = TreburiTabara.DeCeNu(m_Ales, t);   // (not tonight: dimmed, and why)
            const float w = k_LatCarte, h = k_InaltCarte, desen = 106f;
            var c = Ui.Nou("Treaba " + info.nume, p);
            Ui.Pune(c, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(w, h), new Vector2(x + w / 2f, -k_YCarti - h / 2f));   // (it grows from its middle)
            if (ales) Tava.Contur(c, "Tabara/lumina_cartonas", new Rect(0f, 0f, w, h), LuminaAles);
            Tava.Pune(c, ales ? "Tabara/cartonas_ales" : "Tabara/cartonas", 0f, 0f, w, h).raycastTarget = true;
            var rama = Tava.Pune(c, "loc_rama", 0f, 0f, w, h, Tava.Rgb(255, 214, 130, 0.55f), true);
            rama.enabled = false;
            var la = new Rect((w - desen) / 2f, 12f, desen, desen);
            Tava.Contur(c, "Tabara/umbra_desen", la, Color.black, 3f);
            Tava.Desen(c, Iconita(info.icon), la, ales ? Color.white : Tava.Rgb(210, 214, 223, nu != null ? 0.35f : 1f));

            float y = 139f;
            foreach (var rand in Randurile(info.nume, m_T.fb, 22f, w - 10f))
            {
                m_T.Rand(c, rand, m_T.fb, 22f, ales ? Tava.Rgb(255, 244, 214) : nu != null ? Tava.CremStins : Tava.Crem, w / 2f, y, 0.5f);
                y += 25f;
            }
            y += 3f;
            var plan = ales ? m_Treburi : new Dictionary<Grupul.Membru, Treaba>(m_Treburi) { [m_Ales] = t };
            foreach (var (text, fel) in nu != null ? new List<(string, int)> { ($"cu rana grea, nu {(m_Ales.fisa.nume.Contains(" și ") ? "pot" : "poate")}", -1) } : Socoteala(plan).PeCartonas(m_Ales))
                foreach (var rand in Randurile(text, m_T.f, 20f, w - 10f))
                {
                    // (one nearly as wide as the card is set a little smaller, off its frame: "mâine doarme în șa")
                    m_T.Rand(c, rand, m_T.f, Latul(rand, m_T.f, 20f) > w - 20f ? 18.5f : 20f, Culoarea(fel), w / 2f, y, 0.5f);
                    y += 23f;
                }
            if (ales && t == Treaba.VorbaBuna && m_Membri.Count > 2) m_T.Rand(c, "clic: cu altcineva", m_T.fi, 18f, Tava.CremStins, w / 2f, y, 0.5f);
            if (aLui) Tava.Pune(c, "romb_plin", w / 2f - 10.8f, -10.8f, 21.6f, 21.6f);

            var lm = LaMouse.Buton(c.gameObject, ales || nu != null ? 1f : 1.02f);
            lm.intra = () => { rama.enabled = !ales && nu == null; Explica(info.nume, nu ?? Lamurire(m_Ales, t)); };
            lm.iese = () => { rama.enabled = false; FaraExplicatie(); };
            if (nu == null) lm.clic = () => Da(t);
        }

        // a text broken into rows no wider than this, word by word; a word left alone on the last row takes the one before it along
        // (as Ui.Legat does in a text that breaks by itself), but for a small one that would stay alone in its turn ("+1")
        List<string> Randurile(string text, TMP_FontAsset font, float marime, float lat)
        {
            var r = new List<string>();
            float spatiu = Latul("n n", font, marime) - 2f * Latul("n", font, marime), plin = 0f;
            foreach (var c in text.Split(' '))
            {
                float l = Latul(c, font, marime);
                if (r.Count > 0 && plin + spatiu + l <= lat)
                {
                    r[r.Count - 1] += " " + c;
                    plin += spatiu + l;
                }
                else
                {
                    r.Add(c);
                    plin = l;
                }
            }
            int u = r.Count - 1, i = u > 0 ? r[u - 1].LastIndexOf(' ') : -1;
            if (i > 3 && !r[u].Contains(' ') && Latul(r[u - 1].Substring(i + 1), font, marime) + spatiu + plin <= lat)
            {
                r[u] = r[u - 1].Substring(i + 1) + " " + r[u];
                r[u - 1] = r[u - 1].Substring(0, i);
            }
            return r;
        }

        // how wide a word is: measured once, then only made larger or smaller (the night's pages try their rows at many sizes)
        readonly Dictionary<(TMP_FontAsset, string), float> m_Late = new Dictionary<(TMP_FontAsset, string), float>();

        float Latul(string text, TMP_FontAsset font, float marime)
        {
            if (!m_Late.TryGetValue((font, text), out float l)) m_Late[(font, text)] = l = m_T.Lat(text, font, 100f);
            return l * marime / 100f;
        }

        // the long words of a chore: what it is, and how good he is at it
        string Lamurire(Grupul.Membru m, Treaba t)
        {
            string cum = TreburiTabara.Cum(t);
            if (t == Treaba.VorbaBuna && m_Membri.Find(x => x.fisa.nume == m_VorbaCu) is { } cu)
                return $"{cum}\n<i>În seara asta, cu {Numele(cu)}{(Grupul.LaPlafon(m_VorbaCu) ? ". " + GrupulPeDrum.RandPlafon(m_VorbaCu) : $": încrederea {GrupulPeDrum.Lui(m_VorbaCu)} e {Grupul.IncredereaLui(m_VorbaCu)} din {Grupul.IncredereMax}.")}</i>";
            return t == Treaba.Lemne ? $"{cum}\n<i>{(m.fisa.nume.Contains(" și ") ? "Se pricep" : "Se pricepe")}: {TreburiTabara.PricepereLemne(m)} din 3. Aici, {TreburiTabara.Locul(m_Teren).cum}.</i>" : cum;
        }

        // the card at the mouse comes only when the mouse rests: one passes over the cards all the time
        const float k_Rabdare = 0.55f;
        float m_ExplicaLa;
        (string titlu, string text) m_Explica;

        void Explica(string titlu, string text)
        {
            m_Explica = (titlu, text);
            m_ExplicaLa = Time.unscaledTime + k_Rabdare;
        }

        void FaraExplicatie()
        {
            m_ExplicaLa = 0f;
            m_T?.FaraFisa();
        }

        void Explicatia()
        {
            // (nor while the tray is about to turn to the next one, whose card is then under the mouse: it would only flash)
            if (m_ExplicaLa <= 0f || Time.unscaledTime < m_ExplicaLa || m_TreceLa > 0f) return;
            m_ExplicaLa = 0f;
            m_T.Fisa(m_Explica.titlu, m_Explica.text, k_Scandura - 6f);   // (over the plank: the numbers on the tray stay in sight)
        }

        // ---------------------------------------------------------------- the night in short

        static void Desparte(RectTransform p, float x) => Tava.Pune(p, "Tabara/despartitor", x, 784f, 1.5f, 266f, Tava.Rgb(150, 108, 58));

        void PeScurt(RectTransform p, SocotealaNoptii s)
        {
            Desparte(p, 1456f);
            m_T.Rand(p, "Noaptea, pe scurt", m_T.titlu, 28f, Tava.Aur, k_XNoapte, 790f);
            // (a sixth row while a word given is to be kept: closer together then)
            var cuvinte = GrupulPeDrum.Cuvinte.Where(GrupulPeDrum.DeTinut).ToList();
            float pas = cuvinte.Count > 0 ? 30f : k_Rand, y = k_YRand - pas;
            void Rand(Sprite semn, string text, bool rau, params (string text, Color c)[] dreapta) => RandScurt(p, y += pas, semn, text, rau, pas, dreapta);
            // more about the row just written, under the mouse
            void Lamurit(string titlu, string text)
            {
                var z = Ui.Imagine(titlu, p, null, Color.clear);
                Tava.La(z.rectTransform, k_XNoapte, y - pas / 2f, k_LatNoapte, pas);
                var lm = LaMouse.Pe(z.gameObject);
                lm.intra += () => Explica(titlu, text);
                lm.iese += FaraExplicatie;
            }
            (string, Color)[] Dela(object de, object la, Color c, string rest = "") => new[] { (de.ToString(), Tava.CremStins), (k_Sageata, c), (la.ToString(), c), (rest, Tava.CremStins) };

            // the fire: one armful burns (at a named stop perhaps two, or none). With as many left as there were it is said in words:
            // "0 > 0" was true (one brought, one burnt) and looked like a fault
            var (macar, mult) = s.LemneRamase;
            bool noroc = s.lemneFoc > 0 && Grupul.Lemne + s.lemneGata + s.lemneMin < 1, laFel = macar == mult && mult == Grupul.Lemne;
            string arde = noroc ? "Focul arde, cu puțin noroc" : !laFel ? "Focul arde · lemne" : s.lemneFoc == 0 ? "Focul arde din ce e pe loc"
                : s.lemneMax > 0 ? "Focul arde cu ce aducem" : "Focul arde din ce e la vatră";
            if (!s.foc) Rand(m_Tema.iconFoc, s.lemneMax > 0 ? "Focul arde doar cu noroc" : "Fără lemne, focul nu arde", true);
            else if (laFel) Rand(m_Tema.iconFoc, arde, false);
            else Rand(m_Tema.iconFoc, arde, false, Dela(Grupul.Lemne, macar == mult ? mult.ToString() : $"{macar}–{mult}", Tava.Crem));

            // the supper
            int luate = s.mancat + s.damb;
            string rest = s.vanatMax > 0 ? $"{Grupul.Ratii + s.vanatMin - luate}–{Grupul.Ratii + s.vanatMax - luate}" : (Grupul.Ratii - luate).ToString();
            bool foame = s.flamanzi.Count > 0;
            string cina = !foame ? (s.damb > 0 ? $"Cina, și una pentru {Animale.Zimbrac}" : "Cina pentru toți · rații") : s.flamanzi.Count == m_Membri.Count ? (s.damb > 0 ? "Toți flămânzi" : "Toți se culcă flămânzi")
                : (s.flamanzi.Count == 1 ? $"Flămând{SocotealaNoptii.A(s.flamanzi[0])}: " : "Flămânzi: ") + (s.flamanzi.Count > (s.damb > 0 ? 1 : 2) ? $"{s.flamanzi.Count} din {m_Membri.Count}" : string.Join(", ", s.flamanzi.Select(Numele)));
            if (foame && Ratia.CateSePot > 0) cina = Ratia.CateSePot == 1 ? "Fă rația din merinde: iese una" : $"Fă rații din merinde: ies {Ratia.CateSePot}";   // (the food is in the backpack)
            else if (foame && s.damb > 0) cina += $" ({Animale.Zimbrac} ia una)";   // (else the numbers beside it would not add up)
            Rand(m_Tema.iconRatii, cina, foame, Dela(Grupul.Ratii, rest, foame ? Rosu : Tava.Crem));
            if (Animale.AreZimbrac && m_Teren == "padure")
                Lamurit(Animale.Zimbrac, Animale.AreOvaz ? "În pădure n-are ce paște: mănâncă din sacul de ovăz, nu din rații." : "În pădure n-are ce paște: ia o rație din desagi, înaintea tuturor.");

            // the watch: green when it is as good as it gets, red when there is none (where no beast comes, none is needed)
            var deStraja = s.straja.Select(Numele).ToList();
            bool caini = deStraja.Count == 0 && TreburiTabara.PazaLa(0, m_Popas) > 0, damb = deStraja.Count == 0 && !caini && Animale.DambLaFoc(s.foc);
            bool nimeni = deStraja.Count == 0 && !caini && !damb && s.atac > 0f;
            string cine = caini ? "Veghează câinii stânei" : damb ? $"{Animale.Zimbrac} doarme lângă foc" : deStraja.Count == 0 ? "Nimeni nu veghează" : deStraja.Count > 2 ? $"Veghează {deStraja.Count} oameni" : "Veghează " + string.Join(" și ", deStraja);
            Color c = nimeni ? Rosu : s.atac <= TreburiTabara.Locul(m_Teren).atac * 0.25f ? Verde : Tava.Crem;
            Rand(Iconita("Straja"), cine, nimeni, ("risc " + SocotealaNoptii.Procent(s.atac), c));

            if (Animale.AreZimbrac)   // (under the mouse, the zimbrac's part in it)
                Lamurit(Animale.Zimbrac, s.foc ? "Doarme lângă foc: fiarele vin mai rar, iar grupul nu e prins în somn." : "Fără foc nu se culcă, iar în noaptea asta nu dă de veste.");

            // everybody's health
            Rand(m_Tema.inima, "Viața tuturor", false, s.viata == s.viataDupa ? new[] { (s.viata.ToString(), Tava.Crem), (" din " + s.viataMax, Tava.CremStins) }
                : Dela(s.viata, s.viataDupa, s.viataDupa > s.viata ? Verde : Rosu, " din " + s.viataMax));

            var (semn, text, rau) = Maine(s);
            Rand(semn, text, rau);
            if (cuvinte.Count > 0)
            {
                // the word given: whether tonight keeps it; whose each is and what it asks, under the mouse
                var rele = Calcate(s);
                if (rele.Count == 0) Rand(Iconita("VorbaBuna"), "Cuvântul dat", false, ("se ține", Verde));
                else Rand(Iconita("VorbaBuna"), rele.Count == 1 ? $"Calci cuvântul dat {GrupulPeDrum.Al(rele[0].nume)}" : rele.Count > 2 ? $"Calci {rele.Count} din {cuvinte.Count} cuvinte date"
                    : "Calci cuvântul dat: " + string.Join(", ", rele.Select(x => TreburiTabara.Scurt(x.nume))), true);
                Lamurit("Cuvântul dat", string.Join("\n", cuvinte.Select(x => $"{TreburiTabara.Scurt(x.nume)}: „{x.vorba}”{(rele.Contains(x) ? $" <color=#{Tava.Hex(Rosu)}>{DeCe(x)}</color>" : "")}")));
            }
            Fapta(p, "Dormi", m_Tema.iconCort, Dormiti, DinRucsac(p, s));
        }

        const string k_Sageata = ">";

        // a row of the short account at the tray's right: a small picture, what it says, and at the end a number, or how it
        // changes; a trouble in red. The rows are so far apart (pas), and with many of them smaller
        void RandScurt(RectTransform p, float y, Sprite semn, string text, bool rau, float pas, params (string text, Color c)[] dreapta)
        {
            float x = k_XNoapte + k_LatNoapte, d = Mathf.Min(32f, pas), m = pas < 25f ? 19f : 21f;
            Tava.Umbra(p, k_XNoapte + 16f, y + 3f, 20f, 18f, 0.6f);
            Tava.Desen(p, semn, Tava.Potrivit(semn, k_XNoapte + 16f, y, d, d));
            foreach (var (t, c) in dreapta.Reverse())
                if (t == k_Sageata)
                {
                    Tava.Pune(p, "sageata", x - 28f, y - 7f, 20f, 16f, c);
                    x -= 34f;
                }
                else x -= Tava.Lat(m_T.Rand(p, t, m_T.fb, m, c, x, y, 1f));
            m_T.Rand(p, text, rau ? m_T.fb : m_T.f, m, rau ? Rosu : Tava.Crem, k_XNoapte + 46f, y, 0f, x - k_XNoapte - 46f - 12f);
        }

        // the row about tomorrow: who will be tired or wounded; without that, what the evening gives for the day
        (Sprite, string, bool) Maine(SocotealaNoptii s)
        {
            var obositi = m_Membri.Where(m => s.oameni[m].obosit).ToList();
            var raniti = m_Membri.Where(m => s.oameni[m].ranit || s.oameni[m].ranaGrea).ToList();
            string Cum(List<Grupul.Membru> l, string unul, string mai) => l.Count > 1 ? "sunt " + mai : "e " + unul + SocotealaNoptii.A(l[0]);
            string Cine(List<Grupul.Membru> l) => l.Count == m_Membri.Count && l.Count > 1 ? "toți" : l.Count > 2 ? l.Count.ToString() : string.Join(" și ", l.Select(Numele));
            if (raniti.Count > 0)
            {
                var semn = !raniti.Any(m => s.oameni[m].ranit) ? m_Tema.RanaGrea : raniti.Any(m => m.noptiOtrava > 1) ? m_Tema.stareOtrava : m_Tema.stareSangerare;
                return obositi.Count == 0 ? (semn, $"Mâine, {Cine(raniti)} {Cum(raniti, "tot rănit", "tot răniți")}", false)
                    : raniti.Count > 1 || obositi.Count > 1 ? (semn, $"Mâine: {raniti.Count} tot {(raniti.Count > 1 ? "răniți" : "rănit")}, {obositi.Count} {(obositi.Count > 1 ? "obosiți" : "obosit")}", false)
                    : (semn, raniti[0] == obositi[0] ? $"Mâine, {Cine(raniti)} e tot rănit{SocotealaNoptii.A(raniti[0])} și obosit{SocotealaNoptii.A(raniti[0])}" : $"Mâine, {Cine(raniti)} tot rănit{SocotealaNoptii.A(raniti[0])}, {Cine(obositi)} obosit{SocotealaNoptii.A(obositi[0])}", false);
            }
            if (obositi.Count > 0) return (m_Tema.iconObosit, $"Mâine, {Cine(obositi)} {Cum(obositi, "obosit", "obosiți")}", false);
            var (bune, _) = s.Maine();
            return bune.Count > 0 ? (m_Tema.vremeSenin, "Mâine: " + string.Join(", ", bune), false)
                : s.inSa != null ? (m_Tema.iconCal, $"Mâine, {Numele(s.inSa)} doarme în șa", false) : (m_Tema.vremeSenin, "Mâine, o zi ca oricare alta", false);
        }

        // the one lit button of the tray, always in the same place: "Dormi", then what goes on with the night
        void Fapta(RectTransform p, string text, Sprite semn, Action clic, float stanga = 0f)
        {
            float w = k_LatNoapte - stanga, h = 52f;
            float desen = semn != null ? 44f : 0f, gol = semn != null ? 14f : 0f;
            var b = m_T.Buton(p, "", k_XNoapte + stanga, 1002f, w, h, 28f, clic, true);
            b.name = "Buton";
            var cerneala = Tava.Rgb(48, 28, 14);
            float x = (w - (desen + gol + m_T.Lat(text, m_T.fb, 28f))) / 2f;
            // (the crossed swords are a plain white shape: in the letters' ink)
            if (semn != null) Tava.Desen(b, semn, semn == Pictograme.Sabii ? new Rect(x + 6f, 10f, 32f, 32f) : Tava.Potrivit(semn, x + desen / 2f, h / 2f, desen, h), semn == Pictograme.Sabii ? cerneala : Color.white);
            m_T.Rand(b, text, m_T.fb, 28f, cerneala, x + desen + gol, h / 2f - 2f, 0f, 0f, false);
        }
    }
}
