using UnityEngine;
using UnityEngine.SceneManagement;

namespace FangsHonor.Sunete
{
    /// <summary>
    /// Who hears the game's sounds in the scenes that have no listener of their own (the roads, the passages, the fights):
    /// one for the whole game, off wherever the scene brings its own (the village, the start menu). It was held by the
    /// sounds' panel (F3), which a final game does not have: every fight would have been mute there. It looks once for each
    /// scene, no longer in every frame.
    /// </summary>
    public class Ascultatorul : MonoBehaviour
    {
        AudioListener m_Al;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Porneste()
        {
            var go = new GameObject("Ascultatorul");
            DontDestroyOnLoad(go);
            go.AddComponent<Ascultatorul>();
        }

        void Awake()
        {
            m_Al = gameObject.AddComponent<AudioListener>();
            m_Al.enabled = false;
            SceneManager.sceneLoaded += LaScena;
        }

        void Start() => Vezi();   // (the first scene, should its own word have come before this one listened)

        void OnDestroy() => SceneManager.sceneLoaded -= LaScena;

        // before the new scene's first frame: with two listeners at once Unity filled the console with lines about it
        void LaScena(Scene s, LoadSceneMode m) => Vezi();

        void Vezi()
        {
            bool altul = false;
            foreach (var a in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                altul |= a != m_Al && a.isActiveAndEnabled;
            m_Al.enabled = !altul;
        }
    }
}
