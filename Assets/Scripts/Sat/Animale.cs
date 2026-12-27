using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The zimbrac and the horse the hamlet's boyar gives (decided by the author, and that the zimbrac was promised to the
    /// orcs). Their names, what each can do and what each cannot are proposed by Claude, PROVISIONAL, and stand here; what is
    /// said of them in the backpack, in <see cref="Seile"/>. They are with the group once their scenes are over
    /// (Surse/Satuc/dar_animale.txt), and nothing of them is kept but the story's signs.
    /// </summary>
    public static class Animale
    {
        public const string Zimbrac = "Dâmb", Cal = "Zăbavă";

        /// <summary>How many each carries.</summary>
        public const int CalaretiZimbrac = 2, CalaretiCal = 1;

        public static bool AreZimbrac => Povestea.Are("zimbrac");
        public static bool AreCal => Povestea.Are("cal");

        /// <summary>What is wanted before they set out for Altaris: the lord's gift waits for them in two places, and his letter
        /// comes last. The great road says it until then (<see cref="SatNavigare.Departe"/>).</summary>
        public static string PanaLaPlecare => AreZimbrac && AreCal
            ? "Întâi trecem iar pe la boier: a zis că are ceva de trimis."
            : "Pe jos e cale lungă. Întâi " + (!Povestea.Are("dar_promis") ? "vorbim cu boierul despre cai"
                : AreCal ? "luăm zimbracul de la țarc" : AreZimbrac ? "luăm calul de la grajduri"
                : "luăm zimbracul de la țarc și calul de la grajduri") + ".";

        // ---------------------------------------------------------------- riding

        /// <summary>What is left of the hours a way takes on foot (Surse/Sector7/sector.txt) when they ride: on good ground, over
        /// plains and fields, a walk of three hours takes two; through the forest and on the plateau the horse chooses every
        /// step, and a walk of five takes four.</summary>
        public const float OreDrumBun = 0.67f, OreDrumGreu = 0.8f;

        /// <summary>How many have a place in a saddle: two on the zimbrac, one on the horse, and the archer comes on her own.</summary>
        public static int LocuriInSa => (AreZimbrac ? CalaretiZimbrac : 0) + (AreCal ? CalaretiCal : 0) + (Grupul.InGrup("Tessa") ? 1 : 0);

        /// <summary>They ride from the day they have both, and only while there is a place for everybody: else all of them walk,
        /// and the saddlebags come along.</summary>
        public static bool Calare => AreZimbrac && AreCal && Grupul.Membri.Count <= LocuriInSa;

        /// <summary>By how much the hours of a piece of way are multiplied, as the group goes now.</summary>
        public static float FactorOre(string teren) => !Calare ? 1f : teren == "padure" || teren == "podis" ? OreDrumGreu : OreDrumBun;

        /// <summary>How the group goes, wherever its way is shown: the zimbrac's head, or the boot.</summary>
        public static Sprite SemnMers(TemaInterfata tema) => Calare && tema.iconZimbrac != null ? tema.iconZimbrac : tema.iconPeJos;

        /// <summary>The news of the first map they open with both of them.</summary>
        public const string SemnVeste = "veste_calare";

        public static string Veste => "De acum mergem călare"
            + (Grupul.InGrup("Finn") && Grupul.InGrup("Fratele Elian") ? $": eu și Finn pe {Zimbrac}, Fratele Elian pe {Cal}" : "")
            + "." + DeUndeNumele
            + " Pe drum bun ajungem de o dată și jumătate mai repede; prin pădure și pe podiș, ceva mai puțin."
            + $" Desagii lor mai țin {2 * Rucsacul.LocuriSa} locuri în rucsac.";

        // a journey from before their scenes, when the boyar gave both on the spot: their names are heard here for the first time,
        // and whoever can tell about them still waits (SemneMisiuni marks him too)
        static string DeUndeNumele => (Povestea.Are("sa_patura"), Povestea.Are("zabava")) switch
        {
            (false, false) => " De unde le vin numele știu Frida, la țarc, și Bătrânul Odo, la grajduri.",
            (false, true) => $" De unde îi vine numele lui {Zimbrac} știe Frida, la țarc.",
            (true, false) => $" De unde îi vine numele lui {Cal} știe Bătrânul Odo, la grajduri.",
            _ => "",
        };

        // ---------------------------------------------------------------- the night's camp

        /// <summary>The zimbrac's gift: while he sleeps by the fire the beasts come more rarely (the chance of an attack times
        /// this), and nobody is caught asleep. Without a fire he doesn't lie down, and it is lost for that night.</summary>
        public const float SimteFiarele = 0.7f;

        public static bool DambLaFoc(bool foc) => AreZimbrac && foc;
        public static float FactorAtac(bool foc) => DambLaFoc(foc) ? SimteFiarele : 1f;

        /// <summary>The health back to one who rests without a fire, under the long saddle's blanket (without it,
        /// TreburiTabara.OdihnaFaraFoc).</summary>
        public const int OdihnaCuPatura = 2;

        /// <summary>The zimbrac's fault: the rations he takes for himself at a camp, before anybody's supper. One in the forest,
        /// where there is no grass, unless he has the sack of oats; anywhere else he grazes.</summary>
        public static int DinDesagi(string teren) => AreZimbrac && teren == "padure" && !AreOvaz ? 1 : 0;

        /// <summary>The horse's gift: the first of those the watch leaves tired sleeps in the saddle on the next day's way, and is
        /// tired no more (null: nobody, or no way to go).</summary>
        public static Grupul.Membru InSa(IEnumerable<Grupul.Membru> obositi) => AreCal && Calatoria.Activa ? obositi.FirstOrDefault() : null;

        // ---------------------------------------------------------------- what is tied to the saddles

        /// <summary>How many things of the road can be tied to each saddle (a zimbrac's is long).</summary>
        public const int LocuriLaSaZimbrac = 2, LocuriLaSaCal = 1;

        /// <summary>The blanket rolled behind the zimbrac's saddle came with him; the sack of oats is old Odo's.</summary>
        public static bool ArePatura => AreZimbrac && Povestea.Are("sa_patura");
        public static bool AreOvaz => (AreZimbrac || AreCal) && Povestea.Are("sa_ovaz");

        /// <summary>The picture of one of them (Resources/Animale); null while it is not there.</summary>
        public static Sprite Lucrul(string nume) => Resources.Load<Sprite>("Animale/" + nume);

        // what is tied there, and what is still free (the oats hang on the horse while there is no zimbrac to eat them)
        static string LaSa(bool zimbrac)
        {
            var l = new List<string>();
            if (zimbrac && ArePatura) l.Add($"pătura (fără foc, odihna dă +{OdihnaCuPatura} viață)");
            if (AreOvaz && zimbrac == AreZimbrac) l.Add("sacul de ovăz");
            int libere = (zimbrac ? LocuriLaSaZimbrac : LocuriLaSaCal) - l.Count;
            if (libere > 0) l.Add(libere == 1 ? "un\u00A0loc\u00A0liber" : $"{(libere == 2 ? "două" : libere.ToString())}\u00A0locuri\u00A0libere");
            return "La șa: " + string.Join(" și ", l) + ".";
        }

        // ---------------------------------------------------------------- how it looks

        /// <summary>Its face, round, in the group's bronze frame; the zimbrac still wears the tribute's red lock if it was not
        /// cut (a layer as large as the picture itself).</summary>
        public static RectTransform Fata(Transform parinte, TemaInterfata tema, bool zimbrac, float d)
        {
            var rt = FataOm.Creeaza(parinte, tema, zimbrac ? "damb" : "zabava", zimbrac ? Zimbrac : Cal, d, fata: Resources.Load<Sprite>("Animale/" + (zimbrac ? "Damb" : "Zabava")));
            var im = zimbrac && Povestea.Are("suvita_lasata") ? rt.Find("Fond/Imagine") : null;
            if (im != null && Resources.Load<Sprite>("Animale/DambSuvita") is { } suvita)
            {
                var s = Ui.Imagine("Suvita", im, suvita, Color.white);
                s.raycastTarget = false;
                Ui.Umple(s.rectTransform);
            }
            return rt;
        }

        // ---------------------------------------------------------------- its own sheet

        /// <summary>What its sheet says: whose words Vale remembers of it, then what it is.</summary>
        public static string Fisa(bool zimbrac) => zimbrac
            ? "<i>„Un deal care respiră. Și care sforăie.”</i>\n"
              + $"Zimbrac. Duce doi oameni într-o șa și {Rucsacul.LocuriSa} locuri în desagi."
              + "\n<b>Darul: simte fiarele.</b> Doarme lângă foc: noaptea, fiarele vin mai rar, iar grupul nu e prins în somn."
              + $"\n<b>Hiba: mâncăcios.</b> În pădure n-are ce paște{(AreOvaz ? ", dar are sacul de ovăz." : ": o rație pe noapte, din desagi.")}"
              + $"\n{LaSa(true)}"
              + (Povestea.Are("suvita_lasata") ? "\nPoartă în coamă șuvița roșie a birului." : "")
            : "<i>„Nu se grăbește niciodată și n-a întârziat niciodată.”</i>\n"
              + $"Cal din grajdurile regelui. Duce un om și {Rucsacul.LocuriSa} locuri în desagi."
              + "\n<b>Darul: pas lin.</b> Cine a stat de strajă doarme a doua zi în șa și nu mai e obosit. Un singur om."
              + "\n<b>Hiba: nu se grăbește.</b> Prin pădure și pe podiș își alege singur pasul: drumul se scurtează mai puțin."
              + $"\n{LaSa(false)}";

        /// <summary>Opens its sheet, on Act 1's small panel, with its face hung on the board.</summary>
        public static void Arata(InterfataSat ui, bool zimbrac)
        {
            if (ui == null || ui.Panza == null || ui.tema == null) return;
            ui.Fisa(null, null);
            var p = PanouMic.Arata(ui.Panza, ui.tema.font, zimbrac ? Zimbrac : Cal, Fisa(zimbrac), false, ("Închide", null));
            const float d = 132f;
            var f = Fata(p.transform.Find("Tabla"), ui.tema, zimbrac, d);
            Ui.Pune(f, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(66f, -96f));
        }
    }
}
