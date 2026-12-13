using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The day/night clock on its own, at the top middle of the screen, for scenes without the fight's interface (the
    /// road). Builds its own canvas on start.
    /// </summary>
    public class CeasPeEcran : MonoBehaviour
    {
        public TemaInterfata tema;

        [Tooltip("Lățimea ceasului, în pixeli la 1920×1080.")]
        public float latime = 200f;

        [Tooltip("Cât de jos de marginea de sus stă, în pixeli la 1920×1080 (0 = lipit de ea).")]
        public float sus = 0f;

        void Start()
        {
            if (tema == null || tema.ceasRama == null)
                return;
            var canvas = Ui.Nou("Canvas ceas", transform);
            var c = canvas.gameObject.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 100;
            var scaler = canvas.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            var ceas = CeasZiNoapte.Creeaza(canvas, tema, latime, false, true);   // hanging from the top edge, as in the fight
            var rt = (RectTransform)ceas.transform;
            Ui.Pune(rt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), rt.sizeDelta, new Vector2(0f, -sus));
        }
    }
}
