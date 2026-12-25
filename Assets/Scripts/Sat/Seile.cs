using System;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The two animals that carry the group's things, the zimbrac and the horse the hamlet's boyar gives: each opens six
    /// more places of the backpack (<see cref="Rucsacul.LocuriSa"/>). WHAT IS SAID OF THEM IS HERE, IN ONE PLACE
    /// (PROVISIONAL, proposed by Claude): over the backpack's places, a lock until the animal is with the group, then its name
    /// over its own. When they get their names, only this table changes.
    /// </summary>
    public static class Seile
    {
        public class Sa
        {
            /// <summary>The story's sign that the animal is with the group.</summary>
            public string semn;
            /// <summary>Over its places in the backpack, and what they are called, on their card.</summary>
            public string nume, rand;
            /// <summary>The card under the mouse, before (the lock) and after.</summary>
            public string titluInchis, inchis, titlu, text;
            public Func<TemaInterfata, Sprite> icon;

            public bool Are => Povestea.Are(semn);
        }

        public static readonly Sa[] Toate =
        {
            new Sa
            {
                semn = "zimbrac", nume = "Zimbrac", rand = "Desagii zimbracului", icon = t => t.iconZimbrac,
                titluInchis = "Șa de zimbrac",
                inchis = $"Un zimbrac duce doi oameni într-o singură șa, iar desagii ei mai țin {Rucsacul.LocuriSa} locuri din rucsac.\n<i>Zimbraci cresc la sătucul de la apus.</i>",
                titlu = "Zimbrac", text = $"Duce doi oameni într-o singură șa, iar desagii ei țin {Rucsacul.LocuriSa} locuri din rucsac.",
            },
            new Sa
            {
                semn = "cal", nume = "Cal", rand = "Desagii calului", icon = t => t.iconCal,
                titluInchis = "Șa de cal",
                inchis = $"Un cal duce un om, iar desagii lui mai țin {Rucsacul.LocuriSa} locuri din rucsac.\n<i>Caii regelui sunt la sătucul de la apus.</i>",
                titlu = "Cal", text = $"Duce un om, iar desagii lui țin {Rucsacul.LocuriSa} locuri din rucsac.",
            },
        };
    }
}
