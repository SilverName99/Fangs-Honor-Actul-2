using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The village's interface, in the fight's style (the same theme): the day/night clock at the top middle, the plaque
    /// with the place's name at the top left and "Înapoi" under it, the buttons for the items, the group's book and the
    /// menu at the top right, the card under the mouse (the place's name and who is there now) and the black of the
    /// changes between views. Built in code at start, like the fight's.
    /// </summary>
    public class InterfataSat : MonoBehaviour
    {
        public TemaInterfata tema;

        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);

        RectTransform m_Canvas, m_Fisa, m_Placa, m_Inapoi;
        TextMeshProUGUI m_FisaTitlu, m_FisaText, m_Nume;
        Image m_Negru;
        CanvasGroup m_FisaGrup;
        float m_Mesaj;   // how long the message card stays

        /// <summary>Clicked "Înapoi".</summary>
        public System.Action inapoi;

        /// <summary>Tests: the mouse is here (screen pixels), not where the real one is.</summary>
        public static Vector2? MouseTest;

        // Play starts without reloading the scripts: a test's mouse must not stay for the next Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaMouseTest() => MouseTest = null;

        /// <summary>Where the mouse is on the screen (or the tests' one).</summary>
        public static Vector2 Mouse => MouseTest ?? (UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.position.ReadValue() : Vector2.zero);

        void Awake()
        {
            var go = new GameObject("Interfata satului", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 50;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920f, 1080f);
            sc.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            m_Canvas = (RectTransform)go.transform;
            if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
                new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem),
                               typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

            if (tema == null) return;

            // the clock, at the top middle
            if (tema.ceasRama != null)
            {
                // at the top right: the middle of the map's top is the church's
                var ceas = CeasZiNoapte.Creeaza(m_Canvas, tema, 230f, false);
                var rt = (RectTransform)ceas.transform;
                Ui.Pune(rt, new Vector2(1f, 1f), new Vector2(1f, 1f), rt.sizeDelta, new Vector2(-22f, -12f));
            }

            // the place's name, at the top left, and "Înapoi" under it
            var pl = Ui.Imagine("Locul", m_Canvas, tema.placa);
            pl.type = Image.Type.Sliced;
            pl.pixelsPerUnitMultiplier = 1.4f;
            pl.raycastTarget = false;
            m_Placa = pl.rectTransform;
            Ui.Pune(m_Placa, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(300f, 64f), new Vector2(24f, -20f));
            m_Nume = Ui.Text("Nume", m_Placa, "", 30f, Auriu, TextAlignmentOptions.Center, tema.FontTitlu);
            Ui.Umple(m_Nume.rectTransform, 22f, 6f);
            m_Nume.textWrappingMode = TextWrappingModes.NoWrap;

            m_Inapoi = Buton("Inapoi", "Înapoi", null, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(170f, 50f), new Vector2(24f, -92f),
                             () => inapoi?.Invoke());

            // the items, the group's book, the menu: at the bottom right (their windows come later)
            var butoane = new (string nume, Sprite icon, string text)[]
            {
                ("Obiecte", tema.obiect, "Obiectele grupului"), ("Grupul", tema.grupul, "Cartea grupului"), ("Meniu", tema.set, "Meniul"),
            };
            for (int i = 0; i < butoane.Length; i++)
            {
                var b = butoane[i];
                string titlu = b.text;
                var rt = Buton(b.nume, b.icon == null ? b.nume : "", b.icon, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(64f, 64f),
                               new Vector2(-24f - (butoane.Length - 1 - i) * 74f, 22f), () => Mesaj(titlu, "În curând."));
                var lm = LaMouse.Pe(rt.gameObject);
                lm.intra += () => { if (m_Mesaj <= 0f) Fisa(titlu, ""); };
                lm.iese += () => { if (m_Mesaj <= 0f) Fisa(null, null); };
            }

            // the card under the mouse
            var f = Ui.Imagine("Fisa", m_Canvas, tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.6f;
            f.raycastTarget = false;
            m_Fisa = f.rectTransform;
            m_FisaGrup = f.gameObject.AddComponent<CanvasGroup>();
            m_FisaGrup.blocksRaycasts = false;
            m_FisaGrup.alpha = 0f;
            Ui.Pune(m_Fisa, Vector2.zero, new Vector2(0f, 1f), new Vector2(280f, 100f), Vector2.zero);
            m_FisaTitlu = Ui.Text("Titlu", m_Fisa, "", 23f, Auriu, TextAlignmentOptions.TopLeft, tema.FontTitlu);
            m_FisaText = Ui.Text("Text", m_Fisa, "", 17f, Crem, TextAlignmentOptions.TopLeft, tema.font);
            m_FisaText.richText = true;
            m_FisaText.lineSpacing = -4f;

            // the black of the changes, over everything
            m_Negru = Ui.Imagine("Negru", m_Canvas, null, new Color(0f, 0f, 0f, 0f));
            Ui.Umple(m_Negru.rectTransform);
            m_Negru.raycastTarget = false;
        }

        RectTransform Buton(string nume, string text, Sprite icon, Vector2 ancora, Vector2 pivot, Vector2 marime, Vector2 poz, System.Action clic)
        {
            var im = Ui.Imagine(nume, m_Canvas, tema.buton);
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 1.6f;
            var rt = im.rectTransform;
            Ui.Pune(rt, ancora, pivot, marime, poz);
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", rt, icon, Crem);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Umple(ic.rectTransform, 12f, 12f);
            }
            if (!string.IsNullOrEmpty(text))
            {
                var t = Ui.Text("Text", rt, text, 22f, Crem, TextAlignmentOptions.Center, tema.FontTitlu);
                Ui.Umple(t.rectTransform, 8f, 2f);
            }
            var lm = LaMouse.Pe(rt.gameObject);
            lm.intra += () => im.color = new Color(1.25f, 1.2f, 1.05f);
            lm.iese += () => im.color = Color.white;
            lm.clic += () => clic?.Invoke();
            return rt;
        }

        /// <summary>Shows a view's name, and "Înapoi" if it has somewhere to go back to.</summary>
        public void Vedere(VedereSat v)
        {
            if (m_Nume == null) return;
            m_Nume.text = v.nume;
            float w = Mathf.Max(200f, m_Nume.GetPreferredValues(v.nume, 1000f, 60f).x + 60f);
            m_Placa.sizeDelta = new Vector2(w, m_Placa.sizeDelta.y);
            m_Inapoi.gameObject.SetActive(!string.IsNullOrEmpty(v.parinte));
        }

        /// <summary>The card for what's under the mouse (null = none): its name and what is there now.</summary>
        public void Fisa(TintaSat t)
        {
            if (t == null)
            {
                Fisa(null, null);
                return;
            }
            var randuri = ProgramSat.Al != null ? ProgramSat.Al.Acum(string.IsNullOrEmpty(t.loc) ? t.name : t.loc, TimpSat.Ora).ToList() : new System.Collections.Generic.List<string>();
            string blocat = t.blocat?.Invoke();
            if (blocat != null) randuri.Add($"<color=#{ColorUtility.ToHtmlStringRGB(Stins)}><i>{blocat}</i></color>");
            else if (string.IsNullOrEmpty(t.vedere)) randuri.Add($"<color=#{ColorUtility.ToHtmlStringRGB(Stins)}><i>Încă nu se poate intra.</i></color>");
            Fisa(t.nume, string.Join("\n", randuri));
        }

        public void Fisa(string titlu, string text)
        {
            if (m_Fisa == null) return;
            if (titlu == null)
            {
                m_FisaGrup.alpha = 0f;
                return;
            }
            m_FisaTitlu.text = titlu;
            m_FisaText.text = text ?? "";
            const float px = 24f, py = 18f, latime = 300f;
            var mt = m_FisaTitlu.GetPreferredValues(titlu, latime - 2 * px, 200f);
            var mx = string.IsNullOrEmpty(text) ? Vector2.zero : m_FisaText.GetPreferredValues(text, latime - 2 * px, 400f);
            float w = Mathf.Clamp(Mathf.Max(mt.x, mx.x) + 2 * px + 4f, 150f, latime);
            float h = py + mt.y + (mx.y > 0f ? 6f + mx.y : 0f) + py;
            m_Fisa.sizeDelta = new Vector2(w, h);
            Ui.Pune(m_FisaTitlu.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(w - 2 * px, mt.y + 4f), new Vector2(px, -py));
            Ui.Pune(m_FisaText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(w - 2 * px, mx.y + 4f), new Vector2(px, -py - mt.y - 6f));
            m_FisaGrup.alpha = 1f;
        }

        /// <summary>A short message in the card at the mouse, for a moment (it can't be entered, it comes later).</summary>
        public void Mesaj(string titlu, string text)
        {
            Fisa(titlu, text);
            m_Mesaj = 1.8f;
        }

        public bool AreMesaj => m_Mesaj > 0f;

        /// <summary>How black the screen is (the changes between views).</summary>
        public void Negru(float a)
        {
            if (m_Negru != null) m_Negru.color = new Color(0f, 0f, 0f, a);
        }

        void LateUpdate()
        {
            if (m_Fisa == null) return;
            if (m_Mesaj > 0f)
            {
                m_Mesaj -= Time.deltaTime;
                if (m_Mesaj <= 0f) m_FisaGrup.alpha = 0f;
            }
            if (m_FisaGrup.alpha <= 0f) return;
            // next to the mouse, kept on the screen
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, Mouse, null, out var p);
            var r = m_Canvas.rect;
            p -= r.min;
            var s = m_Fisa.sizeDelta;
            float x = p.x + 26f, y = p.y - 26f;
            if (x + s.x > r.width - 8f) x = p.x - 18f - s.x;
            if (y - s.y < 8f) y = p.y + 18f + s.y;
            m_Fisa.anchoredPosition = new Vector2(x, y);
        }
    }
}
