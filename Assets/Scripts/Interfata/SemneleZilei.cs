using System;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The day's signs at the top of the screen (interfata_actul2.md, layout A, changed by the author: the time, the
    /// weather and the hour between the place's name and the four buttons): the day/night dial with the hour and the
    /// date under it, the weather beside it (what it does under the mouse, as in the fight), and under the buttons the
    /// days the orcs' convoy still has to Altaris. Anchored to the top right, left of the buttons; the same in the
    /// village, on the road and at the camp.
    /// </summary>
    public class SemneleZilei : MonoBehaviour
    {
        TemaInterfata m_Tema;
        MomentulZilei m_Timp;
        UnityEngine.UI.Image m_Vreme;
        TextMeshProUGUI m_Convoi;
        Action<string, string> m_Fisa;
        int m_VremeAratata = -1, m_ZiAratata = -1;

        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.93f, 0.88f, 0.76f);

        /// <summary>
        /// Builds them on <paramref name="canvas"/>: the dial's right edge <paramref name="dreapta"/> from the screen's
        /// right (left of the buttons), the convoy's sign under the buttons. <paramref name="fisa"/> shows a card.
        /// </summary>
        public static SemneleZilei Creeaza(RectTransform canvas, TemaInterfata tema, float dreapta, Action<string, string> fisa)
        {
            var root = Ui.Nou("Semnele zilei", canvas);
            Ui.Umple(root);
            var s = root.gameObject.AddComponent<SemneleZilei>();
            s.m_Tema = tema;
            s.m_Fisa = fisa;

            // the dial, half as big (asked by the author), with the hour and the date on their plaque under it, wider
            // than the dial so they stay readable
            const float lat = 118f, placa = 196f;
            var ceas = CeasZiNoapte.Creeaza(root, tema, lat, false, false, true, placa);
            var cr = (RectTransform)ceas.transform;
            Ui.Pune(cr, new Vector2(1f, 1f), new Vector2(1f, 1f), cr.sizeDelta, new Vector2(-dreapta - (placa - lat) / 2f, -10f));

            // the weather, in a small slate frame on the dial's left, its card under the mouse (as in the fight)
            var vf = Ui.Imagine("Vremea", root, tema.sectiune);
            vf.type = UnityEngine.UI.Image.Type.Sliced;
            vf.pixelsPerUnitMultiplier = 3f;
            Ui.Pune(vf.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(60f, 56f), new Vector2(-dreapta - placa - 8f, -22f));
            s.m_Vreme = Ui.Imagine("Iconita", vf.rectTransform, tema.vremeSenin);
            Ui.Umple(s.m_Vreme.rectTransform, 11f, 10f);
            s.m_Vreme.preserveAspect = true;
            s.m_Vreme.raycastTarget = false;
            var vm = LaMouse.Pe(vf.gameObject);
            vm.intra = () => { int v = s.m_Timp != null ? s.m_Timp.VremeaCurenta : 0; s.m_Fisa?.Invoke(EfectVreme.Nume(v), EfectVreme.Text(v)); };
            vm.iese = () => s.m_Fisa?.Invoke(null, null);

            // the convoy's days, under the buttons
            var cv = Ui.Imagine("Convoiul", root, tema.banda != null ? tema.banda : tema.placa);
            cv.type = UnityEngine.UI.Image.Type.Sliced;
            cv.pixelsPerUnitMultiplier = 3.4f;
            Ui.Pune(cv.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(212f, 50f), new Vector2(-22f, -136f));   // under Act 1's bigger buttons
            if (tema.iconConvoi != null)
            {
                var ic = Ui.Imagine("Iconita", cv.rectTransform, tema.iconConvoi);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(38f, 36f), new Vector2(30f, 0f));
            }
            s.m_Convoi = Ui.Text("Text", cv.rectTransform, "", 22f, Auriu, TextAlignmentOptions.Left, tema.FontTitlu);
            Ui.Umple(s.m_Convoi.rectTransform, 74f, 4f);
            s.m_Convoi.textWrappingMode = TextWrappingModes.NoWrap;
            s.m_Convoi.richText = true;
            var cm = LaMouse.Pe(cv.gameObject);
            cm.intra = () => s.m_Fisa?.Invoke("Convoiul orcilor",
                "Cam câte zile mai are armata orcilor până la Altaris. Grupul trebuie să ajungă înaintea ei.\n<i>Socoteala e provizorie.</i>");
            cm.iese = () => s.m_Fisa?.Invoke(null, null);
            s.Actualizeaza();
            return s;
        }

        void Update() => Actualizeaza();

        void Actualizeaza()
        {
            if (m_Timp == null) m_Timp = FindAnyObjectByType<MomentulZilei>();
            int v = m_Timp != null ? m_Timp.VremeaCurenta : 0;
            if (v != m_VremeAratata)
            {
                m_VremeAratata = v;
                m_Vreme.sprite = m_Tema.Vreme(v);
            }
            int zi = m_Timp != null ? m_Timp.Ziua : 1;
            if (zi != m_ZiAratata)
            {
                m_ZiAratata = zi;
                int z = Grupul.ZileConvoi(zi);
                m_Convoi.text = $"~ {z} <size=72%><color=#{ColorUtility.ToHtmlStringRGB(Crem)}>{(z == 1 ? "zi" : "de zile")}</color></size>";
            }
        }
    }
}
