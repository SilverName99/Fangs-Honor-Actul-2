using System;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The group's panel outside the fight (interfata_actul2.md, layout A chosen by the author): the faces of the group
    /// in a row, each in the fight's medallion with its health ring (red) and armour (grey) and its states under it, and
    /// under them the provisions: the rations (one a day for each; how many days they last, lit red when few) and the
    /// coins. A face under the mouse shows who it is and how they are; a click opens them in the book (later). From
    /// <see cref="Grupul"/>. Built in code, so any interface can have it: the village's, the road's, the camp's.
    /// </summary>
    public class BaraGrupului : MonoBehaviour
    {
        TemaInterfata m_Tema;
        Medalion[] m_Fete;
        TextMeshProUGUI m_Ratii, m_Monede;
        Action<string, string> m_Fisa;
        Action<Grupul.Membru> m_Clic;
        float m_Pana;

        /// <summary>The coins' plate, the lowest of the bar (the big map's card goes under it).</summary>
        public RectTransform PlacaMonede => m_Monede != null ? (RectTransform)m_Monede.transform.parent : null;

        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.93f, 0.88f, 0.76f);
        static Color Rosu => new Color(1f, 0.45f, 0.36f);

        /// <summary>
        /// Builds it under <paramref name="parinte"/>, its top left at <paramref name="poz"/> (from the top left corner),
        /// the faces <paramref name="d"/> across. <paramref name="fisa"/> shows a card (title, text; null hides it),
        /// <paramref name="clic"/> is a click on a face.
        /// </summary>
        public static BaraGrupului Creeaza(RectTransform parinte, TemaInterfata tema, Vector2 poz, float d,
                                           Action<string, string> fisa, Action<Grupul.Membru> clic)
        {
            var root = Ui.Nou("Grupul", parinte);
            Ui.Pune(root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(700f, 200f), poz);
            var b = root.gameObject.AddComponent<BaraGrupului>();
            b.m_Tema = tema;
            b.m_Fisa = fisa;
            b.m_Clic = clic;
            var forme = new Forme();
            var membri = Grupul.Membri;
            b.m_Fete = new Medalion[membri.Count];
            float pas = Medalion.Latime(d, true) + 18f;   // room between the rings (asked by the author)
            for (int i = 0; i < membri.Count; i++)
            {
                var m = Medalion.Creeaza(root, tema, forme, d, true);
                var rt = (RectTransform)m.transform;
                Ui.Pune(rt, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(pas * 0.5f + i * pas, -pas * 0.5f));
                m.Cer(tema.Cer(0, false));
                int k = i;
                var lm = LaMouse.Pe(rt.Find("Fond").gameObject);
                lm.intra = () => { b.Arata(k); rt.localScale = Vector3.one * 1.06f; };
                lm.iese = () => { b.m_Fisa?.Invoke(null, null); rt.localScale = Vector3.one; };
                lm.clic = () => b.m_Clic?.Invoke(Grupul.Membri[k]);
                b.m_Fete[i] = m;
            }

            // the provisions, under the faces
            float y = -pas - d * 0.42f;
            b.m_Ratii = Placa(root, tema, tema.iconRatii, new Vector2(0f, y), new Vector2(262f, 50f), "Rațiile",
                              "O rație pe personaj pe zi, din mâncare și băutură (decis de autor). Arată câte sunt și pentru câte zile ajung.", b);
            // the coins under the rations (asked by the author)
            b.m_Monede = Placa(root, tema, tema.iconMonede, new Vector2(0f, y - 56f), new Vector2(150f, 50f), "Monedele",
                               "În sate, în sătuc și la Altaris tot se cumpără și se plătește.", b);
            b.Actualizeaza();
            return b;
        }

        // where the text starts on a plate (after the icon) and the room the pointed end at the right takes
        const float k_TextDe = 78f, k_Capat = 46f;

        // the plate as long as its text, no longer (asked by the author: no room left empty at the right)
        static void Potriveste(TextMeshProUGUI t)
        {
            var rt = (RectTransform)t.transform.parent;
            float w = k_TextDe + t.GetPreferredValues(t.text, 1000f, 50f).x + k_Capat + 6f;
            rt.sizeDelta = new Vector2(Mathf.Max(130f, w), rt.sizeDelta.y);
        }

        static TextMeshProUGUI Placa(RectTransform root, TemaInterfata tema, Sprite icon, Vector2 poz, Vector2 marime, string titlu, string text, BaraGrupului b)
        {
            var im = Ui.Imagine("Placa", root, tema.banda != null ? tema.banda : tema.placa);
            im.type = UnityEngine.UI.Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 3.4f;   // small pointed ends: the plate is short
            Ui.Pune(im.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), marime, poz);
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", im.rectTransform, icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                // a little smaller, clear of the band's pointed end (asked by the author)
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(31f, 29f), new Vector2(39f, 0f));
            }
            var t = Ui.Umbra(Ui.Text("Text", im.rectTransform, "", 22f, Auriu, TextAlignmentOptions.Left, tema.FontTitlu));
            Ui.Umple(t.rectTransform, 0f, 4f);
            t.rectTransform.offsetMin = new Vector2(k_TextDe, t.rectTransform.offsetMin.y);
            t.rectTransform.offsetMax = new Vector2(-k_Capat, t.rectTransform.offsetMax.y);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.richText = true;
            var lm = LaMouse.Pe(im.gameObject);
            lm.intra = () => b.m_Fisa?.Invoke(titlu, text);
            lm.iese = () => b.m_Fisa?.Invoke(null, null);
            return t;
        }

        void Arata(int k)
        {
            var mb = Grupul.Membri[k];
            if (mb.fisa == null) return;
            string text = $"Viață {mb.viata}/{mb.ViataMax}" + (mb.ArmuraMax > 0 ? $" · armură {mb.armura}/{mb.ArmuraMax}" : "") +
                          "\n<i>Un clic îl deschide în carte.</i>";
            m_Fisa?.Invoke(mb.fisa.nume, text);
        }

        void Update()
        {
            m_Pana -= Time.unscaledDeltaTime;
            if (m_Pana <= 0f)
            {
                m_Pana = 0.5f;
                Actualizeaza();
            }
            // few rations: the count breathes in red
            int zile = Grupul.ZileRatii;
            if (m_Ratii != null && zile <= 2)
                m_Ratii.color = Color.Lerp(Rosu, Auriu, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3f));
        }

        void Actualizeaza()
        {
            var membri = Grupul.Membri;
            for (int i = 0; i < m_Fete.Length && i < membri.Count; i++) m_Fete[i].ArataMembru(membri[i]);
            int zile = Grupul.ZileRatii;
            m_Ratii.text = $"{Grupul.Ratii} <size=70%><color=#{ColorUtility.ToHtmlStringRGB(Crem)}>rații · {zile} {(zile == 1 ? "zi" : "zile")}</color></size>";
            if (zile > 2) m_Ratii.color = Auriu;
            m_Monede.text = $"{Grupul.Monede}";
            Potriveste(m_Ratii);
            Potriveste(m_Monede);
        }
    }
}
