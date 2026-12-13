using UnityEngine;

namespace FangsHonor.Camere
{
    /// <summary>
    /// A background layer laid out of pieces end to end instead of one repeating image (a walk from one place into
    /// another: the forest's tiles, the forest's edge, the plains' tiles; Tools/unity/FundalBuilder.cs, route=). The
    /// layer's own renderer draws nothing but keeps its colour and on/off, which the time of day and the fog set
    /// (<see cref="Lumina.MomentulZilei"/>); the pieces follow them.
    /// </summary>
    public class PieseStrat : MonoBehaviour
    {
        [Tooltip("Rendererul stratului: culoarea lui și dacă se vede.")]
        public SpriteRenderer sursa;

        [Tooltip("Bucățile, de la stânga la dreapta.")]
        public SpriteRenderer[] piese = new SpriteRenderer[0];

        void LateUpdate()
        {
            if (sursa == null)
                return;
            var c = sursa.color;
            bool vizibil = sursa.enabled;
            foreach (var p in piese)
            {
                if (p == null)
                    continue;
                p.color = c;
                p.enabled = vizibil;
            }
        }
    }
}
