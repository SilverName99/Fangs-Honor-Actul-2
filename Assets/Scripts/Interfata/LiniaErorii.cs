using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// A development build only: when something breaks, one small line at the very bottom of the screen says what, where and
    /// in which file it is told whole. So an error is never a black screen with no word, nor Unity's own console over half of
    /// the picture (which this turns off, with the words "Development Build" in the corner of the map's icon). It shows the
    /// first error, the one the others usually come from, and how many followed; F4 takes it away until the next one.
    /// In the Editor the Console does all this.
    /// </summary>
    public class LiniaErorii : MonoBehaviour
    {
        readonly object m_Lacat = new object();
        string m_Ce;      // what broke first, and where
        int m_Cate;       // how many errors since
        string m_Scris;   // the line as it is drawn, cut to the width it was made for
        float m_Latime;
        GUIStyle m_Stil;
        Texture2D m_Fond;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Porneste()
        {
            if (Application.isEditor || Application.isBatchMode || !Debug.isDebugBuild) return;
            Debug.developerConsoleEnabled = false;
            UnityEngine.Rendering.Watermark.showDeveloperWatermark = false;
            var go = new GameObject("Linia erorii");
            DontDestroyOnLoad(go);
            go.AddComponent<LiniaErorii>();
        }

        void Awake()
        {
            useGUILayout = false;
            Application.logMessageReceivedThreaded += Aude;
        }

        void OnDestroy()
        {
            Application.logMessageReceivedThreaded -= Aude;
            if (m_Fond != null) Destroy(m_Fond);
        }

        /// <summary>What Unity itself says as the game starts when Windows won't tell where the mouse is (the screen is locked, or
        /// the window is on another desktop, as in the hidden check): it harms nothing. Heard since the game starts straight
        /// in its menu, without Unity's sign.</summary>
        public static bool Nevinovata(string text) => text != null && text.StartsWith("Failed to get first mouse position", StringComparison.Ordinal);

        void Aude(string text, string stiva, LogType fel)
        {
            if (fel == LogType.Log || fel == LogType.Warning || Nevinovata(text)) return;
            lock (m_Lacat)
            {
                m_Cate++;
                m_Ce ??= Pe(text, stiva);
                m_Scris = null;
            }
        }

        /// <summary>"PanouEveniment.Deschide: NullReferenceException: ...": the first line of the error, after the game's own
        /// method it came from.</summary>
        public static string Pe(string text, string stiva)
        {
            text = (text ?? "").Split('\n')[0].Trim();
            foreach (var linie in (stiva ?? "").Split('\n'))
            {
                int i = linie.IndexOf("FangsHonor.", StringComparison.Ordinal), p = linie.IndexOf('(');
                if (i < 0 || p < i) continue;
                // the class and the method; "+<Start>d__33.MoveNext", "+<>c.<Start>b__4": what the compiler made of Start (with
                // a point in place of the "+" when nothing was thrown, only logged)
                var nume = Regex.Replace(linie.Substring(i, p - i).Replace(':', '.').Trim(), @"[+.]<(?:>c[^<]*<)?(\w+)>.*$", ".$1").Split('.');
                return $"{nume[nume.Length - 2]}.{nume[nume.Length - 1]}: {text}";
            }
            return text;
        }

        void Update()
        {
            var k = Keyboard.current;
            if (m_Ce == null || k == null || !k.f4Key.wasPressedThisFrame) return;
            lock (m_Lacat)
            {
                m_Ce = m_Scris = null;
                m_Cate = 0;
            }
        }

        void OnGUI()
        {
            if (m_Ce == null || Event.current.type != EventType.Repaint) return;
            int litera = Mathf.Max(14, Mathf.RoundToInt(Screen.height / 72f));
            if (m_Stil == null)
            {
                m_Fond = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
                m_Fond.SetPixel(0, 0, new Color(0.13f, 0.02f, 0.02f, 0.9f));
                m_Fond.Apply();
                m_Stil = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, wordWrap = false, clipping = TextClipping.Clip, padding = new RectOffset(10, 10, 0, 0) };
                m_Stil.normal.background = m_Fond;
                m_Stil.normal.textColor = EcranulJocului.PentruOnGUI(new Color(1f, 0.8f, 0.72f));
            }
            if (m_Stil.fontSize != litera || m_Latime != Screen.width)
            {
                m_Stil.fontSize = litera;
                m_Latime = Screen.width;
                m_Scris = null;
            }
            lock (m_Lacat) m_Scris ??= Randul(m_Ce, m_Cate, Application.consoleLogPath, t => m_Stil.CalcSize(new GUIContent(t)).x, m_Latime);
            GUI.depth = -1000;
            m_Stil.Draw(new Rect(0f, Screen.height - litera - 8f, Screen.width, litera + 8f), m_Scris, false, false, false, false);
        }

        /// <summary>The line, no wider than it may be: the file's path is always whole, what broke is cut.</summary>
        public static string Randul(string ce, int cate, string fisier, Func<string, float> latime, float cel)
        {
            string Tot(string c) => $"Eroare în joc: {c}{(cate > 1 ? $" (și încă {cate - 1})" : "")} · Detalii în {fisier} · F4 ascunde rândul";
            if (latime(Tot(ce)) <= cel) return Tot(ce);
            int de = 0, la = ce.Length;   // the longest piece that fits
            while (la - de > 1)
            {
                int m = (de + la) / 2;
                if (latime(Tot(ce.Substring(0, m).TrimEnd() + "…")) <= cel) de = m;
                else la = m;
            }
            return Tot(ce.Substring(0, de).TrimEnd() + "…");
        }
    }
}
