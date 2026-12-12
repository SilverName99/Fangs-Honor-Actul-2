using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FangsHonor.Personaje
{
    /// <summary>
    /// A character made of several drawings (one child per drawing, e.g. walking, at rest, fighting) shows the drawing of
    /// the Animator's current state. During a transition between two states with different drawings, the new drawing
    /// fades in over the old one, which stays fully visible until the transition ends; then the old one is hidden.
    /// The fade lasts as long as the Animator transition (its duration, in seconds).
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class Desene : MonoBehaviour
    {
        [System.Serializable]
        public class Desen
        {
            [Tooltip("Starea din Animator care arată desenul.")]
            public string stare;

            [Tooltip("Copilul cu desenul.")]
            public GameObject desen;
        }

        [Tooltip("Ce desen arată fiecare stare din Animator.")]
        public List<Desen> desene = new List<Desen>();

        /// <summary>The drawing shown fully (during a fade, the old one).</summary>
        public GameObject Jos { get; private set; }

        /// <summary>During a fade, the new drawing, drawn over the old one; otherwise null.</summary>
        public GameObject Sus { get; private set; }

        /// <summary>How far the fade is, 0..1 (0 when there is none).</summary>
        public float Trecere { get; private set; }

        Animator m_Animator;
        readonly Dictionary<int, GameObject> m_DupaStare = new Dictionary<int, GameObject>();
        readonly Dictionary<GameObject, SpriteRenderer[]> m_Randari = new Dictionary<GameObject, SpriteRenderer[]>();
        readonly Dictionary<GameObject, SortingGroup> m_Grupuri = new Dictionary<GameObject, SortingGroup>();
        readonly Dictionary<GameObject, float> m_Opacitate = new Dictionary<GameObject, float>();

        void Awake()
        {
            m_Animator = GetComponent<Animator>();
            foreach (var d in desene)
            {
                if (d.desen == null || string.IsNullOrEmpty(d.stare))
                    continue;
                m_DupaStare[Animator.StringToHash(d.stare)] = d.desen;
                if (m_Randari.ContainsKey(d.desen))
                    continue;
                var grup = d.desen.GetComponent<SortingGroup>();
                if (grup == null)
                    grup = d.desen.AddComponent<SortingGroup>();
                m_Grupuri[d.desen] = grup;
                m_Randari[d.desen] = d.desen.GetComponentsInChildren<SpriteRenderer>(true);
                m_Opacitate[d.desen] = -1f;
            }
        }

        void OnEnable()
        {
            // On the first frame the Animator may not have evaluated yet: show the drawing of its default state.
            Arata(DesenulStarii(m_Animator.GetCurrentAnimatorStateInfo(0)), null, 0f);
        }

        void LateUpdate()
        {
            var curent = DesenulStarii(m_Animator.GetCurrentAnimatorStateInfo(0));
            if (m_Animator.IsInTransition(0))
            {
                var urmator = DesenulStarii(m_Animator.GetNextAnimatorStateInfo(0));
                if (urmator != null && urmator != curent)
                {
                    Arata(curent, urmator, Mathf.Clamp01(m_Animator.GetAnimatorTransitionInfo(0).normalizedTime));
                    return;
                }
            }
            Arata(curent, null, 0f);
        }

        GameObject DesenulStarii(AnimatorStateInfo info) =>
            m_DupaStare.TryGetValue(info.shortNameHash, out var d) ? d : null;

        // `jos` fully visible; `sus` (if any) drawn above it at opacity `t`; every other drawing hidden.
        void Arata(GameObject jos, GameObject sus, float t)
        {
            if (jos == null && sus == null)
                return;
            Jos = jos ?? sus;
            Sus = jos != null ? sus : null;
            Trecere = Sus != null ? t : 0f;
            foreach (var d in m_Randari.Keys)
            {
                bool vizibil = d == jos || d == sus;
                if (d.activeSelf != vizibil)
                    d.SetActive(vizibil);
                if (!vizibil)
                {
                    m_Opacitate[d] = -1f;
                    continue;
                }
                m_Grupuri[d].sortingOrder = d == sus ? 1 : 0;
                Opacitate(d, d == sus ? t : 1f);
            }
        }

        void Opacitate(GameObject d, float a)
        {
            if (Mathf.Approximately(m_Opacitate[d], a))
                return;
            m_Opacitate[d] = a;
            foreach (var r in m_Randari[d])
            {
                var c = r.color;
                c.a = a;
                r.color = c;
            }
        }
    }
}
