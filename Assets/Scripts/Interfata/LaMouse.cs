using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FangsHonor.Interfata
{
    /// <summary>Calls back when the mouse comes over a piece of the interface, leaves it or clicks it.</summary>
    public class LaMouse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public Action intra, iese, clic;

        public void OnPointerEnter(PointerEventData e) => intra?.Invoke();
        public void OnPointerExit(PointerEventData e) => iese?.Invoke();

        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left) clic?.Invoke();
        }

        /// <summary>Adds (or finds) one on <paramref name="go"/>.</summary>
        public static LaMouse Pe(GameObject go)
        {
            var m = go.GetComponent<LaMouse>();
            return m != null ? m : go.AddComponent<LaMouse>();
        }
    }
}
