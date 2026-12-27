using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The menu in the game, as Act 1's: the hanging wooden board (ui_meniu_panou, 1728 × 1080 of the 1920 × 1080 stage)
    /// with its title on the blue band and the big parchment buttons with their icons, two to a row (the measures are
    /// Act 1's, data/aranjare/ui.json). "Continuă" (back to the game), "Opțiuni", "Meniul principal" and "Ieșire"; under
    /// them, when the journey was last saved. The last two ask first, and say what leaving does: the journey is saved
    /// where the group stands still, else what came after the last save is lost (<see cref="Salvare"/>). The options are
    /// on the same board: the sound in steps and the full screen. The start menu opens the options alone
    /// (<see cref="ArataOptiunile"/>), with "Ieșire" beside "Înapoi".
    /// </summary>
    public class MeniulJocului : MonoBehaviour
    {
        public static MeniulJocului Deschis => Ferestre.Cea<MeniulJocului>();

        const float k_Latime = 1728f, k_Inaltime = 1080f, k_Sus = 305f, k_Jos = 127f, k_Lateral = 250f;
        const float k_Corp = k_Latime - 2f * k_Lateral;

        static readonly Color k_Titlu = new Color(243f / 255f, 223f / 255f, 174f / 255f);

        RectTransform m_Panza, m_Tabla, m_Corp;
        TMP_FontAsset m_Altfel;
        TextMeshProUGUI m_Titlu;
        bool m_DoarOptiuni, m_InOptiuni;
        Forme m_Forme;

        // the options, as they are shown
        readonly List<Image> m_Trepte = new List<Image>(), m_Viteze = new List<Image>();
        TextMeshProUGUI m_CatSunet, m_EcranText;
        float m_VeziEcranul;

        /// <summary>Makes the menu on <paramref name="panza"/>, hidden: the caller shows it (over its blurred screen).</summary>
        public static MeniulJocului Creeaza(RectTransform panza, TMP_FontAsset altfel) => Nou(panza, altfel, 0.3f, false);

        /// <summary>The options alone, over the start menu.</summary>
        public static MeniulJocului ArataOptiunile(RectTransform panza, TMP_FontAsset altfel)
        {
            var m = Nou(panza, altfel, 0.6f, true);
            m.gameObject.SetActive(true);
            return m;
        }

        static MeniulJocului Nou(RectTransform panza, TMP_FontAsset altfel, float voal, bool doarOptiuni)
        {
            var root = Ui.Nou("Meniul jocului", panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var m = root.gameObject.AddComponent<MeniulJocului>();
            m.m_Panza = panza;
            m.m_Altfel = altfel;
            m.m_DoarOptiuni = doarOptiuni;
            m.Construieste(voal);
            root.gameObject.SetActive(false);   // only now: TextMeshPro doesn't measure words that are not shown
            return m;
        }

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra, estompat: true);
        void OnDisable() => Ferestre.Inchide(this);

        void Construieste(float voal)
        {
            var root = (RectTransform)transform;
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(voal)));   // takes the clicks beside the board
            Ui.Umple(umbra.rectTransform, -20f, -20f);
            var tabla = Ui.Imagine("Tabla", root, FonturiActul1.Piesa("ui_meniu_panou"));
            m_Tabla = tabla.rectTransform;
            Ui.Pune(m_Tabla, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_Latime, k_Inaltime), Vector2.zero);
            m_Titlu = Ui.Umbra(Ui.Text("Titlu", m_Tabla, "", 66f, k_Titlu, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Altfel)), 1f);
            m_Titlu.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(m_Titlu.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(560f, 100f), new Vector2(0f, -158f));
            if (m_DoarOptiuni) Optiunile();
            else Butoanele();
        }

        RectTransform CorpNou(string titlu)
        {
            if (m_Corp != null)
            {
                m_Corp.gameObject.SetActive(false);
                Destroy(m_Corp.gameObject);
            }
            m_Trepte.Clear();
            m_Viteze.Clear();
            m_CatSunet = m_EcranText = null;
            m_Titlu.text = titlu;
            m_Corp = Ui.Nou("Corp", m_Tabla);
            Ui.Pune(m_Corp, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Corp, k_Inaltime - k_Sus - k_Jos), new Vector2(0f, -k_Sus));
            Ferestre.Schimbat();   // (the second click of a double one finds other buttons there)
            return m_Corp;
        }

        // ---------------------------------------------------------------- the four buttons

        void Butoanele()
        {
            m_InOptiuni = false;
            CorpNou("Meniu");
            var b = new (string text, string icon, Action clic)[]
            {
                ("Continuă", "ui_icon_continua", Inchide),
                ("Opțiuni", "ui_icon_optiuni", Optiunile),
                ("Meniul principal", "ui_icon_meniul_principal", () => Intreaba("Meniul principal", "Mergi la meniu", Joc.LaMeniu)),
                ("Ieșire", "ui_icon_iesire", () => Intreaba("Ieșire", "Ieși din joc", Joc.Iesire)),
            };
            const float h = 165f, ry = 44f, rx = 46f;
            float w = (k_Corp - rx) / 2f;
            float y0 = -((m_Corp.sizeDelta.y - 2f * h - ry) / 2f);
            for (int i = 0; i < b.Length; i++)
                Butonul(b[i].text, b[i].icon, b[i].clic, new Vector2(w, h), new Vector2(i % 2 == 0 ? -(w + rx) / 2f : (w + rx) / 2f, y0 - i / 2 * (h + ry)));
            string ultima = Salvare.Ultima == null ? "Jocul nu e salvat încă."
                : $"{(Salvare.AltaCalatorie is string alta ? "Salvare " + alta : "Ultima salvare")}: {Salvare.Ultima.UndeSiCand(true)}";
            var t = Ui.Umbra(Ui.Text("Ultima salvare", m_Corp, ultima, 26f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.Georgia(m_Altfel)));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(k_Corp, 40f), new Vector2(0f, y0 - 2f * h - ry - 48f));
        }

        // Act 1's big button: the icon (115) and the word (Georgia 700 34) together, in the middle of the parchment
        void Butonul(string text, string icon, Action clic, Vector2 marime, Vector2 poz)
        {
            var rt = PanouMic.Buton(m_Corp, text, marime, 34f, m_Altfel);
            Ui.Pune(rt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), marime, poz);
            LaMouse.Pe(rt.gameObject).clic += () => { if (Ferestre.Aude(this)) clic(); };
            var piesa = FonturiActul1.Piesa(icon);
            if (piesa == null) return;
            var t = rt.GetComponentInChildren<TextMeshProUGUI>();
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.alignment = TextAlignmentOptions.MidlineLeft;
            const float ic = 104f, gol = 20f;
            float lt = t.GetPreferredValues(text, 1000f, 100f).x + 4f, x0 = -(ic + gol + lt) / 2f;
            var im = Ui.Imagine("Iconita", rt, piesa);
            im.preserveAspect = true;
            im.raycastTarget = false;
            Ui.Pune(im.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), new Vector2(ic, ic), new Vector2(x0, 0f));
            Ui.Pune(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), new Vector2(lt, 100f), new Vector2(x0 + ic + gol, 0f));
        }

        // leaving: the journey is saved at the click; where it can't be, what is lost is said first
        void Intreaba(string titlu, string da, Action apoi)
        {
            bool pierde = Salvare.SePierde;
            string dupa = Salvare.Ultima != null ? $" Ultima salvare:\n{Salvare.Ultima.UndeSiCand(true)}.\nCe a urmat se pierde." : "\nCe ai făcut până acum se pierde.";
            void Pleaca() => Joc.PrinNegru(m_Panza, apoi);
            PanouMic.Arata(m_Panza, m_Altfel, titlu, pierde ? "Acum nu se poate salva." + dupa : "Jocul se salvează acum:\nîl reiei de aici, cu „Continuă”.", false,
                (da, () =>
                {
                    if (!Salvare.SePoate || Salvare.Acum("left through the menu")) Pleaca();
                    else PanouMic.Arata(m_Panza, m_Altfel, titlu, "Jocul nu s-a putut salva.\nPoate discul e plin." + dupa, false, ("Pleacă oricum", Pleaca), ("Rămâi", null));
                }),
                ("Rămâi", null));
        }

        // ---------------------------------------------------------------- the options

        void Optiunile()
        {
            m_InOptiuni = true;
            CorpNou("Opțiuni");
            const float rand = 150f;

            // the sound: a step down, the ten steps (a click on one sets it), a step up, the number
            var r = Randul("Sunetul", 0f, rand);
            m_Forme ??= new Forme();
            const float lat = 34f, gol = 7f, sina = Joc.TrepteSunet * (lat + gol) - gol;
            float x = 416f;
            Patrat(r, "Mai incet", "−", x, () => Joc.Sunet--, () => Joc.Sunet > 0);
            x += 74f + 22f;
            var fond = Ui.Imagine("Sina", r, m_Forme.rotunjit, new Color(0.03f, 0.018f, 0.01f, 0.92f));
            fond.type = Image.Type.Sliced;
            fond.pixelsPerUnitMultiplier = 1.4f;
            Ui.Pune(fond.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(sina + 20f, 56f), new Vector2(x, 0f));
            for (int i = 0; i < Joc.TrepteSunet; i++)
            {
                int treapta = i + 1;
                var t = Ui.Imagine("Treapta " + treapta, fond.rectTransform, m_Forme.rotunjit);
                t.type = Image.Type.Sliced;
                t.pixelsPerUnitMultiplier = 2.6f;
                Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(lat, 38f), new Vector2(10f + i * (lat + gol), 0f));
                var tm = LaMouse.Buton(t.gameObject, 1.08f);
                tm.clic += () => { Joc.Sunet = treapta; ArataSunetul(); };
                tm.poate = () => Joc.Sunet != treapta;
                m_Trepte.Add(t);
            }
            x += sina + 20f + 22f;
            Patrat(r, "Mai tare", "+", x, () => Joc.Sunet++, () => Joc.Sunet < Joc.TrepteSunet);
            x += 74f + 18f;
            m_CatSunet = Ui.Umbra(Ui.Text("Cat", r, "", 28f, FonturiActul1.Crem, TextAlignmentOptions.MidlineLeft, FonturiActul1.Georgia(m_Altfel)));
            m_CatSunet.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(m_CatSunet.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(150f, 50f), new Vector2(x, 0f));
            Linia(-rand);

            r = Randul("Ecran complet", -rand, rand);
            var e = PanouMic.Buton(r, "Ecran", new Vector2(260f, 104f), 26f, m_Altfel);
            e.name = "Buton Ecran complet";
            Ui.Pune(e, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(260f, 104f), new Vector2(416f, 0f));
            m_EcranText = e.GetComponentInChildren<TextMeshProUGUI>();
            LaMouse.Pe(e.gameObject).clic += () => { Joc.ComutaEcranComplet(); m_VeziEcranul = 0.3f; };
            Linia(-2f * rand);

            // the fight's pace, as on its own button (InterfataLupta.Ritmul.cs)
            r = Randul("Viteza luptei", -2f * rand, rand);
            for (int i = 0; i < Joc.Viteze.Length; i++)
            {
                int v = Joc.Viteze[i];
                var p = Patrat(r, "Viteza " + v, "×" + v, 416f + i * 92f, () => { Joc.VitezaLuptei = v; ArataViteza(); }, () => Joc.VitezaLuptei != v, 30f);
                LaMouse.Pe(p.gameObject).iese += ArataViteza;   // (the chosen one keeps its lit edge)
                m_Viteze.Add(p);
            }

            var ina = PanouMic.Buton(m_Corp, "Înapoi", new Vector2(300f, 120.4f), 28f, m_Altfel);
            Ui.Pune(ina, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(300f, 120.4f), new Vector2(m_DoarOptiuni ? 168f : 0f, 60f));
            LaMouse.Pe(ina.gameObject).clic += Inapoi;
            if (m_DoarOptiuni)
            {
                // the start menu has no button of its own for it (the author's picture of Act 1's)
                var ies = PanouMic.Buton(m_Corp, "Ieșire", new Vector2(300f, 120.4f), 28f, m_Altfel);
                Ui.Pune(ies, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(300f, 120.4f), new Vector2(-168f, 60f));
                LaMouse.Pe(ies.gameObject).clic += () => { if (Ferestre.Aude(this)) Joc.PrinNegru(m_Panza, Joc.Iesire); };
            }

            ArataSunetul();
            ArataEcranul();
            ArataViteza();
        }

        RectTransform Randul(string nume, float y, float inaltime)
        {
            var r = Ui.Nou("Rand " + nume, m_Corp);
            Ui.Pune(r, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Corp, inaltime), new Vector2(0f, y));
            var t = Ui.Umbra(Ui.Text("Nume", r, nume, 32f, FonturiActul1.Crem, TextAlignmentOptions.MidlineLeft, FonturiActul1.Georgia(m_Altfel)));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(360f, 60f), new Vector2(46f, 0f));
            return r;
        }

        // the thin gold line between two rows (Act 1's)
        void Linia(float y)
        {
            var l = Ui.Imagine("Linie", m_Corp, null, new Color(226f / 255f, 182f / 255f, 90f / 255f, 0.35f));
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(k_Corp - 60f, 2f), new Vector2(0f, y));
        }

        Image Patrat(RectTransform rand, string nume, string semn, float x, Action clic, Func<bool> poate, float litera = 44f)
        {
            var normal = FonturiActul1.Piesa("ui_hud_buton");
            var sub = FonturiActul1.Piesa("ui_hud_buton_hover");
            var im = Ui.Imagine(nume, rand, normal);
            Ui.Pune(im.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(74f, 74f), new Vector2(x, 0f));
            var t = Ui.Text("Semn", im.rectTransform, semn, litera, k_Titlu, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Altfel));
            Ui.Umple(t.rectTransform);
            var lm = LaMouse.Buton(im.gameObject, 1.06f);
            lm.intra += () => { if (sub != null) im.sprite = sub; };
            lm.iese += () => im.sprite = normal;
            lm.clic += () => { clic(); ArataSunetul(); };
            lm.poate = poate;   // (the glove's fingertip is not lit where a click changes nothing)
            return im;
        }

        // the chosen one with its edge lit, as a square under the mouse; the others dimmed
        void ArataViteza()
        {
            var normal = FonturiActul1.Piesa("ui_hud_buton");
            var aprins = FonturiActul1.Piesa("ui_hud_buton_hover");
            for (int i = 0; i < m_Viteze.Count; i++)
            {
                if (m_Viteze[i] == null) continue;   // (the scene going away takes the mouse off one of them)
                bool ales = Joc.Viteze[i] == Joc.VitezaLuptei;
                m_Viteze[i].sprite = ales && aprins != null ? aprins : normal;
                m_Viteze[i].color = ales ? Color.white : new Color(0.72f, 0.7f, 0.68f);
                m_Viteze[i].GetComponentInChildren<TextMeshProUGUI>().color = ales ? k_Titlu : new Color(k_Titlu.r, k_Titlu.g, k_Titlu.b, 0.55f);
            }
        }

        void ArataSunetul()
        {
            int s = Joc.Sunet;
            for (int i = 0; i < m_Trepte.Count; i++)
                m_Trepte[i].color = i < s ? Color.Lerp(new Color(0.72f, 0.48f, 0.13f), new Color(0.95f, 0.78f, 0.42f), i / (Joc.TrepteSunet - 1f)) : new Color(0.2f, 0.135f, 0.08f);
            if (m_CatSunet != null) m_CatSunet.text = s == 0 ? "fără sunet" : $"{s * 100 / Joc.TrepteSunet}%";
        }

        void ArataEcranul()
        {
            if (m_EcranText != null) m_EcranText.text = Joc.EcranComplet ? "Oprește" : "Pornește";
        }

        // ---------------------------------------------------------------- going back and closing

        void Inapoi()
        {
            if (m_DoarOptiuni) Inchide();
            else Butoanele();
        }

        public void Inchide()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        void Update()
        {
            // F changes the full screen too, and the window takes a moment to change
            m_VeziEcranul -= Time.unscaledDeltaTime;
            if (m_EcranText != null && m_VeziEcranul <= 0f)
            {
                m_VeziEcranul = 0.25f;
                ArataEcranul();
            }
            if (!Ferestre.Inapoi(this)) return;
            if (m_InOptiuni && !m_DoarOptiuni) Butoanele();
            else Inchide();
        }
    }
}
