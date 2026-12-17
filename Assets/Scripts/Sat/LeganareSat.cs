using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Swings a little on its hinge in the wind (the tavern's sign on its chains), more when it rains hard, slowly, with
    /// the gusts coming and going.
    /// </summary>
    public class LeganareSat : MonoBehaviour
    {
        [Tooltip("Cât se leagănă, în grade, de o parte și de alta.")]
        public float grade = 2.5f;
        [Tooltip("Cât ține o legănare dus-întors, în secunde.")]
        public float perioada = 3.4f;

        float m_Seed;

        void Awake() => m_Seed = Random.value * 50f;

        void Update()
        {
            float vant = 0.6f + 0.8f * Mathf.PerlinNoise(Time.time * 0.15f, m_Seed) + TimpSat.Ploaie;
            float u = Mathf.Sin(Time.time * Mathf.PI * 2f / perioada) * grade * vant;
            transform.localRotation = Quaternion.Euler(0f, 0f, u);
        }
    }
}
