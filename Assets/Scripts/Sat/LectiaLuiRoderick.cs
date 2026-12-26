using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Roderick's lesson at the dummies (accepted by the author, 23 December 2026: "lecția jucată"): a small fight that
    /// cannot be lost, Vale alone against two straw dummies in the front column, low and high. Three steps, each with its
    /// goal: Împunsătura on one, Lovitura cu scutul (a state: Amețeală), then the new ability, Tăietura largă, on both with
    /// one blow. After a miss or another ability Roderick says so and the step is tried again. At the end Vale knows
    /// Tăietura largă (the story's sign <see cref="Semn"/>), four hours have passed and he is back at the training place.
    /// It starts from Roderick's talk in Baum (the effect lectie= in Surse/Baum/dialoguri_lectie.txt). Who leaves Baum
    /// without it learns the blow after the first fight won on the road (<see cref="DupaVictorie"/>). ALL PROVISIONAL,
    /// proposed by Claude: the steps, the four hours, the texts.
    /// </summary>
    public static class LectiaLuiRoderick
    {
        /// <summary>He knows the blow, from the lesson or from the road.</summary>
        public const string Semn = "taietura_larga";

        /// <summary>He learned it here, at the dummies (the book tells the two apart).</summary>
        const string SemnLectie = "lectie_facuta";

        public const string Abilitatea = "Tăietura largă", Manechin = "Manechin de paie";

        /// <summary>How long the lesson takes, whatever the rounds played (PROVISIONAL; it is said in the talk too).</summary>
        public const float Ore = 4f;

        const string k_Scena = "Test_LuptaLanuri";   // the fight's scene at the edge of the fields
        const string k_Vedere = "antrenament";       // the view he comes back to
        const string k_Dupa = "lectie_dupa", k_Plecat = "lectie_plecat";   // what is said there: Surse/Baum/dialoguri_lectie.txt

        // ---------------------------------------------------------------- what Roderick says (text, button)
        // on Act 1's small panel: up to eight lines at its full size; the slanted line is the interface's

        static readonly (string, string) k_Incepe = ("Doi oameni de paie. Nu dau înapoi și nu se plâng: mai buni ca orice recrut. Întâi arată-mi ce știi, băiete. Împunge-l pe cel de jos.\n<i>Alege Împunsătura, apoi manechinul de jos.</i>", "(Ridic sabia.)");
        static readonly (string, string) k_Scutul = ("Așa. Vârful ajunge la unul singur, în față sau la mijloc. Acum scutul: izbește-l și uită-te ce pățește.\n<i>Alege Lovitura cu scutul, apoi un manechin.</i>", "(Strâng scutul.)");
        static readonly (string, string) k_Ametit = ("Vezi semnul de lângă el? L-ai amețit. Un om ar sta năuc și n-ar mai apuca să dea. Paiele n-au ce pierde.\n<i>Amețeală: inamicul își pierde tura următoare.</i>", "(Mă uit.)");
        static readonly (string, string) k_Larg = ("Acum uită-te la amândoi: umăr la umăr, sus și jos, ca doi orci la o barieră. Ridici sabia și o tragi larg, prin amândoi. Nu tare. Larg.\n<i>Ai o abilitate nouă: Tăietura largă. Atinge-i pe amândoi dintr-o lovitură.</i>", "(Încerc.)");
        static readonly (string, string) k_Gata = ("Nu-i rău. Ții sabia tot ca un țăran. Dar acum țăranul ajunge la doi.", "Mulțumesc, unchiule.");

        // the three steps: the ability asked for, what he says of another one, and of a miss
        static readonly (string abilitatea, string alta, string ratat)[] k_Pasi =
        {
            ("Împunsătura", "Nu asta, băiete. Vârful înainte.\n<i>Alege Împunsătura, apoi un manechin.</i>",
             "Pe lângă. Și paiele se feresc, dacă le dai timp."),
            ("Lovitura cu scutul", "Scutul, băiete. Sabia stă cuminte de data asta.\n<i>Alege Lovitura cu scutul, apoi un manechin.</i>",
             "L-ai mângâiat. Scutul se dă cu tot umărul."),
            (Abilitatea, "Nu vârful și nu scutul. Larg, băiete: prin amândoi.\n<i>Alege Tăietura largă, a patra abilitate.</i>",
             "Ai tăiat aerul. Respiră."),
        };

        const string k_Unul = "Unul. Pe drum, celălalt te-ar fi tăiat deja. Mai larg: sabia nu se oprește în primul.";
        const string k_IncaOData = "(Încă o dată.)";

        // ---------------------------------------------------------------- the journal and the road (Vale's voice)

        const string k_Jurnal = "Unchiul m-a învățat la manechin tăietura largă: de acum ajung la amândoi cei din fața mea.";
        const string k_JurnalSingur = "Am învățat din mers tăietura largă: ajung la amândoi cei din fața mea.";
        const string k_CuUnchiul = "Unchiul îmi ia sabia din mână și mi-o pune înapoi altfel. „Larg, băiete: când vin doi, o tragi prin amândoi. Ce nu ți-am arătat eu la manechin, ți-a arătat drumul.”";
        const string k_Singur = "Abia după luptă îmi dau seama ce făcea mâna mea la sfârșit: nu mai împungea, tăia larg, cât pentru doi. Unchiul ar zice că țin sabia tot ca un țăran.";

        /// <summary>What the interface says when the blow is learned on the road (under the scene in which he learns it).</summary>
        public const string Invatat = "Ai învățat Tăietura largă: îi atinge pe amândoi inamicii din față.";

        // ----------------------------------------------------------------

        [Uitat("of the lesson under way")] static int s_Pas;          // which of the three steps he is at
        [Uitat("of the lesson under way")] static float s_Inceput;    // the hour it began at (hours since the first day's midnight)
        [Uitat("of the lesson under way")] static string s_Inapoi;    // the village's scene

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Pas = 0;
            s_Inceput = 0f;
            s_Inapoi = null;
        }

        static FisaLuptator Vale => ListaLuptatori.Incarca()?.aliati.Find(f => f != null && f.nume == "Vale");

        static Abilitate Taietura => Vale?.abilitati.Find(a => a != null && a.nume == Abilitatea);

        /// <summary>The story says he knows it: his sheet gives it to him in the fights, in the free place among the four
        /// active ones. Called before every fight on the road (Calatoria.Lupta).</summary>
        public static void TineMinte()
        {
            var a = Taietura;
            if (a != null && Povestea.Are(Semn)) FisaLuptator.Deblocate.Add(a);
        }

        /// <summary>Starts the lesson from the village (the talk with Roderick has just closed); false = it can't.</summary>
        public static bool Incepe()
        {
            var vale = Vale;
            var manechin = ListaLuptatori.Incarca()?.inamici.Find(f => f != null && f.nume == Manechin);
            if (Taietura == null || manechin == null || manechin.prefab == null || TimpSat.Momentul == null)
            {
                Debug.LogError("Roderick's lesson can't start: the dummy or his sheet is missing (Tools/unity/ManechinBuilder.cs, then LuptatoriBuilder.cs).");
                return false;
            }
            s_Pas = 0;
            s_Inceput = TimpSat.Momentul.OraTotalaTinta;
            s_Inapoi = SceneManager.GetActiveScene().name;
            LuptaPeRunde.UitaDrumul();   // nothing of another fight, nothing left from a night's camp
            // with the abilities of his sheet, whichever he takes on the road now: the lesson asks for them by name
            AsezareLupta.Pregatit = (f, l) => l.active = new List<Abilitate>(f.active);
            // he comes as he is in the book: his health and his armour, with what he wears (the dummies take nothing from him)
            AsezareLupta.Stare = f =>
            {
                var m = Grupul.Membri.FirstOrDefault(x => x.fisa == f);
                return m != null ? (m.viata, m.armura, m.ArmuraMax) : ((int, int, int)?)null;
            };
            AsezareLupta.Cerut = (new List<FisaLuptator> { vale }, new List<FisaLuptator> { manechin, manechin });   // places 0 and 1: the front column, low and high
            LuptaPeRunde.FaraObiecte = true;
            LuptaPeRunde.LaInceput = lupta => Spune(lupta, k_Incepe);
            LuptaPeRunde.DupaAbilitate = Dupa;
            LuptaPeRunde.LaFuga = () => Inapoi(false);
            LuptaPeRunde.IntrebareFuga = ("Pleci de la lecție?", "Lovitura nouă n-o înveți azi, dar unchiul ți-o arată și altă dată.", "Pleacă", "Rămâi");
            // it never ends by itself (the dummies stand again after each blow); if it did, he would come back all the same
            LuptaPeRunde.LaSfarsit = (r, aliati) =>
            {
                r.buton = "Mai departe";
                r.apoi = () => Inapoi(false);
            };
            Calatoria.Incarca(k_Scena);
            return true;
        }

        // after each ability of Vale: was it the one asked for, and did it reach what it had to?
        static IEnumerator Dupa(LuptaPeRunde lupta, InLupta vale, Abilitate a, List<LuptaPeRunde.Rezultat> rez)
        {
            yield return new WaitForSeconds(0.6f);   // time to see what the blow did
            foreach (var m in lupta.asezare.inamiciPusi) m.viata = m.viataMax;   // the dummies stand again: nothing falls here
            lupta.ui.Actualizeaza();
            var pas = k_Pasi[s_Pas];
            int atinse = rez.Count(r => !r.ratat && !r.oprit);
            string nu = a.nume != pas.abilitatea ? pas.alta : atinse == 0 ? pas.ratat : s_Pas == 2 && atinse < 2 ? k_Unul : null;
            if (nu != null)
            {
                yield return Spune(lupta, (nu, k_IncaOData));
                yield break;
            }
            switch (s_Pas)
            {
                case 0:
                    s_Pas = 1;
                    yield return Spune(lupta, k_Scutul);
                    break;
                case 1:
                    s_Pas = 2;
                    yield return Spune(lupta, k_Ametit);
                    // the new blow, in his free place, for this fight; it is his for good only at the end
                    var t = Taietura;
                    if (!vale.active.Contains(t) && vale.active.Count < 4) vale.active.Add(t);
                    lupta.ui.Actualizeaza();
                    lupta.ui.Numar(vale, Abilitatea, new Color(1f, 0.85f, 0.4f), 30f);
                    yield return new WaitForSeconds(1.2f);
                    yield return Spune(lupta, k_Larg);
                    break;
                default:
                    yield return Spune(lupta, k_Gata);
                    Povestea.Pune(Semn);
                    Povestea.Pune(SemnLectie);
                    JurnalulDrumului.Scrie(k_Jurnal, s_Inceput + Ore);
                    lupta.Opreste();
                    Inapoi(true);
                    break;
            }
        }

        static IEnumerator Spune(LuptaPeRunde lupta, (string text, string buton) c) => lupta.Spune(("Roderick", c.text, c.buton));

        // back to the training place; learned: four hours after it began, with Roderick's last word; else as much later as
        // the rounds took, and the offer stays in his menu
        static void Inapoi(bool invatat)
        {
            LuptaPeRunde.UitaDrumul();
            if (invatat) TineMinte();
            SatNavigare.Cerut = k_Vedere;
            SatNavigare.RamuraCeruta = invatat ? k_Dupa : k_Plecat;
            Calatoria.Incarca(string.IsNullOrEmpty(s_Inapoi) ? "Baum" : s_Inapoi);
            if (invatat) MomentulZilei.OraCeruta = s_Inceput + Ore;   // after Incarca, which asks for the fight's own hour
        }

        /// <summary>He left Baum without the lesson: the first fight won on the road teaches him the blow. The story's
        /// sentences for the news after the fight (the interface's line is <see cref="Invatat"/>), or null: he knows it
        /// already.</summary>
        public static string DupaVictorie()
        {
            if (Povestea.Are(Semn) || Taietura == null) return null;
            Povestea.Pune(Semn);
            TineMinte();
            JurnalulDrumului.Scrie(k_JurnalSingur);
            return Grupul.InGrup("Roderick") ? k_CuUnchiul : k_Singur;
        }
    }
}
