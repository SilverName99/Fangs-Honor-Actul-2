using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Act 1's chest and backpack screen (asked by the author, 20 December 2026: a click on the chest in Vale's room
    /// opens it, as in Act 1; and "N-ai loc pentru…" as in Act 1): the painted cabinet (<see cref="Dulapul"/>), the
    /// chest's sheet on the left ("În cufăr", 40 places) and the backpack's on the right ("Rucsac"), both drawn by
    /// <see cref="FoileRucsacului"/>; things are dragged from one sheet to the other. Without the chest (opened by
    /// "Aruncă ceva" elsewhere) only the backpack's sheet. What didn't fit waits at the top of the backpack's sheet.
    /// Behind it the screen is blurred, as behind the other windows, so nothing of the interface shows at the edges.
    /// </summary>
    public class CufarulSat : MonoBehaviour
    {
        public static CufarulSat Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = null;

        Dulapul m_D;
        FoileRucsacului m_Foi;
        bool m_CuCufar;

        /// <summary>Opens the screen: with the chest (Vale's room) or only the backpack. It shows at this frame's end,
        /// once the screen under it is copied.</summary>
        public static CufarulSat Arata(InterfataSat ui, bool cuCufar)
        {
            if (Deschis != null) Destroy(Deschis.gameObject);
            var root = Ui.Nou("Cufarul", ui.Panza);
            Ui.Umple(root);
            var c = root.gameObject.AddComponent<CufarulSat>();
            c.m_CuCufar = cuCufar;
            Deschis = c;
            ui.Fisa(null, null);
            ui.PesteEstompat(root, () =>
            {
                if (c == null) return;   // closed before it showed
                var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.35f));
                Ui.Umple(umbra.rectTransform, -20f, -20f);
                c.m_D = new Dulapul(ui, root);
                c.m_Foi = new FoileRucsacului(c.m_D, cuCufar, c.Refa);
                c.Refa();
            });
            return c;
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

        bool m_Inchide;

        // Esc or the right button close it (not under a small panel that waits for its answer, nor while something is
        // dragged)
        void Update()
        {
            if (PanouMic.Deschis != null) return;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if ((kb != null && kb.escapeKey.wasPressedThisFrame) || (mouse != null && mouse.rightButton.wasPressedThisFrame && (m_Foi == null || !m_Foi.SeTrage)))
                m_Inchide = true;
        }

        // closed at the frame's end: whoever else hears the same key in this frame (the village, the road seen up
        // close) still finds the screen open and stays in its view, whichever of them is updated first; closed at
        // once, the road took the same Esc for "back to the map"
        void LateUpdate()
        {
            if (m_Inchide) Inchide();
        }

        /// <summary>Everything anew (after a move, a throw, a take).</summary>
        public void Refa()
        {
            if (m_D == null) return;
            m_D.Goleste();
            if (m_CuCufar) m_D.TitluMare("Cufărul", true);
            m_D.TitluMare("Rucsacul", false);
            m_Foi.Deseneaza();
            m_D.Inchide("Închide", Inchide);
        }
    }
}
