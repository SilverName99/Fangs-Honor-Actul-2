using System.Collections.Generic;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The page at a fight's end, on Act 1's small panel made larger (ui_panou, the board of "Dormi"), over the darkened
    /// fight: how it ended and how long it took; each of the group with his face, his health now against the health he
    /// came with, his armour and a word ("neatins", "−8 viață", "a căzut"); the loot, or what was lost; the
    /// items used; and one button. Enter and Space press it too. Up to six in the group.
    /// </summary>
    public class PaginaLuptei : MonoBehaviour
    {
        const float k = 1.38f;                       // against the small panel's 860 × 669.2
        const float k_L = 860f * k, k_H = 669.2f * k;
        const float k_Lat = 900f;                    // the inside's width
        const float k_Sus = 202f, k_Jos = 106f;      // the parchment's free part: from the top (under the ribbon's ends), from the bottom
        const float k_Buton = 96f;

        static Color Maro => FonturiActul1.Maro;
        static Color MaroStins => new Color(0.36f, 0.23f, 0.12f);
        static Color Rosu => new Color(0.55f, 0.07f, 0.05f);

        TemaInterfata m_Tema;
        Forme m_Forme;
        RaportLupta m_R;
        RectTransform m_Corp;
        CanvasGroup m_Grup;
        TMP_FontAsset m_F, m_FB, m_FI;
        bool m_Apasat;

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        public static PaginaLuptei Arata(RectTransform panza, TemaInterfata tema, Forme forme, RaportLupta r)
        {
            var root = Ui.Nou("Pagina luptei", panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var p = root.gameObject.AddComponent<PaginaLuptei>();
            p.m_Tema = tema;
            p.m_Forme = forme;
            p.m_R = r;
            p.Construieste(root);
            return p;
        }

        void Construieste(RectTransform root)
        {
            m_F = FonturiActul1.Georgia(m_Tema.font);
            m_FB = FonturiActul1.GeorgiaBold(m_Tema.font);
            m_FI = FonturiActul1.GeorgiaItalic(m_Tema.font);
            m_Grup = root.gameObject.AddComponent<CanvasGroup>();
            m_Grup.alpha = 0f;
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(0.6f)));
            Ui.Umple(umbra.rectTransform, -20f, -20f);   // takes the clicks: nothing under it is pressed
            var tabla = Ui.Imagine("Tabla", root, FonturiActul1.Piesa("ui_panou")).rectTransform;
            Ui.Pune(tabla, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_L, k_H), Vector2.zero);

            var titlu = Ui.Text("Titlu", tabla, m_R.titlu, 44f, new Color(243f / 255f, 223f / 255f, 174f / 255f), TextAlignmentOptions.Center, m_FB);
            titlu.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umbra(titlu, 1f);
            Ui.Pune(titlu.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(620f, 70f), new Vector2(0f, -70.3f * k));

            float inaltime = k_H - k_Sus - k_Jos;
            m_Corp = Ui.Nou("Corp", tabla);
            Ui.Pune(m_Corp, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Lat, inaltime), new Vector2(0f, -k_Sus));

            // measured first, so the page sits in the middle of the parchment however many are in the group
            float rand = m_R.oameni.Count > 4 ? 46f : 54f;
            var tx = Ui.Cerneala(Ui.Text("Text", m_Corp, Ui.Legat(m_R.text), 23f, Maro, TextAlignmentOptions.Top, m_F), 0.12f);
            float hText = tx.GetPreferredValues(tx.text, k_Lat - 40f, 400f).y + 4f;
            bool prada = m_R.prada.Count > 0, pierderi = m_R.pierderi.Count > 0, folosite = m_R.folosite.Count > 0;
            const float antet = 32f;
            float notaGrup = string.IsNullOrEmpty(m_R.notaGrup) ? 0f : 26f, nota = prada && !string.IsNullOrEmpty(m_R.notaPrada) ? 24f : 0f;
            float total = hText + 8f + antet + rand * m_R.oameni.Count + notaGrup
                        + (prada ? 8f + antet + 50f + nota : 0f) + (pierderi ? 8f + antet + 30f : 0f) + (folosite ? 8f + antet + 28f : 0f) + 10f + k_Buton;
            // more to say than there is room for: the group's rows stand closer and, if that is not enough, without their heading
            int cati = Mathf.Max(1, m_R.oameni.Count);
            float mic = (rand - 35f) * cati;
            bool antetGrup = total - inaltime <= mic;
            if (!antetGrup) total -= antet;
            float scade = Mathf.Clamp(total - inaltime, 0f, mic);
            rand -= scade / cati;
            total -= scade;
            float y = Mathf.Max(0f, (inaltime - total) * 0.5f);
            Ui.Pune(tx.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Lat - 40f, hText), new Vector2(0f, -y));
            y += hText + 8f;

            if (antetGrup) Antet("Grupul", ref y, antet);
            foreach (var o in m_R.oameni)
            {
                Rand(o, y, rand);
                y += rand;
            }
            if (notaGrup > 0f) Linie(m_R.notaGrup, y, notaGrup, MaroStins, m_FI);
            y += notaGrup;
            if (prada)
            {
                y += 8f;
                Antet("Prada", ref y, antet);
                Prada(y, 50f);
                y += 50f;
                if (nota > 0f) Linie(m_R.notaPrada, y, nota, MaroStins, m_FI);
                y += nota;
            }
            if (pierderi)
            {
                y += 8f;
                Antet("Am pierdut", ref y, antet);
                Linie(string.Join(" · ", m_R.pierderi), y, 30f, Rosu, m_FB);
                y += 30f;
            }
            if (folosite)
            {
                y += 8f;
                Antet("Am folosit", ref y, antet);
                Linie(string.Join(" · ", m_R.folosite), y, 28f, Maro, m_F);
                y += 28f;
            }
            y += 10f;
            var b = PanouMic.Buton(m_Corp, m_R.buton, new Vector2(k_Buton * 2.49f, k_Buton), 22f, m_Tema.font);
            Ui.Pune(b, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Buton * 2.49f, k_Buton), new Vector2(0f, -y));
            LaMouse.Pe(b.gameObject).clic += Apasa;
        }

        TextMeshProUGUI Scris(string s, float marime, Color c, TMP_FontAsset f, float x, float y, float w, float h, TextAlignmentOptions al)
        {
            var t = Ui.Cerneala(Ui.Text("Text", m_Corp, s, marime, c, al, f), f == m_FB ? 0.06f : 0.16f);   // (dark on parchment, as Pergament.Scrie)
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true;   // one too long for its place is set smaller, on one line
            t.fontSizeMax = marime;
            t.fontSizeMin = 12f;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return t;
        }

        void Linie(string s, float y, float h, Color c, TMP_FontAsset f) => Scris(s, 20f, c, f, 4f, y, k_Lat - 8f, h, TextAlignmentOptions.MidlineLeft);

        // the name of a part, with a fine gold line after it
        void Antet(string s, ref float y, float h)
        {
            var t = Scris(s, 20f, MaroStins, m_FB, 4f, y, 200f, h - 4f, TextAlignmentOptions.MidlineLeft);
            float w = t.GetPreferredValues(s).x + 16f;
            var l = Ui.Imagine("Linie", m_Corp, null, new Color(0.58f, 0.38f, 0.1f, 0.75f));
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(k_Lat - 8f - w, 2f), new Vector2(4f + w, -y - (h - 4f) * 0.5f));
            y += h;
        }

        // one of the group: his face, his name, his health (what this fight took, in a paler red after it), his armour, a word
        void Rand(RaportLupta.Om o, float y, float h)
        {
            float mij = -y - h * 0.5f;
            var med = Medalion.Creeaza(m_Corp, m_Tema, m_Forme, h - 12f, false, false);
            med.ArataMembru(new Grupul.Membru { fisa = o.fisa, viata = Mathf.Max(1, o.viata), armura = o.armura });
            Ui.Pune((RectTransform)med.transform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(h - 12f, h - 12f), new Vector2(30f, mij));
            foreach (var g in med.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            Scris(o.fisa != null ? o.fisa.nume : "", 21f, Maro, m_FB, 64f, y, 166f, h, TextAlignmentOptions.MidlineLeft);

            const float x0 = 240f, lung = 230f, gros = 18f;
            var fund = Ui.Imagine("Bara", m_Corp, null, new Color(0.1f, 0.05f, 0.03f));
            fund.raycastTarget = false;
            Ui.Pune(fund.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(lung, gros), new Vector2(x0, mij));
            float max = Mathf.Max(1, o.viataMax);
            void Plin(float de, float pana, Color c)
            {
                if (pana <= de) return;
                var p = Ui.Imagine("Plin", fund.rectTransform, null, c);
                p.raycastTarget = false;
                Ui.Pune(p.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2((pana - de) * (lung - 4f), gros - 4f), new Vector2(2f + de * (lung - 4f), 0f));
            }
            Plin(0f, o.viata / max, new Color(0.7f, 0.12f, 0.08f));
            Plin(o.viata / max, o.viataInainte / max, new Color(0.78f, 0.45f, 0.36f));
            Scris($"{o.viata} din {o.viataMax}", 20f, Maro, m_FB, x0 + lung + 14f, y, 106f, h, TextAlignmentOptions.MidlineLeft);
            if (o.armuraMax > 0)
            {
                var sc = Ui.Imagine("Armura", m_Corp, m_Tema.scutMic);
                sc.preserveAspect = true;
                sc.raycastTarget = false;
                Ui.Pune(sc.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(24f, 24f), new Vector2(596f, mij));
                Scris($"{o.armura}/{o.armuraMax}", 19f, Maro, m_F, 626f, y, 54f, h, TextAlignmentOptions.MidlineLeft);
            }
            var (pierdut, stari) = Cuvantul(o);
            const float lat = k_Lat - 690f;
            bool amandoua = pierdut != "" && stari != "";
            var cum = Scris(amandoua ? $"{pierdut}, {stari}" : pierdut + stari, 18f, o.cazut || stari != "" ? Rosu : MaroStins, m_FI, 686f, y, lat, h, TextAlignmentOptions.MidlineRight);
            if (amandoua && cum.GetPreferredValues(cum.text).x > lat * 1.2f)   // too small to read on one line: one under the other
            {
                cum.text = $"{pierdut}\n{stari}";
                cum.lineSpacing = -10f;   // (close together: the rows of a full page stand close too)
            }
        }

        // what he lost in it and how he comes out of it, in words (either may be empty)
        static (string pierdut, string stari) Cuvantul(RaportLupta.Om o)
        {
            bool doi = o.fisa != null && o.fisa.nume.Contains(" și ");
            string a = doi ? "au" : "a";
            int viata = o.viataInainte - o.viata, armura = o.armuraInainte - o.armura;
            string pierdut = "";
            if (o.cazut) pierdut = o.ranaGrea ? $"{a} căzut" : o.ridicat ? $"{a} căzut, {(doi ? "i-am" : "l-am")} ridicat" : $"{a} căzut, {(doi ? "s-au" : "s-a")} ridicat";
            else if (viata > 0) pierdut = armura > 0 ? $"−{viata} viață, −{armura} armură" : $"−{viata} viață";
            else if (armura > 0) pierdut = $"−{armura} armură";
            else if (viata < 0) pierdut = $"+{-viata} viață";
            var s = new List<string>();
            if (o.ranaGrea) s.Add("rană grea");
            if (o.sangereaza) s.Add("sângerează");
            if (o.otravit) s.Add(doi ? "otrăviți" : "e otrăvit");
            return (pierdut == "" && s.Count == 0 ? (doi ? "neatinși" : "neatins") : pierdut, string.Join(", ", s));
        }

        // the loot on one line: each thing with its picture; more of them than fit (a garrison's stores), all a little smaller
        void Prada(float y, float h)
        {
            const float gol = 34f;
            var texte = new List<(TextMeshProUGUI t, float lat)>();
            float total = -gol;
            foreach (var l in m_R.prada)
            {
                var t = Scris(l.text, 22f, Maro, m_FB, 0f, y, 400f, h, TextAlignmentOptions.MidlineLeft);
                float lat = t.GetPreferredValues(l.text).x + 2f;
                texte.Add((t, lat));
                total += h + 10f + lat + gol;
            }
            float f = Mathf.Min(1f, (k_Lat - 8f) / total), x = 4f;
            for (int i = 0; i < texte.Count; i++)
            {
                var icon = m_R.prada[i].monede ? m_Tema.iconMonede : m_R.prada[i].icon;
                if (icon != null)
                {
                    var ic = Ui.Imagine("Prada", m_Corp, icon);
                    ic.preserveAspect = true;
                    ic.raycastTarget = false;
                    Ui.Pune(ic.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(h * f, h * f), new Vector2(x, -y - h * 0.5f));
                    x += (h + 10f) * f;
                }
                var (t, lat) = texte[i];
                t.fontSizeMax = 22f * f;   // its size against the others', not only what its own box asks
                Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(lat * f + 1f, h), new Vector2(x, -y));
                x += (lat + gol) * f;
            }
        }

        void Update()
        {
            m_Grup.alpha = Mathf.MoveTowards(m_Grup.alpha, 1f, Time.unscaledDeltaTime / 0.3f);
            var kb = Keyboard.current;
            if (kb == null || !Ferestre.Aude(this) || Ferestre.PreaDevreme) return;   // (a last blow's key or click is not „Mai departe”)
            if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame) Apasa();
        }

        void Apasa()
        {
            if (m_Apasat) return;   // a second click while the next scene loads does nothing
            m_Apasat = true;
            m_R.apoi?.Invoke();
        }
    }
}
