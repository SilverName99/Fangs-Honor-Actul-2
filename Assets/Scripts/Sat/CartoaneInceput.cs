using System.Collections;
using System.Collections.Generic;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The cards on black before Vale's room, at "Joc nou" (PROVISIONAL, proposed by Claude): where he is and what has
    /// happened up to this night, in his own words. One at a time: a click, Space or Enter goes on (a card still coming up
    /// is first shown whole), Esc skips them all. The texts are the lines of the branch "cartoane" in
    /// Surse/Baum/dialoguri.txt; <see cref="SatNavigare"/> shows them. A Play begun straight in Baum has none.
    /// </summary>
    public class CartoaneInceput : MonoBehaviour
    {
        /// <summary>Asked by "Joc nou" of the scene about to open.</summary>
        [Uitat("asked of the next scene")] public static bool Cerute;

        /// <summary>Asked together with <see cref="Cerute"/>: no words, only the room coming up from the black (the opening films,
        /// when they are there, have told what the cards tell).</summary>
        [Uitat("asked of the next scene")] public static bool DoarNegrul;

        /// <summary>Tests: no cards (set while they show, they close at once).</summary>
        [Uitat("for tests")] public static bool Sari;

        static CartoaneInceput s_Acum;

        /// <summary>They are on the screen: the village waits until the black has lifted.</summary>
        public static bool Deschise => s_Acum != null;

        /// <summary>The black is still whole: nothing of the room is heard yet.</summary>
        public static bool PeNegru => s_Acum != null && s_Acum.m_PeNegru;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            Cerute = Sari = DoarNegrul = false;
            s_Acum = null;
        }

        CanvasGroup m_Tot;
        TextMeshProUGUI m_Text, m_Sfat;
        bool m_PeNegru = true, m_MaiDeparte, m_Peste;
        Camera m_Cam;
        int m_Vede;   // what the camera sees when the room is not hidden

        /// <summary>Covers <paramref name="panza"/> with black at once: called before the first frame is drawn.</summary>
        public static CartoaneInceput Creeaza(RectTransform panza, TMP_FontAsset altfel)
        {
            var root = Ui.Nou("Cartoane", panza);
            Ui.Umple(root, -20f, -20f);
            root.SetAsLastSibling();
            var c = root.gameObject.AddComponent<CartoaneInceput>();
            c.m_Tot = root.gameObject.AddComponent<CanvasGroup>();
            var negru = Ui.Imagine("Negru", root, null, Color.black);
            Ui.Umple(negru.rectTransform);
            LaMouse.Pe(negru.gameObject).clic = () => c.m_MaiDeparte = true;

            var font = FonturiActul1.Georgia(altfel);
            c.m_Text = Ui.Text("Text", root, "", 36f, FonturiActul1.Crem, TextAlignmentOptions.Center, font);
            c.m_Text.lineSpacing = 18f;
            Ui.Pune(c.m_Text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1120f, 700f), Vector2.zero);
            var crem = FonturiActul1.Crem;
            crem.a = 0.45f;
            c.m_Sfat = Ui.Text("Sfat", root, "Un clic: mai departe · Esc: sari peste", 20f, crem, TextAlignmentOptions.BottomRight, font);
            Ui.Pune(c.m_Sfat.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(700f, 40f), new Vector2(-80f, 56f));
            c.m_Sfat.enabled = !DoarNegrul;
            return s_Acum = c;
        }

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        void Update()
        {
            m_Peste |= Sari;
            var kb = Keyboard.current;
            if (kb == null || !Ferestre.Aude(this)) return;
            if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) m_MaiDeparte = true;
            if (kb.escapeKey.wasPressedThisFrame) m_Peste = true;
        }

        /// <summary>The cards one after another, then the room from under the black.</summary>
        public IEnumerator Arata(IReadOnlyList<string> texte)
        {
            yield return null;   // (the room is drawn once under the black: nothing is left to load when it lifts)
            CameraVede(false);
            m_Peste |= DoarNegrul;
            DoarNegrul = false;
            foreach (var t in texte)
            {
                if (m_Peste) break;
                m_Text.text = Ui.Legat(t.Replace("<br>", "\n"));   // (no word alone on the last row of a paragraph)
                Ferestre.Schimbat();   // (a hand that goes on clicking gets to this one, not past it: Ferestre.Apasat)
                yield return Trece(0f, 1f, 0.8f);
                m_MaiDeparte = false;
                while (!m_MaiDeparte && !m_Peste) yield return null;
                yield return Trece(1f, 0f, 0.4f);
            }
            CameraVede(true);
            m_PeNegru = false;
            m_Sfat.enabled = false;
            for (float a = 1f; a > 0f; a -= Pas / 1.2f)
            {
                m_Tot.alpha = a;
                yield return null;
            }
            s_Acum = null;
            Destroy(gameObject);
        }

        // Under the whole black the camera draws nothing of the room: in a window of an odd height no interface covers its
        // top row of pixels, and a line of the room stood over the cards.
        void CameraVede(bool vede)
        {
            if (!vede && m_Cam == null && (m_Cam = Camera.main) != null)
            {
                m_Vede = m_Cam.cullingMask;
                m_Cam.cullingMask = 0;
            }
            else if (vede && m_Cam != null)
            {
                m_Cam.cullingMask = m_Vede;
                m_Cam = null;
            }
        }

        void OnDestroy() => CameraVede(true);

        // the card comes up or goes out; a click meanwhile ends it at once
        IEnumerator Trece(float de, float la, float secunde)
        {
            m_MaiDeparte = false;
            for (float s = 0f; s < 1f && !m_MaiDeparte && !m_Peste; s += Pas / secunde)
            {
                m_Text.alpha = Mathf.Lerp(de, la, s);
                yield return null;
            }
            m_Text.alpha = m_Peste ? 0f : la;
        }

        // (the first frame of a scene is long: it doesn't eat the card's coming up)
        static float Pas => Mathf.Min(Time.unscaledDeltaTime, 0.05f);
    }
}
