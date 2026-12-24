using FangsHonor.Sat;
using UnityEngine;

namespace FangsHonor.Camere
{
    /// <summary>
    /// A layer of a scene's land that looks otherwise once a sign of the story is set (layer_after= in the scene's spec,
    /// Tools/unity/FundalBuilder.cs): the bridge with its barrier broken. The sign may come in the middle of the fight,
    /// between its two waves.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class StratDupaSemn : MonoBehaviour
    {
        [Tooltip("Semnul poveștii după care se schimbă imaginea.")]
        public string semn;
        [Tooltip("Imaginea de după semn: aceeași mărime și aceeași scară ca prima.")]
        public Sprite dupa;

        SpriteRenderer m_Desen;
        Sprite m_Inainte;

        void Awake()
        {
            m_Desen = GetComponent<SpriteRenderer>();
            m_Inainte = m_Desen.sprite;
            Arata();
        }

        void Update() => Arata();

        void Arata()
        {
            var cum = dupa != null && Povestea.Are(semn) ? dupa : m_Inainte;
            if (m_Desen.sprite == cum) return;
            var marime = m_Desen.size;   // the layer repeats side by side (drawn tiled): it keeps its width
            m_Desen.sprite = cum;
            m_Desen.size = marime;
        }
    }
}
