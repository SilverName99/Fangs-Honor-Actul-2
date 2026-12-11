using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The weapon a character holds: a sprite on the hand bone. Weapons are prepared with Tools/rig/weapon_prep.py
    /// (blade pointing right, pivot where the hand holds it, size set by the hilt), so changing the weapon is only
    /// changing the sprite.
    /// </summary>
    [ExecuteAlways]
    public class ArmaInMana : MonoBehaviour
    {
        [Tooltip("Obiectul de pe osul mâinii care desenează arma.")]
        public SpriteRenderer slot;

        [Tooltip("Arma din mână (o imagine pregătită cu Tools/rig/weapon_prep.py).")]
        public Sprite arma;

        void OnEnable() => Aplica();

#if UNITY_EDITOR
        void OnValidate() => UnityEditor.EditorApplication.delayCall += () => { if (this) Aplica(); };
#endif

        /// <summary>Puts another weapon in the hand.</summary>
        public void Pune(Sprite noua)
        {
            arma = noua;
            Aplica();
        }

        void Aplica()
        {
            if (slot != null && slot.sprite != arma) slot.sprite = arma;
        }
    }
}
