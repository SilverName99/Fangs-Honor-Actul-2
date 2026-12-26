using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace FangsHonor.Interfata
{
    /// <summary>
    /// A picture or a prefab read from the disk only when it is needed. Whoever names it keeps its path, not the thing
    /// itself: a fighter's sheet his prefab, his strike images each picture, the story the portraits. Named directly,
    /// all of them would be in memory in every scene that knows the fighters or the people, the village first.
    /// The asset is a small holder in Resources (LaCerere/&lt;folder&gt;/&lt;file&gt;), made by the builders when they set such a
    /// field; the picture stays where it was. What was read stays in memory till the scene ends.
    /// </summary>
    public class LaCerere : ScriptableObject
    {
        const string k_Folder = "LaCerere";

        public Sprite desen;
        public GameObject prefab;

        [Uitat("what was read from the disk in this scene")]
        static readonly Dictionary<string, LaCerere> s_Citite = new Dictionary<string, LaCerere>();

        [Uitat("what is being read ahead of its need")]
        static readonly HashSet<string> s_Cerute = new HashSet<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput()
        {
            Elibereaza();
            SceneManager.sceneUnloaded -= Pleaca;
            SceneManager.sceneUnloaded += Pleaca;
        }

        // with the scene goes what was read for it: Unity frees it once the next one is in, unless that one shows it too
        static void Pleaca(Scene scena) => Elibereaza();

        static void Elibereaza()
        {
            s_Citite.Clear();
            s_Cerute.Clear();
        }

        /// <summary>The picture at that path; null when the path is empty.</summary>
        public static Sprite Desen(string cale)
        {
            var l = Ia(cale);
            return l != null ? l.desen : null;
        }

        /// <summary>The prefab at that path; null when the path is empty.</summary>
        public static GameObject Prefab(string cale)
        {
            var l = Ia(cale);
            return l != null ? l.prefab : null;
        }

        static LaCerere Ia(string cale)
        {
            if (string.IsNullOrEmpty(cale)) return null;
            if (s_Citite.TryGetValue(cale, out var l) && (l is null || l != null)) return l;   // (missing: said once; let go by Unity: read again)
            s_Cerute.Remove(cale);
            l = Resources.Load<LaCerere>(cale);   // begun already: this waits for its end
            if (l == null) Debug.LogError($"Resources/{cale} is not there: run the builder that made it again");
            return s_Citite[cale] = l;
        }

        /// <summary>Begins to read it now, beside the game, for a moment when it must be there at once (a strike).</summary>
        public static void Pregateste(string cale)
        {
            if (string.IsNullOrEmpty(cale) || s_Citite.ContainsKey(cale) || !s_Cerute.Add(cale)) return;
            var r = Resources.LoadAsync<LaCerere>(cale);
            r.completed += _ => { if (s_Cerute.Remove(cale) && r.asset is LaCerere l) s_Citite[cale] = l; };
        }

#if UNITY_EDITOR
        /// <summary>For the builders: the holder of a picture or a prefab of the project (made if it is missing), and its
        /// path. False when it is not a file of the project, or in Play: then the one who asks keeps the thing itself.</summary>
        public static bool Pastreaza(Object ce, out string cale)
        {
            cale = "";
            string fisier = ce == null || Application.isPlaying ? "" : AssetDatabase.GetAssetPath(ce);
            if (!fisier.StartsWith("Assets/") || !(ce is Sprite || ce is GameObject)) return false;
            string folder = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(fisier));
            cale = $"{k_Folder}/{folder}/{System.IO.Path.GetFileNameWithoutExtension(fisier)}";
            string aici = $"Assets/Resources/{cale}.asset";
            var l = AssetDatabase.LoadAssetAtPath<LaCerere>(aici);
            if (l != null && l.desen == ce as Sprite && l.prefab == ce as GameObject) return true;
            bool nou = l == null;
            if (nou) l = CreateInstance<LaCerere>();
            var alta = l.desen != null ? l.desen : (Object)l.prefab;
            if (alta != null && AssetDatabase.GetAssetPath(alta) != fisier) Debug.LogWarning($"{aici} held {AssetDatabase.GetAssetPath(alta)}; now {fisier}");
            l.desen = ce as Sprite;
            l.prefab = ce as GameObject;
            if (nou)
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(aici));
                AssetDatabase.CreateAsset(l, aici);
                s_Citite.Remove(cale);   // (looked for before it was made: it is there now)
            }
            else EditorUtility.SetDirty(l);
            AssetDatabase.SaveAssetIfDirty(l);   // on the disk at once: a builder that makes a scene saves the scene only
            return true;
        }
#endif
    }
}
