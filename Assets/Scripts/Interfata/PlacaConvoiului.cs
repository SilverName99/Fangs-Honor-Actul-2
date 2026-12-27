using FangsHonor.Lumina;
using FangsHonor.Lupta;
using FangsHonor.Sat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The orcs' convoy at the top right, under the buttons (accepted by the author, 23 December 2026; the study's Î12):
    /// about how many days it still has to Altaris, and six diamonds, one more lit at each step of its way (at 50, 40,
    /// 30, 20 and 10 days). It is only read: no card under the mouse and nothing at a click (decided by the author, 27
    /// December 2026). The same on the map, in the village, on the road. Its steps are the convoy's own (Sat/Convoiul.cs).
    /// </summary>
    public class PlacaConvoiului : MonoBehaviour
    {
        TemaInterfata m_Tema;
        MomentulZilei m_Timp;
        RectTransform m_Placa;
        TextMeshProUGUI m_Text;
        readonly Image[] m_Romburi = new Image[6];
        int m_Aratate = -1;

        static Color Auriu => Pergament.Maro;
        static Color Galben => new Color(0.55f, 0.29f, 0.03f);
        static Color Rosu => Pergament.Rosu;
        static Color Crem => Pergament.MaroStins;

        /// <summary>The plate, its right end at (<paramref name="dreapta"/>, <paramref name="sus"/>) from the top right
        /// corner of <paramref name="parinte"/> (a whole-screen object).</summary>
        public static PlacaConvoiului Creeaza(RectTransform parinte, TemaInterfata tema, float dreapta, float sus)
        {
            var im = Pergament.Placuta("Convoiul", parinte, 50f);
            var p = im.gameObject.AddComponent<PlacaConvoiului>();
            p.m_Tema = tema;
            p.m_Placa = im.rectTransform;
            Ui.Pune(p.m_Placa, Vector2.one, Vector2.one, new Vector2(330f, 50f), new Vector2(-dreapta, -sus));
            if (tema.iconConvoi != null)
            {
                var ic = Ui.Imagine("Iconita", p.m_Placa, tema.iconConvoi);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(38f, 36f), new Vector2(36f, 0f));
            }
            p.m_Text = Ui.Cerneala(Ui.Text("Text", p.m_Placa, "", 22f, Auriu, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            p.m_Text.textWrappingMode = TextWrappingModes.NoWrap;
            p.m_Text.richText = true;
            for (int i = 0; i < p.m_Romburi.Length; i++)
            {
                var r = Ui.Imagine("Treapta", p.m_Placa, tema.diamant != null ? tema.diamant : tema.ornament);
                r.preserveAspect = true;
                r.raycastTarget = false;
                p.m_Romburi[i] = r;
            }
            p.Actualizeaza();
            return p;
        }

        void Update() => Actualizeaza();

        void Actualizeaza()
        {
            if (m_Timp == null) m_Timp = FindAnyObjectByType<MomentulZilei>();
            int z = Grupul.ZileConvoi(m_Timp != null ? m_Timp.Ziua : 1);
            if (z == m_Aratate) return;
            m_Aratate = z;
            string crem = ColorUtility.ToHtmlStringRGB(Crem);
            int treapta = Convoiul.Treapta(z);
            m_Text.text = z > 0 ? $"~{z} <size=72%><color=#{crem}>{HartaSectorului.Unitatea(z, "zi", "zile")}</color></size>" : "a ajuns";
            m_Text.color = z <= 0 ? Crem : treapta >= 3 ? Rosu : treapta == 2 ? Galben : Auriu;   // (from its third step on, from the fourth)
            // as long as what is on it: the days, then the six steps
            float w = m_Text.GetPreferredValues(m_Text.text, 1000f, 50f).x + 1f, x = 80f;
            Ui.Pune(m_Text.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, 44f), new Vector2(x, 1f));
            x += w + 14f;
            for (int i = 0; i < m_Romburi.Length; i++)
            {
                m_Romburi[i].color = i <= treapta ? Color.white : new Color(0.33f, 0.25f, 0.17f, 0.55f);
                float d = i == treapta ? 20f : 15f;
                Ui.Pune(m_Romburi[i].rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(x + 8f + i * 17f, 0f));
            }
            m_Placa.sizeDelta = new Vector2(x + 6 * 17f + 34f, 50f);
        }
    }
}
