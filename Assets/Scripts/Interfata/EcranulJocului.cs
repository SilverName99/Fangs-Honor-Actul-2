using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The screen of the built game (in the Editor it is the Game view's: <see cref="Joc"/>; a game started with -batchmode
    /// has none). It keeps two rules:
    /// <para>The picture that fills the screen is never narrower than 16:9, the shape every screen of the game is laid out
    /// for (<see cref="Plin"/>), whichever way the game got there: its first start, the choice kept from before, F, the
    /// buttons, Alt+Enter, or the window moved to another monitor.</para>
    /// <para>Without the focus the game waits, silent: no hour passes on the road, no foe strikes, and the video card is
    /// free for whatever the player went to.</para>
    /// </summary>
    public class EcranulJocului : MonoBehaviour
    {
        /// <summary>The size of the picture in full screen: the whole display, or, on one narrower than 16:9 (2560×1600), the
        /// largest 16:9 that fits (2560×1440). Unity itself puts it in the middle, between two black bands, and counts the
        /// mouse from its corner.</summary>
        static Vector2Int Plin
        {
            get
            {
                var d = Screen.mainWindowDisplayInfo;   // the display the window is on
                int w = d.width, h = d.height;
                if (w <= 0 || h <= 0) (w, h) = (Display.main.systemWidth, Display.main.systemHeight);
                return new Vector2Int(w, Mathf.Min(h, Mathf.RoundToInt(w * 9f / 16f)));
            }
        }

        static Vector2Int Acum => new Vector2Int(Screen.width, Screen.height);

        /// <summary>The whole screen, or a 16:9 window that leaves room for the taskbar and its own title; nothing when it is
        /// so already. (Unity makes the change at the end of the frame.)</summary>
        public static void Pune(bool plin)
        {
            if (plin)
            {
                var p = Plin;
                if (!Screen.fullScreen || Acum != p) Screen.SetResolution(p.x, p.y, FullScreenMode.FullScreenWindow);
            }
            else if (Screen.fullScreen)
            {
                int w = Mathf.RoundToInt(Mathf.Min(Display.main.systemWidth, Display.main.systemHeight * 16f / 9f) * 0.8f);
                Screen.SetResolution(w, Mathf.RoundToInt(w * 9f / 16f), FullScreenMode.Windowed);
            }
        }

        /// <summary>A colour for what is drawn with OnGUI (the sounds' panel, the error's line), so that it is in the built game the one
        /// written, as in the Editor: a player in linear colour space shows the colour of such a text, and GUI.color, darker
        /// (0.82 as 0.65), and the small print was lost.</summary>
        public static Color PentruOnGUI(Color c) => Application.isEditor || QualitySettings.activeColorSpace != ColorSpace.Linear ? c : c.gamma;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Porneste()
        {
            if (Application.isEditor || Application.isBatchMode) return;
            Application.runInBackground = Joc.DeProba;   // (a check is played on a desktop nobody looks at: never in front)
            var go = new GameObject("Ecranul jocului");
            DontDestroyOnLoad(go);
            go.AddComponent<EcranulJocului>();
        }

        const int k_Asezat = 5;   // frames: a change just asked has been made by then
        Vector2Int m_Vazut, m_Cerut;
        int m_DeCand;

        // what comes from outside the game: Alt+Enter, another monitor
        void Update()
        {
            bool plin = Screen.fullScreen;
            m_DeCand = plin && Acum == m_Vazut ? m_DeCand + 1 : 0;
            m_Vazut = Acum;
            if (!plin) m_Cerut = Vector2Int.zero;
            if (m_DeCand < k_Asezat) return;
            var p = Plin;
            if (Acum == p) m_Cerut = Vector2Int.zero;
            else if (m_Cerut != p)   // (once: should Unity give another size, that one stays)
            {
                m_Cerut = p;
                Pune(true);
            }
        }
    }
}
