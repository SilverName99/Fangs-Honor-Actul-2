using UnityEngine;

namespace FangsHonor.Personaje
{
    /// <summary>
    /// Puts Vale's garments on and off. Each garment is every piece of the character whose name starts with
    /// its prefix from the PSB (for example "vesta_" also covers the flaps and the front shoulder piece).
    /// Works in the editor and in Play; the animation moves the bones, so it keeps running.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class ValeEchipament : MonoBehaviour
    {
        [Tooltip("Pantalonii (coapse și gambe).")]
        public bool pantaloni = true;

        [Tooltip("Cămașa (trunchiul, mânecile și poala).")]
        public bool camasa = true;

        [Tooltip("Cizmele (carâmbul și laba).")]
        public bool cizme = true;

        [Tooltip("Vesta (trunchiul, pulpanele și umărul din față).")]
        public bool vesta = true;

        [Tooltip("Curelele și punga.")]
        public bool curele = true;

        bool m_Dirty = true;

        void OnEnable()
        {
            Apply();
        }

        void OnValidate()
        {
            // SetActive is not allowed inside OnValidate: apply right after it.
            m_Dirty = true;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                    Apply();
            };
#endif
        }

        void Update()
        {
            if (m_Dirty)
                Apply();
        }

        /// <summary>Turns every garment on or off.</summary>
        public void SetAll(bool on)
        {
            pantaloni = camasa = cizme = vesta = curele = on;
            Apply();
        }

        /// <summary>Shows or hides the pieces of each garment to match the checkboxes.</summary>
        public void Apply()
        {
            m_Dirty = false;
            foreach (Transform child in transform)
            {
                bool? on = StateFor(child.name);
                if (on.HasValue && child.gameObject.activeSelf != on.Value)
                    child.gameObject.SetActive(on.Value);
            }
        }

        bool? StateFor(string pieceName)
        {
            if (pieceName.StartsWith("pantaloni_")) return pantaloni;
            if (pieceName.StartsWith("camasa_")) return camasa;
            if (pieceName.StartsWith("cizme_")) return cizme;
            if (pieceName.StartsWith("vesta_")) return vesta;
            if (pieceName.StartsWith("curele_")) return curele;
            return null; // the body ("corp_") and the bones are never touched
        }
    }
}
