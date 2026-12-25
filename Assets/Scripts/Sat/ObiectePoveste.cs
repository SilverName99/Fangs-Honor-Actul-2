using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The story's things (asked by the author, 24 December 2026; Act 1's "Obiecte de poveste"): what the group was given or
    /// won and carries without a place in the backpack, and can neither throw away nor lose. They have no list of their own:
    /// each is with the group while the story's signs say so. ONE ROW FOR EACH, HERE (PROVISIONAL, proposed by Claude); a
    /// new one is a new row. The texts tell only what Vale knows of it. The pictures: Tools/img/obiecte_poveste.py.
    /// </summary>
    public static class ObiectePoveste
    {
        public class Obiect
        {
            /// <summary>When it is with the group, as the talks say it (semn=…;fara=…).</summary>
            public string cere;
            public string nume, text;
            public Func<TemaInterfata, Sprite> icon;
            /// <summary>How large it lies on the inventory's plank (the box it goes into).</summary>
            public Vector2 cutie = new Vector2(430f, 260f);
            /// <summary>What can be done with it: a view it opens, and the word on the button (null = only looked at).</summary>
            public string vedere, buton;
        }

        public static readonly Obiect[] Toate =
        {
            new Obiect
            {
                cere = "semn=" + InterfataSat.SemnHartaSectorului, nume = "Harta Sectorului 7", icon = t => t.iconHartaZonei,
                text = "De la Kaia: a însemnat pe ea ce a văzut.", cutie = new Vector2(500f, 372f), vedere = "sector", buton = "Deschide harta",
            },
            // (sealed: nobody reads it on the way)
            new Obiect
            {
                cere = "semn=scrisoare", nume = "Scrisoarea boierului", icon = _ => Imagine("Scrisoare"),
                text = "Pecetluită cu ceară verde. Pentru sfatul regelui, la Altaris.", cutie = new Vector2(330f, 260f),
            },
            // (a trophy of the great fights: Finn folds it up after the bridge, "Pentru rege.")
            new Obiect
            {
                cere = "semn=" + TextePod.SemnSteag, nume = "Steagul garnizoanei", icon = _ => Imagine("Steag"),
                text = "De pe palisada de la podul de piatră. Pentru rege.",
            },
        };

        static Sprite Imagine(string nume) => Resources.Load<Sprite>("Poveste/" + nume);

        /// <summary>The ones with the group now.</summary>
        public static List<Obiect> Avute() => Toate.Where(o => Povestea.Indeplinite(o.cere)).ToList();
    }
}
