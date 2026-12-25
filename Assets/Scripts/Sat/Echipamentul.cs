using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Each one's gear (interfata_actul2.md: the weapon, the set of head, coat and trousers, with which the character
    /// looks different, and the armour), and the pieces in the group's backpack, moved by drag and drop in the book
    /// (asked by the author, as Vale's gear in Act 1). PROVISIONAL (proposed by Claude): the pieces, their armour and the
    /// hunter's set, until the story and the shops bring theirs. The armour they give goes into the fight with him
    /// (Grupul.Membru.ArmuraMax: one number, the same in every window and in the fight). The icons are in
    /// Assets/Resources/Echipament.
    /// </summary>
    public static class Echipamentul
    {
        public enum Loc { Cap, Haina, Pantaloni, Arma, Mana }

        public static readonly string[] NumeLoc = { "Capul", "Haina", "Pantalonii", "Arma", "Mâna a doua" };

        public class Piesa : ICitit
        {
            public string id, nume, iconita, descriere, set;
            public Loc loc;
            public int armura;
            /// <summary>His own, from the start (his weapon): it doesn't leave him.</summary>
            public bool fixa;
            /// <summary>Whose it was from the start (null = the group's, from the backpack): leaving the group, he keeps it.</summary>
            public string aLui;
            public Sprite Sprite => string.IsNullOrEmpty(iconita) ? null : Resources.Load<Sprite>("Echipament/" + iconita);

            /// <summary>Read from a save: what the game says of it now (its name, its picture, its armour may have changed
            /// since). One the start doesn't have (bought, found) stays as it was written.</summary>
            void ICitit.Citit()
            {
                var (purtat, rucsac) = LaInceput();
                var p = purtat.Values.SelectMany(d => d.Values).Concat(rucsac).FirstOrDefault(x => x.id == id);
                if (p == null) return;
                (nume, iconita, descriere, set, armura) = (p.nume, p.iconita, p.descriere, p.set, p.armura);
            }
        }

        /// <summary>The hunter's set (PROVISIONAL): the three together give a little more armour, and a new look once drawn.</summary>
        public const string SetVanator = "Setul de vânător";
        public static readonly string[] PieseSetVanator = { "caciula", "mantie", "pantaloni_piele" };
        public const int BonusSet = 1;

        [Salvat] static Dictionary<string, Dictionary<Loc, Piesa>> s_Purtat;
        [Salvat] static List<Piesa> s_Rucsac;

        // what each one who has just left the group gave back (for the news of his leaving)
        [Uitat("told at once, in the news of the leaving")] static readonly Dictionary<string, List<Piesa>> s_Lasate = new Dictionary<string, List<Piesa>>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Purtat = null;
            s_Rucsac = null;
            s_Lasate.Clear();
            Grupul.LaPlecare -= Lasa;
            Grupul.LaPlecare += Lasa;
            Grupul.ArmuraDinEchipament = Armura;
        }

        // Someone leaves the group (Roderick or Bram, home from the hamlet or left in the village): the pieces the
        // player put on him go back to the backpack, where gear takes no place; they used to leave with him, kept
        // under his name and seen nowhere. What was his own from the start stays his.
        static void Lasa(Grupul.Membru m)
        {
            Incepe();
            string cheie = Cheie(m);
            if (!s_Purtat.TryGetValue(cheie, out var d)) return;
            var inapoi = d.Where(kv => kv.Value != null && !kv.Value.fixa && kv.Value.aLui != cheie).ToList();
            if (inapoi.Count == 0) return;
            foreach (var kv in inapoi)
            {
                d.Remove(kv.Key);
                s_Rucsac.Add(kv.Value);
            }
            s_Lasate[cheie] = inapoi.Select(kv => kv.Value).ToList();
        }

        /// <summary>What someone who has just left the group gave back to the backpack, for the news of his leaving
        /// (told once: asked again, nothing).</summary>
        public static List<Piesa> CeALasat(string nume)
        {
            if (!s_Lasate.TryGetValue(nume, out var l)) return new List<Piesa>();
            s_Lasate.Remove(nume);
            return l;
        }

        static Piesa P(string id, string nume, Loc loc, string iconita, int armura, string descriere, string set = null) =>
            new Piesa { id = id, nume = nume, loc = loc, iconita = iconita, armura = armura, descriere = descriere, set = set };

        static void Incepe()
        {
            if (s_Purtat == null) (s_Purtat, s_Rucsac) = LaInceput();
        }

        // what each one wears at the start of the game, and what the backpack holds
        static (Dictionary<string, Dictionary<Loc, Piesa>> purtat, List<Piesa> rucsac) LaInceput()
        {
            var purtat = new Dictionary<string, Dictionary<Loc, Piesa>>
            {
                ["Vale"] = new Dictionary<Loc, Piesa>
                {
                    [Loc.Mana] = P("scut", "Scut de lemn", Loc.Mana, "Scut", 1, "Scutul rotund al lui Vale, cu bordură și umbo de fier."),
                    [Loc.Haina] = P("vesta", "Vestă de piele", Loc.Haina, "Vesta", 0, "Vesta lui Vale, purtată peste cămașă."),
                    [Loc.Pantaloni] = P("pantaloni_panza", "Pantaloni de pânză", Loc.Pantaloni, "PantaloniPanza", 0, "Pantaloni de pânză groasă, de drum."),
                },
                ["Fratele Elian"] = new Dictionary<Loc, Piesa>
                {
                    [Loc.Haina] = P("roba", "Robă a Cercului Luminii", Loc.Haina, "Roba", 0, "Roba de preot, cu pieptarul albastru și rombul de aur al Cercului."),
                },
                ["Finn"] = new Dictionary<Loc, Piesa>
                {
                    [Loc.Haina] = P("tunica", "Tunică din piele de mistreț", Loc.Haina, "Tunica", 0, "Cusută de Miriam după eliberarea satului; la curea, trei cuțite de aruncat."),
                    [Loc.Pantaloni] = P("pantaloni_peticiti", "Pantaloni peticiți", Loc.Pantaloni, "PantaloniPeticiti", 0, "Din aceeași piele de mistreț, peticiți."),
                },
            };
            foreach (var kv in purtat)
                foreach (var p in kv.Value.Values) p.aLui = kv.Key;   // each one's own from the start
            var rucsac = new List<Piesa>
            {
                P("caciula", "Căciulă de blană", Loc.Cap, "Caciula", 1, "Ține de cald pe drum.", SetVanator),
                P("mantie", "Mantie de lână", Loc.Haina, "Mantie", 1, "O mantie groasă, cu glugă, pentru nopțile reci.", SetVanator),
                P("pantaloni_piele", "Pantaloni de piele", Loc.Pantaloni, "PantaloniPiele", 1, "Cu apărători la genunchi.", SetVanator),
                P("gambeson", "Gambeson", Loc.Haina, "Gambeson", 2, "Haină groasă, căptușită, care oprește o lovitură."),
                P("coif", "Coif de fier", Loc.Cap, "Coif", 2, "Coif deschis, cu apărătoare de nas."),
                P("pumnal", "Pumnal", Loc.Mana, "Pumnal", 0, "Un pumnal de oțel, pentru mâna a doua."),
            };
            return (purtat, rucsac);
        }

        static string Cheie(Grupul.Membru m) => m?.fisa != null ? m.fisa.nume : "";

        /// <summary>Each one's own weapon, ONE ROW FOR EACH, HERE (PROVISIONAL, proposed by Claude): what it is called, its
        /// picture in Resources/Echipament (null: the one on his sheet) and a line about it, which says only what Act 1 or the
        /// drawings show. Elian fights with bare light: his is the book it comes from. Who has no row keeps the name of the
        /// place and its general drawing. The pictures: Tools/img/arme_inventar.py.</summary>
        static (string nume, string iconita, string despre) ArmaLui(string cine) => cine switch
        {
            "Vale" => ("Sabie de fier", null, "Din fierăria lui Bram. Cu ea l-a învățat Roderick pe Vale să lovească."),
            "Roderick" => ("Sabie a Străjii", "SabieRoderick", "A primit-o la șaisprezece ani, când a\u00a0jurat la Straja Hotarelor."),
            "Fratele Elian" => ("Carte de rugăciuni", "CarteElian", "Rugăciuni mai vechi decât biserica. Îi\u00a0aprind lumina din palme."),
            "Bram" => ("Topor cu două tăișuri", "ToporBram", "Greu. Îl ține cu amândouă mâinile și îl\u00a0ascute singur."),
            "Finn" => ("Cuțite de aruncat", "CutiteFinn", "Trei, la curea, lustruite până strălucesc."),
            // (not in the group yet; her sheet will be called so)
            "Tessa" => ("Arc lung", "ArcTessa", "La țintele de la casa mesagerilor, săgețile ei se strâng în mijloc."),
            _ => ("Arma", null, null),
        };

        /// <summary>What a member wears at a place (null = nothing). The weapon is his own: its numbers are on his sheet.</summary>
        public static Piesa Purtat(Grupul.Membru m, Loc loc)
        {
            Incepe();
            if (loc == Loc.Arma && m?.fisa != null)
            {
                var (nume, iconita, despre) = ArmaLui(Cheie(m));
                string cifre = $"Daune {m.fisa.dauneMin}–{m.fisa.dauneMax} · Precizie {m.fisa.precizie} · Critic {m.fisa.critic}%";
                return new Piesa { id = "arma_" + m.fisa.nume, nume = nume, iconita = iconita, loc = Loc.Arma, fixa = true, descriere = despre != null ? $"{cifre}\n{despre}" : cifre };
            }
            return s_Purtat.TryGetValue(Cheie(m), out var d) && d.TryGetValue(loc, out var p) ? p : null;
        }

        /// <summary>Takes a piece out of the backpack (into the chest, thrown away); false = it isn't there.</summary>
        public static bool DinRucsac(Piesa p)
        {
            var r = Rucsac;   // makes it, if not yet
            return p != null && s_Rucsac.Remove(p);
        }

        /// <summary>Puts a piece in the backpack (out of the chest).</summary>
        public static void InRucsac(Piesa p)
        {
            var r = Rucsac;
            if (p != null && !s_Rucsac.Contains(p)) s_Rucsac.Add(p);
        }

        public static IReadOnlyList<Piesa> Rucsac
        {
            get
            {
                Incepe();
                return s_Rucsac;
            }
        }

        /// <summary>Puts a piece from the backpack (or from another place of his) on a member: what was there goes to the backpack.</summary>
        public static bool Pune(Grupul.Membru m, Piesa p, Loc loc)
        {
            Incepe();
            if (p == null || p.fixa || p.loc != loc) return false;
            var inainte = Maxime();
            var cheie = Cheie(m);
            if (!s_Purtat.TryGetValue(cheie, out var d)) s_Purtat[cheie] = d = new Dictionary<Loc, Piesa>();
            // off from wherever it was: the backpack or someone (him or another)
            s_Rucsac.Remove(p);
            foreach (var alt in s_Purtat.Values)
                foreach (var k in alt.Where(kv => kv.Value == p).Select(kv => kv.Key).ToList()) alt.Remove(k);
            if (d.TryGetValue(loc, out var vechi) && vechi != null) s_Rucsac.Add(vechi);
            d[loc] = p;
            Schimbate(inainte);
            return true;
        }

        // The most armour each one can have, before something is put on or taken off; after it, his armour goes up or
        // down by the difference (what was broken off it stays broken).
        static List<(Grupul.Membru m, int armura)> Maxime() => Grupul.Membri.Select(x => (x, x.ArmuraMax)).ToList();

        static void Schimbate(List<(Grupul.Membru m, int armura)> inainte)
        {
            foreach (var (x, a) in inainte) x.SchimbaArmura(x.ArmuraMax - a);
        }

        /// <summary>Takes a piece off a member, into the backpack.</summary>
        public static bool Scoate(Grupul.Membru m, Loc loc)
        {
            Incepe();
            if (!s_Purtat.TryGetValue(Cheie(m), out var d) || !d.TryGetValue(loc, out var p) || p == null || p.fixa) return false;
            var inainte = Maxime();
            d.Remove(loc);
            s_Rucsac.Add(p);
            Schimbate(inainte);
            return true;
        }

        /// <summary>The armour his pieces add (the set's bonus included).</summary>
        public static int Armura(Grupul.Membru m)
        {
            Incepe();
            if (!s_Purtat.TryGetValue(Cheie(m), out var d)) return 0;
            return d.Values.Where(p => p != null).Sum(p => p.armura) + (AreSetul(m) ? BonusSet : 0);
        }

        /// <summary>He wears the whole hunter's set.</summary>
        public static bool AreSetul(Grupul.Membru m) => PieseSetVanator.All(id => Poarta(m, id));

        public static bool Poarta(Grupul.Membru m, string id)
        {
            Incepe();
            return s_Purtat.TryGetValue(Cheie(m), out var d) && d.Values.Any(p => p != null && p.id == id);
        }
    }
}
