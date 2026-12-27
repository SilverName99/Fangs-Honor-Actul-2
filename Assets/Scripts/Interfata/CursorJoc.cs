using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The game's mouse cursor (the author's leather glove, 14 December 2026): the pointing hand, and over anything that can
    /// be pressed, or while a mouse button is held down, the same hand with its fingertip lit. Made at start, kept through every scene. The pictures are in
    /// Resources/Cursor (imported as cursors by Tools/unity/InterfataBuilder.cs, line "cursor=" in Surse/interfata.txt).
    /// </summary>
    public class CursorJoc : MonoBehaviour
    {
        /// <summary>The fingertip, in the 48 px picture: where the click lands.</summary>
        static readonly Vector2 k_Varf = new Vector2(2f, 2f);

        Texture2D m_Normal, m_Clic;
        bool m_Apasat;
        [Uitat("a frame of this Play")] static int s_Peste = -10;   // the last frame in which the mouse was over something that can be pressed

        /// <summary>The mouse is over something that can be pressed (said again in every frame it is).</summary>
        public static void Aprinde() => s_Peste = Time.frameCount;

        // the frames are counted anew in every Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Peste = -10;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Porneste()
        {
            if (FindAnyObjectByType<CursorJoc>() != null) return;
            var go = new GameObject("Cursorul");
            DontDestroyOnLoad(go);
            go.AddComponent<CursorJoc>();
        }

        void Awake()
        {
            m_Normal = Resources.Load<Texture2D>("Cursor/Cursor");
            m_Clic = Resources.Load<Texture2D>("Cursor/CursorClic");
            Pune(false);
        }

        void Update()
        {
            var m = Mouse.current;
            Ferestre.Cadru();
            if (m != null && m.leftButton.wasPressedThisFrame) Ferestre.Apasat();
            // (a frame's grace: whoever says it may come after this one in the frame; not where a click would not be heard)
            bool aprins = Time.frameCount - s_Peste <= 1 && Ferestre.SeAudeClicul || m != null && (m.leftButton.isPressed || m.rightButton.isPressed);
            if (aprins != m_Apasat) Pune(aprins);
        }

        void Pune(bool apasat)
        {
            m_Apasat = apasat;
            var t = apasat && m_Clic != null ? m_Clic : m_Normal;
            if (t != null) Cursor.SetCursor(t, k_Varf, CursorMode.Auto);
        }

        void OnDestroy() => Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
