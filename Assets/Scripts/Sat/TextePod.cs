using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Every text of the garrison's bridge, fought in two waves, IN ONE PLACE (the panel's text by day, while the barrier
    /// stands, is the bridge's own: sector_bariera= in Surse/Sector7/sector.txt). ALL PROVISIONAL, proposed by Claude, to be
    /// changed by the author. The story speaks through Vale ("noi", on the road); what the interface says is in italics or on
    /// its buttons and says "tu". The words of the game ("val", "rundă") stay out of the story: "cei de la barieră", "cei din
    /// palisadă". No text counts the orcs: how many they are depends on how many of ours come (<see cref="Inamicii"/>).
    /// </summary>
    public static class TextePod
    {
        /// <summary>The story's signs: those at the barrier fell (what fell stays fallen; the barrier breaks on the field too:
        /// Camere/StratDupaSemn); the garrison's banner is ours.</summary>
        public const string SemnBariera = "pod_bariera", SemnSteag = "trofeu_steag";

        /// <summary>The picture of the panel and of the bridge's card once the barrier has fallen: the fire out, the barrier
        /// broken, the palisade shut (Resources/Evenimente, Resources/Locuri).</summary>
        public const string ImagineRupta = "pod_liber";

        /// <summary>A fight started at this hour is a night attack: those in the palisade sleep, and we have not.</summary>
        public static bool Noapte(float ora)
        {
            float o = Mathf.Repeat(ora, 24f);
            return o >= 20f || o < 5.5f;
        }

        // ---------------------------------------------------------------- the panel at the bridge (PanouEveniment)

        const string k_Noaptea = "Palisada orcilor e o umbră pe malul dinspre Baum. Focul de la barieră arde mic. Lângă el veghează câțiva războinici și un aruncător. Zdrobitorul nu se vede, dar din palisadă se aude un sforăit gros.";
        const string k_Rupta = "Bariera e ruptă, iar cei care o țineau nu s-au mai ridicat. Focul de pe mal e stins. Poarta palisadei e închisă. Dinăuntru se aud glasuri: zdrobitorul nu e singur.";
        const string k_NoapteaRegula = "E noapte: cei din palisadă dorm și își pierd prima tură. Noi, nedormiți, țintim mai prost.";
        const string k_NoapteaRupta = "E noapte, dar de data asta acolo nu doarme nimeni. Noi, nedormiți, țintim mai prost.";
        const string k_Raniti = "Cel mult jumătate din viață: ", k_Obositi = "Oboseală: ", k_Sfat = "O noapte de odihnă ar schimba lupta.";
        const string k_RaniGrele = "Răni grele: ", k_RaniAmandoua = "Răni grele și cel mult jumătate din viață: ", k_SfatOblojire = "O noapte la foc, cu Oblojirea lui Elian, ar schimba lupta.";

        /// <summary>The panel's text: what is seen (<paramref name="ziua"/> = by day, with the barrier standing), the night's
        /// rule, and who of ours is hurt or tired (their names, null or empty = nobody).</summary>
        public static string Panoul(string ziua, bool rupta, bool noaptea, string raniti, string obositi, string raniGrele = null)
        {
            string t = rupta ? k_Rupta : noaptea ? k_Noaptea : ziua;
            if (noaptea) t += "\n\n" + (rupta ? k_NoapteaRupta : k_NoapteaRegula);
            bool grele = !string.IsNullOrEmpty(raniGrele), aceiasi = grele && raniGrele == raniti;   // (after a defeat: all of them, twice)
            if (string.IsNullOrEmpty(raniti) && string.IsNullOrEmpty(obositi) && !grele) return t;
            t += "\n\n";
            if (grele) t += $"{(aceiasi ? k_RaniAmandoua : k_RaniGrele)}{raniGrele}. ";
            if (!string.IsNullOrEmpty(raniti) && !aceiasi) t += $"{k_Raniti}{raniti}. ";
            if (!string.IsNullOrEmpty(obositi)) t += $"{k_Obositi}{obositi}. ";
            return t + (grele ? k_SfatOblojire : k_Sfat);
        }

        /// <summary>The choice to attack.</summary>
        public static string Ataca(bool rupta, bool noaptea) => rupta ? "(Atacăm palisada.)" : noaptea ? "(Atacăm acum, pe întuneric.)" : "(Atacăm garnizoana.)";

        const string k_Urmare = "Scoatem armele. Cel de la barieră se ridică rânjind. „Ia uite cine-a venit! Pui de om, cu fier în mână.” Cei de la foc sar la arme. Zdrobitorul se trage în poarta palisadei și se uită.";
        const string k_UrmareUnchiul = "Unchiul scuipă într-o parte. „Podul ăsta l-am trecut o singură dată, când m-am întors acasă. Mâncam un măr. Acum îi cer voie unui orc.”";
        const string k_UrmareNoaptea = "Ne apropiem pe lângă râu, pe întuneric. „Hei! Cine-i acolo?! Sus! Sus, toți!” Cei de la foc sar la arme. Din palisadă nu răspunde nimeni.";
        const string k_UrmareRupta = "Trecem peste bariera ruptă. Poarta palisadei se dă de perete înainte s-o atingem. „Hrr. V-ați întors.”";

        /// <summary>What follows that choice (then the button "La luptă"); the uncle's word first, by day.</summary>
        public static string Urmarea(bool rupta, bool noaptea, bool cuUnchiul) =>
            rupta ? k_UrmareRupta : noaptea ? k_UrmareNoaptea : cuUnchiul ? k_UrmareUnchiul + "\n\n" + k_Urmare : k_Urmare;

        /// <summary>The red line of the bridge's card on the map once the barrier has fallen (until then, the panel's text by
        /// day): what fell is not told as standing.</summary>
        public const string CardRupta = "Bariera e ruptă. În palisadă au rămas zdrobitorul și ai lui.";

        // ---------------------------------------------------------------- in the fight, between the two waves (PanouMic)

        const string k_TitluCazut = "Bariera a căzut", k_ButonCazut = "Mai departe";
        const string k_Cazut = "Cei de la barieră nu se mai ridică. Dincolo de pari, cineva trage bârna de la poartă.";

        const string k_TitluRagaz = "Răgaz", k_ButonRagaz = "Ne tragem sufletul";
        const string k_RagazElian = "Fratele Elian ne face semn să ne strângem lângă el. „Stați jos. Toți. Am lumină pentru unul singur, până se deschide poarta.”";
        const string k_RagazUnchiul = "Unchiul își șterge sabia de iarbă și se uită la palisadă. „Ăsta a fost gardul. Acum iese câinele.”";
        const string k_RagazBram = "Domnul Bram își trece degetul mare pe tăișul toporului. „La cel mare nu te uiți la mâini, băiete. Te uiți la umeri.”";
        const string k_RagazFinn = "Finn stă cu ochiul la o crăpătură dintre pari. „Cel mare face cât doi, și nu e singur. Mai putem pleca, zic și eu.”";
        const string k_RagazSingur = "Sunt singurul rămas în picioare. Aud râul, apoi bârna porții, trasă încet.";
        const string k_RagazCum = "\n<i>Răgaz: fiecare are o tură. Poți folosi un obiect, vindeca pe cineva sau schimba locul. Cu „Fugi” te retragi cu prada.</i>";

        const string k_TitluVine = "Palisada", k_ButonVine = "La luptă";
        const string k_Vine = "Poarta se dă de perete. Zdrobitorul iese primul, cu ciocanul pe umăr. „Pe ăștia i-ați prins la masă. Pe mine, nu.” După el, ceilalți.";
        const string k_VineAdormit = "Poarta se deschide greu. Zdrobitorul iese clătinându-se, buimac de somn, cu ceilalți după el.\n<i>Își pierd prima tură.</i>";

        // who speaks in the respite: Elian when one still standing is at half of his health or less, bleeding or poisoned, or when one has
        // fallen; else the uncle, else Bram, else Finn, each only if he stands; Vale alone, his own thought
        static string Ragazul(List<InLupta> ai)
        {
            var sus = ai.Where(l => l != null && l.Viu).ToList();
            bool In(string nume) => sus.Exists(l => l.Nume == nume);
            bool rau = sus.Count < ai.Count || sus.Exists(l => l.viata * 2 <= l.viataMax || l.Are(Efect.Sangerare) || l.Are(Efect.Otrava));
            string cine = rau && In("Fratele Elian") ? k_RagazElian
                        : In("Roderick") ? k_RagazUnchiul
                        : In("Bram") ? k_RagazBram
                        : In("Finn") ? k_RagazFinn
                        : In("Fratele Elian") ? k_RagazElian
                        : k_RagazSingur;
            return cine + k_RagazCum;
        }

        /// <summary>What the fight says between the two waves; <paramref name="laCazut"/>: what follows from the barrier's
        /// fall is done there, and it gives the loot's line.</summary>
        public static LuptaPeRunde.InValuri Valuri(bool adormiti, Func<string> laCazut) => new LuptaPeRunde.InValuri
        {
            laCazut = () => (k_TitluCazut, $"{k_Cazut}\n<i>{laCazut()}</i>", k_ButonCazut),
            ragaz = ai => (k_TitluRagaz, Ragazul(ai), k_ButonRagaz),
            vine = (k_TitluVine, adormiti ? k_VineAdormit : k_Vine, k_ButonVine),
            retragere = ("Te retragi?", $"Bariera rămâne căzută și păstrezi prada. Pierzi {HartaSectorului.Cate(UrmariLupta.FugaOre, "oră", "ore")}.", "Retrage-te", "Rămâi"),
            adormiti = adormiti,
        };

        // ---------------------------------------------------------------- how it ended: on the page (the victory: its scene, on the map)

        public const string Victorie = "Cel mare cade pe o parte, încet, ca un mal surpat. Podul e al nostru, iar drumul mare spre sătuc e deschis.\n\nFinn dezleagă steagul de pe palisadă și îl împăturește în patru. „Pentru rege. Să nu zică nimeni că ne-am lăudat.” În palisadă găsim merindele lor și monede de-ale noastre, roase de atâtea mâini.";
        public const string Retragere = "Ne tragem înapoi de la pod, cu ce am luat. Bariera rămâne ruptă în urma noastră. Zdrobitorul stă în palisadă, cu poarta proptită.";

        /// <summary>A defeat, by how far they got.</summary>
        public static string Infrangere(bool rupta) => rupta
            ? "Cei din palisadă ne-au respins. Ne-am trezit în zori, pe malul nostru. Bariera a rămas ruptă: ce am doborât rămâne doborât."
            : "Orcii ne-au respins de la barieră. Ne-am trezit în zori, pe malul nostru.";

        // ---------------------------------------------------------------- the journal (the book, "Jurnal")

        public const string JurnalBariera = "La pod, cei de la barieră au căzut.";
        public const string JurnalRetragere = "Ne-am tras înapoi de la pod, cu bariera ruptă în urma noastră.";
        public const string JurnalVictorie = "Am luat podul de piatră. Drumul mare e deschis până la sătuc. Ducem cu noi steagul lor.";
        public const string JurnalInfrangere = "Orcii ne-au respins de la pod.";

        /// <summary>The green row of the stage's page, where the group gets next (Etapa).</summary>
        public const string DrumDeschis = "Podul de piatră e liber: drumul mare e deschis.";
    }
}
