using System;
using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>The ways a fight ends; Retragere = they went back between two waves of foes, with what they had taken: no
    /// defeat, and not the price of a flight.</summary>
    public enum SfarsitLupta { Victorie, Infrangere, Fuga, Retragere }

    /// <summary>
    /// How a fight ended, for the page at its end (Interfata/PaginaLuptei): what each one lost, how long it took, the
    /// loot, what the end cost and which items were used. The fight writes what it knows (LuptaPeRunde.Termina); on the
    /// road, Sat/Calatoria adds what follows from it (the price, the loot, where the group goes on from).
    /// </summary>
    public class RaportLupta
    {
        public class Om
        {
            public FisaLuptator fisa;
            public int viataInainte, viata, viataMax, armuraInainte, armura, armuraMax;
            /// <summary>He fell during the fight; <see cref="ridicat"/>: a comrade raised him before its end.</summary>
            public bool cazut, ridicat;
            /// <summary>He leaves the fight with a wound that still bleeds, or poisoned.</summary>
            public bool sangereaza, otravit;
            /// <summary>He leaves it with a heavy wound: he fell in it, or in one before.</summary>
            public bool ranaGrea;
        }

        public class Lucru
        {
            public Sprite icon;
            /// <summary>Coins: the interface's own icon.</summary>
            public bool monede;
            public string text;
        }

        public SfarsitLupta fel;
        public string titlu, text;
        public int runde;
        /// <summary>How many minutes of the day the fight took.</summary>
        public int minute;
        public readonly List<Om> oameni = new List<Om>();
        /// <summary>A line under them: what a word said there means (the heavy wound, and how it passes).</summary>
        public string notaGrup;
        /// <summary>How many foes there were, and those of them who ran: beaten, but what they had went with them.</summary>
        public int inamici;
        public readonly List<FisaLuptator> fugiti = new List<FisaLuptator>();
        public readonly List<Lucru> prada = new List<Lucru>();
        /// <summary>A line under the loot (where it comes from, what doesn't fit in the backpack).</summary>
        public string notaPrada;
        /// <summary>What the end cost ("−2 rații"), and the items used ("Pansament ×1 (mai ai 2)").</summary>
        public readonly List<string> pierderi = new List<string>(), folosite = new List<string>();
        /// <summary>A fight with consequences (the road's); the try-out from F2 has no loot and no price.</summary>
        public bool peDrum;
        public string buton = "Mai departe";
        public Action apoi;
    }
}
