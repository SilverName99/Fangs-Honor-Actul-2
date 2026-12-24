using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The view's background once a sign of the story is set (fundal_dupa= in its spec): the sector's map with the bridge
    /// free of its garrison. The whole picture changes, day and night, not a patch over it: the road's small map
    /// (<see cref="Calatoria.HartaZi"/>) then has the change too. Added by Tools/unity/SatBuilder.cs beside the
    /// background's <see cref="ZiNoapte"/>.
    /// </summary>
    [RequireComponent(typeof(ZiNoapte))]
    public class FundalDupaSemn : MonoBehaviour
    {
        [Tooltip("Semnul poveștii după care se schimbă imaginea.")]
        public string semn;
        public Sprite zi, noapte;

        ZiNoapte m_Fundal;
        Sprite m_Zi, m_Noapte;   // the pictures from before the sign

        void Awake()
        {
            m_Fundal = GetComponent<ZiNoapte>();
            m_Zi = m_Fundal.zi != null ? m_Fundal.zi.sprite : null;
            m_Noapte = m_Fundal.noapte != null ? m_Fundal.noapte.sprite : null;
            Arata();
        }

        void OnEnable() => Arata();

        void Update() => Arata();   // the sign may come (or go, from a test) with the map on the screen

        void Arata()
        {
            if (m_Fundal == null) return;
            bool dupa = Povestea.Are(semn);
            Pune(m_Fundal.zi, dupa && zi != null ? zi : m_Zi);
            Pune(m_Fundal.noapte, dupa && noapte != null ? noapte : m_Noapte);
        }

        static void Pune(SpriteRenderer desen, Sprite imagine)
        {
            if (desen != null && desen.sprite != imagine) desen.sprite = imagine;
        }
    }
}
