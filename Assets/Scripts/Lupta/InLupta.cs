using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Lupta
{
    /// <summary>Something an ability left on a fighter, for a few more rounds (a wound: as many as its number).</summary>
    [System.Serializable]
    public class Stare
    {
        public Efect efect;
        public int runde;
        public int tarie;
        /// <summary>Who left it on him (null: the camp, the road, the fight itself); for <see cref="Efect.Aparat"/>, the
        /// comrade who takes his blows.</summary>
        public InLupta dinPartea;
        /// <summary>The ability that left it, or null.</summary>
        public Abilitate cu;
        /// <summary>For <see cref="Efect.Pregatit"/>: the line his charge is aimed at (0 low, 1 high); -1: the first one
        /// on each line.</summary>
        public int linie = -1;
        /// <summary>A wound he came into the fight with (Sat.TreburiTabara). One got here, or added to it here, is not.</summary>
        public bool purtata;
    }

    /// <summary>What one of the group can come into a fight with from the road and the camp, in the order it is shown (the
    /// harm first).</summary>
    public enum FelDrum { RanaGrea, Oboseala, Curaj, ArmeAscutite }

    /// <summary>One of those, for the whole fight: what it adds to his numbers, and where he has it from ("din strajă").</summary>
    public class DePeDrum
    {
        public FelDrum fel;
        public int precizie, critic, atac;   // aim, critical, damage in percent; below 0, a loss
        public string deUnde;
    }

    /// <summary>
    /// A fighter in a fight: their side, their place, their sheet and how they are now (health, armour, active
    /// abilities, what is on them). Put on by <see cref="AsezareLupta"/>.
    /// </summary>
    public class InLupta : MonoBehaviour
    {
        [Tooltip("Aliat (în stânga) sau inamic (în dreapta).")]
        public bool aliat;

        [Tooltip("Locul, în ordinea în care se umplu (0 = în față, jos).")]
        public int loc;

        [Tooltip("Imaginile lui de lovitură.")]
        public ImaginiLovitura imagini;

        [Tooltip("Fișa lui.")]
        public FisaLuptator fisa;

        public int viata, viataMax, armura, armuraMax;

        [Tooltip("Cele 4 abilități active.")]
        public List<Abilitate> active = new List<Abilitate>();

        public List<Stare> stari = new List<Stare>();

        /// <summary>Whether he has already acted this round.</summary>
        [System.NonSerialized] public bool aJucat;

        /// <summary>Whether he was struck this round (for the counterattack).</summary>
        [System.NonSerialized] public bool lovitRundaAsta;

        /// <summary>He fell in this fight, even if he was raised after (for the page at its end).</summary>
        [System.NonSerialized] public bool aCazut;

        /// <summary>His bleeding was stopped with a bandage: he doesn't carry it out of the fight.</summary>
        [System.NonSerialized] public bool pansat;

        // ---- what a foe remembers from a turn to the next, for his rule (RegulaInamic)

        /// <summary>Whose blow (or answer) landed on him last: neither missed, nor stopped by his shield of light.</summary>
        [System.NonSerialized] public InLupta ranitDe;

        /// <summary>A blow has landed on him since his last turn, played or lost (a wound that goes on is not one).</summary>
        [System.NonSerialized] public bool ranit;

        /// <summary>He has roared (Răcnetul): once a fight.</summary>
        [System.NonSerialized] public bool racnit;

        /// <summary>His last deed; a turn lost leaves it as it was (the beasts that do one thing after another).</summary>
        [System.NonSerialized] public Abilitate dinainte;

        /// <summary>How many times he has used the one on himself (the Scorburar curls up twice at most).</summary>
        [System.NonSerialized] public int cateOri;

        /// <summary>Whom the thrower aims at with his next axe (<see cref="RegulaInamic.Tintit"/>).</summary>
        [System.NonSerialized] public InLupta ochit;

        /// <summary>His last axe was the jagged one.</summary>
        [System.NonSerialized] public bool zimtatUltima;

        /// <summary>His tearing bite would go past the armour: the first of the pack that lands
        /// (<see cref="Socoteala.PrinArmura"/>).</summary>
        [System.NonSerialized] public bool prinArmura;

        /// <summary>He ran from the fight: beaten, but what he had went with him.</summary>
        [System.NonSerialized] public bool fugit;

        /// <summary>The blow he had ready has just fallen: something lighter at his next turn (<see cref="RegulaInamic"/>).</summary>
        [System.NonSerialized] public bool dupaPregatita;

        /// <summary>The blow he had ready was spoiled: till he gives another one, nothing more takes his turn (never two in a
        /// row).</summary>
        [System.NonSerialized] public bool stricata;

        /// <summary>The hunter lay in wait at his last turn (or has only just come): the spear next, never two waits in a row.</summary>
        [System.NonSerialized] public bool aPandit;

        /// <summary>Vale, for one whose trust in him has reached their ability of two (LuptaPeRunde.Grup.cs, each round); null:
        /// not yet, or Vale is not in this fight.</summary>
        [System.NonSerialized] public InLupta inDoi;

        /// <summary>That ability works now: both are on their feet, and nothing takes this one's turn.</summary>
        public bool InDoi => inDoi != null && inDoi.Viu && Treaz;

        /// <summary>On his feet, with nothing on him that takes his turn.</summary>
        public bool Treaz => Viu && !Are(Efect.Ametire) && !Are(Efect.Orbit);

        /// <summary>The heavy blow he has ready for his next turn (<see cref="Efect.Pregatit"/>), or null.</summary>
        public Stare Pregatita => stari.Find(s => s.efect == Efect.Pregatit);

        /// <summary>In the fight, on his feet. (One who ran keeps his health: the panel shows it as he goes.)</summary>
        public bool Viu => viata > 0 && !fugit;

        /// <summary>A foe with no abilities on his sheet (the straw dummies of Roderick's lesson): he has no turn and does
        /// not bleed.</summary>
        public bool DePaie => !aliat && fisa != null && fisa.abilitati.Count == 0;

        /// <summary>Fallen: no health left, but still lying on the field (the group's fallen stay till the fight ends, so
        /// Vindecarea can raise them; decided by the author).</summary>
        public bool Cazut => viata <= 0 && gameObject.activeInHierarchy;

        SemnePeCamp m_Semne;

        /// <summary>What shows on the field round him: his shield of light, the blinded sign, him fallen (added by the fight).</summary>
        public SemnePeCamp Semne => m_Semne != null ? m_Semne : m_Semne = GetComponent<SemnePeCamp>();

        /// <summary>His number among the foes of the same kind ("Lup cenușiu 2"); 0 = the only one of his kind.</summary>
        [System.NonSerialized] public int numar;

        public string Nume => (fisa != null ? fisa.nume : name) + CuNumar;

        /// <summary>His name inside a sentence, with its article ("Mistrețul", "Lupul cenușiu 2").</summary>
        public string NumeInFraza => fisa != null && !string.IsNullOrEmpty(fisa.numeInFraza) ? fisa.numeInFraza + CuNumar : Nume;

        string CuNumar => numar > 0 ? " " + numar : "";

        /// <summary>Takes his numbers and active abilities from his sheet.</summary>
        public void Pregateste(FisaLuptator f)
        {
            fisa = f;
            if (f == null) return;
            viataMax = viata = f.viata;
            armuraMax = armura = f.ArmuraCuNivel;   // with its level (improved armour)
            active = f.ActiveLaInceput();
            if (imagini == null) imagini = f.imagini;
            f.PregatesteImaginile(active);
        }

        public int Suma(Efect e)
        {
            int s = 0;
            foreach (var st in stari) if (st.efect == e) s += st.tarie;
            return s;
        }

        public bool Are(Efect e) => stari.Exists(s => s.efect == e);

        public int Viteza => fisa != null ? fisa.viteza : 5;

        /// <summary>What he came with from the road and the camp, by name, as the panel says it (tired, courage from
        /// Roderick's story, the edge Bram put on the weapons). It stays the whole fight, even if he falls and is raised.</summary>
        [System.NonSerialized] public readonly List<DePeDrum> dePeDrum = new List<DePeDrum>();

        /// <summary>What all of it adds to his aim, his critical and his damage in percent (<see cref="PuneDePeDrum"/>).</summary>
        public int precizieTabara, criticTabara, atacTabara;

        /// <summary>One thing more from the road: named, and counted. One of each kind: he is not tired twice.</summary>
        public void PuneDePeDrum(DePeDrum d)
        {
            if (d == null || AreDePeDrum(d.fel)) return;
            int i = dePeDrum.FindIndex(x => x.fel > d.fel);
            dePeDrum.Insert(i < 0 ? dePeDrum.Count : i, d);
            precizieTabara += d.precizie;
            criticTabara += d.critic;
            atacTabara += d.atac;
        }

        public bool AreDePeDrum(FelDrum fel) => dePeDrum.Exists(d => d.fel == fel);

        public int Precizie => (fisa != null ? fisa.precizie : 80) + Suma(Efect.Incurajare) - Suma(Efect.Ingrozit) + precizieTabara;
        /// <summary>His precision and speed with the weather's loss taken off: the ones he fights with and the ones shown,
        /// the same everywhere. The precision is that of his blows from close by; with an ability, <see cref="PrecizieCu"/>.</summary>
        public int PrecizieAcum => Precizie - EfectVreme.Precizie(EfectVreme.Acum, false);
        /// <summary>His precision with an ability, its own added; from afar the weather takes more.</summary>
        public int PrecizieCu(Abilitate a) => Precizie + a.precizie - EfectVreme.Precizie(EfectVreme.Acum, a.deDeparte);
        public int VitezaAcum => Viteza - EfectVreme.Viteza(EfectVreme.Acum);
        public int Eschiva => (fisa != null ? fisa.eschiva : 5) + Suma(Efect.Umbra);   // in the shadows: hard to hit (Pas în umbră)
        public int Critic => (fisa != null ? fisa.critic : 5) + Suma(Efect.Incurajare) + criticTabara;
        public int DauneMin => fisa != null ? fisa.dauneMin : 3;
        public int DauneMax => fisa != null ? fisa.dauneMax : 6;

        /// <summary>His armour now, with the guard on him.</summary>
        public int Armura => armura + Suma(Efect.Garda);

        /// <summary>How much more damage he does, in percent: all that is on him added up (Strigătul Străjii, the edge Bram
        /// put on the weapons, less Ember's roar), but never over <see cref="Socoteala.PlafonAtac"/>, up or down.</summary>
        public int AtacInPlus => Mathf.Clamp(Suma(Efect.Atac) - Suma(Efect.Ingrozit) + atacTabara, -Socoteala.PlafonAtac, Socoteala.PlafonAtac);

        /// <summary>How much more damage he takes, in percent: the largest of what is on him (the hunter's sign), not their
        /// sum.</summary>
        public int DaunaInPlus => Mathf.Max(Suma(Efect.Marcat), Suma(Efect.Vanat));

        /// <summary>Takes damage: the guard goes first, then the armour, then health. Returns the health lost.</summary>
        public int IaDauna(int dauna)
        {
            foreach (var st in stari)
            {
                if (dauna <= 0) break;
                if (st.efect != Efect.Garda) continue;
                int luat = Mathf.Min(st.tarie, dauna);
                st.tarie -= luat;
                dauna -= luat;
            }
            stari.RemoveAll(s => s.efect == Efect.Garda && s.tarie <= 0);
            int dinArmura = Mathf.Min(armura, dauna);
            armura -= dinArmura;
            dauna -= dinArmura;
            int pierdut = Mathf.Min(viata, dauna);
            viata -= pierdut;
            return pierdut;
        }

        /// <summary>A wound (bleeding, poison) takes health straight away: neither the guard nor the armour stop it. Returns
        /// the health lost.</summary>
        public int PierdeDinViata(int cat)
        {
            int pierdut = Mathf.Clamp(cat, 0, viata);
            viata -= pierdut;
            return pierdut;
        }

        /// <summary>How much health a blow of <paramref name="dauna"/> would take now (after the guard and the armour),
        /// without taking it.</summary>
        public int PierdeViata(int dauna) => Mathf.Min(viata, Mathf.Max(0, dauna - Suma(Efect.Garda) - armura));

        /// <summary>
        /// Puts an effect on him. A wound adds to the one of its kind, up to <see cref="Socoteala.RanaMax"/>; a new guard
        /// takes the place of the old one; of anything else he already has, the greater strength and the more rounds stay.
        /// Opposites put each other out (<see cref="Socoteala.Opusa"/>). Returns what is on him now, or null when they did.
        /// </summary>
        public Stare PuneStare(Efect e, int runde, int tarie, InLupta dinPartea = null, Abilitate cu = null)
        {
            if (e == Efect.Niciunul || stari.RemoveAll(s => s.efect == Socoteala.Opusa(e)) > 0) return null;
            var veche = stari.Find(s => s.efect == e);
            if (Socoteala.Rana(e)) runde = tarie = Mathf.Min(Socoteala.RanaMax, tarie + (veche != null ? veche.tarie : 0));
            else if (veche != null && e != Efect.Aparat)
            {
                tarie = Mathf.Max(tarie, veche.tarie);
                if (veche.runde > runde)   // it stays the old one: his turn may be counting it down now
                {
                    veche.tarie = tarie;
                    return veche;
                }
            }
            stari.Remove(veche);
            var noua = new Stare { efect = e, runde = runde, tarie = tarie, dinPartea = dinPartea, cu = cu };
            stari.Add(noua);
            return noua;
        }

        /// <summary>Whether he has a wound of this kind got in this fight, not just the one he came with.</summary>
        public bool RanitAici(Efect e) => stari.Exists(s => s.efect == e && !s.purtata);

        /// <summary>Who takes the blows meant for him now (a guarding comrade still standing), or himself.</summary>
        public InLupta CinePrimeste()
        {
            var s = stari.Find(x => x.efect == Efect.Aparat);
            return s != null && s.dinPartea != null && s.dinPartea != this && s.dinPartea.Viu ? s.dinPartea : this;
        }

        public void Vindeca(int cat) => viata = Mathf.Min(viataMax, viata + cat);

        /// <summary>How much armour <paramref name="cat"/> would give back now: up to his whole armour, no more.</summary>
        public int ArmuraDeRefacut(int cat) => Mathf.Clamp(armuraMax - armura, 0, Mathf.Max(0, cat));

        /// <summary>Armour beaten straight again (Mâna de fierar), up to his whole armour.</summary>
        public void RefaArmura(int cat) => armura = Mathf.Min(armuraMax, armura + Mathf.Max(0, cat));

        /// <summary>Raised from the fallen with <paramref name="cat"/> health (Vindecarea), with nothing left on him but, on one
        /// of ours, the heavy wound of the fall: he aims worse from now on, and carries it out of the fight.</summary>
        public void Ridica(int cat)
        {
            stari.Clear();
            viata = Mathf.Clamp(cat, 1, viataMax);
            if (aliat) PuneDePeDrum(Socoteala.RanaGrea("a căzut în luptă"));
        }

        /// <summary>
        /// The shares of the health ring (and bar): the whole is his health and armour when whole, so both show even at
        /// full health; red for the health left, grey after it for the armour left (with the guard), dark for the rest.
        /// </summary>
        public (float viata, float armura) Parti()
        {
            float tot = viataMax + Mathf.Max(armuraMax, Armura);
            if (tot <= 0f) return (0f, 0f);
            return (viata / tot, Armura / tot);
        }

        /// <summary>Whether a picture under him is a picture of him: his body, or him fallen. The rings on the ground (named
        /// "Inel") and the signs of what is on him (<see cref="SemnePeCamp"/>, named "Semn") are not: his box and his outline
        /// leave them out, or a blinded one would be drawn bigger in the strike.</summary>
        public static bool AlLui(Renderer r)
        {
            // asked many times in every frame, and a name read from Unity is a new string each time: remembered
            if (s_AleLor.TryGetValue(r, out bool da)) return da;
            string n = r.gameObject.name;
            return s_AleLor[r] = !n.StartsWith("Inel", System.StringComparison.Ordinal) && !n.StartsWith("Semn", System.StringComparison.Ordinal);
        }

        [Uitat("which of the pictures in this fight are of the fighters themselves")]
        static readonly Dictionary<Renderer, bool> s_AleLor = new Dictionary<Renderer, bool>();

        [Uitat("his pictures, looked for over and over into the same list")]
        static readonly List<SpriteRenderer> s_Desene = new List<SpriteRenderer>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void DeLaInceput() => s_AleLor.Clear();

        void OnDestroy() => s_AleLor.Clear();   // the fight is over (or he left it): the ones still in it are asked again

        /// <summary>The pictures he is drawn from now, in a list that is filled again at the next call.</summary>
        public List<SpriteRenderer> Desene()
        {
            GetComponentsInChildren(s_Desene);
            return s_Desene;
        }

        /// <summary>The box around him as he is drawn now. Another drawing of him for a while (<see cref="SemnePeCamp.Poza"/>) leaves it
        /// as it was: his bar, his ring and his size in a strike do not change. <paramref name="cuPoza"/>: with that drawing too
        /// (what the mouse can be on, what the glow goes round).</summary>
        public Bounds Margini(bool cuPoza = false)
        {
            var b = new Bounds(transform.position, Vector3.zero);
            bool first = true;
            foreach (var r in Desene())
            {
                if (!r.enabled || r.sprite == null || !AlLui(r) || !cuPoza && r.gameObject.name == SemnePeCamp.PozaPeCamp) continue;   // with the hammer up he is as tall as before
                if (first) { b = r.bounds; first = false; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }
    }
}
