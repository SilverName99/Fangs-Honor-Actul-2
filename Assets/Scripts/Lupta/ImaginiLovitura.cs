using System;
using FangsHonor.Interfata;
using UnityEngine;
using UnityEngine.Serialization;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// A fighter's strike images, as in DD: one of them striking and one of them struck, shown at his place in the
    /// fight by <see cref="Lovitura"/>. Each image knows which of its edges are cut off (at the knees, the body behind),
    /// so those fade out. Made by Tools/unity/LovituraBuilder.cs from Surse/lovituri.txt.
    /// </summary>
    [CreateAssetMenu(menuName = "Fangs&Honor/Imaginile loviturii", fileName = "Lovituri")]
    public class ImaginiLovitura : ScriptableObject
    {
        [Serializable]
        public class Imagine
        {
            [SerializeField, FormerlySerializedAs("sprite")] Sprite direct;
            [SerializeField] string cale;

            /// <summary>The picture, read from the disk when it is first asked for (<see cref="LaCerere"/>): all of them,
            /// of all the fighters, are hundreds of megabytes. Set by a builder, only its path is kept.</summary>
            public Sprite sprite
            {
                get => direct != null ? direct : LaCerere.Desen(cale);
                set
                {
                    direct = value;
                    cale = null;
#if UNITY_EDITOR
                    if (LaCerere.Pastreaza(value, out cale)) direct = null;
#endif
                }
            }

            /// <summary>Begins to read it, so that it is there when he strikes.</summary>
            public void Pregateste() => LaCerere.Pregateste(cale);

            [Tooltip("Marginile la care desenul e tăiat: rămân în afara ecranului.")]
            public bool taiatJos, taiatSus, taiatStanga, taiatDreapta;

            [Tooltip("Cât de înaltă e imaginea asta față de el pe câmp (0: cât spune fișa). O imagine întreagă are mărimea ei: într-o fandare e mai jos decât în picioare.")]
            public float parte;

            [Tooltip("Unde îi e pieptul în imagine (parte din lățime de la stânga, din înălțime de sus), măsurat din desen de LovituraBuilder: acolo cad razele și strălucirile. 0,0: nemăsurat (o treime de sus, la mijloc).")]
            public Vector2 piept;
        }

        [Tooltip("El, când lovește.")]
        public Imagine lovitura = new Imagine();

        [Tooltip("El, când e lovit.")]
        public Imagine lovit = new Imagine();

        [Tooltip("El, când o lovitură îl ratează (se ferește). Goală: imaginea „lovit”, sărind înapoi.")]
        public Imagine ferit = new Imagine();

        [Tooltip("El, în picioare: de exemplu aliatul apărat la Gardă, lângă cel care îl apără. Desenul lui de pe câmp.")]
        public Imagine stat = new Imagine();

        [Tooltip("El, căzut: rămâne pe câmp până la sfârșitul luptei și respiră ușor (din cod, fără oase). Mărimea: cât de înaltă e imaginea față de el în picioare.")]
        public Imagine cazut = new Imagine();

        [Tooltip("Imaginea „căzut” e provizorie (de hotărât), până o face autorul.")]
        public bool cazutProvizoriu;

        [Tooltip("Cât de înaltă e imaginea față de el pe câmp (una întreagă, în poza loviturii, poate fi mai joasă sau mai înaltă; una tăiată jos, de la cap la tăietură).")]
        [Range(0.3f, 1.6f)] public float parte = 0.78f;

        [Tooltip("Cel mult cât din înălțimea ecranului ocupă o imagine (lovitura de dinainte, mare pe ecran).")]
        [Range(0.2f, 1f)] public float inaltimeMaxima = 0.9f;

        [Tooltip("Cel mult cât din lățimea ecranului ocupă o imagine.")]
        [Range(0.2f, 1f)] public float latimeMaxima = 0.5f;
    }
}
