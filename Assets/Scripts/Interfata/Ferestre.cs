using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The one place that knows what is open, on every map, on the road and in a fight: the windows in the order they stand one
    /// over another. The one on top hears Esc, the right button and its own keys, and nobody else hears the same press; whether
    /// the hours pass, whether the world under them takes clicks, whether the book may be opened, is asked here, not of each
    /// window in turn. A new window joins with three lines:
    /// <code>
    /// void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
    /// void OnDisable() => Ferestre.Inchide(this);
    /// if (!Ferestre.Aude(this)) return;      // first in its Update, before it reads a key (or: if (Ferestre.Inapoi(this)) ...)
    /// </code>
    /// One closed in the middle of a frame by its own button says so at once, before what the button does: Inchide(this), then
    /// Destroy. Its clicks need nothing: <see cref="LaMouse"/> asks for all of them.
    /// </summary>
    public static class Ferestre
    {
        /// <summary>What a window does to the rest, from the lowest layer to the highest; one of a lower layer opened later still
        /// stands under those of a higher one.</summary>
        public enum Fel
        {
            /// <summary>A place's sheet on the map: the world under it still takes clicks; Esc closes it first.</summary>
            Foaie,
            /// <summary>A page of the road (an event, a stage, the night's camp): the world under it hears nothing; the backpack, the book
            /// and the menu may be opened over it.</summary>
            Pagina,
            /// <summary>A talk, a question, the book, the menu: the hours stand still, and nothing else is opened over it by a key.</summary>
            Fereastra,
            /// <summary>The black between two scenes: nobody hears anything.</summary>
            Negru,
        }

        [Uitat("which windows are open now")] static readonly List<(Component cine, Fel fel, bool estompat)> s_Toate = new List<(Component, Fel, bool)>();
        [Uitat("when something was last opened or closed")] static int s_Cadru = -9;
        [Uitat("when something was last opened or closed")] static float s_De = -9f;
        [Uitat("when something was last opened or closed")] static bool s_Iute;    // (a hand may hurry through it)
        [Uitat("another scene has just come")] static bool s_Scena;

        const float k_Vazut = 0.35f;   // how long a finger already on its way was meant for what stood there before (as the road's pages had it)
        const float k_Odihna = 0.3f;   // a hand that goes on clicking there is heard only after it has rested this long (as at the road's events). PROVISIONAL

        // (those still there stay: a new game begins with the start menu's own windows open)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            Curata();
            s_Cadru = -9;
            s_De = -9f;
            s_Iute = s_Scena = false;
            SceneManager.sceneLoaded -= AltaScena;
            SceneManager.sceneLoaded += AltaScena;
        }

        // Another scene: what was clicked while it was read from the disk was meant for the one before (the second click of a double one
        // on "De aproape" pressed "Pe hartă", which has the same place on the road seen up close). It is counted again from the next frame:
        // this one's time is from before the reading
        static void AltaScena(Scene s, LoadSceneMode m)
        {
            Schimbat();
            s_Scena = true;
        }

        /// <summary>Said by the cursor in every frame.</summary>
        public static void Cadru()
        {
            if (!s_Scena || Time.frameCount <= s_Cadru) return;
            s_Scena = false;
            Schimbat();
        }

        // ---------------------------------------------------------------- opening and closing

        /// <summary>It is on the screen from now on, over all those of its layer (said again while it is open: nothing changes).
        /// <paramref name="estompat"/>: it stands over the screen blurred.</summary>
        public static void Deschide(Component cine, Fel fel, bool estompat = false)
        {
            Curata();
            if (cine == null || !cine.gameObject.activeInHierarchy || Locul(cine) >= 0) return;
            int i = s_Toate.Count;
            while (i > 0 && s_Toate[i - 1].fel > fel) i--;
            s_Toate.Insert(i, (cine, fel, estompat));
            Schimbat();
        }

        /// <summary>It is not on the screen any more, from this very moment (not open: nothing changes).</summary>
        public static void Inchide(Component cine)
        {
            int i = Locul(cine);
            if (i < 0) return;
            s_Toate.RemoveAt(i);
            Schimbat();
        }

        /// <summary>What is on the screen is not what it was a moment ago: said by itself when a window opens or closes, and by one that
        /// turns to another page with other buttons (the menu, its options). <paramref name="iute"/>: what came may be hurried through
        /// (a talk's lines after an answer), so only the second click of a double one is lost, not those of a hand that goes on.</summary>
        public static void Schimbat(bool iute = false)
        {
            s_Cadru = Time.frameCount;
            s_De = Time.unscaledTime;
            s_Iute = iute;
        }

        /// <summary>The left button went down (said by the cursor, at every press). Too early, it was lost, and it holds the next ones off a
        /// little longer: a third or a fourth click in the same place put them to sleep in the bed's panel before a word of it could be read.</summary>
        public static void Apasat()
        {
            if (PreaDevreme && !s_Iute) s_De = Mathf.Max(s_De, Time.unscaledTime + k_Odihna - k_Vazut);
        }

        static int Locul(Component cine)
        {
            for (int i = s_Toate.Count - 1; i >= 0; i--)
                if (ReferenceEquals(s_Toate[i].cine, cine)) return i;
            return -1;
        }

        // one gone without a word (with its scene, or hidden together with what it stood on) is not open
        static void Curata()
        {
            for (int i = s_Toate.Count - 1; i >= 0; i--)
            {
                var cine = s_Toate[i].cine;
                if (cine != null && cine.gameObject.activeInHierarchy) continue;
                s_Toate.RemoveAt(i);
                s_Cadru = Time.frameCount;
            }
        }

        // ---------------------------------------------------------------- what is open

        // the layer on top (-1: nothing is open)
        static int Varful
        {
            get
            {
                Curata();
                return s_Toate.Count == 0 ? -1 : (int)s_Toate[s_Toate.Count - 1].fel;
            }
        }

        /// <summary>The window on top (null: none is open).</summary>
        public static Component Sus => Varful < 0 ? null : s_Toate[s_Toate.Count - 1].cine;

        /// <summary>The one of this kind that is open, the topmost (null: none).</summary>
        public static T Cea<T>() where T : Component
        {
            Curata();
            for (int i = s_Toate.Count - 1; i >= 0; i--)
                if (s_Toate[i].cine is T t) return t;
            return null;
        }

        public static bool Deschisa<T>() where T : Component => Cea<T>() != null;

        /// <summary>The hours stand still, and the walk with them: a window waits for the player.</summary>
        public static bool StauOrele => Varful >= (int)Fel.Fereastra;

        /// <summary>One of those open stands over the screen blurred.</summary>
        public static bool Estompat
        {
            get
            {
                Curata();
                return s_Toate.Exists(f => f.estompat);
            }
        }

        // ---------------------------------------------------------------- who hears the keys and the mouse

        // nothing was opened or closed in this very frame: a press is heard by one window only, whichever is updated first
        static bool Asezat => Time.frameCount != s_Cadru;

        /// <summary>The keys are this window's: it is the one on top (and the press that has just opened or closed something is nobody
        /// else's).</summary>
        public static bool Aude(Component cine) => cine != null && Sus == cine && Asezat;

        /// <summary>The world hears the mouse and the keys: nothing is open, or only a place's sheet.</summary>
        public static bool LumeaAude => Varful <= (int)Fel.Foaie && Asezat;

        /// <summary>The backpack, the book and the menu may be opened: over the world and over the road's pages, not over a talk, a question
        /// or one another.</summary>
        public static bool SePoateDeschide => Varful <= (int)Fel.Pagina && Asezat;

        /// <summary>"Back" was pressed (Esc or the right button), and it is this window's.</summary>
        public static bool Inapoi(Component cine) => ApasatInapoi && Aude(cine);

        /// <summary>"Back" was pressed, and it is the world's.</summary>
        public static bool LumeaInapoi => ApasatInapoi && LumeaAude;

        static bool ApasatInapoi => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame || Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;

        /// <summary>What is on the screen came only now: a click, or a key that chooses, was meant for what stood there before (the second
        /// click of a double one, the "2" that hurries the walk). Esc and the right button only go back: they are heard at once.</summary>
        public static bool PreaDevreme => Time.frameCount <= s_Cadru + 1 || Time.unscaledTime < s_De + k_Vazut;

        /// <summary>A click is heard now: not over what came only now, nor in the black between two scenes (the glove's fingertip is lit
        /// only then).</summary>
        public static bool SeAudeClicul => !PreaDevreme && Varful < (int)Fel.Negru;
    }
}
