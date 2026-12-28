using System;
using System.Collections;
using System.Reflection;
using FangsHonor.Sat;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The game as a whole, outside any scene: a new game (all the state as at the start), the way to the start menu and
    /// out of the game, and the player's options (the sound, the full screen), kept from one start to the next. The
    /// start menu is <see cref="MeniuPornire"/> (the scene Meniu, first in the build), the menu in the game
    /// <see cref="MeniulJocului"/>. The journey itself is on the disk: <see cref="Salvare"/>.
    /// </summary>
    public static class Joc
    {
        public const string ScenaMeniului = "Meniu", ScenaInceputului = "Baum";

        // ---------------------------------------------------------------- a new game

        /// <summary>
        /// The state of the game as at its first start: whatever the game keeps in statics is put back by the very
        /// methods that do it at each start (RuntimeInitializeOnLoadMethod, SubsystemRegistration), all of them. So a
        /// system added later, which must have such a method anyway (Play starts without reloading the scripts), is
        /// forgotten at a new game too, with nothing to add here.
        /// </summary>
        public static int DeLaInceput()
        {
            int cate = 0;
            foreach (var t in typeof(Joc).Assembly.GetTypes())
            {
                if (t.Namespace == null || !t.Namespace.StartsWith("FangsHonor")) continue;
                foreach (var m in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    var a = m.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
                    if (a == null || a.loadType != RuntimeInitializeLoadType.SubsystemRegistration || m.GetParameters().Length > 0) continue;
                    m.Invoke(null, null);
                    cate++;
                }
            }
            Time.timeScale = 1f;
            return cate;
        }

        /// <summary>A new game: everything as at the start, then the cards on black and Vale waking up in his room (the book and
        /// the films before it are the start menu's). <paramref name="faraCartoane"/>: the films have told it, so the room only
        /// comes up from the black.</summary>
        public static void JocNou(bool faraCartoane = false)
        {
            DeLaInceput();
            CartoaneInceput.Cerute = true;
            CartoaneInceput.DoarNegrul = faraCartoane;
            SceneManager.LoadScene(ScenaInceputului);
        }

        /// <summary>"Continuă": the journey last saved (or <paramref name="care"/>, from "Încarcă joc"), taken up where it was left.
        /// False = there is none that can be read (nothing has changed then).</summary>
        public static bool Continua(Salvare.Antet care = null)
        {
            if (!Salvare.Incarca(care)) return false;
            Sat.HartaSectorului.Reluata = true;
            SceneManager.LoadScene(ScenaInceputului);
            return true;
        }

        /// <summary>To the start menu; what was not saved of the game under way is lost.</summary>
        public static void LaMeniu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(ScenaMeniului);
        }

        public static void Iesire()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>The screen goes black (nothing can be clicked meanwhile), then <paramref name="apoi"/>, which opens another
        /// scene or closes the game. <paramref name="nimic"/>: neither came (<see cref="DupaNegru"/>).</summary>
        public static void PrinNegru(RectTransform panza, Action apoi, float durata = 0.5f, Action nimic = null)
        {
            var im = Ui.Imagine("Negru", panza, null, Color.clear);
            Ui.Umple(im.rectTransform, -20f, -20f);
            im.rectTransform.SetAsLastSibling();
            im.gameObject.AddComponent<Negru>().Porneste(im, apoi, durata, nimic);
        }

        /// <summary>What is done under the black: <paramref name="apoi"/> opens another scene, and whoever waits here is gone with
        /// the old one. When it does not (an error on the way, a scene that the build does not have), the black must not stay
        /// for ever: two seconds later <paramref name="inapoi"/> takes it away. The error itself is told as any other.</summary>
        public static IEnumerator DupaNegru(Action apoi, Action inapoi)
        {
            try { apoi?.Invoke(); }
            catch (Exception e) { Debug.LogException(e); }
            yield return new WaitForSecondsRealtime(2f);
            Debug.LogError("After the black no other scene came: the one before is shown again.");
            inapoi();
        }

        class Negru : MonoBehaviour
        {
            public void Porneste(Image im, Action apoi, float durata, Action nimic) => StartCoroutine(Stinge(im, apoi, durata, nimic));

            void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Negru);
            void OnDisable() => Ferestre.Inchide(this);

            static IEnumerator Stinge(Image im, Action apoi, float durata, Action nimic)
            {
                for (float a = 0f; a < 1f; a += Time.unscaledDeltaTime / Mathf.Max(0.05f, durata))
                {
                    im.color = new Color(0f, 0f, 0f, a);
                    yield return null;
                }
                im.color = Color.black;
                yield return null;   // the black is on the screen while the next scene loads
                yield return DupaNegru(apoi, () =>
                {
                    Destroy(im.gameObject);
                    nimic?.Invoke();
                });
            }
        }

        // ---------------------------------------------------------------- the options

        const string k_Sunet = "optiuni.sunet", k_Ecran = "optiuni.ecran_complet", k_Viteza = "optiuni.viteza_lupta", k_Denumiri = "optiuni.denumirile_hartii";

        /// <summary>The sound's steps: 0 = silence, the last = as loud as the game was made.</summary>
        public const int TrepteSunet = 10;

        /// <summary>How loud the whole game is, 0..<see cref="TrepteSunet"/>; heard at once and kept.</summary>
        public static int Sunet
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(k_Sunet, TrepteSunet), 0, TrepteSunet);
            set
            {
                PlayerPrefs.SetInt(k_Sunet, Mathf.Clamp(value, 0, TrepteSunet));
                PlayerPrefs.Save();
                AudioListener.volume = Sunet / (float)TrepteSunet;
            }
        }

        /// <summary>The paces a fight can go at, as in Act 1.</summary>
        public static readonly int[] Viteze = { 1, 2, 4 };

        /// <summary>How many times faster a fight goes while the player is not asked anything (LuptaPeRunde.Ritmul.cs), and
        /// kept.</summary>
        public static int VitezaLuptei
        {
            get
            {
                int v = DeProba ? 1 : PlayerPrefs.GetInt(k_Viteza, 1);
                return Array.IndexOf(Viteze, v) >= 0 ? v : 1;
            }
            set
            {
                if (DeProba || Array.IndexOf(Viteze, value) < 0) return;
                PlayerPrefs.SetInt(k_Viteza, value);
                PlayerPrefs.Save();
            }
        }

        [Uitat("read from the options")] static bool? s_Denumiri;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaDenumirile() => s_Denumiri = null;

        /// <summary>The names of the places stand on the sector's map, all of them (else only that of the place under the mouse); chosen on
        /// the map itself, and kept from one game to the next.</summary>
        public static bool DenumirileHartii
        {
            get => s_Denumiri ??= !DeProba && PlayerPrefs.GetInt(k_Denumiri, 0) != 0;
            set
            {
                s_Denumiri = value;
                if (DeProba) return;
                PlayerPrefs.SetInt(k_Denumiri, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>Whether the game fills the screen now. In the Editor: the Game view fills the Editor's window.</summary>
        public static bool EcranComplet
        {
            get
            {
#if UNITY_EDITOR
                var w = FereastraJocului();
                return w != null && w.maximized;
#else
                return Screen.fullScreen;
#endif
            }
        }

        /// <summary>The full screen on or off (F, the button at the top right, the options), and kept.</summary>
        public static void ComutaEcranComplet() => PuneEcranComplet(!EcranComplet);

        static void PuneEcranComplet(bool da)
        {
            PlayerPrefs.SetInt(k_Ecran, da ? 1 : 0);
            PlayerPrefs.Save();
#if UNITY_EDITOR
            var w = FereastraJocului();
            if (w != null) w.maximized = da;
#else
            EcranulJocului.Pune(da);
#endif
        }

#if UNITY_EDITOR
        static UnityEditor.EditorWindow FereastraJocului()
        {
            var tip = Type.GetType("UnityEditor.GameView,UnityEditor");
            var toate = tip != null ? Resources.FindObjectsOfTypeAll(tip) : null;
            return toate != null && toate.Length > 0 ? toate[0] as UnityEditor.EditorWindow : null;
        }
#endif

        /// <summary>The built game goes through a check by itself (<c>-proba</c>, Assets/Scripts/Test/ProbaAscunsa.cs): it makes no
        /// sound, and neither reads nor changes what the player chose.</summary>
        public static bool DeProba => !Application.isEditor && (Application.isBatchMode || Array.IndexOf(Environment.GetCommandLineArgs(), "-proba") >= 0);

        // at each start, what the player chose (in the Editor after its own "Play Maximized", which would hide the choice)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void PuneOptiunile()
        {
            AudioListener.volume = DeProba ? 0f : Sunet / (float)TrepteSunet;
#if UNITY_EDITOR
            if (PlayerPrefs.HasKey(k_Ecran))
                UnityEditor.EditorApplication.delayCall += () =>
                {
                    bool da = PlayerPrefs.GetInt(k_Ecran) != 0;
                    if (Application.isPlaying && EcranComplet != da) PuneEcranComplet(da);
                };
#else
            if (!Application.isBatchMode) EcranulJocului.Pune(DeProba || PlayerPrefs.GetInt(k_Ecran, 1) != 0);   // (nothing chosen yet: full screen)
#endif
        }
    }
}
