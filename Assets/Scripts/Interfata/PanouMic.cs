using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Act 1's small panel (asked by the author, 20 December 2026: "Dormi", "N-ai loc pentru…" as in Act 1): the board
    /// with the blue band (ui_panou, 860 × 669 on the 1920 × 1080 stage) over a darkened screen, its title on the band
    /// (Georgia 700 34, #f3dfae), a text (28, #2a1a0e) and the parchment buttons, two to a row (ui_meniu_buton, 300 × 120,
    /// Georgia 700 24; their glowing picture under the mouse). A click beside it, or Esc, closes it, unless it must be
    /// answered.
    /// </summary>
    public class PanouMic : MonoBehaviour
    {
        public static PanouMic Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = null;

        /// <summary>Shows a panel on <paramref name="panza"/>: its title (null = none), its text (null = none) and its
        /// buttons; each button closes it, then does what it says. <paramref name="fix"/>: a click beside it doesn't close it.</summary>
        public static PanouMic Arata(RectTransform panza, TMP_FontAsset altfel, string titlu, string text, bool fix, params (string text, Action clic)[] butoane)
        {
            if (Deschis != null) Destroy(Deschis.gameObject);
            var root = Ui.Nou("Panoul mic", panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var p = root.gameObject.AddComponent<PanouMic>();
            Deschis = p;
            p.m_Fix = fix;
            p.m_Cadru = Time.frameCount;
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(0.6f)));
            Ui.Umple(umbra.rectTransform, -20f, -20f);
            if (!fix) LaMouse.Pe(umbra.gameObject).clic = () => p.Inchide();
            else LaMouse.Pe(umbra.gameObject);   // takes the click, closes nothing

            var tabla = Ui.Imagine("Tabla", root, FonturiActul1.Piesa("ui_panou"));
            var rt = tabla.rectTransform;
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(860f, 669.2f), Vector2.zero);
            LaMouse.Pe(tabla.gameObject);   // a click on the board itself closes nothing

            if (!string.IsNullOrEmpty(titlu))
            {
                var t = Ui.Text("Titlu", rt, titlu, 34f, new Color(243f / 255f, 223f / 255f, 174f / 255f), TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(altfel));
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Umbra(t, 1f);
                // (between the ribbon's golden leaves: a long name, „În dosul gardului viu”, is set smaller)
                while (t.GetPreferredValues(titlu).x > 320f && t.fontSize > 22f) t.fontSize -= 1f;
                Ui.Pune(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(560f, 60f), new Vector2(0f, -70.3f));
            }

            // the inside of the board: padding 167 at the top, 103 at the sides, 80 at the bottom; the rows in the middle
            float latime = 860f - 2f * 103.2f, inaltime = 669.2f - 167.3f - 80.3f;
            var corp = Ui.Nou("Corp", rt);
            Ui.Pune(corp, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(latime, inaltime), new Vector2(0f, -167.3f));
            float hText = 0f;
            TextMeshProUGUI tx = null;
            int randuri = (butoane.Length + 1) / 2;
            float hButoane = randuri * 120.4f + Mathf.Max(0, randuri - 1) * 14f;
            if (!string.IsNullOrEmpty(text))
            {
                text = Pergament.Legat(text);
                tx = Ui.Cerneala(Ui.Text("Text", corp, text, 28f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.Georgia(altfel)), 0.1f);
                tx.lineSpacing = 12f;
                hText = tx.GetPreferredValues(text, latime, 400f).y + 4f;
                // a text too long for the board (a long piece of news) is set smaller, down to 20, so it stays on it
                float loc = inaltime - hButoane - (butoane.Length > 0 ? 14f : 0f);
                while (hText > loc && tx.fontSize > 20f)
                {
                    tx.fontSize -= 1f;
                    hText = tx.GetPreferredValues(text, latime, 400f).y + 4f;
                }
                p.m_Litera = tx.fontSize;
            }
            float total = hText + (hText > 0f && butoane.Length > 0 ? 14f : 0f) + hButoane;
            float y = -(inaltime - total) / 2f;
            if (tx != null)
            {
                Ui.Pune(tx.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(latime, hText), new Vector2(0f, y));
                y -= hText + 14f;
            }
            for (int i = 0; i < butoane.Length; i++)
            {
                var (bt, clic) = butoane[i];
                int rand = i / 2;
                bool singur = i == butoane.Length - 1 && butoane.Length % 2 == 1;
                float x = singur ? 0f : (i % 2 == 0 ? -(150f + 7f) : 150f + 7f);
                var b = Buton(corp, bt, new Vector2(300f, 120.4f), 24f, altfel);
                Ui.Pune(b, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(300f, 120.4f), new Vector2(x, y - rand * (120.4f + 14f)));
                LaMouse.Pe(b.gameObject).clic += () =>
                {
                    p.Inchide();
                    clic?.Invoke();
                };
                if (butoane.Length > 1) p.CuTasta(b, altfel);
            }
            return p;
        }

        /// <summary>News to be read (how a fight ended, who leaves the group): the panel with its title, its text and one
        /// button, which closes it and then does <paramref name="apoi"/>. It stays until that button is pressed (a
        /// click beside it does nothing); Enter and Space press it too, as they go on in a dialogue. One of several
        /// paragraphs whose letters would get too small on it (the bridge won, and a blow learned there) is read on two: the
        /// last paragraph on the second.</summary>
        public static PanouMic Veste(RectTransform panza, TMP_FontAsset altfel, string titlu, string text, string buton = "Mai departe", Action apoi = null)
        {
            var p = Arata(panza, altfel, titlu, text, true, (buton, apoi));
            int ultimul = p.m_Litera < k_LiteraVestii ? text.LastIndexOf("\n\n", StringComparison.Ordinal) : -1;
            if (ultimul > 0)
            {
                string rest = text.Substring(ultimul + 2), butonul = buton;
                Action dupa = apoi;
                apoi = () => Veste(panza, altfel, titlu, rest, butonul, dupa);
                p = Arata(panza, altfel, titlu, text.Substring(0, ultimul), true, ("Mai departe", apoi));
            }
            p.m_LaTasta = () =>
            {
                p.Inchide();
                apoi?.Invoke();
            };
            p.m_Cadru = Time.frameCount;
            return p;
        }

        /// <summary>The board in a fight (LaStanga): a little smaller, between the round's row and the panel at the bottom, so that it
        /// cuts neither; on our side of the field or, when it speaks of ours, on the foes'.</summary>
        public void InLupta(bool dreapta)
        {
            LaStanga();
            var tabla = (RectTransform)transform.Find("Tabla");
            tabla.localScale = Vector3.one * 0.9f;
            float loc = ((RectTransform)transform).rect.width * 0.5f - tabla.sizeDelta.x * 0.45f - 24f;   // on a narrow window, only as far as its edge
            tabla.anchoredPosition = new Vector2((dreapta ? 1f : -1f) * Mathf.Clamp(loc, 0f, 500f), 62f);
        }

        /// <summary>The board on the left half of the screen, over a lighter veil: what it speaks of, on the right, stays
        /// in sight (Roderick's words at the dummies).</summary>
        public void LaStanga()
        {
            var tabla = (RectTransform)transform.Find("Tabla");
            float loc = ((RectTransform)transform).rect.width * 0.5f - tabla.sizeDelta.x * 0.5f - 24f;   // on a narrow window, only as far as its edge
            tabla.anchoredPosition = new Vector2(-Mathf.Clamp(loc, 0f, 500f), 0f);
            transform.Find("Umbra").GetComponent<Image>().color = new Color(0f, 0f, 0f, FonturiActul1.Voal(0.25f));
        }

        /// <summary>The same, over a painting as large as the screen (null: the board stays where it is).</summary>
        public void CuPictura(Sprite s)
        {
            if (s == null) return;
            LaStanga();
            var im = Ui.Imagine("Pictura", transform, s);
            im.raycastTarget = false;
            im.rectTransform.SetAsFirstSibling();   // under the veil
            var fit = im.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = s.rect.width / s.rect.height;
        }

        /// <summary>Two ways to go on, face to face, with what each costs written over its button (dusk on the road: the
        /// camp, or the march). It stays until one is chosen. It comes by itself, while on the road "2" hurries the walk: its
        /// keys are heard only a moment later, as at an event (else a "2" pressed at sunset was the march through the dark).</summary>
        public static PanouMic DouaCai(RectTransform panza, TMP_FontAsset altfel, string titlu, string text,
                                       (string pret, string buton, Action clic) unu, (string pret, string buton, Action clic) doi)
        {
            text = Pergament.Legat(text);
            var p = Arata(panza, altfel, titlu, null, true);
            p.m_DeCand = Time.unscaledTime + 0.35f;
            var corp = (RectTransform)p.transform.Find("Tabla/Corp");
            float latime = corp.sizeDelta.x, inaltime = corp.sizeDelta.y;
            var tx = Ui.Cerneala(Ui.Text("Text", corp, text, 27f, FonturiActul1.Maro, TextAlignmentOptions.Top, FonturiActul1.Georgia(altfel)), 0.1f);
            float h = tx.GetPreferredValues(text, latime, 400f).y + 4f;
            Ui.Pune(tx.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(latime, h), new Vector2(0f, -4f));
            const float butonH = 120.4f, col = 314f;
            float sus = h + 22f, mijloc = inaltime - sus - butonH - 10f;
            // a thin line of ink between the two
            var linie = Ui.Imagine("Linie", corp, null, new Color(FonturiActul1.Maro.r, FonturiActul1.Maro.g, FonturiActul1.Maro.b, 0.35f));
            linie.raycastTarget = false;
            Ui.Pune(linie.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(2f, mijloc - 8f), new Vector2(0f, -sus));
            for (int i = 0; i < 2; i++)
            {
                var (pret, buton, clic) = i == 0 ? unu : doi;
                float x = i == 0 ? -(col / 2f + 6f) : col / 2f + 6f;
                var pr = Ui.Cerneala(Ui.Text("Pret", corp, pret, 21f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.Georgia(altfel)), 0.12f);
                pr.richText = true;
                pr.lineSpacing = 8f;
                pr.enableAutoSizing = true;
                pr.fontSizeMin = 16f;
                pr.fontSizeMax = 21f;
                Ui.Pune(pr.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(col - 14f, mijloc - 8f), new Vector2(x, -sus));
                var b = Buton(corp, buton, new Vector2(300f, butonH), 23f, altfel);
                Ui.Pune(b, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(300f, butonH), new Vector2(x, 0f));
                LaMouse.Pe(b.gameObject).clic += () =>
                {
                    p.Inchide();
                    clic?.Invoke();
                };
                p.CuTasta(b, altfel);
            }
            return p;
        }

        const float k_LiteraVestii = 24f;   // the smallest letters of news that could be read on two boards
        float m_Litera = 28f;               // the size its text ended at
        Action m_LaTasta;   // a panel of news: what Enter and Space do (its one button)
        int m_Cadru;
        float m_DeCand;     // from when on the keys are its own (0: at once)
        bool m_Fix, m_Inchide;

        void Update()
        {
            if (Time.frameCount == m_Cadru || Time.unscaledTime < m_DeCand) return;   // not the key that opened it
            var k = Keyboard.current;
            if (k == null) return;
            // Esc closes a panel that a click beside it closes too ("Dormi"); one that waits for its answer stays
            if (!m_Fix && k.escapeKey.wasPressedThisFrame) m_Inchide = true;
            for (int i = 0; i < m_Taste.Count && i < 9; i++)
                if (k[Key.Digit1 + i].wasPressedThisFrame || k[Key.Numpad1 + i].wasPressedThisFrame)
                {
                    m_Taste[i].clic?.Invoke();
                    return;
                }
            if (m_LaTasta == null) return;
            if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)
            {
                var f = m_LaTasta;
                m_LaTasta = null;
                f();
            }
        }

        // closed by Esc at the frame's end: whoever else hears the same Esc in this frame (the village, the road seen
        // up close) still finds the panel open and stays in its view, whichever of them is updated first
        void LateUpdate()
        {
            if (m_Inchide) Inchide();
        }

        // its buttons by the keys 1, 2, 3...: the number is written on each, small, before its word
        readonly List<LaMouse> m_Taste = new List<LaMouse>();

        void CuTasta(RectTransform b, TMP_FontAsset altfel)
        {
            m_Taste.Add(LaMouse.Pe(b.gameObject));
            var t = Ui.Text("Tasta", b, m_Taste.Count.ToString(), 18f, new Color(FonturiActul1.Maro.r, FonturiActul1.Maro.g, FonturiActul1.Maro.b, 0.9f), TextAlignmentOptions.Center, FonturiActul1.Georgia(altfel));
            t.raycastTarget = false;
            Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(26f, 26f), new Vector2(38f, 2f));
            // the button's words start after it. Words held together that have no room there ("până la Trecătoarea.)") are
            // let go; then the letters get smaller, until each word is whole and the rows stay on the parchment
            const float stanga = 48f, inalt = 70f;   // (as much at the right: the words stand in the middle of the button)
            var cuvinte = b.Find("Text").GetComponent<TextMeshProUGUI>();
            float loc = b.sizeDelta.x - 2f * stanga;
            cuvinte.rectTransform.offsetMin = new Vector2(stanga, cuvinte.rectTransform.offsetMin.y);
            cuvinte.rectTransform.offsetMax = new Vector2(-stanga, cuvinte.rectTransform.offsetMax.y);
            bool Incap(string[] bucati) => Array.TrueForAll(bucati, x => cuvinte.GetPreferredValues(x, 1000f, 60f).x <= loc);
            if (!Incap(cuvinte.text.Split(' ', '\n'))) cuvinte.text = cuvinte.text.Replace('\u00A0', ' ');
            while (cuvinte.fontSize > 18f && (!Incap(cuvinte.text.Split(' ', '\n')) || cuvinte.GetPreferredValues(cuvinte.text, loc, 200f).y > inalt)) cuvinte.fontSize -= 0.5f;
        }

        /// <summary>Act 1's parchment button (ui_meniu_buton, its glowing picture under the mouse), with its word in Georgia
        /// bold, dark brown; the click is the caller's.</summary>
        public static RectTransform Buton(Transform parinte, string text, Vector2 marime, float font, TMP_FontAsset altfel)
        {
            var normal = FonturiActul1.Piesa("ui_meniu_buton");
            var sub = FonturiActul1.Piesa("ui_meniu_buton_hover");
            var im = Ui.Imagine("Buton " + text, parinte, normal);
            var rt = im.rectTransform;
            rt.sizeDelta = marime;
            var t = Ui.Text("Text", rt, PeButon(text), font, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(altfel));
            t.lineSpacing = -10f;
            Ui.Umple(t.rectTransform, Mathf.Min(36f, marime.x * 0.12f), 4f);
            var lm = LaMouse.Pe(im.gameObject);
            lm.intra += () => { if (sub != null) im.sprite = sub; else im.color = new Color(1.15f, 1.1f, 1f); };
            lm.iese += () => { im.sprite = normal; im.color = Color.white; };
            return rt;
        }

        // the words of a button: the last two held together, but no short word left alone on the first row ("Ne tragem / sufletul")
        static string PeButon(string text)
        {
            var c = text.Split(' ');
            return c.Length == 3 && c[0].Length <= 3 ? $"{c[0]}\u00A0{c[1]} {c[2]}" : Ui.Legat(text);
        }

        public void Inchide()
        {
            if (Deschis == this) Deschis = null;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (Deschis == this) Deschis = null;
        }
    }
}
