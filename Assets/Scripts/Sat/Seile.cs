using System;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The two animals that carry the group's things, the zimbrac and the horse the hamlet's boyar gives (<see
    /// cref="Animale"/>): each opens six more places of the backpack (<see cref="Rucsacul.LocuriSa"/>). WHAT IS SAID OF THEM IN
    /// SHORT IS HERE, IN ONE PLACE (PROVISIONAL, proposed by Claude): over the backpack's places, a lock until the animal is
    /// with the group, then its name over its own; and beside the group's faces.
    /// </summary>
    public static class Seile
    {
        public class Sa
        {
            /// <summary>The story's sign that the animal is with the group.</summary>
            public string semn;
            /// <summary>Its name, over its places in the backpack, and what they are called, on their card.</summary>
            public string nume, rand;
            /// <summary>The card of its places: before (the lock) and after.</summary>
            public string titluInchis, inchis, text;
            /// <summary>The card of its face, beside the group's.</summary>
            public string scurt;
            public Func<TemaInterfata, Sprite> icon;

            public bool Are => Povestea.Are(semn);
        }

        static string Rand(string nume) => $"{Rucsacul.LocuriSa} locuri în plus, cât e {nume} cu grupul. Rucsacul e unul singur: numele arată doar de unde vin locurile.{k_Fisa}";

        const string k_Fisa = "\n<i>Un clic: fișa lui.</i>";

        public static readonly Sa[] Toate =
        {
            new Sa
            {
                semn = "zimbrac", nume = Animale.Zimbrac, rand = "Desagii lui " + Animale.Zimbrac, icon = t => t.iconZimbrac,
                titluInchis = "Șa de zimbrac",
                inchis = $"Un zimbrac duce doi oameni într-o singură șa, iar desagii ei mai țin {Rucsacul.LocuriSa} locuri din rucsac.\n<i>Zimbraci cresc la sătucul de la apus.</i>",
                text = Rand(Animale.Zimbrac), scurt = "Zimbrac. Duce doi oameni și desagii." + k_Fisa,
            },
            new Sa
            {
                semn = "cal", nume = Animale.Cal, rand = "Desagii lui " + Animale.Cal, icon = t => t.iconCal,
                titluInchis = "Șa de cal",
                inchis = $"Un cal duce un om, iar desagii lui mai țin {Rucsacul.LocuriSa} locuri din rucsac.\n<i>Caii regelui sunt la sătucul de la apus.</i>",
                text = Rand(Animale.Cal), scurt = "Cal din grajdurile regelui. Duce un om și desagii." + k_Fisa,
            },
        };
    }
}
