using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// What a comrade's trust in Vale does in the fight (the thresholds are accepted by the author; the deeds, their names and
    /// their numbers are proposed by Claude, PROVISIONAL). At 3, "Umăr la umăr": once a fight, when a foe's blow leaves Vale on
    /// his feet with a third of his health or less, one of them steps in, whoever's turn it is. At 5, an ability of two with
    /// Vale: it works by itself, as long as both are on their feet and nothing takes the comrade's turn, and it takes none of
    /// his four places. None of these costs a turn or is answered, and none uses or spends the sure critical its doer keeps for a
    /// blow of his own.
    /// </summary>
    public partial class LuptaPeRunde
    {
        /// <summary>From how much trust, of <see cref="Grupul.IncredereMax"/>.</summary>
        public const int PragGest = 3, PragInDoi = 5;

        /// <summary>The name of the gesture at 3, the same whoever makes it.</summary>
        public const string NumeGest = "Umăr la umăr";

        /// <summary>The name of the ability of two that this one has with Vale (null: he has none).</summary>
        public static string NumeInDoi(string nume) => nume switch
        {
            "Fratele Elian" => "Scut și lumină",
            "Finn" => "Deschide-mi drum",
            "Roderick" => "Spate în spate",
            "Bram" => "Nicovala și ciocanul",
            _ => null,
        };

        const int k_GestArmura = 4;   // what Bram has more while he stands before Vale: as much as his Zidul gives
        static readonly Color k_Auriu = new Color(1f, 0.85f, 0.4f);

        bool m_GestFacut;      // one a fight, whoever makes it (accepted by the author: more would upset the player's plan)
        string m_DeLaSine;     // what is done now comes by itself, in nobody's turn: its name (null: somebody's own deed)
        Abilitate m_InFata;    // Bram before Vale: made here, it stands on nobody's sheet

        InLupta Aliat(string nume) => asezare.aliatiPusi.Find(l => l.Nume == nume);

        /// <summary>One he knows, by its name, whether it is among his four or not (null: he does not know it).</summary>
        static Abilitate Stiuta(InLupta l, string nume) =>
            l.fisa != null ? l.fisa.abilitati.Find(a => a != null && a.nume == nume && l.fisa.Stie(a)) : null;

        /// <summary>As a round begins: who has an ability of two with Vale.</summary>
        void Legaturile()
        {
            var vale = Aliat("Vale");
            foreach (var l in asezare.aliatiPusi)
                l.inDoi = l != vale && NumeInDoi(l.Nume) != null && Grupul.IncredereaLui(l.Nume) >= PragInDoi ? vale : null;
        }

        /// <summary>Done by itself, in nobody's turn: no steps, no answer to it, and over him in the strike its own name.</summary>
        IEnumerator DeLaSine(InLupta cine, Abilitate a, InLupta pe, string numele)
        {
            m_DeLaSine = numele;
            yield return Executa(cine, a, new List<InLupta> { pe }, true);
            m_DeLaSine = null;
        }

        // ---------------------------------------------------------------- at 5: an ability of two

        /// <summary>"Spate în spate": while he waits for blows (his Riposta), Roderick answers those from close by that land on
        /// Vale too, if Vale still stands after them (null: he does not). One that has struck them both he answers for himself.</summary>
        Raspuns SpateInSpate(InLupta cine, Abilitate a, List<Rezultat> rez)
        {
            var rod = Aliat("Roderick");
            if (cine.aliat || !cine.Viu || !a.Loveste || a.deDeparte || rod == null || !rod.InDoi || !rod.Are(Efect.Riposta)) return null;
            if (rez.Exists(r => r.tinta == rod && !r.ratat && !r.oprit)) return null;   // it has just felled him
            var v = rez.Find(r => r.tinta == rod.inDoi && !r.ratat && !r.oprit);
            var cu = Socoteala.CuCeRaspunde(rod);
            if (v.tinta == null || cu == null || Socoteala.Pierde(cine, a, v.tinta, v.dauna) >= v.tinta.viata) return null;
            return new Raspuns { cine = rod, cu = cu, rez = Arunca(rod, cu, cine), pazitor = v.tinta, cuvant = NumeInDoi(rod.Nume) };
        }

        /// <summary>"Nicovala și ciocanul": Bram's blow has landed harder on one who is stunned (<see cref="Socoteala.PeNicovala"/>):
        /// its name, over him in the strike (null: not this one).</summary>
        static string CuvantulLoviturii(InLupta cine, Abilitate a, List<Rezultat> rez) =>
            a.Loveste && rez.Exists(r => !r.ratat && !r.oprit && Socoteala.PeNicovala(cine, r.tinta)) ? NumeInDoi(cine.Nume) : null;

        /// <summary>"Scut și lumină": whether the shield of light that stops a blow on this one blinds the one who gives it, by
        /// Elian's Lumina orbitoare (<paramref name="lumina"/>). As that one does, it leaves alone whoever has just lost a turn,
        /// and it spoils a heavy blow made ready.</summary>
        public static bool Orbeste(AsezareLupta s, InLupta pe, InLupta lovitor, out InLupta elian, out Abilitate lumina)
        {
            elian = s.aliatiPusi.Find(l => l.Nume == "Fratele Elian" && l.InDoi && l.inDoi == pe);
            lumina = elian != null ? Stiuta(elian, "Lumina orbitoare") : null;
            return lumina != null && !lovitor.aliat && lovitor.Viu && Socoteala.SePrinde(lovitor, lumina, 0) == Prinderea.Prinde;
        }

        void ScutSiLumina(InLupta pe, InLupta lovitor)
        {
            if (!Orbeste(asezare, pe, lovitor, out var elian, out var lumina)) return;
            ui.Numar(pe, NumeInDoi(elian.Nume), k_Auriu, 30f);
            ui.Numar(lovitor, "Orbire", k_Auriu, 30f);
            Lasa(elian, lumina, new Rezultat { tinta = lovitor, prinderea = Prinderea.Prinde });
        }

        /// <summary>"Deschide-mi drum": what Finn throws at once at the one this ability of Vale's stuns (null: nothing).</summary>
        public static Abilitate CutitulLuiFinn(AsezareLupta s, InLupta cine, Abilitate a, out InLupta finn)
        {
            finn = a.PeInamici && a.efect == Efect.Ametire ? s.aliatiPusi.Find(l => l.Nume == "Finn" && l.InDoi && l.inDoi == cine) : null;
            return finn != null ? Stiuta(finn, "Cuțitul aruncat") : null;
        }

        // ---------------------------------------------------------------- after a blow

        /// <summary>What those who trust Vale add to a blow, once it has landed and the fallen are down.</summary>
        IEnumerator Impreuna(InLupta cine, Abilitate a, List<Rezultat> rez, Raspuns rip)
        {
            var cutit = CutitulLuiFinn(asezare, cine, a, out var finn);
            if (cutit != null)
            {
                var t = rez.Find(r => !r.ratat && !r.oprit && r.prinderea == Prinderea.Prinde && r.tinta.Viu && r.tinta.Are(Efect.Ametire)).tinta;
                if (t != null) yield return DeLaSine(finn, cutit, t, NumeInDoi(finn.Nume));
            }
            yield return UmarLaUmar(cine, a, rez, rip);
        }

        /// <summary>The gesture at 3. Of those who trust Vale so much and can do something now, the one who trusts him most (as
        /// they stand in the group, when they are alike). The others keep to their places for the rest of the fight.</summary>
        IEnumerator UmarLaUmar(InLupta cine, Abilitate a, List<Rezultat> rez, Raspuns rip)
        {
            var vale = Aliat("Vale");
            if (m_GestFacut || vale == null || !vale.Viu || vale.viata * 3 > vale.viataMax) yield break;
            // the foe whose blow has just landed on him: in his own turn, or answering one of Vale's
            InLupta lovitor = null;
            Abilitate cuCe = null;
            if (!cine.aliat && a.Loveste && rez.Exists(r => r.tinta == vale && !r.ratat && !r.oprit)) (lovitor, cuCe) = (cine, a);
            else if (cine == vale && rip != null && !rip.rez.ratat && !rip.rez.oprit) (lovitor, cuCe) = (rip.cine, rip.cu);
            if (lovitor == null) yield break;
            foreach (var t in asezare.aliatiPusi.Where(l => l != vale && l.Treaz && Grupul.IncredereaLui(l.Nume) >= PragGest)
                                                .OrderByDescending(l => Grupul.IncredereaLui(l.Nume)).ToList())
            {
                var (cu, pe) = Gestul(t, vale, lovitor, cuCe);
                if (cu == null) continue;
                m_GestFacut = true;
                yield return DeLaSine(t, cu, pe, NumeGest);
                yield break;
            }
        }

        /// <summary>With what this one steps in, and on whom (null: he can do nothing for him now). From any place, whatever
        /// his ability asks for.</summary>
        (Abilitate cu, InLupta pe) Gestul(InLupta t, InLupta vale, InLupta lovitor, Abilitate cuCe) => t.Nume switch
        {
            "Fratele Elian" when !vale.Are(Efect.ScutLumina) => (Stiuta(t, "Scutul de lumină"), vale),
            "Finn" when lovitor.Viu => (Stiuta(t, "Cuțitul aruncat"), lovitor),
            "Roderick" when lovitor.Viu && !cuCe.deDeparte => (Stiuta(t, "Lovitura"), lovitor),   // as his Riposta: only one from close by
            "Bram" => (InFata(t), vale),
            _ => (null, null),
        };

        /// <summary>Bram puts himself before Vale: the blows meant for Vale fall on him, with more armour meanwhile, until his turn
        /// of the next round. (He plays late, often right after the orc who struck: ended at his very next turn, his step was mostly
        /// for nothing.) What Vale's Garda does, not his own Zidul: that one keeps those behind him, and Vale stands in front.</summary>
        Abilitate InFata(InLupta bram)
        {
            if (m_InFata != null) return m_InFata;
            m_InFata = ScriptableObject.CreateInstance<Abilitate>();
            m_InFata.nume = NumeGest;
            m_InFata.peAliati = true;
            m_InFata.daune = 0f;
            m_InFata.efect = Efect.Aparat;
            m_InFata.efectRunde = 1;
            m_InFata.efectTarie = k_GestArmura;
            var zidul = Stiuta(bram, "Zidul");
            if (zidul != null) (m_InFata.imagine, m_InFata.iconita) = (zidul.imagine, zidul.iconita);
            return m_InFata;
        }
    }
}
