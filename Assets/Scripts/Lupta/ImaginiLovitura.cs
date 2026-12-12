using System;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// A fighter's strike images, as in DD: a big one of them striking and one of them struck, shown over the fight by
    /// <see cref="Lovitura"/>. Each image knows which of its edges are cut off (at the knees, the body behind), so those
    /// stay outside the screen. Made by Tools/unity/LovituraBuilder.cs from Surse/lovituri.txt.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Imaginile loviturii", fileName = "Lovituri")]
    public class ImaginiLovitura : ScriptableObject
    {
        [Serializable]
        public class Imagine
        {
            public Sprite sprite;

            [Tooltip("Marginile la care desenul e tăiat: rămân în afara ecranului.")]
            public bool taiatJos, taiatSus, taiatStanga, taiatDreapta;
        }

        [Tooltip("El, când lovește.")]
        public Imagine lovitura = new Imagine();

        [Tooltip("El, când e lovit.")]
        public Imagine lovit = new Imagine();

        [Tooltip("Cel mult cât din înălțimea ecranului ocupă o imagine.")]
        [Range(0.2f, 1f)] public float inaltimeMaxima = 0.9f;

        [Tooltip("Cel mult cât din lățimea ecranului ocupă o imagine.")]
        [Range(0.2f, 1f)] public float latimeMaxima = 0.5f;
    }
}
