using System;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The weapon a character holds: a sprite on the hand bone. Weapons are prepared with Tools/rig/weapon_prep.py
    /// (blade pointing right, pivot where the hand holds it, size set by the hilt), so changing the weapon is only
    /// changing the sprite. The weapon can be changed in the Inspector (also in Play) or with Pune().
    /// </summary>
    [ExecuteAlways]
    public class ArmaInMana : MonoBehaviour
    {
        [Serializable]
        public class Arma
        {
            [Tooltip("Numele din meniul de alegere.")]
            public string nume;

            [Tooltip("Imaginea armei, pregătită cu Tools/rig/weapon_prep.py.")]
            public Sprite imagine;
        }

        [Tooltip("Obiectul de pe osul mâinii care desenează arma.")]
        public SpriteRenderer slot;

        [Tooltip("Armele pe care le poate ține mâna.")]
        public Arma[] arme = Array.Empty<Arma>();

        [Tooltip("Arma din mână: poziția ei în listă.")]
        public int aleasa;

        /// <summary>The weapon in the hand, or null if the choice is outside the list.</summary>
        public Arma Curenta => arme != null && aleasa >= 0 && aleasa < arme.Length ? arme[aleasa] : null;

        void OnEnable() => Aplica();

#if UNITY_EDITOR
        void OnValidate() => UnityEditor.EditorApplication.delayCall += () => { if (this) Aplica(); };
#endif

        /// <summary>Puts the weapon at this position in the list in the hand.</summary>
        public void Pune(int index)
        {
            aleasa = index;
            Aplica();
        }

        /// <summary>Puts the weapon with this name in the hand; false if the list has no such weapon.</summary>
        public bool Pune(string nume)
        {
            int index = Array.FindIndex(arme, a => a != null && a.nume == nume);
            if (index < 0) return false;
            Pune(index);
            return true;
        }

        void Aplica()
        {
            var imagine = Curenta?.imagine;
            if (slot != null && slot.sprite != imagine) slot.sprite = imagine;
        }
    }
}
