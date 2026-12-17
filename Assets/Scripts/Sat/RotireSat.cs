using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Turns slowly (the mill's sails, in their own plane: the parent shows the plane at its angle), a little faster
    /// and slower as the wind comes and goes.
    /// </summary>
    public class RotireSat : MonoBehaviour
    {
        [Tooltip("Unghiul de pornire, în grade.")]
        public float baza;
        [Tooltip("Grade pe secundă.")]
        public float viteza = 12f;
        [Tooltip("Cât variază vântul (0..1).")]
        public float rafale = 0.3f;

        float m_U, m_Seed;

        void Awake() => m_Seed = Random.value * 50f;

        void Update()
        {
            float vant = 1f + rafale * (Mathf.PerlinNoise(Time.time * 0.07f, m_Seed) * 2f - 1f);
            m_U += viteza * vant * Time.deltaTime;
            transform.localRotation = Quaternion.Euler(0f, 0f, baza + m_U);
        }
    }
}
