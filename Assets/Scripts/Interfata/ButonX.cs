using System;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The way out of a sheet (decided by the author, 28 December 2026, in place of "Închide"): an X in a dark disc with a gold ring,
    /// on the sheet's corner; under the mouse the ring brightens and it grows a little.
    /// </summary>
    public static class ButonX
    {
        static readonly Color k_Fond = new Color(0.17f, 0.085f, 0.035f), k_Lemn = new Color(0.33f, 0.18f, 0.08f), k_Inel = new Color(0.95f, 0.78f, 0.42f), k_X = new Color(0.96f, 0.84f, 0.56f);

        /// <summary>An X <paramref name="d"/> across, its middle on the top right corner of <paramref name="foaie"/>, so far inside
        /// it.</summary>
        public static RectTransform Pe(RectTransform foaie, TemaInterfata tema, float d, Vector2 inauntru, Action clic)
        {
            var f = Pergament.Forme;
            var umbra = Ui.Imagine("Umbra X", foaie, f.disc, new Color(0f, 0f, 0f, 0.3f));
            umbra.raycastTarget = false;
            Ui.Pune(umbra.rectTransform, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.one * (d + 3f), new Vector2(-inauntru.x + 1f, -inauntru.y - 3f));
            var disc = Ui.Imagine("Inchide", foaie, f.disc, k_Fond);
            var rt = disc.rectTransform;
            Ui.Pune(rt, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.one * d, -inauntru);
            var lemn = Ui.Imagine("Lemn", rt, f.pata, k_Lemn);   // (a little lighter in its middle)
            lemn.raycastTarget = false;
            Ui.Umple(lemn.rectTransform, d * 0.06f, d * 0.06f);
            for (int i = 0; i < 2; i++)
            {
                var l = Ui.Imagine("Linie", rt, f.rotunjit, k_X);
                l.type = Image.Type.Sliced;
                l.pixelsPerUnitMultiplier = 32f / (d * 0.1f);   // (round ends)
                l.raycastTarget = false;
                Ui.Pune(l.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(d * 0.5f, d * 0.1f), Vector2.zero);
                l.rectTransform.localEulerAngles = new Vector3(0f, 0f, i == 0 ? 45f : -45f);
            }
            var inel = Ui.Imagine("Inel", rt, tema != null && tema.inelAur != null ? tema.inelAur : f.inel, k_Inel);
            inel.raycastTarget = false;
            Ui.Umple(inel.rectTransform, -d * 0.05f, -d * 0.05f);
            var halou = Ui.Imagine("Lumina", rt, f.pata, new Color(1f, 0.72f, 0.25f, 0.24f));
            halou.raycastTarget = false;
            Ui.Umple(halou.rectTransform, -d * 0.35f, -d * 0.35f);
            halou.transform.SetAsFirstSibling();
            halou.enabled = false;
            var lm = LaMouse.Buton(disc.gameObject, 1.1f);
            lm.intra += () => { inel.color = Color.white; lemn.color = new Color(0.4f, 0.21f, 0.09f); halou.enabled = true; };
            lm.iese += () => { inel.color = k_Inel; lemn.color = k_Lemn; halou.enabled = false; };
            lm.clic += clic;
            return rt;
        }
    }
}
