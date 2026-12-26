using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The sign of what is new in the book: the interface's gold rhomb, lit, on a small dark disc. The same on the screen's
    /// button, on the book's tab and on the row, so that the eye follows it to what it speaks of (Sat/Noutati.cs says of
    /// what). The disc and the light tell it from the bare rhomb, which is the main road's.
    /// </summary>
    public static class SemnNou
    {
        /// <summary>One <paramref name="d"/> across, its middle at a point of its parent; the mouse goes through it.</summary>
        public static RectTransform Pune(Transform parinte, TemaInterfata tema, float d, Vector2 ancora, Vector2 poz)
        {
            var disc = Pergament.Semn("Nou", parinte, d, new Color(0.075f, 0.055f, 0.045f, 0.96f), tema != null ? tema.diamant : null, Color.white, 0.13f);
            var inel = Ui.Imagine("Inel", disc.rectTransform, Pergament.Forme.canal, new Color(1f, 0.82f, 0.4f, 0.55f));
            var lumina = Ui.Imagine("Lumina", disc.rectTransform, Pergament.Forme.pata, new Color(1f, 0.86f, 0.45f));
            inel.raycastTarget = lumina.raycastTarget = false;
            Ui.Umple(inel.rectTransform);
            Ui.Umple(lumina.rectTransform, d * 0.22f, d * 0.22f);
            Ui.Pune(disc.rectTransform, ancora, new Vector2(0.5f, 0.5f), new Vector2(d, d), poz);
            return disc.rectTransform;
        }
    }
}
