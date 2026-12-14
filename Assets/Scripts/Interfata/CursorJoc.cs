using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The game's mouse cursor (the author's leather glove, 14 December 2026): the pointing hand, and while a mouse button is
    /// held down, the same hand with its fingertip lit. Made at start, kept through every scene. The pictures are in
    /// Resources/Cursor (imported as cursors by Tools/unity/InterfataBuilder.cs, line "cursor=" in Surse/interfata.txt).
    /// </summary>
    public class CursorJoc : MonoBehaviour
    {
        /// <summary>The fingertip, in the 48 px picture: where the click lands.</summary>
        static readonly Vector2 k_Varf = new Vector2(2f, 2f);

        Texture2D m_Normal, m_Clic;
        bool m_Apasat;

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
            bool apasat = m != null && (m.leftButton.isPressed || m.rightButton.isPressed);
            if (apasat != m_Apasat) Pune(apasat);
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
