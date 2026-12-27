using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// A window of the start menu on Act 1's hanging board, as the menu in the game and the options are (<see cref="MeniulJocului"/>):
    /// the title on the blue band, a room for what it shows and "Înapoi" at the foot. Esc and the right button close it.
    /// </summary>
    public abstract class TablaMeniului : MonoBehaviour
    {
        protected const float k_Latime = 1228f, k_Inaltime = 510f;

        protected RectTransform m_Panza, m_Tabla, m_Corp;
        protected TMP_FontAsset m_Altfel;

        /// <summary>The buttons at the foot of the board, in the middle.</summary>
        protected RectTransform m_Jos;

        static readonly Color k_Titlu = new Color(243f / 255f, 223f / 255f, 174f / 255f);

        protected static T Creeaza<T>(RectTransform panza, TMP_FontAsset altfel, string titlu) where T : TablaMeniului
        {
            var root = Ui.Nou(titlu, panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var m = root.gameObject.AddComponent<T>();
            m.m_Panza = panza;
            m.m_Altfel = altfel;
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(0.55f)));   // takes the clicks beside the board
            Ui.Umple(umbra.rectTransform, -20f, -20f);
            m.m_Tabla = Ui.Imagine("Tabla", root, FonturiActul1.Piesa("ui_meniu_panou")).rectTransform;
            Ui.Pune(m.m_Tabla, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1728f, 1080f), Vector2.zero);
            var t = Ui.Umbra(Ui.Text("Titlu", m.m_Tabla, titlu, 60f, k_Titlu, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(altfel)), 1f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(560f, 100f), new Vector2(0f, -158f));
            m.m_Corp = Ui.Nou("Corp", m.m_Tabla);
            Ui.Pune(m.m_Corp, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Latime, k_Inaltime), new Vector2(0f, -302f));
            m.m_Jos = Ui.Nou("Jos", m.m_Tabla);
            Ui.Pune(m.m_Jos, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(k_Latime, 110f), new Vector2(0f, 208f));
            return m;
        }

        /// <summary>A room as large as the board's, for a content <paramref name="inalt"/> high: what doesn't fit is reached with the wheel, or by dragging.</summary>
        protected RectTransform Derulare(float inalt)
        {
            var vede = Ui.Imagine("Vederea", m_Corp, null, Color.clear);   // (takes the wheel between the rows too)
            Ui.Umple(vede.rectTransform);
            vede.gameObject.AddComponent<RectMask2D>().padding = new Vector4(-12f, 0f, -12f, 0f);
            var lista = Ui.Nou("Lista", vede.rectTransform);
            lista.anchorMin = new Vector2(0f, 1f);
            lista.anchorMax = Vector2.one;
            lista.pivot = new Vector2(0.5f, 1f);
            lista.sizeDelta = new Vector2(0f, inalt);
            var s = vede.gameObject.AddComponent<ScrollRect>();
            s.content = lista;
            s.viewport = vede.rectTransform;
            s.horizontal = false;
            s.movementType = ScrollRect.MovementType.Clamped;
            s.scrollSensitivity = 60f;
            return lista;
        }

        /// <summary>Buttons side by side at the foot; the last one is "Înapoi".</summary>
        protected void Butoanele(params (string text, System.Action clic)[] b)
        {
            const float w = 270f, h = 108.4f, gol = 30f;
            for (int i = 0; i <= b.Length; i++)
            {
                var (text, clic) = i < b.Length ? b[i] : ("Înapoi", (System.Action)Inchide);
                var rt = PanouMic.Buton(m_Jos, text, new Vector2(w, h), 25f, m_Altfel);
                Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(w, h), new Vector2((i - b.Length / 2f) * (w + gol), 0f));
                LaMouse.Pe(rt.gameObject).clic += () => { if (Ferestre.Aude(this)) clic(); };
            }
        }

        /// <summary>A line in the middle of an empty board.</summary>
        protected void Gol(string text)
        {
            var t = Ui.Umbra(Ui.Text("Gol", m_Corp, text, 30f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.Georgia(m_Altfel)));
            Ui.Umple(t.rectTransform);
        }

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        public void Inchide()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        protected virtual void Update()
        {
            if (Ferestre.Inapoi(this)) Inchide();
        }
    }
}
