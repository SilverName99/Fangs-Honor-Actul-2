using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// For an unlit picture (the washing in the wind has its own shader): takes the colour of the moment's light, as
    /// the lit ones around it do, and leaves its alpha to whoever sets it (the change between day and night).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class CuLuminaSat : MonoBehaviour
    {
        SpriteRenderer m_S;

        void Awake() => m_S = GetComponent<SpriteRenderer>();

        void LateUpdate()
        {
            var l = TimpSat.Lumina;
            var c = m_S.color;
            m_S.color = new Color(l.r, l.g, l.b, c.a);
        }
    }
}
