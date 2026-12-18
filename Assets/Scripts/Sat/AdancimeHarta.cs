using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// On a map, who walks in front of a house and who behind it (asked by the author, 18 December 2026). The pieces
    /// are drawn by the bottom of their picture, but a picture's bottom is its yard, its fence, its ground, lower than
    /// where the house stands: someone on the road in front of the tavern was still above that bottom, so behind it.
    /// Each piece has its foundation line instead (temelie= in the map's spec, where the building meets the ground; the
    /// bottom of its picture when it has none): someone whose feet are under the line, at their x, is in front of the
    /// piece; above it, behind it. Asked by the villagers on the paths and the birds of the yards.
    /// </summary>
    public class AdancimeHarta : MonoBehaviour
    {
        [Serializable]
        public class Piesa
        {
            public string nume;
            public int ordine;
            [Tooltip("Unde e desenată, în pixeli pe imaginea de 1920×1080: stânga, sus, dreapta, jos.")]
            public Vector4 cutie;
            [Tooltip("Linia temeliei, de la stânga la dreapta, în pixeli.")]
            public List<Vector2> temelie = new List<Vector2>();

            /// <summary>The foundation's height at x (its ends kept beyond them).</summary>
            public float La(float x)
            {
                if (temelie.Count == 0) return cutie.w;
                if (x <= temelie[0].x) return temelie[0].y;
                for (int i = 1; i < temelie.Count; i++)
                    if (x <= temelie[i].x)
                        return Mathf.Lerp(temelie[i - 1].y, temelie[i].y, Mathf.InverseLerp(temelie[i - 1].x, temelie[i].x, x));
                return temelie[temelie.Count - 1].y;
            }
        }

        public List<Piesa> piese = new List<Piesa>();

        /// <summary>
        /// The drawing order for someone standing at <paramref name="picioare"/> (pixels), <paramref name="latime"/> wide
        /// and <paramref name="inaltime"/> tall: in front of the pieces whose foundation is above their feet, behind those
        /// whose foundation is under them, where their pictures meet; elsewhere <paramref name="obisnuit"/>.
        /// </summary>
        public int Ordine(Vector2 picioare, float latime, float inaltime, int obisnuit)
        {
            int jos = int.MinValue, sus = int.MaxValue;
            foreach (var p in piese)
            {
                if (picioare.x + latime * 0.5f < p.cutie.x || picioare.x - latime * 0.5f > p.cutie.z) continue;   // not over it
                if (picioare.y < p.cutie.y || picioare.y - inaltime > p.cutie.w) continue;
                if (picioare.y >= p.La(picioare.x)) jos = Mathf.Max(jos, p.ordine + 5);   // over its night and its variants too
                else sus = Mathf.Min(sus, p.ordine - 2);
            }
            int o = obisnuit;
            if (jos != int.MinValue && o < jos) o = jos;
            if (sus != int.MaxValue && o > sus) o = sus;
            if (jos != int.MinValue && o < jos) o = jos;   // both at once: in front wins (it stands on the road)
            return o;
        }
    }
}
