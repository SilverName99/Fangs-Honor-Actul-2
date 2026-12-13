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
    /// the interface (or Wait, which skips the turn, Swap places, Flee; an item is free, as in DD; there is no Defend,
    /// decided by the author: armour instead); the enemies attack by themselves. What an
    /// ability left on someone counts down at the start of each of his turns (bleeding strikes then; a stunned one loses
    /// the turn). The dead fade away and those behind them on the same line step forward. Each round moves the day's
    /// hour on by 10 minutes, so the light changes slowly. The fight ends when one side has no one left.
    /// </summary>
    public class LuptaPeRunde : MonoBehaviour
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
        readonly List<InLupta> m_Ordine = new List<InLupta>();

        void Awake()
        {
            if (asezare == null) asezare = GetComponent<AsezareLupta>();
            if (ui == null) ui = GetComponent<InterfataLupta>();
            if (lovitura == null) lovitura = GetComponent<Lovitura>();
            ui.laAbilitate = AlegeAbilitatea;
            ui.laTinta = AlegeTinta;
            ui.laAsteapta = Asteapta;
            ui.laSchimba = Schimba;
            ui.laFugi = Fuge;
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
            while (!m_Gata)
            {
                Runda++;
                ui.Runda = Runda;
                if (Runda > 1 && m_Timp != null) m_Timp.AvanseazaOra(minutePeRunda / 60f, secundeCeas);
                foreach (var l in Toti()) { l.aJucat = false; l.lovitRundaAsta = false; }
                OrdineaRundei();
                foreach (var l in new List<InLupta>(m_Ordine))
                {
                    if (m_Gata) break;
                    if (!l.Viu) continue;
                    m_Curent = l;
                    ArataRandul();
                    yield return Tura(l);
                    l.aJucat = true;
                    VerificaSfarsitul();
                }
            }
        }

        IEnumerable<InLupta> Toti()
        {
            foreach (var l in asezare.aliatiPusi) yield return l;
            foreach (var l in asezare.inamiciPusi) yield return l;
        }

        int Vreme => m_Timp != null ? m_Timp.VremeaCurenta : 0;

        void OrdineaRundei()
        {
            m_Ordine.Clear();
            var cu = new List<(InLupta l, int v)>();
            foreach (var l in Toti())
                if (l.Viu) cu.Add((l, l.Viteza - EfectVreme.Viteza(Vreme) + UnityEngine.Random.Range(0, zarViteza + 1)));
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

        // ---------------------------------------------------------------- a turn

        IEnumerator Tura(InLupta l)
        {
            // his guard over a comrade ends as his own turn comes (Garda)
            foreach (var o in asezare.aliatiPusi) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l);
            foreach (var o in asezare.inamiciPusi) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l);
            // what is on him counts down; bleeding strikes, stun takes the turn
            bool ametit = false;
            foreach (var s in new List<Stare>(l.stari))
            {
                if (s.efect == Efect.Aparat) continue;   // ends with his guard's turn, not his own
                if (s.efect == Efect.Sangerare)
                {
                    int p = l.IaDauna(s.tarie);
                    ui.Numar(l, $"-{p}", new Color(0.9f, 0.15f, 0.1f));
                }
                if (s.efect == Efect.Ametire) ametit = true;
                s.runde--;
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
                ui.Numar(l, "Amețit", new Color(1f, 0.85f, 0.4f), 30f);
                yield return new WaitForSeconds(1f);
                yield break;
            }
            if (l.aliat) yield return TuraJucatorului(l);
            else yield return TuraInamicului(l);
        }

        IEnumerator TuraJucatorului(InLupta l)
        {
            m_Aleasa = null;
            m_DeFacut = null;
            ui.CelLaRand(l, true);
            while (m_DeFacut == null && !m_Gata) yield return null;
            if (m_Gata) yield break;
            var f = m_DeFacut;
            m_DeFacut = null;
            m_Aleasa = null;
            ui.Tinte(null, null);
            yield return f();
        }

        IEnumerator TuraInamicului(InLupta l)
        {
            yield return new WaitForSeconds(pauzaInamic);
            while (ui.GrupulDeschis) yield return null;   // nobody attacks while the group's book is open
            var bune = l.active.FindAll(a => ReguliLupta.PoateFolosi(l, a, asezare));
            if (bune.Count == 0)
            {
                ui.Numar(l, "Așteaptă", new Color(0.9f, 0.85f, 0.75f), 28f);
                yield return new WaitForSeconds(0.8f);
                yield break;
            }
            // the bite most of the time, the tearing now and then
            var a = bune.Count > 1 && UnityEngine.Random.value < 0.35f ? bune[1] : bune[0];
            var tinte = ReguliLupta.Tinte(l, a, asezare);
            var alese = ReguliLupta.Loviti(l, a, tinte[UnityEngine.Random.Range(0, tinte.Count)], asezare);
            ui.Tinte(a, alese);
            yield return new WaitForSeconds(0.45f);
            ui.Tinte(null, null);
            yield return Executa(l, a, alese);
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
            ui.Numar(c, "Așteaptă", new Color(0.9f, 0.85f, 0.75f), 28f);
            yield return new WaitForSeconds(0.6f);
        }

        void Schimba()
        {
            var c = m_Curent;
            if (c == null || m_DeFacut != null) return;
            var vecini = new List<InLupta>();
            var (linie, col) = AsezareLupta.Loc(c.loc);
            foreach (var l in asezare.aliatiPusi)
            {
                if (l == c || !l.Viu) continue;
                var (li, co) = AsezareLupta.Loc(l.loc);
                if ((li == linie && Mathf.Abs(co - col) == 1) || (co == col && li != linie)) vecini.Add(l);
            }
            m_Aleasa = vecini.Count > 0 ? m_Schimb : null;
            ui.Tinte(m_Aleasa, m_Aleasa != null ? vecini : null);
            if (vecini.Count == 0) ui.Numar(c, "N-are cu cine", new Color(0.9f, 0.85f, 0.75f), 26f);
        }

        IEnumerator SchimbaLocul(InLupta a, InLupta b)
        {
            int la = a.loc, lb = b.loc;
            yield return Muta(new[] { (a, lb), (b, la) });
        }

        void Fuge()
        {
            if (m_Curent == null || m_DeFacut != null) return;
            m_DeFacut = Fuga;
        }

        IEnumerator Fuga()
        {
            m_Gata = true;
            ui.CelLaRand(null, false);
            ui.Mesaj("Ați fugit", "Grupul a scăpat din luptă, de data asta.", "Încă o luptă", Reia);
            yield break;
        }

        void FolosesteObiect(int i)
        {
            var c = m_Curent;
            if (c == null || !c.aliat || ui.obiecte == null || i >= ui.cateObiecte.Count || ui.cateObiecte[i] <= 0) return;
            var o = ui.obiecte.obiecte[i];
            ui.cateObiecte[i]--;
            switch (o.efect)
            {
                case EfectObiect.Vindecare:
                    c.Vindeca(o.tarie);
                    ui.Numar(c, $"+{o.tarie}", new Color(0.45f, 0.9f, 0.4f));
                    break;
                case EfectObiect.Pansament:
                    c.stari.RemoveAll(s => s.efect == Efect.Sangerare);
                    c.Vindeca(o.tarie);
                    ui.Numar(c, $"+{o.tarie}", new Color(0.45f, 0.9f, 0.4f));
                    break;
                case EfectObiect.Vigoare:
                    c.PuneStare(Efect.Incurajare, 3, o.tarie);
                    ui.Numar(c, "Îmbărbătat", new Color(1f, 0.85f, 0.4f), 30f);
                    break;
            }
            ui.Actualizeaza();
        }

        // ---------------------------------------------------------------- an ability

        /// <summary>What an ability did to one fighter.</summary>
        public struct Rezultat
        {
            public InLupta tinta;
            public bool ratat, critic;
            public int dauna;
        }

        IEnumerator Executa(InLupta cine, Abilitate a, List<InLupta> tinte, bool raspuns = false)
        {
            if (a.Loveste)   // a blow meant for a guarded fighter goes to his guard (Vale's Garda)
            {
                var alt = new List<InLupta>();
                foreach (var t in tinte)
                {
                    var p = t.CinePrimeste();
                    if (!alt.Contains(p)) alt.Add(p);
                }
                tinte = alt;
            }
            var rez = new List<Rezultat>();
            foreach (var t in tinte)
            {
                var r = new Rezultat { tinta = t };
                if (a.Loveste)
                {
                    int sansa = Mathf.Clamp(cine.Precizie + a.precizie - EfectVreme.Precizie(Vreme) - t.Eschiva, 5, 95);
                    r.ratat = UnityEngine.Random.Range(0, 100) >= sansa;
                    if (!r.ratat)
                    {
                        float d = UnityEngine.Random.Range(cine.DauneMin, cine.DauneMax + 1) * a.daune;
                        r.critic = UnityEngine.Random.Range(0, 100) < cine.Critic + a.critic;
                        if (r.critic) d *= 1.5f;
                        if (cine.lovitRundaAsta) d *= a.dacaLovit;
                        d *= 1f + cine.AtacInPlus / 100f;   // Strigătul Străjii
                        d *= 1f + t.DaunaInPlus / 100f;
                        r.dauna = Mathf.Max(1, Mathf.RoundToInt(d));
                    }
                }
                rez.Add(r);
            }

            // the strike on screen, with the numbers in it
            if (lovitura != null)
            {
                ui.Intunecat(true);
                yield return lovitura.Joaca(cine, a, rez);
                ui.Intunecat(false);
            }

            foreach (var r in rez)
            {
                var t = r.tinta;
                if (a.Loveste)
                {
                    if (r.ratat) continue;
                    t.IaDauna(r.dauna);
                    t.lovitRundaAsta = true;
                    if (t.Viu && a.efect != Efect.Niciunul) t.PuneStare(a.efect, a.efectRunde, a.efectTarie);
                }
                else if (a.efect == Efect.Aparat)
                {
                    // Garda: the comrade is guarded until the user's next turn, and the user has more armour meanwhile
                    t.PuneStare(Efect.Aparat, 1, 0, cine);
                    cine.PuneStare(Efect.Garda, 1, a.efectTarie);
                    ui.Numar(cine, $"+{a.efectTarie} armură", new Color(0.8f, 0.82f, 0.86f), 26f);
                    if (lovitura == null) ui.Numar(t, a.nume, new Color(1f, 0.85f, 0.4f), 28f);
                }
                else
                {
                    t.PuneStare(a.efect, a.efectRunde, a.efectTarie);
                    if (lovitura == null) ui.Numar(t, a.nume, new Color(1f, 0.85f, 0.4f), 28f);
                }
            }
            ui.Actualizeaza();

            // Riposta: one struck from close by while he has it gives his basic blow back (an answer is not answered)
            if (a.Loveste && !a.deDeparte && !raspuns)
                foreach (var r in rez)
                {
                    var t = r.tinta;
                    if (r.ratat || !t.Viu || !cine.Viu || t.aliat == cine.aliat || !t.Are(Efect.Riposta)) continue;
                    var raspunsCu = t.fisa != null ? t.fisa.abilitati.Find(x => x != null && x.Loveste && t.fisa.Stie(x)) : null;
                    if (raspunsCu == null) continue;
                    ui.Numar(t, "Riposta", new Color(1f, 0.85f, 0.4f), 30f);
                    yield return new WaitForSeconds(0.35f);
                    yield return Executa(t, raspunsCu, new List<InLupta> { cine }, true);
                }

            foreach (var r in rez)
                if (!r.tinta.Viu && r.tinta.gameObject.activeSelf) yield return Moare(r.tinta);
        }

        // ---------------------------------------------------------------- death and places

        IEnumerator Moare(InLupta l)
        {
            foreach (var o in asezare.aliatiPusi) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l);   // no guard any more
            foreach (var o in asezare.inamiciPusi) o.stari.RemoveAll(s => s.efect == Efect.Aparat && s.dinPartea == l);
            var rs = l.GetComponentsInChildren<SpriteRenderer>();
            var c0 = new Color[rs.Length];
            for (int i = 0; i < rs.Length; i++) c0[i] = rs[i].color;
            for (float t = 0f; t < 0.7f; t += Time.deltaTime)
            {
                for (int i = 0; i < rs.Length; i++) rs[i].color = new Color(c0[i].r, c0[i].g, c0[i].b, c0[i].a * (1f - t / 0.7f));
                yield return null;
            }
            l.gameObject.SetActive(false);
            ui.Actualizeaza();
            yield return InainteazaLocurile(l.aliat);
            ui.Actualizeaza();
        }

        /// <summary>On each line of a side, those behind an empty place step forward into it.</summary>
        IEnumerator InainteazaLocurile(bool aliati)
        {
            var tabara = aliati ? asezare.aliatiPusi : asezare.inamiciPusi;
            var mutari = new List<(InLupta, int)>();
            for (int linie = 0; linie < 2; linie++)
            {
                var pe = tabara.FindAll(l => l.Viu && AsezareLupta.Loc(l.loc).linie == linie);
                pe.Sort((a, b) => a.loc.CompareTo(b.loc));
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
                l.loc = loc;
                var sg = l.GetComponent<UnityEngine.Rendering.SortingGroup>();
                if (sg != null) sg.sortingOrder = AsezareLupta.OrdineaLocului(loc);
            }
            ui.Actualizeaza();
            for (float t = 0f; t < 0.5f; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / 0.5f);
                for (int i = 0; i < mutari.Count; i++) mutari[i].l.transform.position = Vector3.Lerp(de[i], spre[i], u);
                yield return null;
            }
            for (int i = 0; i < mutari.Count; i++) mutari[i].l.transform.position = spre[i];
            ui.Actualizeaza();
        }

        // ---------------------------------------------------------------- the end

        void VerificaSfarsitul()
        {
            if (m_Gata) return;
            bool aliati = asezare.aliatiPusi.Exists(l => l.Viu), inamici = asezare.inamiciPusi.Exists(l => l.Viu);
            if (aliati && inamici) return;
            m_Gata = true;
            ui.CelLaRand(null, false);
            if (aliati) ui.Mesaj("Victorie", $"Inamicii au fost învinși în {Runda} {(Runda == 1 ? "rundă" : "runde")}.", "Încă o luptă", Reia);
            else ui.Mesaj("Înfrângere", "Grupul a căzut. Inamicii au rămas stăpâni pe drum.", "Încearcă din nou", Reia);
        }

        static void Reia() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
