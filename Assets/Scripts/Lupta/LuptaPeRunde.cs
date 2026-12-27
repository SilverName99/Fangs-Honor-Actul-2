using System;
using System.Collections;
using System.Collections.Generic;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FangsHonor.Lupta
{
    /// <summary>
    /// The fight in rounds, as in DD: in each round everyone acts once, in the order of their speed (plus a small roll,
    /// as in DD, so equals do not always go the same way). On Vale's turn the player chooses an ability and a target in
    /// the interface (or Wait, which skips the turn, Swap places, Flee; one item a turn is free, before the ability; there
    /// is no Defend, decided by the author: armour instead); the enemies attack by themselves, each kind by its own rule
    /// (<see cref="RegulaInamic"/>), and the heavy blows are announced a round ahead (<see cref="Efect.Pregatit"/>). What an
    /// ability left on someone counts down at the start of each of his turns (a wound takes health then; a stunned one loses
    /// the turn, and can't be stunned again till the end of his next). Fallen enemies fade away; the group's fallen stay on the field, lying, till the fight ends (decided by
    /// the author), so Vindecarea can raise them; when one falls, only those behind him on his line step forward, one
    /// place each, and his body goes behind them. Each round moves the day's
    /// hour on by 10 minutes, so the light changes slowly. The fight ends when one side has no one left; with foes that come
    /// in waves (<see cref="Valuri"/>), when the last wave has none.
    /// </summary>
    public partial class LuptaPeRunde : MonoBehaviour
    {
        public AsezareLupta asezare;
        public InterfataLupta ui;
        public Lovitura lovitura;

        [Tooltip("Câte minute din zi trec într-o rundă.")]
        public float minutePeRunda = 10f;

        [Tooltip("În câte secunde se mișcă ceasul la o rundă nouă.")]
        public float secundeCeas = 1.5f;

        [Tooltip("Cât stă un inamic până atacă, în secunde.")]
        public float pauzaInamic = 0.8f;

        [Tooltip("Cât de mare e zarul aruncat peste viteză (ca în DD).")]
        public int zarViteza = 3;

        public int Runda { get; private set; }

        MomentulZilei m_Timp;
        InLupta m_Curent;
        Abilitate m_Aleasa, m_Schimb;
        Func<IEnumerator> m_DeFacut;
        bool m_Gata;
        int m_CateValuri;   // how many waves there are in all (0 or 1: the foes are all there from the start)
        bool m_IntreValuri, m_Ragaz;   // those on the field are down and others are still to come; the round with nobody but ours
        readonly List<InLupta> m_Ordine = new List<InLupta>();

        // what is on the one at turn and counts down after his turn, not before it (what is put on him during the turn is not
        // here, so it does not count this one): what changes his own blows, so "2 rounds" are two of them, and what keeps his
        // turn after one lost
        readonly List<Stare> m_DupaTura = new List<Stare>();
        static bool ScadeDupaTura(Efect e) => e == Efect.Atac || e == Efect.Incurajare || e == Efect.Ingrozit || e == Efect.Dezmeticire;

        // for the page at the end: how each of ours came into the fight, and the items used
        readonly Dictionary<InLupta, (int viata, int armura)> m_Inainte = new Dictionary<InLupta, (int, int)>();
        readonly Dictionary<int, int> m_Folosite = new Dictionary<int, int>();

        void Awake()
        {
            if (asezare == null) asezare = GetComponent<AsezareLupta>();
            if (ui == null) ui = GetComponent<InterfataLupta>();
            if (lovitura == null) lovitura = GetComponent<Lovitura>();
            ui.laAbilitate = AlegeAbilitatea;
            ui.laTinta = AlegeTinta;
            ui.laLoc = AlegeLocul;
            ui.laAsteapta = Asteapta;
            ui.laSchimba = Schimba;
            ui.laFugi = Fuge;
            ui.ceFaceFuga = CeFaceFuga;
            ui.laObiect = FolosesteObiect;
            ui.poateFolosi = (l, a) => ReguliLupta.PoateFolosi(l, a, asezare);
            m_Schimb = ScriptableObject.CreateInstance<Abilitate>();
            m_Schimb.nume = "Schimbă locul";
            m_Schimb.peAliati = true;
            m_Schimb.daune = 0f;
        }

        IEnumerator Start()
        {
            m_Timp = FindAnyObjectByType<MomentulZilei>();
            yield return null;   // the fighters are put on the field in AsezareLupta.Start
            yield return null;   // and the interface is built
            foreach (var l in asezare.aliatiPusi) m_Inainte[l] = (l.viata, l.armura);
            foreach (var l in Toti())   // the shield, the blinded sign and the fallen image on the field
                if (l.GetComponent<SemnePeCamp>() == null) l.gameObject.AddComponent<SemnePeCamp>();
            if (Valuri != null)
            {
                m_CateValuri = 1 + Valuri.urmeaza.Count;
                foreach (var val in Valuri.urmeaza)   // those who come later are read now, beside the game
                    foreach (var (f, _) in val) if (f != null) f.Pregateste();
            }
            if (CuAsezare) yield return AsazaGrupul();
            ArataValul();
            while (!m_Gata)
            {
                if (m_IntreValuri) yield return IncepeRagazul();
                Runda++;
                ui.Runda = Runda;
                if (Runda > 1 && m_Timp != null) m_Timp.AvanseazaOra(minutePeRunda / 60f, secundeCeas);
                foreach (var l in Toti()) { l.aJucat = false; l.lovitRundaAsta = false; }
                Legaturile();   // who has an ability of two with Vale (LuptaPeRunde.Grup.cs)
                OrdineaRundei();
                if (Runda == 1 && LaInceput != null && m_Ordine.Count > 0)   // somebody leads this fight (a lesson): his words, with everybody already on the screen
                {
                    m_Curent = m_Ordine[0];
                    ArataRandul();
                    ui.CelLaRand(m_Curent, false);
                    yield return LaInceput(this);
                }
                foreach (var l in new List<InLupta>(m_Ordine))
                {
                    if (m_Gata || m_IntreValuri) break;
                    if (!l.Viu) continue;
                    m_Curent = l;
                    if (l.fisa != null) l.fisa.PregatesteImaginile(l.active);   // (his abilities may be others than when the fight opened: the book, a lesson)
                    ArataRandul();
                    yield return Tura(l);
                    foreach (var s in m_DupaTura) s.runde--;
                    m_DupaTura.Clear();
                    l.stari.RemoveAll(s => s.runde <= 0);
                    l.aJucat = true;
                    l.ranit = false;   // his turn is over, played or lost: what lands on him counts from here
                    VerificaSfarsitul();
                }
                if (m_Ragaz && !m_Gata) yield return VineValul();
            }
        }

        IEnumerable<InLupta> Toti()
        {
            foreach (var l in asezare.aliatiPusi) yield return l;
            foreach (var l in asezare.inamiciPusi) yield return l;
        }

        void OrdineaRundei()
        {
            m_Ordine.Clear();
            var cu = new List<(InLupta l, int v)>();
            foreach (var l in Toti())
                if (l.Viu && !l.DePaie) cu.Add((l, l.VitezaAcum + UnityEngine.Random.Range(0, zarViteza + 1)));
            cu.Sort((a, b) => b.v != a.v ? b.v.CompareTo(a.v) : (a.l.aliat == b.l.aliat ? 0 : a.l.aliat ? -1 : 1));
            foreach (var x in cu) m_Ordine.Add(x.l);
        }

        void ArataRandul()
        {
            var urmeaza = new List<InLupta>();
            var auJucat = new List<InLupta>();
            foreach (var l in m_Ordine)
            {
                if (!l.Viu || l == m_Curent) continue;
                (l.aJucat ? auJucat : urmeaza).Add(l);
            }
            ui.Rand(m_Curent, urmeaza, auJucat);
        }

        // ---------------------------------------------------------------- between two waves

        /// <summary>Beside the round: which wave is on the field, or the respite.</summary>
        void ArataValul() => ui.Val = m_CateValuri < 2 ? null : m_Ragaz ? "Răgaz" : $"Valul {m_CateValuri - Valuri.urmeaza.Count} din {m_CateValuri}";

        /// <summary>Those on the field are down and others are still to come: what follows from it is said and done (the loot,
        /// for the respite too), then one round with nobody but ours, as any other round: the wounds stay, what is on each
        /// one counts down, one item a turn.</summary>
        IEnumerator IncepeRagazul()
        {
            m_IntreValuri = false;
            m_Ragaz = true;
            ArataValul();
            foreach (var l in asezare.inamiciPusi)   // their places are free for those who come
            {
                l.loc = -1;
                l.gameObject.SetActive(false);
            }
            NimeniLaRand();
            var cazut = Valuri.laCazut();
            if (PeDrum && ui.obiecte != null)   // what they left is on the shelf as soon as it is told
                for (int i = 0; i < ui.cateObiecte.Count; i++) ui.cateObiecte[i] = Grupul.CateObiecte(ui.obiecte.obiecte[i]);
            ui.Actualizeaza();
            yield return Spune(cazut);
            yield return Spune(Valuri.ragaz(asezare.aliatiPusi));
        }

        /// <summary>The respite is over: the next ones are on the field as soon as their words are on the screen, and the
        /// rounds go on.</summary>
        IEnumerator VineValul()
        {
            m_Ragaz = false;
            var val = Valuri.urmeaza[0];
            Valuri.urmeaza.RemoveAt(0);
            ArataValul();
            foreach (var l in asezare.AdaugaVal(val))
            {
                if (l.GetComponent<SemnePeCamp>() == null) l.gameObject.AddComponent<SemnePeCamp>();
                if (Valuri.adormiti) l.PuneStare(Efect.Ametire, 1, 0);   // they lose their first turn, and only that one (Dezmeticire)
            }
            NimeniLaRand();
            yield return Spune(Valuri.vine);
        }

        /// <summary>While a word is read nobody can act; the panel and the round's row show one of ours who still stands.</summary>
        void NimeniLaRand()
        {
            if (m_Curent == null || !m_Curent.aliat || !m_Curent.Viu) m_Curent = asezare.aliatiPusi.Find(l => l.Viu);
            ArataRandul();
            ui.CelLaRand(m_Curent, false);
        }

        // ---------------------------------------------------------------- a turn

        IEnumerator Tura(InLupta l)
        {
            // his guard over a comrade ends as his own turn comes (Garda); the one Bram stepped in with, at the next one when he had
            // not played yet in that round (LuptaPeRunde.Grup.cs)
            foreach (var o in asezare.aliatiPusi) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l && --s.runde <= 0);
            foreach (var o in asezare.inamiciPusi) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l);
            if (l.Pregatita == null) l.Semne?.Poza(null);   // so far he was as his last deed had left him (the Scorburar curled up); with a heavy blow ready, he stays so till it falls
            // what is on him counts down; a wound takes health, stun takes the turn
            bool ametit = false, orbit = false;
            m_DupaTura.Clear();
            foreach (var s in new List<Stare>(l.stari))
            {
                if (ScadeDupaTura(s.efect))
                {
                    if (s.runde < Socoteala.FaraTermen) m_DupaTura.Add(s);   // (a drum's lasts as long as it beats)
                    continue;
                }
                // the guard ends with his guard's turn; the sure critical with his next knife
                if (s.efect == Efect.Aparat || s.efect == Efect.CriticSigur) continue;
                if (Socoteala.Rana(s.efect))
                {
                    // a wound takes its number, straight from his health, and its number goes down by one
                    if (l.Viu)
                    {
                        int cat = l.PierdeDinViata(s.tarie);
                        ui.Numar(l, $"−{cat}", s.efect == Efect.Otrava ? CuloareOtrava : CuloareSange);
                        ui.SaIntamplat($"{l.NumeInFraza}, {InterfataLupta.NumeStare(s.efect)}: −{cat} viață{(l.Viu ? "" : ", cade")}");
                    }
                    s.runde = --s.tarie;
                    continue;
                }
                if (Socoteala.IaTura(s.efect)) { ametit = true; orbit |= s.efect == Efect.Orbit; }
                if (s.runde < Socoteala.FaraTermen) s.runde--;
                if (s.efect == Efect.ScutLumina && s.runde <= 0 && l.Viu) ui.Numar(l, "Scutul s-a stins", new Color(1f, 0.85f, 0.4f), 26f);   // unspent, if it had a term
            }
            l.stari.RemoveAll(s => s.runde <= 0);
            ui.CelLaRand(l, false);
            if (!l.Viu)
            {
                yield return new WaitForSeconds(0.6f);
                yield return Moare(l);
                yield break;
            }
            if (ametit)
            {
                string ce = orbit ? "Orbire" : "Amețeală";
                ui.Numar(l, ce, new Color(1f, 0.85f, 0.4f), 30f);
                ui.CeFace($"{l.NumeInFraza} își pierde tura: {ce}");
                ui.SaIntamplat($"{l.NumeInFraza} își pierde tura: {ce}");
                if (TobaTace(l)) ui.Numar(l, "Toba tace", new Color(0.9f, 0.85f, 0.75f), 26f);
                if (l.Pregatita != null) ui.Numar(l, "Lovitură amânată", new Color(0.9f, 0.85f, 0.75f), 26f);
                // not one turn after another: till the end of his next one; after a heavy blow spoiled, till he gives another
                l.PuneStare(Efect.Dezmeticire, l.stricata ? Socoteala.FaraTermen : 1, 0);
                yield return new WaitForSeconds(1.4f);
                yield break;
            }
            if (l.aliat) yield return TuraJucatorului(l);
            else yield return TuraInamicului(l);
        }

        IEnumerator TuraJucatorului(InLupta l)
        {
            m_Aleasa = null;
            m_DeFacut = null;
            ui.ObiectFolosit = false;   // one item a turn, before the ability (accepted by the author, 23 December 2026)
            ui.CelLaRand(l, true);
            m_LaJucator = true;   // (he thinks at the game's own pace: LuptaPeRunde.Ritmul.cs)
            while (m_DeFacut == null && !m_Gata) yield return null;
            m_LaJucator = false;
            if (m_Gata) yield break;
            var f = m_DeFacut;
            m_Aleasa = null;
            ui.Tinte(null, null);
            yield return f();
            m_DeFacut = null;   // only now: till it is done nothing else can be picked (after a blow in Roderick's lesson the panel is already lit)
        }

        IEnumerator TuraInamicului(InLupta l)
        {
            // he chooses before his pause, not after it, so there is time to read what comes: which blow, at whom, how likely
            var f = RegulaInamic.Alege(l, asezare);
            ui.CeFace(f.spune);
            if (f.cu != null) ui.Atacul(l, f.cu, f.tinte, f.fel == Fapta.Fel.Pregateste);
            yield return new WaitForSeconds(pauzaInamic);
            while (ui.GrupulDeschis) yield return null;   // nobody attacks while the group's book is open
            if (f.fel != Fapta.Fel.Foloseste) ui.SaIntamplat(f.spune + (f.fel == Fapta.Fel.Pregateste ? ": " + f.cu.nume : ""));
            switch (f.fel)
            {
                case Fapta.Fel.Asteapta:
                    ui.Numar(l, "Așteaptă", new Color(0.9f, 0.85f, 0.75f), 28f);
                    yield return new WaitForSeconds(0.8f);
                    break;
                case Fapta.Fel.Fuge:
                    yield return FugeDinLupta(l);
                    break;
                case Fapta.Fel.Pregateste:
                    yield return Pregateste(l, f);
                    break;
                case Fapta.Fel.InGol:
                    GataPregatirea(l, true);
                    ui.Numar(l, "Dă în gol", new Color(0.9f, 0.85f, 0.75f), 28f);
                    ui.Actualizeaza();
                    ui.SubMouseDinNou();
                    yield return new WaitForSeconds(1.2f);
                    break;
                case Fapta.Fel.Rasufla:
                    ui.Numar(l, "Gâfâie", new Color(0.9f, 0.85f, 0.75f), 28f);
                    yield return new WaitForSeconds(0.8f);
                    break;
                default:
                    if (!f.cu.PeInamici) l.Semne?.Poza(f.cu.peCamp, f.cu.peCampMuta);   // he stays so on the field till his next turn
                    ui.Tinte(f.cu, f.tinte);
                    yield return ui.Clipeste(f.tinte);   // the ones he goes for flicker first (asked by the author)
                    ui.Tinte(null, null);
                    if (f.pregatita) GataPregatirea(l, true);
                    yield return Executa(l, f.cu, f.tinte);
                    break;
            }
            RegulaInamic.Dupa(l, f, asezare);
        }

        /// <summary>He makes ready a heavy blow (Zdrobitorul raises his hammer, the boar paws the ground): what comes, and over
        /// whom, stays in sight till his next turn (InterfataLupta.Pregatite.cs).</summary>
        IEnumerator Pregateste(InLupta l, Fapta f)
        {
            l.PuneStare(Efect.Pregatit, Socoteala.FaraTermen, 0, null, f.cu).linie = f.linie;
            l.Semne?.Poza(f.cu.peCamp, f.cu.peCampMuta);   // Zdrobitorul, his hammer up; the Pietros on his hind legs
            ui.Numar(l, "Lovitură pregătită", new Color(1f, 0.6f, 0.25f), 28f);
            ui.Actualizeaza();
            ui.SubMouseDinNou();   // the mouse is often on him still: his card says now what is ready, and what stops it
            yield return new WaitForSeconds(1.2f);
            if (PrimaPregatire == null) yield break;
            var c = PrimaPregatire();   // the first one in the game: what can be done about it
            PrimaPregatire = null;
            yield return Spune(c, true);   // (of the red rings under ours: the board on the foes' side)
        }

        /// <summary>The heavy blow he had ready is no more: given (<paramref name="data"/>; from now on a stun and a blinding
        /// catch on him again), or spoiled by a blinding.</summary>
        static void GataPregatirea(InLupta l, bool data)
        {
            l.stari.RemoveAll(s => s.efect == Efect.Pregatit || data && s.efect == Efect.Dezmeticire && s.runde >= Socoteala.FaraTermen);
            l.stricata = !data;
            l.Semne?.Poza(null);
        }

        /// <summary>Hurt so that he will run at his turn (the Pietros, his stone broken), he gives up at once the heavy blow he had
        /// ready: the rings go out as nothing comes any more.</summary>
        void RenuntaLaLovitura(InLupta l)
        {
            if (!l.Viu || l.Pregatita == null || !RegulaInamic.VaFugi(l, asezare)) return;
            GataPregatirea(l, false);
            ui.Numar(l, "Lovitură stricată", new Color(1f, 0.85f, 0.4f), 28f);
        }

        // ---------------------------------------------------------------- what the player picks

        void AlegeAbilitatea(Abilitate a)
        {
            if (m_Curent == null || !m_Curent.aliat || m_DeFacut != null) return;
            m_Aleasa = a;
            ui.Tinte(a, a == null ? null : ReguliLupta.Tinte(m_Curent, a, asezare));
        }

        void AlegeTinta(InLupta t)
        {
            var c = m_Curent;
            var a = m_Aleasa;
            if (c == null || a == null || m_DeFacut != null) return;
            if (a == m_Schimb)
            {
                m_DeFacut = () => SchimbaLocul(c, t);
                return;
            }
            var tinte = ReguliLupta.Loviti(c, a, t, asezare);
            m_DeFacut = () => Executa(c, a, tinte);
        }

        /// <summary>Wait: skips his turn, as in DD (in place of Defend, decided by the author).</summary>
        void Asteapta()
        {
            var c = m_Curent;
            if (c == null || m_DeFacut != null) return;
            m_DeFacut = () => Asteptarea(c);
        }

        IEnumerator Asteptarea(InLupta c)
        {
            ui.SaIntamplat($"{c.NumeInFraza} așteaptă");
            ui.Numar(c, "Așteaptă", new Color(0.9f, 0.85f, 0.75f), 28f);
            yield return new WaitForSeconds(0.6f);
        }

        void Schimba()
        {
            var c = m_Curent;
            if (c == null || m_DeFacut != null) return;
            // the places next to his, on the diagonal too, as Vale's Garda; one with a comrade in it (standing or fallen) is
            // swapped, an empty one is stepped into. There is always one.
            var vecini = asezare.aliatiPusi.FindAll(l => l != c && (l.Viu || l.Cazut) && ReguliLupta.Langa(c.loc, l.loc));
            var goale = new List<int>();
            for (int loc = 0; loc < AsezareLupta.Locuri; loc++)
                if (ReguliLupta.Langa(c.loc, loc) && !asezare.aliatiPusi.Exists(l => l.loc == loc)) goale.Add(loc);
            m_Aleasa = m_Schimb;
            ui.Tinte(m_Schimb, vecini, goale);
        }

        /// <summary>A step into an empty place next to him; it takes his turn, as a swap does.</summary>
        void AlegeLocul(int loc)
        {
            var c = m_Curent;
            if (c == null || !c.aliat || m_Aleasa != m_Schimb || m_DeFacut != null) return;
            m_DeFacut = () =>
            {
                ui.SaIntamplat($"{c.NumeInFraza} își schimbă locul");
                return Muta(new[] { (c, loc) });
            };
        }

        IEnumerator SchimbaLocul(InLupta a, InLupta b)
        {
            int la = a.loc, lb = b.loc;
            ui.SaIntamplat($"{a.NumeInFraza} și {b.NumeInFraza} își schimbă locurile");
            yield return Muta(new[] { (a, lb), (b, la) });
        }

        void Fuge()
        {
            // it asks first, on Act 1's small panel, and says the price (between two waves: another one)
            if (m_Curent == null || !m_Curent.aliat || m_DeFacut != null || m_Gata) return;
            if (Runda <= 1 && !string.IsNullOrEmpty(FaraFuga))
            {
                ui.Intreaba("Nu poți fugi încă", FaraFuga, ("Rămâi", null));
                return;
            }
            var (titlu, text, da, nu) = m_Ragaz ? Valuri.retragere
                : IntrebareFuga ?? ("Fugi din luptă?", PeDrum ? PretulFugii : "E o luptă de probă: fuga nu costă nimic.", "Fugi", "Rămâi");
            ui.Intreaba(titlu, text, (da, () => { if (m_DeFacut == null && !m_Gata) m_DeFacut = Fuga; }), (nu, null));
        }

        IEnumerator Fuga()
        {
            if (LaFuga == null) Termina(m_Ragaz ? SfarsitLupta.Retragere : SfarsitLupta.Fuga);
            else
            {
                Opreste();
                LaFuga();
            }
            yield break;
        }

        /// <summary>Stops the fight where it is, with no page at its end (a lesson that is over).</summary>
        public void Opreste() => m_Gata = true;

        /// <summary>A word on the small panel, on our side of the screen, so the foes' side stays in sight; the fight waits
        /// till it is read.</summary>
        public IEnumerator Spune((string titlu, string text, string buton) c, bool laDreapta = false)
        {
            bool citit = false;
            ui.Mesaj(c.titlu, c.text, c.buton, () => citit = true, true, laDreapta);
            while (!citit) yield return null;
        }

        const int k_RundeVigoare = 3;

        void FolosesteObiect(int i)
        {
            // on the player's turn, on the comrade chosen on the left (clicked on; asked by the author), or the one at turn
            if (FaraObiecte || m_Curent == null || !m_Curent.aliat || ui.obiecte == null || i >= ui.cateObiecte.Count || ui.cateObiecte[i] <= 0) return;
            if (ui.ObiectFolosit)
            {
                ui.Numar(m_Curent, "Un singur obiect pe tură", new Color(0.9f, 0.85f, 0.75f), 26f);
                return;
            }
            var c = ui.Selectat;
            if (c == null || !c.aliat || !c.Viu) c = m_Curent;
            var o = ui.obiecte.obiecte[i];
            // one that would do nothing for him is not used up, and says why
            int da = Mathf.Min(o.tarie, c.viataMax - c.viata);   // the health it really gives back
            bool sange = c.Are(Efect.Sangerare);
            string nu = o.efect switch
            {
                EfectObiect.Vindecare => da <= 0 ? "Are viața plină" : null,
                EfectObiect.Pansament => da <= 0 && !sange ? "N-are nicio rană" : null,
                EfectObiect.Vigoare => c.stari.Exists(s => s.efect == Efect.Incurajare && s.runde >= k_RundeVigoare && s.tarie >= o.tarie) ? "Are deja curaj" : null,
                _ => null,
            };
            if (nu != null)
            {
                ui.Numar(c, nu, new Color(0.9f, 0.85f, 0.75f), 26f);
                return;
            }
            var era = CumStau()[c];
            ui.ObiectFolosit = true;
            ui.cateObiecte[i]--;
            m_Folosite[i] = (m_Folosite.TryGetValue(i, out int cate) ? cate : 0) + 1;
            if (PeDrum) Grupul.PuneObiecte(o, ui.cateObiecte[i]);   // gone from the backpack too (not in a try-out from F2)
            switch (o.efect)
            {
                case EfectObiect.Vindecare:
                    c.Vindeca(da);
                    ui.Numar(c, $"+{da}", new Color(0.45f, 0.9f, 0.4f));
                    break;
                case EfectObiect.Pansament:
                    if (sange) c.pansat = true;
                    c.stari.RemoveAll(s => s.efect == Efect.Sangerare);
                    c.Vindeca(da);
                    if (da > 0) ui.Numar(c, $"+{da}", new Color(0.45f, 0.9f, 0.4f));
                    else ui.Numar(c, "Nu mai sângerează", new Color(0.45f, 0.9f, 0.4f), 26f);
                    break;
                case EfectObiect.Vigoare:
                    var curaj = c.PuneStare(Efect.Incurajare, k_RundeVigoare, o.tarie);
                    if (curaj != null && c == m_Curent && !m_DupaTura.Contains(curaj)) m_DupaTura.Add(curaj);   // drunk before his blow: this turn counts
                    ui.Numar(c, curaj != null ? "Curaj" : "Groaza a trecut", new Color(1f, 0.85f, 0.4f), 30f);
                    break;
            }
            ui.SaIntamplat($"{o.nume} → {c.NumeInFraza}: {CePateste(c, era) ?? k_FaraUrmari}");
            ui.Actualizeaza();
        }

        // ---------------------------------------------------------------- an ability

        /// <summary>What an ability did to one fighter.</summary>
        public struct Rezultat
        {
            public InLupta tinta;
            public bool ratat, critic;
            /// <summary>It went through empty air, whatever its chance: he was lost in the fog (<see cref="Efect.Ceata"/>). It is a
            /// miss with another word.</summary>
            public bool prinGol;
            public int dauna;
            /// <summary>The blow was stopped by his shield of light (Scutul de lumină): no damage, nothing left on him.</summary>
            public bool oprit;
            /// <summary>Why what the ability leaves does not catch on him (<see cref="Socoteala.SePrinde"/>).</summary>
            public Prinderea prinderea;
            /// <summary>Health given back (Vindecarea); <see cref="ridicat"/>: he was fallen and stands up again.</summary>
            public int vindecat;
            public bool ridicat;
            /// <summary>Armour given back (Mâna de fierar), as much as was missing.</summary>
            public int armura;
            /// <summary>Only shown in the strike, untouched: the guarded one behind his guard, who answers the blow (Riposta).</summary>
            public bool doarArata;
        }

        /// <summary>The colour of armour numbers: cold steel.</summary>
        public static readonly Color CuloareArmura = new Color(0.74f, 0.84f, 0.95f);

        /// <summary>The colour of the health a bleeding wound takes.</summary>
        public static readonly Color CuloareSange = new Color(0.9f, 0.15f, 0.1f);

        /// <summary>The colour of poison (its numbers, the poisoned one's tint): a sickly green.</summary>
        public static readonly Color CuloareOtrava = new Color(0.62f, 0.92f, 0.22f);

        IEnumerator Executa(InLupta cine, Abilitate a, List<InLupta> tinte, bool raspuns = false)
        {
            var tintit = new Dictionary<InLupta, InLupta>();   // the one who took a blow meant for another: whom it was meant for
            // a blow meant for a guarded fighter goes to his guard (Vale's Garda), or to the wall before him (Bram's Zidul)
            tinte = Socoteala.Primitori(a, tinte, asezare, tintit);
            var rez = new List<Rezultat>();
            for (int i = 0; i < tinte.Count; i++) rez.Add(Arunca(cine, a, tinte[i], Socoteala.Parte(a, i)));
            if (a.Loveste && !raspuns) cine.stari.RemoveAll(s => s.efect == Efect.CriticSigur || s.efect == Efect.Ceata);   // the sure critical is spent, hit or miss; who strikes out of the fog is seen again

            // Riposta: one struck from close by while he has it, and still standing after the blow, gives his basic blow
            // back (his first ability that strikes), in the same strike (asked by the author); an answer is not answered
            Raspuns rip = null;
            if (!raspuns)
                foreach (var r in rez)
                {
                    if (r.ratat || r.oprit) continue;
                    // he answers a blow on himself; and one meant for him that his guard took (Socoteala.CineRaspunde)
                    var cel = Socoteala.CineRaspunde(cine, a, r.tinta, tintit.TryGetValue(r.tinta, out var o) ? o : null, r.dauna);
                    if (cel == null) continue;
                    var cu = Socoteala.CuCeRaspunde(cel);
                    rip = new Raspuns { cine = cel, cu = cu, rez = Arunca(cel, cu, cine), pazitor = cel != r.tinta ? r.tinta : null };
                    break;
                }

            if (rip == null && !raspuns) rip = SpateInSpate(cine, a, rez);
            string cuvant = m_DeLaSine ?? CuvantulLoviturii(cine, a, rez);   // a word over him in the strike (LuptaPeRunde.Grup.cs)

            // the strike on screen, with the numbers in it
            if (lovitura != null)
            {
                ui.Intunecat(true);
                yield return lovitura.Joaca(cine, a, rez, rip, cuvant);
                ui.Intunecat(false);
            }
            else if (cuvant != null) ui.Numar(cine, cuvant, new Color(1f, 0.85f, 0.4f), 30f);

            var era = CumStau();
            foreach (var r in rez)
            {
                var t = r.tinta;
                if (a.PeInamici)
                {
                    // the rays leave no burnt marks on the ground (asked by the author, 14 December 2026)
                    bool dinCeata = (r.prinGol || a.DeLumina) && t.stari.RemoveAll(s => s.efect == Efect.Ceata) > 0;   // the fog is spent; a light finds him in it, even when it misses
                    if (dinCeata && (r.ratat || !a.Loveste || Socoteala.Pierde(cine, a, t, r.dauna) < t.viata))   // (not said over one the light has felled)
                        ui.Numar(t, "Se vede iar", new Color(0.9f, 0.85f, 0.75f), 26f);
                    if (r.ratat) continue;
                    if (r.oprit)
                    {
                        t.stari.RemoveAll(s => s.efect == Efect.ScutLumina);   // it broke, stopping the blow
                        ScutSiLumina(t, cine);
                        continue;
                    }
                    if (a.Loveste)
                    {
                        if (Socoteala.PrinArmura(cine, a))
                        {
                            t.PierdeDinViata(r.dauna);
                            foreach (var o in Toti()) o.prinArmura = false;   // only the first of the pack
                        }
                        else t.IaDauna(r.dauna);
                        t.lovitRundaAsta = t.ranit = true;
                        t.ranitDe = cine;
                    }
                    Lasa(cine, a, r);
                }
                else if (a.efect == Efect.Aparat)
                {
                    // Garda: the comrade is guarded until the user's next turn, and the user has more armour meanwhile
                    int tine = a == m_InFata && !cine.aJucat ? 2 : 1;   // (Bram before Vale, by himself: a whole round at least)
                    t.PuneStare(Efect.Aparat, tine, 0, cine, a);
                    cine.PuneStare(Efect.Garda, tine, a.efectTarie, cine, a);
                    ui.Numar(cine, $"+{a.efectTarie} armură", new Color(0.8f, 0.82f, 0.86f), 26f);
                    if (lovitura == null) ui.Numar(t, a.nume, new Color(1f, 0.85f, 0.4f), 28f);
                }
                else
                {
                    if (r.ridicat)
                    {
                        bool ranit = t.AreDePeDrum(FelDrum.RanaGrea);   // (he came with it, or this is not his first fall)
                        t.Ridica(r.vindecat);   // Vindecarea raises a fallen comrade (as in Act 1)
                        if (t.Semne != null) yield return t.Semne.Ridica();
                        ui.Numar(t, $"+{r.vindecat}", new Color(0.55f, 0.95f, 0.45f));
                        if (!ranit && t.AreDePeDrum(FelDrum.RanaGrea)) ui.Numar(t, "Rană grea", new Color(1f, 0.5f, 0.38f), 28f);
                    }
                    else if (r.vindecat > 0)
                    {
                        t.Vindeca(r.vindecat);
                        if (lovitura == null) ui.Numar(t, $"+{r.vindecat}", new Color(0.55f, 0.95f, 0.45f));
                    }
                    if (a.RefaceArmura)   // Mâna de fierar: his armour beaten straight again
                    {
                        t.RefaArmura(r.armura);
                        if (lovitura == null) ui.Numar(t, r.armura > 0 ? $"+{r.armura} armură" : "Armura e întreagă", CuloareArmura, 26f);
                    }
                    if (a.efect == Efect.Zid) t.PuneStare(Efect.Garda, a.efectRunde, a.efectTarie, cine, a);   // Zidul: armour more while it stands
                    if (a.efect == Efect.Umbra) t.PuneStare(Efect.CriticSigur, 1, 0, cine, a);   // Pas în umbră: and his next knife surely critical
                    Lasa(cine, a, r);
                    if (lovitura == null) ui.Numar(t, a.nume, new Color(1f, 0.85f, 0.4f), 28f);
                }
            }
            // the answer lands on the striker
            if (rip != null)
            {
                var rr = rip.rez;
                if (lovitura == null) ui.Numar(rip.cine, rip.cuvant ?? "Ripostă", new Color(1f, 0.85f, 0.4f), 30f);
                if (!rr.ratat)
                {
                    if (rr.oprit)
                    {
                        cine.stari.RemoveAll(s => s.efect == Efect.ScutLumina);
                        ScutSiLumina(cine, rip.cine);
                    }
                    else
                    {
                        cine.IaDauna(rr.dauna);
                        cine.lovitRundaAsta = cine.ranit = true;
                        cine.ranitDe = rip.cine;
                        Lasa(rip.cine, rip.cu, rr);
                    }
                }
            }
            foreach (var r in rez) RenuntaLaLovitura(r.tinta);
            SpuneFapta(cine, m_DeLaSine ?? a.nume, a, rez, rip, era);
            ui.Actualizeaza();

            // all it felled go down together
            var cazuti = new List<InLupta>();
            foreach (var r in rez) if (DeCazut(r.tinta) && !cazuti.Contains(r.tinta)) cazuti.Add(r.tinta);
            if (DeCazut(cine) && !cazuti.Contains(cine)) cazuti.Add(cine);   // the answer felled the striker
            if (cazuti.Count > 0) yield return Cad(cazuti);

            // a leap to the front of his line after it (Saltul lui Ember, asked by the author): the one there takes his place
            if (a.laFata && cine.Viu && !raspuns && AsezareLupta.Loc(cine.loc).coloana > 0)
            {
                int loc = AsezareLupta.Loc(cine.loc).linie;   // column 0 of his line
                var cel = (cine.aliat ? asezare.aliatiPusi : asezare.inamiciPusi).Find(l => l != cine && l.loc == loc);
                yield return Muta(cel != null ? new[] { (cine, loc), (cel, cine.loc) } : new[] { (cine, loc) });
            }

            // a step forward after it (Străpungerea, asked by the author): he swaps places with the one in front of him
            if (a.inainte > 0 && cine.Viu && !raspuns)
                for (int k = 0; k < a.inainte; k++)
                {
                    var (linie, col) = AsezareLupta.Loc(cine.loc);
                    if (col == 0) break;
                    int loc = (col - 1) * 2 + linie;
                    var cel = (cine.aliat ? asezare.aliatiPusi : asezare.inamiciPusi).Find(l => l != cine && l.loc == loc);
                    yield return Muta(cel != null ? new[] { (cine, loc), (cel, cine.loc) } : new[] { (cine, loc) });
                }

            // a step back into the shadows after it (Pas în umbră): he withdraws one column on his line
            if (a.inapoi > 0 && cine.Viu && !raspuns) yield return Retrage(cine, a.inapoi);

            if (!raspuns) yield return Impreuna(cine, a, rez, rip);   // what those who trust Vale add to it (LuptaPeRunde.Grup.cs)

            if (DupaAbilitate != null && cine.aliat && !raspuns) yield return DupaAbilitate(this, cine, a, rez);
        }

        /// <summary>Leaves on the one it reached what the ability leaves, if it catches (the roll settled that); his courage
        /// and a fright only put each other out.</summary>
        void Lasa(InLupta cine, Abilitate a, Rezultat r)
        {
            if (a.efect == Efect.Niciunul || r.prinderea != Prinderea.Prinde || !r.tinta.Viu) return;
            if (r.tinta.PuneStare(a.efect, a.efectRunde, Socoteala.Tarie(a, r.critic), cine, a) == null)
                ui.Numar(r.tinta, "Anulat", new Color(0.9f, 0.85f, 0.75f), 28f);
            else if (a.efect == Efect.Orbit && r.tinta.Pregatita != null)   // blinded, he lets go of the heavy blow he had ready
            {
                GataPregatirea(r.tinta, false);
                ui.Numar(r.tinta, "Lovitură stricată", new Color(1f, 0.85f, 0.4f), 28f);
            }
            else if (Socoteala.IaTura(a.efect) && CadePavaza(r.tinta))   // nor does he hold his shield before another any more
                ui.Numar(r.tinta, "Pavăza cade", new Color(1f, 0.85f, 0.4f), 28f);
        }

        /// <summary>A foe whose turn has just been taken lets go of the one he kept behind his shield (Pavăza): the blows meant
        /// for that one are his own again, and the armour the shield gave is gone too. Whether he kept anybody. (Vale's guard
        /// holds till his turn whatever happens to him, as its card says.)</summary>
        bool CadePavaza(InLupta l)
        {
            var pazit = RegulaInamic.Pazit(l, asezare);
            if (pazit == null) return false;
            foreach (var o in asezare.inamiciPusi) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l);
            l.stari.RemoveAll(s => s.efect == Efect.Garda && s.cu != null && s.cu.efect == Efect.Aparat);
            return true;
        }

        /// <summary>
        /// A step back after it (Pas în umbră, asked by the author): he swaps places with the one behind him on his line, or
        /// takes the empty place there. Not behind a fallen comrade: the bodies stay at the back of the line.
        /// </summary>
        IEnumerator Retrage(InLupta cine, int pasi)
        {
            for (int k = 0; k < pasi; k++)
            {
                var (linie, col) = AsezareLupta.Loc(cine.loc);
                if (col >= 2) yield break;
                int loc = (col + 1) * 2 + linie;
                var cel = (cine.aliat ? asezare.aliatiPusi : asezare.inamiciPusi).Find(l => l != cine && l.loc == loc && l.gameObject.activeInHierarchy);
                if (cel != null && !cel.Viu) yield break;
                yield return Muta(cel != null ? new[] { (cine, loc), (cel, cine.loc) } : new[] { (cine, loc) });
            }
        }

        /// <summary>Who answers a blow (Riposta), with what, and what his answer does to the striker.</summary>
        public class Raspuns
        {
            public InLupta cine;
            public Abilitate cu;
            public Rezultat rez;
            /// <summary>The guard who took the blow meant for him (Vale's Garda), or Vale, for whom he answers ("Spate în
            /// spate"); null: he took it himself.</summary>
            public InLupta pazitor;
            /// <summary>The word over him as he answers, when it is not "Ripostă".</summary>
            public string cuvant;
        }

        /// <summary>What an ability of <paramref name="cine"/> does to <paramref name="t"/>: whether it misses or is stopped
        /// by a shield of light, how much damage and whether critical, how much health it gives back. The sums are
        /// <see cref="Socoteala"/>'s, the ones shown before the click.</summary>
        Rezultat Arunca(InLupta cine, Abilitate a, InLupta t, float parte = 1f)
        {
            var r = new Rezultat { tinta = t };
            if (Socoteala.PrinGol(a, t))
            {
                r.ratat = r.prinGol = true;
                return r;
            }
            if (a.PeInamici)   // a blow, or a power on the foes (Lumina orbitoare): it can miss (a roar, a sign: not)
            {
                r.ratat = UnityEngine.Random.Range(0, 100) >= Socoteala.Sansa(cine, a, t);
                r.oprit = !r.ratat && t.Are(Efect.ScutLumina);   // his shield of light stops it whole
                if (!r.ratat && !r.oprit && a.Loveste)
                {
                    int zar = UnityEngine.Random.Range(cine.DauneMin, cine.DauneMax + 1);
                    r.critic = UnityEngine.Random.Range(0, 100) < Socoteala.Critic(cine, a, m_DeLaSine != null);
                    r.dauna = Socoteala.Dauna(cine, a, t, zar, r.critic, parte);
                }
                if (!r.ratat && !r.oprit) r.prinderea = Socoteala.SePrinde(t, a, Socoteala.Pierde(cine, a, t, r.dauna));
            }
            if (a.Vindeca)
            {
                // what it really gives back (not over his whole health): the number shown is this one
                r.vindecat = Socoteala.Vindecare(t, UnityEngine.Random.Range(a.vindecareMin, a.vindecareMax + 1));
                r.ridicat = !t.Viu;
            }
            if (a.RefaceArmura) r.armura = t.ArmuraDeRefacut(UnityEngine.Random.Range(a.armuraMin, a.armuraMax + 1));
            return r;
        }

        // ---------------------------------------------------------------- death and places

        /// <summary>Whether he has no health left and has not gone down yet.</summary>
        static bool DeCazut(InLupta l) => !l.Viu && l.gameObject.activeSelf && !(l.Semne != null && l.Semne.EsteCazut);

        IEnumerator Moare(InLupta l) => Cad(new List<InLupta> { l });

        /// <summary>
        /// These have fallen, all by the same blow: they go down together, and only then the lines close, once. (One after
        /// another, the second was walked to the back of his line, standing, before he faded.)
        /// </summary>
        IEnumerator Cad(List<InLupta> cazuti)
        {
            foreach (var l in cazuti)
            {
                foreach (var o in Toti()) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l);   // no guard any more
                TobaTace(l);
                l.stari.Clear();
                l.aCazut = true;
            }
            int inca = cazuti.Count;
            IEnumerator Unul(InLupta l)
            {
                // the group's fallen stay on the field, lying, till the fight ends (decided by the author); a foe is seen fallen a moment
                yield return l.aliat && l.Semne != null ? l.Semne.Cade() : ZaceSiSeStinge(l);
                inca--;
            }
            foreach (var l in cazuti) StartCoroutine(Unul(l));
            while (inca > 0) yield return null;
            ui.Actualizeaza();
            if (cazuti.Exists(l => l.aliat)) yield return InainteazaCeiDinSpate(cazuti);
            if (cazuti.Exists(l => !l.aliat)) yield return StrangeInamicii();
            ui.Actualizeaza();
        }

        /// <summary>A fallen foe goes down into his fallen image, lies there a moment, then fades away and leaves the field; one
        /// without it (the grey wolf, the boar) fades from his feet, as they all did.</summary>
        IEnumerator ZaceSiSeStinge(InLupta l)
        {
            var im = l.imagini != null ? l.imagini.cazut : null;
            if (l.Semne == null || im == null || im.sprite == null)
            {
                yield return SeStinge(l);
                yield break;
            }
            yield return l.Semne.Cade();
            yield return new WaitForSeconds(0.9f);
            for (float t = 0f; t < 0.7f; t += Time.deltaTime)
            {
                l.Semne.Vizibil = 1f - t / 0.7f;
                yield return null;
            }
            l.gameObject.SetActive(false);
        }

        /// <summary>A fallen foe with no fallen image fades away and leaves the field.</summary>
        IEnumerator SeStinge(InLupta l)
        {
            var rs = l.GetComponentsInChildren<SpriteRenderer>();
            var c0 = new Color[rs.Length];
            for (int i = 0; i < rs.Length; i++) c0[i] = rs[i].color;
            for (float t = 0f; t < 0.7f; t += Time.deltaTime)
            {
                for (int i = 0; i < rs.Length; i++) rs[i].color = new Color(c0[i].r, c0[i].g, c0[i].b, c0[i].a * (1f - t / 0.7f));
                yield return null;
            }
            l.gameObject.SetActive(false);
        }

        /// <summary>He runs (the last wolf, wounded; the Pietros with his stone broken): he turns round and is gone, over the edge
        /// of the screen. He is beaten, but what he had goes with him (<see cref="RaportLupta.fugiti"/>).</summary>
        IEnumerator FugeDinLupta(InLupta l)
        {
            if (l.Semne != null && l.Semne.InAltaPoza)   // from another pose, on his feet first
            {
                l.Semne.Poza(null);
                yield return new WaitForSeconds(0.45f);
            }
            ui.Numar(l, "Fuge", new Color(0.9f, 0.85f, 0.75f), 30f);
            l.fugit = true;
            l.stari.Clear();
            ui.Actualizeaza();
            // turned round where he stands, whatever side of him his drawing hangs from
            var t = l.transform;
            float mijloc = l.Margini().center.x;
            t.localScale = Vector3.Scale(t.localScale, new Vector3(-1f, 1f, 1f));
            t.position += new Vector3(mijloc - l.Margini().center.x, 0f, 0f);
            var rs = l.GetComponentsInChildren<SpriteRenderer>();
            var c0 = new Color[rs.Length];
            for (int i = 0; i < rs.Length; i++) c0[i] = rs[i].color;
            var de = t.position;
            bool greu = l.Viteza < 4;   // a heavy one trots off, close to the ground
            float durata = greu ? 1.9f : 1.1f, salt = greu ? 0.1f : 0.35f;
            for (float s = 0f; s < durata; s += Time.deltaTime)
            {
                float u = s / durata;
                t.position = de + new Vector3(16f * u * u, salt * Mathf.Abs(Mathf.Sin(u * Mathf.PI * 4f)), 0f);   // in bounds, faster and faster
                for (int i = 0; i < rs.Length; i++) rs[i].color = new Color(c0[i].r, c0[i].g, c0[i].b, c0[i].a * Mathf.Clamp01((1f - u) * 2.5f));
                yield return null;
            }
            l.gameObject.SetActive(false);
            yield return StrangeInamicii();
            ui.Actualizeaza();
        }

        /// <summary>The drum he beats for another (an <see cref="Efect.Atac"/> without a term) stops: he fell, or lost his turn.
        /// Whether there was any.</summary>
        bool TobaTace(InLupta l)
        {
            int n = 0;
            foreach (var o in Toti()) n += o.stari.RemoveAll(s => s.efect == Efect.Atac && s.runde >= Socoteala.FaraTermen && s.dinPartea == l);
            return n > 0;
        }

        /// <summary>
        /// Some of the group fell: only those standing behind one of them on his line step forward, one place for each fallen
        /// before them, and the bodies they step over go behind them (proposed by Claude: the others keep their places, so
        /// Elian is not pushed to the front, where he can use nothing, when someone else falls).
        /// </summary>
        IEnumerator InainteazaCeiDinSpate(List<InLupta> cazuti)
        {
            var mutari = new List<(InLupta, int)>();
            for (int linie = 0; linie < 2; linie++)
            {
                var acum = cazuti.FindAll(l => l.aliat && AsezareLupta.Loc(l.loc).linie == linie);
                if (acum.Count == 0) continue;
                acum.Sort((a, b) => a.loc.CompareTo(b.loc));
                var pe = asezare.aliatiPusi.FindAll(l => AsezareLupta.Loc(l.loc).linie == linie && l.loc >= acum[0].loc);
                pe.Sort((a, b) => a.loc.CompareTo(b.loc));
                var luate = new HashSet<int>();
                foreach (var l in pe)
                {
                    if (!l.Viu) continue;
                    int loc = l.loc - 2 * acum.FindAll(c => c.loc < l.loc).Count;
                    luate.Add(loc);
                    mutari.Add((l, loc));
                }
                var peste = pe.FindAll(l => !l.Viu && luate.Contains(l.loc));   // the bodies they step over
                foreach (var t in pe) if (!t.Viu) luate.Add(t.loc);
                foreach (var t in peste)
                    for (int loc = acum[0].loc; loc < AsezareLupta.Locuri; loc += 2)
                        if (luate.Add(loc)) { mutari.Add((t, loc)); break; }
            }
            if (mutari.Count > 0) yield return Muta(mutari);
        }

        /// <summary>On each line of the foes, those standing step forward into the places of the dead.</summary>
        IEnumerator StrangeInamicii()
        {
            var tabara = asezare.inamiciPusi;
            var mutari = new List<(InLupta, int)>();
            for (int linie = 0; linie < 2; linie++)
            {
                var pe = tabara.FindAll(l => (l.Viu || l.Cazut) && AsezareLupta.Loc(l.loc).linie == linie);
                pe.Sort((a, b) => a.Viu != b.Viu ? (a.Viu ? -1 : 1) : a.loc.CompareTo(b.loc));
                for (int col = 0; col < pe.Count; col++)
                {
                    int loc = col * 2 + linie;
                    if (pe[col].loc != loc) mutari.Add((pe[col], loc));
                }
            }
            if (mutari.Count > 0) yield return Muta(mutari);
        }

        /// <summary>Moves fighters to new places, walking them there in half a second.</summary>
        IEnumerator Muta(IList<(InLupta l, int loc)> mutari)
        {
            var de = new Vector3[mutari.Count];
            var spre = new Vector3[mutari.Count];
            for (int i = 0; i < mutari.Count; i++)
            {
                var (l, loc) = mutari[i];
                Vector3 d = asezare.Mutare(l, l.loc, loc);
                de[i] = l.transform.position;
                spre[i] = de[i] + d;
                // over or behind the others as where he goes: along his line from the first step (two who change places there pass one
                // before the other), from one line to the other half way (till then he is still before, or behind, the one beside him)
                bool peLinie = AsezareLupta.Loc(l.loc).linie == AsezareLupta.Loc(loc).linie;
                l.loc = loc;
                if (peLinie) Adancime(l);
            }
            ui.Actualizeaza();
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / 0.5f);
                if (u >= 0.5f) foreach (var m in mutari) Adancime(m.l);
                for (int i = 0; i < mutari.Count; i++)
                {
                    var l = mutari[i].l;
                    if (l.Cazut && l.Semne != null)
                    {
                        // a body does not slide: it fades out where it lies and in again at the back
                        l.Semne.Vizibil = Mathf.Abs(1f - 2f * u);
                        l.transform.position = u < 0.5f ? de[i] : spre[i];
                    }
                    else l.transform.position = Vector3.Lerp(de[i], spre[i], u);
                }
                yield return null;
            }
            for (int i = 0; i < mutari.Count; i++)
            {
                mutari[i].l.transform.position = spre[i];
                Adancime(mutari[i].l);
                if (mutari[i].l.Semne != null) mutari[i].l.Semne.Vizibil = 1f;
            }
            ui.Actualizeaza();

            static void Adancime(InLupta l)
            {
                var sg = l.GetComponent<UnityEngine.Rendering.SortingGroup>();
                if (sg != null) sg.sortingOrder = AsezareLupta.OrdineaLocului(l.loc);
            }
        }

        // ---------------------------------------------------------------- the end

        void VerificaSfarsitul()
        {
            if (m_Gata) return;
            bool aliati = asezare.aliatiPusi.Exists(l => l.Viu), inamici = asezare.inamiciPusi.Exists(l => l.Viu);
            if (aliati && inamici) return;
            if (aliati && m_Ragaz) return;   // between two waves there is nobody to fall
            if (aliati && Valuri != null && Valuri.urmeaza.Count > 0)
            {
                m_IntreValuri = true;
                return;
            }
            Termina(aliati ? SfarsitLupta.Victorie : SfarsitLupta.Infrangere);
        }

        // the end, whichever way: the page says how it went and what each one lost; on the road, what follows from it is
        // added by Sat.Calatoria (LaSfarsit); a try-out from F2 only starts again
        void Termina(SfarsitLupta fel)
        {
            if (m_Gata) return;
            m_Gata = true;
            if (SeAseaza) ui.GataAsezarea();   // (ended by a test while the places were being chosen)
            SeAseaza = false;
            ui.CelLaRand(null, false);
            var r = new RaportLupta { fel = fel, runde = Runda, minute = Mathf.RoundToInt((Runda - 1) * minutePeRunda), peDrum = PeDrum };
            foreach (var l in asezare.aliatiPusi)
            {
                var (viata, armura) = m_Inainte.TryGetValue(l, out var a) ? a : (l.viataMax, l.armuraMax);
                r.oameni.Add(new RaportLupta.Om
                {
                    fisa = l.fisa, viataInainte = viata, viata = Mathf.Max(1, l.viata), viataMax = l.viataMax,
                    armuraInainte = armura, armura = Mathf.Max(0, l.armura), armuraMax = l.armuraMax,
                    cazut = l.aCazut || !l.Viu, ridicat = l.aCazut && l.Viu,
                    sangereaza = l.Viu && l.Are(Efect.Sangerare), otravit = l.Viu && l.Are(Efect.Otrava),
                });
            }
            r.inamici = asezare.inamiciPusi.Count;
            foreach (var l in asezare.inamiciPusi) if (l.fugit) r.fugiti.Add(l.fisa);
            foreach (var kv in m_Folosite)
                r.folosite.Add($"{ui.obiecte.obiecte[kv.Key].nume} ×{kv.Value} ({(ui.cateObiecte[kv.Key] > 0 ? $"mai ai {ui.cateObiecte[kv.Key]}" : "nu mai ai")})");
            r.titlu = fel == SfarsitLupta.Victorie ? "Victorie!" : fel == SfarsitLupta.Infrangere ? "Înfrângere"
                    : fel == SfarsitLupta.Retragere ? "Ne-am retras" : "Am fugit";
            if (LaSfarsit != null) LaSfarsit(r, asezare.aliatiPusi);
            else
            {
                r.text = fel == SfarsitLupta.Victorie ? "I-am învins. " + CatATinut(r)
                       : fel == SfarsitLupta.Infrangere ? "Am căzut cu toții. Inamicii au rămas stăpâni pe drum. " + CatATinut(r)
                       : "Am scăpat din luptă, de data asta. " + CatATinut(r);
                r.buton = fel == SfarsitLupta.Infrangere ? "Încearcă din nou" : "Încă o luptă";
                r.apoi = Reia;
            }
            ui.Sfarsitul(r);
        }

        /// <summary>"Lupta a ținut 3 runde, cam 20 de minute."</summary>
        public static string CatATinut(RaportLupta r)
        {
            string De(int n, string unu, string multe) => n == 1 ? unu : n % 100 == 0 || n % 100 >= 20 ? $"{n} de {multe}" : $"{n} {multe}";
            int h = r.minute / 60, m = r.minute % 60;
            string timp = r.minute <= 0 ? "câteva minute"
                        : h == 0 ? De(m, "un minut", "minute")
                        : De(h, "o oră", "ore") + (m > 0 ? " și " + De(m, "un minut", "minute") : "");
            return $"Lupta a ținut {De(r.runde, "o rundă", "runde")}: {timp}.";
        }

        /// <summary>A fight on the road (Sat.Calatoria): what follows it, with the allies as they are at the end. It writes
        /// in the report the price, the loot and what the page's button does.</summary>
        public static System.Action<RaportLupta, List<InLupta>> LaSfarsit;

        /// <summary>A fight on the road, with consequences (else a try-out: F2, a fight's scene opened by itself).</summary>
        public static bool PeDrum => LaSfarsit != null;

        /// <summary>What it costs to flee from this fight (the question says it), and why it can't be done in the first
        /// round (null = it can). Set by Sat.Calatoria.</summary>
        [Uitat("of the fight under way")] public static string PretulFugii, FaraFuga;

        /// <summary>That price in few words, for the line under the mouse ("−2 ore, −2 viață fiecăruia").</summary>
        [Uitat("of the fight under way")] public static string PretulFugiiScurt;

        // what "Fugi" would do now, for that line
        string CeFaceFuga()
        {
            if (Runda <= 1 && !string.IsNullOrEmpty(FaraFuga)) return "Fugi: nu poți în prima rundă.";
            if (m_Ragaz) return $"Fugi: te retragi cu prada, −{Sat.HartaSectorului.Cate(Sat.UrmariLupta.FugaOre, "oră", "ore")}.";
            if (LaFuga != null) return "Fugi: pleci de la lecție.";
            return !PeDrum || string.IsNullOrEmpty(PretulFugiiScurt) ? "Fugi: lupta se încheie, fără pierderi." : $"Fugi: {PretulFugiiScurt}.";
        }

        // ---- a fight led by somebody (Roderick's lesson at the dummies: Sat.LectiaLuiRoderick); all null in any other fight

        /// <summary>Before the first turn, with everybody on the screen.</summary>
        public static Func<LuptaPeRunde, IEnumerator> LaInceput;

        /// <summary>After each ability of ours, with what it did to each one; the next turn waits for it.</summary>
        public static Func<LuptaPeRunde, InLupta, Abilitate, List<Rezultat>, IEnumerator> DupaAbilitate;

        /// <summary>Fleeing does this, and the fight has no page at its end.</summary>
        public static Action LaFuga;

        /// <summary>The question "Fugi" asks, in place of the usual one: its title, its text, its two buttons.</summary>
        [Uitat("of the fight under way")] public static (string titlu, string text, string da, string nu)? IntrebareFuga;

        /// <summary>No items in this fight.</summary>
        [Uitat("of the fight under way")] public static bool FaraObiecte;

        // ---- foes who come in waves (the garrison's bridge: Sat.Calatoria.Lupta, its words in Sat.TextePod)

        /// <summary>The waves after those on the field, and what is said and done between two of them: when nobody stands on
        /// the foes' side and others are still to come, the fight does not end. Ours have one round of respite, in which they
        /// may also go back with what they have taken (<see cref="SfarsitLupta.Retragere"/>); then the next wave comes.</summary>
        public class InValuri
        {
            /// <summary>Those still to come, wave by wave: their sheets, and the place each one stands at.</summary>
            public readonly List<List<(FisaLuptator fisa, int loc)>> urmeaza = new List<List<(FisaLuptator, int)>>();

            /// <summary>Those on the field are down: what follows from it is done here; what to say.</summary>
            public Func<(string titlu, string text, string buton)> laCazut;

            /// <summary>The respite begins (with all of ours, the fallen ones too).</summary>
            public Func<List<InLupta>, (string titlu, string text, string buton)> ragaz;

            /// <summary>The next ones are here.</summary>
            public (string titlu, string text, string buton) vine;

            /// <summary>What "Fugi" asks in the respite.</summary>
            public (string titlu, string text, string da, string nu) retragere;

            /// <summary>Those who come were asleep: they lose their first turn.</summary>
            public bool adormiti;
        }

        /// <summary>What is said at the first heavy blow made ready in the game (null: it was said already, or a try-out). Set by
        /// Sat.Calatoria.</summary>
        public static Func<(string titlu, string text, string buton)> PrimaPregatire;

        /// <summary>The next fight's waves; null = all the foes are there from the start.</summary>
        [Uitat("of the fight under way")] public static InValuri Valuri;

        /// <summary>The next fight is no longer the road's (it ended, or a try-out starts from F2).</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void UitaDrumul()
        {
            LaSfarsit = null;
            PretulFugii = PretulFugiiScurt = FaraFuga = null;
            LaInceput = null;
            DupaAbilitate = null;
            LaFuga = null;
            IntrebareFuga = null;
            FaraObiecte = CuAsezare = false;
            PrimaPregatire = null;
            Valuri = null;
            AsezareLupta.Cerut = null;
            AsezareLupta.CerutLocuri = null;   // a try-out (F2) keeps the order chosen there
            AsezareLupta.CerutLocuriInamici = null;
            AsezareLupta.Stare = null;
            AsezareLupta.Pregatit = null;
        }

        // the same fight again (a try-out), at the hour and in the weather it stopped at
        void Reia()
        {
            if (m_Timp != null)
            {
                MomentulZilei.OraCeruta = m_Timp.OraTotalaTinta;
                MomentulZilei.CerutaVreme = m_Timp.VremeaCurenta;
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
