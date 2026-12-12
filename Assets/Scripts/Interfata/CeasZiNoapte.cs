using FangsHonor.Lumina;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The day/night clock, with no hands and no numbers, like the old day/night dials of wall clocks: a half-round
    /// window in the interface's frame, behind which a disc turns slowly, the day (blue sky, the sun) on one half and
    /// the night (dark sky, the moon, stars) on the other, with morning and evening passing between them. At noon the
    /// sun stands at the top of the window, at midnight the moon; the sun rises on the left and sets on the right. It
    /// follows the hour of <see cref="MomentulZilei"/>. Next to it, small, the round (in a fight). Made in code
    /// (<see cref="Creeaza"/>), so it can sit in any interface: the fight's or the road's (<see cref="CeasPeEcran"/>).
    /// </summary>
    public class CeasZiNoapte : MonoBehaviour
    {
        [Tooltip("Momentul zilei, de unde ia ora (gol = cel din scenă).")]
        public MomentulZilei timp;

        RectTransform m_Disc;
        TextMeshProUGUI m_Runda;
        GameObject m_Placuta;

        /// <summary>
        /// Builds the clock under <paramref name="parinte"/>, <paramref name="latime"/> wide (in canvas units), its
        /// bottom-middle at the parent's anchor point; with a small round plaque on its right when <paramref name="cuRunda"/>.
        /// </summary>
        public static CeasZiNoapte Creeaza(Transform parinte, TemaInterfata tema, float latime, bool cuRunda)
        {
            var rama = tema.ceasRama;
            float inaltime = latime * rama.rect.height / rama.rect.width;
            var root = Ui.Nou("Ceas", parinte);
            root.sizeDelta = new Vector2(latime, inaltime);
            var ceas = root.gameObject.AddComponent<CeasZiNoapte>();

            // the window: the hole of the frame, as a mask; the disc turns behind it
            var fereastra = Ui.Imagine("Fereastra", root, tema.ceasFereastra);
            Ui.Umple(fereastra.rectTransform);
            fereastra.raycastTarget = false;
            fereastra.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = false;
            var disc = Ui.Imagine("Disc", fereastra.transform, tema.ceasDisc);
            disc.raycastTarget = false;
            float d = 2f * tema.ceasRaza * latime * 1.02f;   // a little over, so no edge shows at the window's corners
            ceas.m_Disc = disc.rectTransform;
            ceas.m_Disc.anchorMin = ceas.m_Disc.anchorMax = tema.ceasOrizont;
            ceas.m_Disc.pivot = new Vector2(0.5f, 0.5f);
            ceas.m_Disc.sizeDelta = new Vector2(d, d);
            ceas.m_Disc.anchoredPosition = Vector2.zero;

            var r = Ui.Imagine("Rama", root, rama);
            Ui.Umple(r.rectTransform);
            r.raycastTarget = false;

            if (cuRunda)
            {
                var p = Ui.Imagine("Runda", root, tema.placuta);
                p.type = UnityEngine.UI.Image.Type.Sliced;
                p.raycastTarget = false;
                var pr = p.rectTransform;
                pr.anchorMin = pr.anchorMax = new Vector2(1f, 0f);
                pr.pivot = new Vector2(0f, 0f);
                pr.sizeDelta = new Vector2(latime * 0.52f, inaltime * 0.36f);
                pr.anchoredPosition = new Vector2(-latime * 0.02f, inaltime * 0.02f);
                ceas.m_Runda = Ui.Text("Text", pr, "Runda 1", inaltime * 0.135f, new Color(0.96f, 0.88f, 0.7f), TextAlignmentOptions.Center, tema.FontTitlu);
                Ui.Umple(ceas.m_Runda.rectTransform, 8f, 4f);
                ceas.m_Placuta = p.gameObject;
            }
            ceas.Actualizeaza();
            return ceas;
        }

        /// <summary>The round shown next to the clock (0 or less hides it).</summary>
        public int Runda
        {
            set
            {
                if (m_Runda == null) return;
                m_Placuta.SetActive(value > 0);
                m_Runda.text = $"Runda {value}";
            }
        }

        void Update() => Actualizeaza();

        void Actualizeaza()
        {
            if (timp == null) timp = FindAnyObjectByType<MomentulZilei>();
            if (timp == null || m_Disc == null) return;
            // the disc turns clockwise through the day: the sun at the left horizon at 6, at the top at 12, at the right at 18
            m_Disc.localRotation = Quaternion.Euler(0f, 0f, -(timp.Ora - 12f) * 15f);
        }
    }
}
