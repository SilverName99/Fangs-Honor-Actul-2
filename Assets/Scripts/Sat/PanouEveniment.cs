using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What happens on the road (decided by the author), told as a scene of Act 1 (accepted by him, 23 December 2026): the
    /// event's painting above, over the darkened road, and the talk's box below, with what happens and the options (to flee,
    /// to fight, others; some only with someone in the group, some only with enough rations or coins). Each option is
    /// numbered and has its price on small plates; the one who does it, or wants it, has his face on it and says a word when
    /// the mouse comes over it. An option chosen shows, in the same box, what follows and what it cost or brought, then "Mai
    /// departe" (or "La luptă"). The faces, the provisions and the clock stay in sight: the options change them. A great
    /// moment (the garrison's bridge) has its painting as large as the screen (Resources/Evenimente/mari). The walk waits for
    /// it. On the sector's map and on the road seen up close. Esc opens the game's menu over it, as in the camp: nothing is
    /// chosen and nothing passed over; where the square buttons at the top right are in sight, they answer the mouse too.
    /// </summary>
    public class PanouEveniment : MonoBehaviour, ICanvasRaycastFilter
    {
        // the box: the room at its sides, where its words begin (under the title's plate), and what is left under it
        const float k_Margine = 50f, k_SubTitlu = 50f, k_Jos = 30f, k_LatText = CasetaDialog.Latime - 2f * k_Margine;
        const float k_Banda = 58f, k_IntreBenzi = 10f, k_Sfat = 46f;
        // the painting: under the day's signs, clear of the provisions at its left and of the convoy's plate at its right
        const float k_LatImagine = 1100f, k_SusImagine = 200f, k_SubImagine = 48f;   // (under the hour an answer leads to, too: PeRaspuns)

        /// <summary>The panel is closed: what was chosen.</summary>
        public bool Gata { get; private set; }
        public float Ore { get; private set; }
        public string Lupta { get; private set; }
        /// <summary>The option chosen (a talk may go on with another).</summary>
        public Calatoria.Optiune Aleasa { get; private set; }

        /// <summary>An event's panel (or the page of a stage) is on the screen, waiting for its choice: the view under it
        /// stays as it is (Esc, the right button and the map's icon do nothing until it is answered).</summary>
        public static bool Deschis => s_Deschise > 0 || PaginaDrumului.Deschisa;

        [Uitat("which window is open now")] static int s_Deschise;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => s_Deschise = 0;

        void OnEnable()
        {
            s_Deschise++;
            if (m_Voal != null) m_Voal.gameObject.SetActive(true);
        }

        void OnDisable()
        {
            s_Deschise = Mathf.Max(0, s_Deschise - 1);
            // what it put among the interface's own pieces goes with it, at once
            if (m_Voal != null) m_Voal.gameObject.SetActive(false);
            Sus(null);
        }

        void OnDestroy()
        {
            if (m_Voal != null) Destroy(m_Voal.gameObject);
        }

        bool m_Jurnal = true;
        bool m_LaEsc;         // Esc and the right button choose the last option (a stop: the walk goes on)

        TemaInterfata m_Tema;
        RectTransform m_Cutie, m_Sub, m_Imagine;   // the box, what stands in it under the words, the painting over it
        Image m_Voal;
        TextMeshProUGUI m_Text;
        float m_Inalt;        // the box's height: it grows if what follows needs more room, it never shrinks
        bool m_CatEcranul;    // the painting is as large as the screen: the interface is under it
        InterfataSat m_Ui;    // whose canvas it stands on
        Calatoria.Eveniment m_E;
        readonly List<RectTransform> m_Sus = new List<RectTransform>();
        // what the keys 1, 2, 3... do (null: an option that cannot be chosen); Space and Enter only go on, when that is all
        // there is to do
        readonly List<Action> m_Taste = new List<Action>();
        bool m_MaiDeparte;
        float m_De;

        /// <summary>Shows it; <paramref name="jurnal"/> = what is chosen goes in the road's journal (not for the talks in
        /// a village, nor for a stop). <paramref name="laEsc"/>: Esc and the right button choose the last option (a stop on
        /// the road, opened by the player himself: they only close it).</summary>
        public static PanouEveniment Arata(RectTransform panza, TemaInterfata tema, Calatoria.Eveniment e, bool jurnal = true, bool laEsc = false)
        {
            // over everything, unseen: neither the world nor the interface takes a click until it is answered
            var fond = Ui.Imagine("Eveniment", panza, null, new Color(0f, 0f, 0f, 0.004f));
            Ui.Umple(fond.rectTransform);
            foreach (var r in panza.GetComponentsInChildren<ReplicileGrupului>()) r.Taci();
            var p = fond.gameObject.AddComponent<PanouEveniment>();
            p.m_Tema = tema;
            p.m_Ui = panza.GetComponentInParent<InterfataSat>();
            p.m_E = e;
            p.m_Jurnal = jurnal;
            p.m_LaEsc = laEsc;
            p.m_De = Time.unscaledTime;
            p.Construieste();
            return p;
        }

        void Construieste()
        {
            Imaginea();
            m_Cutie = CasetaDialog.Cutia(transform, m_Tema);
            CasetaDialog.Titlu(m_Cutie, m_Tema, m_E.titlu);
            m_Text = Ui.Text("Text", m_Cutie, "", 27f, CasetaDialog.Crem, TextAlignmentOptions.TopLeft, FonturiActul1.Georgia(m_Tema.font));
            m_Text.richText = true;
            m_Text.lineSpacing = 8f;
            Alegerea();
        }

        /// <summary>Everything under it is shut to the mouse, but for the square buttons at the top right, where they are in
        /// sight: what their keys do over an event (the backpack, the book, the menu) a click on them does too.</summary>
        public bool IsRaycastLocationValid(Vector2 ecran, Camera cam) => m_CatEcranul || m_Ui == null || !m_Ui.PeButoane(ecran);

        // A click is heard only a moment after what it would choose has come: on the road the panel opens by itself, under a finger still
        // busy with what lay there before ("Pornește", "×2"), and a hurried one chose before a word could be read (the keys wait too).
        // One that comes too soon is lost, and a hand that goes on clicking is not heard until it has rested a little
        float m_ClicDeLa;
        void AsteaptaClicul() => m_ClicDeLa = Time.unscaledTime + 0.5f;
        void LaClic(Action ce)
        {
            if (Time.unscaledTime >= m_ClicDeLa) ce();
            else m_ClicDeLa = Mathf.Max(m_ClicDeLa, Time.unscaledTime + 0.3f);
        }

        // the words and the options, as they are now
        void Alegerea()
        {
            AsteaptaClicul();
            m_Taste.Clear();
            Potriveste(Raspunsurile(Cuvintele(m_E.text)));
        }

        // ---------------------------------------------------------------- the painting and the veil

        // The event's painting (Resources/Evenimente; with the id of the event, or the one it names): as large as the screen
        // for the great moments, which have one in "mari", else in a gold frame over the darkened road. Without one the road
        // itself, a little darker, is what one looks at (a stop, an event not painted yet). By night the painting of the night
        // takes its place, where there is one: the same name and "_noapte", at the hours when the bridge's words tell of the night
        void Imaginea()
        {
            string nume = string.IsNullOrEmpty(m_E.imagine) ? m_E.id : m_E.imagine;
            bool deNoapte = TextePod.Noapte(TimpSat.Ora) && Pictata(nume + "_noapte");
            if (deNoapte) nume += "_noapte";
            var mare = Resources.Load<Sprite>("Evenimente/mari/" + nume);
            var s = mare != null ? mare : Resources.Load<Sprite>("Evenimente/" + nume);
            m_CatEcranul = mare != null;
            if (!m_CatEcranul) m_Voal = CasetaDialog.Voal(this, s != null ? 0.62f : 0.35f);
            if (s == null) return;
            m_Imagine = Ui.Nou("Imagine", transform);
            Transform loc = m_Imagine;
            if (!m_CatEcranul)
            {
                var umbra = Ui.Imagine("Umbra", m_Imagine, Pergament.Forme.rotunjit, new Color(0f, 0f, 0f, 0.55f));
                umbra.type = Image.Type.Sliced;
                umbra.raycastTarget = false;
                Ui.Umple(umbra.rectTransform, -9f, -9f);
                // (its corners are cut round, as the frame's)
                var masca = Ui.Imagine("Masca", m_Imagine, Pergament.Forme.rotunjit);
                masca.type = Image.Type.Sliced;
                masca.pixelsPerUnitMultiplier = 0.7f;
                masca.raycastTarget = false;
                Ui.Umple(masca.rectTransform);
                masca.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                loc = masca.rectTransform;
            }
            else
            {
                // (black under it: a compressed painting is not opaque everywhere (254 of 255), and in a dark sky the bright plates of the
                // interface under it showed through, as faint blocks)
                var negru = Ui.Imagine("Negru", m_Imagine, null, Color.black);
                negru.raycastTarget = false;
                Ui.Umple(negru.rectTransform);
            }
            // (painted by day: at night the moon's blue is over it. PROVISIONAL)
            var im = Ui.Imagine("Pictura", loc, s, Color.Lerp(Color.white, new Color(0.5f, 0.56f, 0.78f), TimpSat.Intuneric));
            im.raycastTarget = false;
            Ui.Umple(im.rectTransform);
            if (!m_CatEcranul) CasetaDialog.Rama(m_Imagine, m_Tema, 7f);
            // its own night is painted: no colour over it. A day's painting loses, with the maps' night, more of its reds: moonlight,
            // not a late evening (with the colour above, about the villages' nights beside their days. PROVISIONAL)
            im.color = deNoapte ? Color.white : im.color * Color.Lerp(Color.white, new Color(0.72f, 0.89f, 0.83f), TimpSat.Noapte);
            m_Imagine.sizeDelta = new Vector2(s.rect.width, s.rect.height);   // its proportions: AsazaImaginea keeps them
        }

        // there is an event's painting with this name, of either size
        static bool Pictata(string nume) => Resources.Load<Sprite>("Evenimente/mari/" + nume) != null || Resources.Load<Sprite>("Evenimente/" + nume) != null;

        // the painting in the room over the box, whole; or over the whole screen
        void AsazaImaginea()
        {
            if (m_Imagine == null) return;
            var r = ((RectTransform)transform).rect;
            var m = m_Imagine.sizeDelta;
            var mijloc = new Vector2(0.5f, 0.5f);
            if (m_CatEcranul)
            {
                float s = Mathf.Max(r.width / m.x, r.height / m.y);
                Ui.Pune(m_Imagine, mijloc, mijloc, m * s, Vector2.zero);
                return;
            }
            float loc = r.height - k_SusImagine - k_SubImagine - k_Jos - m_Inalt;
            float k = Mathf.Min(k_LatImagine / m.x, loc / m.y);
            m_Imagine.gameObject.SetActive(k > 0.2f);
            Ui.Pune(m_Imagine, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), m * k, new Vector2(0f, -k_SusImagine - (loc - m.y * k) * 0.5f));
        }

        // ---------------------------------------------------------------- the box

        // the words, from under the title's plate; returns where what follows them begins
        float Cuvintele(string text)
        {
            // (an empty line between two parts of a long text is a half one)
            text = Ui.Legat((text ?? "").Trim()).Replace("\n\n", "\n<size=45%>\n</size>");
            m_Text.text = text;
            float h = 0f;
            foreach (float marime in new[] { 27f, 25f, 23f })
            {
                m_Text.fontSize = marime;
                h = m_Text.GetPreferredValues(text, k_LatText, 2000f).y;
                if (h <= 5.2f * marime * 1.3f) break;   // more than five lines: a little smaller
            }
            Ui.Pune(m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(k_LatText, h + 4f), new Vector2(k_Margine, -k_SubTitlu));
            if (m_Sub != null)
            {
                m_Sub.gameObject.SetActive(false);
                Destroy(m_Sub.gameObject);
            }
            m_Sub = Ui.Nou("Sub", m_Cutie);
            Ui.Umple(m_Sub);
            return k_SubTitlu + h + 18f;
        }

        // gives the box the height it needs, and the painting what is left
        void Potriveste(float h)
        {
            m_Inalt = Mathf.Max(m_Inalt, Mathf.Max(CasetaDialog.Inaltime, h + 20f));
            Ui.Pune(m_Cutie, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(CasetaDialog.Latime, m_Inalt), new Vector2(0f, k_Jos));
            AsazaImaginea();
        }

        // an option as it stands in the box, before its place is known
        class Rand
        {
            public RectTransform rt;
            public float text, dreapta;   // how long its words are, and how much its faces and prices take at its right end
            public List<Calatoria.Sfat> sfat;
        }

        // The options, numbered, on two columns when each has its words and its prices whole there, else one under the
        // other; under them, a line for the word of who helps
        float Raspunsurile(float y)
        {
            var randuri = new List<Rand>();
            for (int i = 0; i < m_E.optiuni.Count; i++)
            {
                var o = m_E.optiuni[i];
                bool aici = Calatoria.Vizibila(o);
                if (!aici && !Lipseste(o)) continue;
                string deCe = aici ? Calatoria.DeCeNu(o) : $"cu {o.cine} în grup";
                // (too few coins or rations: the price itself, with how many there are)
                var preturi = deCe == null || deCe == "n-ai destule monede" || deCe == "n-ai destule rații" ? Calatoria.Costuri(o) : new List<string> { deCe };
                // (the options are counted as the data writes them, the hidden ones too)
                var sfat = aici && m_Jurnal ? Sfatuitori(m_E.id, i + 1, o) : new List<Calatoria.Sfat>();
                Action clic = deCe != null ? (Action)null : () => LaClic(() => Alege(o));
                m_Taste.Add(deCe != null ? (Action)null : () => Alege(o));
                randuri.Add(Raspunsul($"{randuri.Count + 1}. {o.text}", preturi, sfat, aici ? o.cine : null, clic, () => PeRaspuns(o, sfat), () => PeRaspuns(null, null)));
            }
            const float intre = 16f, coloana = (k_LatText - intre) / 2f;
            // (words a sixth smaller still count as whole)
            bool doua = randuri.Count > 1 && randuri.All(r => 24f + r.text * 0.84f + r.dreapta <= coloana);
            for (int i = 0; i < randuri.Count; i++)
            {
                int col = doua ? i % 2 : 0, rand = doua ? i / 2 : i;
                CasetaDialog.Asaza(randuri[i].rt, k_Margine + col * (coloana + intre), y + rand * (k_Banda + k_IntreBenzi), doua ? coloana : k_LatText, k_Banda, randuri[i].dreapta);
            }
            y += (doua ? (randuri.Count + 1) / 2 : randuri.Count) * (k_Banda + k_IntreBenzi);
            // whose words can be heard, and the keys, at the bottom right
            int cati = randuri.Count > 0 ? randuri.Max(r => r.sfat.Count) : 0;
            m_Sfaturi = null;
            if (cati > 0)
            {
                m_Sfaturi = Ui.Nou("Sfaturi", m_Sub);
                Ui.Pune(m_Sfaturi, Vector2.up, Vector2.up, new Vector2(k_LatText, cati * k_Sfat), new Vector2(k_Margine, -y));
                var au = randuri.SelectMany(r => r.sfat).Where(s => !string.IsNullOrEmpty(s.text)).Select(s => Al(s.cine)).Distinct().ToList();
                m_AuDeSpus = au.Count == 0 ? "" : $"{TreburiTabara.Nume(au)} {(au.Count == 1 ? "are" : "au")} ceva de spus: ține mouse-ul pe răspunsul {(au.Count == 1 ? "lui" : "lor")}.";
                PeRaspuns(null, null);
            }
            int taste = m_Taste.Count;
            if (taste > 1)
            {
                var t = Pergament.Scrie(m_Sub, m_Tema, "Taste", $"tastele 1–{taste} aleg{(m_LaEsc ? $" · Esc: {(m_E.optiuni.Last().text.Contains("rămânem") ? "rămâi" : "mai departe")}" : m_Jurnal ? " · Esc: meniul" : "")}", 16f, CasetaDialog.Stins, Pergament.Litera.Inclinata, 0f, 0f, 420f, 22f, TextAlignmentOptions.BottomRight);
                Ui.Pune(t.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(420f, 22f), new Vector2(-94f, 18f));   // (clear of the frame's corner)
            }
            return y + (cati > 0 ? cati * k_Sfat - 4f : taste > 1 ? 22f : 4f);
        }

        // One option: its words, then, at its right end, the faces of who does it or wants it, and what it costs
        Rand Raspunsul(string text, List<string> preturi, List<Calatoria.Sfat> sfat, string cine, Action clic, Action peste, Action afara)
        {
            var r = new Rand { sfat = sfat };
            var (rt, t, lm) = CasetaDialog.Raspuns(m_Sub, m_Tema, text, clic);
            r.rt = rt;
            lm.intra += peste;
            lm.iese += afara;
            r.text = t.GetPreferredValues(text, 4000f, k_Banda).x;
            float x = 16f;
            for (int i = preturi.Count - 1; i >= 0; i--)
            {
                var p = CasetaDialog.Pret(rt, m_Tema, preturi[i]);
                Ui.Pune(p, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), p.sizeDelta, new Vector2(-x, 0f));
                x += p.sizeDelta.x + 8f;
            }
            // (without the counsel, in a village's talk, the face of the one whose doing it is)
            var fete = sfat.Select(s => s.cine).ToList();
            if (fete.Count == 0 && Al(cine) != null) fete.Add(cine);
            for (int i = Mathf.Min(2, fete.Count) - 1; i >= 0; i--)
            {
                var m = Fata(rt, Al(fete[i]), 36f, sfat.Count > 0 && DeCeNuMaiCreste(fete[i]) != null);
                Ui.Pune(m, new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(36f, 36f), new Vector2(-x - 23f, 0f));
                x += 52f;
            }
            r.dreapta = x + 6f;
            return r;
        }

        // a small face in its bronze frame, dim when his counsel brings no more trust; the click stays its button's
        RectTransform Fata(Transform parinte, Grupul.Membru mb, float d, bool stinsa = false)
        {
            var m = Medalion.Creeaza(parinte, m_Tema, Pergament.Forme, d, false, false);
            m.CuCerulDeAfara();
            m.ArataMembru(mb);
            if (stinsa) m.Stins(true);
            foreach (var g in m.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            return (RectTransform)m.transform;
        }

        // the one of the group with this name (null: nobody, or not with us)
        static Grupul.Membru Al(string cine) => string.IsNullOrEmpty(cine) ? null : Grupul.Membri.FirstOrDefault(m => m.fisa != null && m.fisa.nume == cine);

        // An option of someone who is not in the group shows, dim, with his name for its price, when he could have been: it
        // says what one more would have brought. Never for who cannot come (Kaia)
        static bool Lipseste(Calatoria.Optiune o) => (o.cine == "Roderick" || o.cine == "Bram") && Al(o.cine) == null && Povestea.Indeplinite(o.cere);

        // ---------------------------------------------------------------- the word of who helps

        RectTransform m_Sfaturi;
        string m_AuDeSpus;

        /// <summary>Who has something to say about an option (its number in the data, from 1), of those in the group: the
        /// sfat= rows of Surse/Drum/evenimente.txt, and the one whose doing it is, with no words of his own then.</summary>
        public static List<Calatoria.Sfat> Sfatuitori(string eveniment, int nr, Calatoria.Optiune o)
        {
            var l = new List<Calatoria.Sfat>();
            foreach (var s in Calatoria.Sfaturi)
                if (s.eveniment == eveniment && s.optiune == nr && Al(s.cine) != null && !l.Exists(x => x.cine == s.cine)) l.Add(s);
            if (o != null && Al(o.cine) != null && !l.Exists(s => s.cine == o.cine)) l.Insert(0, new Calatoria.Sfat { eveniment = eveniment, optiune = nr, cine = o.cine });
            return l.Take(2).ToList();
        }

        // why following his counsel brings no more trust on this road (null = it does)
        static string DeCeNuMaiCreste(string cine) => Grupul.SfatAscultat(cine) ? $"L-ai ascultat deja pe {TreburiTabara.Scurt(cine)} pe drumul ăsta."
            : Grupul.LaPlafon(cine) ? GrupulPeDrum.RandPlafon(cine) : null;

        // the mouse is over an option (null: over none): the words of those who want it, and at the top of the screen, beside
        // what it changes, what it takes
        void PeRaspuns(Calatoria.Optiune o, List<Calatoria.Sfat> sfat)
        {
            Sus(o);
            if (m_Sfaturi == null) return;
            foreach (Transform c in m_Sfaturi)
            {
                c.gameObject.SetActive(false);
                Destroy(c.gameObject);
            }
            if (sfat == null || sfat.Count == 0)
            {
                if (o == null && m_AuDeSpus != "")
                    Pergament.Scrie(m_Sfaturi, m_Tema, "Indemn", m_AuDeSpus, 17f, CasetaDialog.Stins, Pergament.Litera.Inclinata, 4f, 0f, 1100f, k_Sfat, TextAlignmentOptions.MidlineLeft);
                return;
            }
            for (int i = 0; i < sfat.Count; i++)
            {
                float y = i * k_Sfat;
                string deCeNu = DeCeNuMaiCreste(sfat[i].cine);
                Ui.Pune(Fata(m_Sfaturi, Al(sfat[i].cine), 34f, deCeNu != null), Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), new Vector2(24f, -y - k_Sfat / 2f));
                string nume = TreburiTabara.Scurt(sfat[i].cine);
                bool are = !string.IsNullOrEmpty(sfat[i].text);
                // (heard already on this road: said small, under his words)
                float h = deCeNu != null ? 27f : k_Sfat;
                if (deCeNu != null)
                    Pergament.Scrie(m_Sfaturi, m_Tema, "Ascultat", deCeNu, 15f, CasetaDialog.Stins, Pergament.Litera.Inclinata, 56f, y + 25f, k_LatText - 56f - 280f, 19f, TextAlignmentOptions.MidlineLeft);
                var n = Pergament.Scrie(m_Sfaturi, m_Tema, "Cine", are ? nume + ":" : $"{nume} se oferă.", 20f, CasetaDialog.Auriu, Pergament.Litera.Groasa, 56f, y, 300f, h, TextAlignmentOptions.MidlineLeft);
                if (!are) continue;
                float x = 56f + n.GetPreferredValues(n.text, 1000f, k_Sfat).x + 10f;
                var v = Pergament.Scrie(m_Sfaturi, m_Tema, "Vorba", $"„{sfat[i].text}”", 20f, CasetaDialog.Crem, Pergament.Litera.Inclinata, x, y, k_LatText - x - 280f, h, TextAlignmentOptions.MidlineLeft);
                Pergament.Incape(v, 15f);
            }
        }

        // The price of the option under the mouse, beside the piece of the interface it changes: the hour they would go on
        // at, under the clock; on the rations and the coins, how many go
        void Sus(Calatoria.Optiune o)
        {
            foreach (var s in m_Sus)
            {
                if (s == null) continue;
                s.gameObject.SetActive(false);
                Destroy(s.gameObject);
            }
            m_Sus.Clear();
            if (o == null || m_CatEcranul || Calatoria.DeCeNu(o) != null) return;
            var c = GetComponentInParent<Canvas>();
            if (c == null) return;
            var (ore, ratii, monede) = Calatoria.Schimba(o);
            void Pune(RectTransform pe, string text, Vector2 ancora, Vector2 pivot, Vector2 poz)
            {
                if (pe == null) return;
                var p = CasetaDialog.Pret(pe, m_Tema, text, 28f);
                Ui.Pune(p, ancora, pivot, p.sizeDelta, poz);
                m_Sus.Add(p);
            }
            string Cu(int n) => (n > 0 ? "+" : "−") + Mathf.Abs(n);
            var bara = c.GetComponentInChildren<BaraGrupului>();
            var dreapta = new Vector2(1f, 0.5f);
            if (bara != null && ratii != 0) Pune(bara.PlacaRatii, Cu(ratii), dreapta, dreapta, new Vector2(2f, 0f));
            if (bara != null && monede != 0) Pune(bara.PlacaMonede, Cu(monede), dreapta, dreapta, new Vector2(2f, 0f));
            var mz = TimpSat.Momentul;
            var semne = c.GetComponentInChildren<SemneleZilei>();
            if (ore > 0f && mz != null && semne != null)
                Pune(semne.Ora, "→ " + HartaSectorului.Ora(mz.OraTotalaTinta + ore), new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -4f));
        }

        // ---------------------------------------------------------------- what was chosen, and what follows

        void Alege(Calatoria.Optiune o)
        {
            if (Aleasa != null) return;
            Sus(null);
            m_Taste.Clear();
            var linii = Calatoria.Aplica(o, out float ore, out string lupta);
            // its own line in the journal (Surse/Drum/evenimente.txt), told in the past; a fight writes its line at its end
            // (with whom, and how it went), and a choice that nothing follows, like waiting at the bridge, leaves none
            if (m_Jurnal && lupta == null)
            {
                string rand = !string.IsNullOrEmpty(o.jurnal) ? o.jurnal : !string.IsNullOrEmpty(o.urmare) ? $"{m_E.titlu}. {o.urmare}" : null;
                if (rand != null) JurnalulDrumului.Scrie(rand);
            }
            // those who wanted it trust him more (not for the detour at the bridge, which is only looked at here: it is followed
            // once they have come round it, HartaSectorului.Sosire)
            if (m_Jurnal && o.efecte != "ocolis")
                foreach (var cine in GrupulPeDrum.AscultaSfatul(m_E.id, m_E.optiuni.IndexOf(o) + 1, o)) linii.Add((GrupulPeDrum.RandCrescut(cine), true));
            Ore = ore;
            Lupta = lupta;
            Aleasa = o;
            // a talk that only goes on with another, with nothing to show: at once
            if (string.IsNullOrEmpty(o.urmare) && linii.Count == 0 && lupta == null)
            {
                Gata = true;
                return;
            }
            // what follows, and what it cost or brought, in the same box
            float y = Cuvintele(o.urmare);
            float x = k_Margine;
            foreach (var (l, bine) in linii)
            {
                // (a line that is no price, like a new mission's, is green or red as it is good or bad)
                var p = CasetaDialog.Pret(m_Sub, m_Tema, l, 34f);
                if (!l.StartsWith("+") && !l.StartsWith("−")) Vopseste(p, bine ? Pergament.Verde : Pergament.Rosu);
                if (x > k_Margine && x + p.sizeDelta.x > k_Margine + k_LatText)
                {
                    x = k_Margine;
                    y += 42f;
                }
                Ui.Pune(p, Vector2.up, Vector2.up, p.sizeDelta, new Vector2(x, -y));
                x += p.sizeDelta.x + 12f;
            }
            if (linii.Count > 0) y += 34f + 16f;
            Potriveste(y + k_Banda);
            AsteaptaClicul();   // (a double click on an option went past what follows it)
            const float lat = 420f;
            var (rt, t, _) = CasetaDialog.Raspuns(m_Sub, m_Tema, lupta != null ? "La luptă" : "Mai departe", () => LaClic(() => Gata = true));
            CasetaDialog.Asaza(rt, (CasetaDialog.Latime - lat) / 2f, m_Inalt - 24f - k_Banda, lat, k_Banda, 24f);
            t.alignment = TextAlignmentOptions.Center;
            if (lupta != null)
            {
                var s = Ui.Imagine("Sabii", rt, Pictograme.Sabii, CasetaDialog.Crem);
                s.raycastTarget = false;
                Ui.Pune(s.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(26f, 26f), new Vector2(-80f, 0f));
            }
            m_Taste.Add(() => Gata = true);
            m_MaiDeparte = true;
            m_De = Time.unscaledTime;
        }

        static void Vopseste(RectTransform pret, Color c)
        {
            foreach (var g in pret.GetComponentsInChildren<Graphic>())
                if (g.name != "Pret") g.color = c;
        }

        bool m_Fereastra;   // the backpack (or another window) is open over the event
        int m_Ocupat = -9;  // the last frame in which one was

        // the options answer to their numbers, "Mai departe" to Space and Enter too, as in a talk
        void Update()
        {
            // rations made in the backpack, or a wound bound there, may open an option that could not be chosen
            bool fereastra = InterfataSat.FereastraDeschisa;
            if (m_Fereastra && !fereastra && Aleasa == null)
            {
                Sus(null);
                Alegerea();
            }
            m_Fereastra = fereastra;
            if (fereastra) m_Ocupat = Time.frameCount;
            var k = Keyboard.current;
            // (not at once: on the road Space holds the walk and 2 hurries it, and the panel may come under that very finger;
            // nor the Esc that has just closed the backpack over it: at a stop it would send them walking)
            if (k == null || Gata || Time.unscaledTime < m_De + 0.35f || Time.frameCount <= m_Ocupat + 1) return;
            var mouse = Mouse.current;
            if (m_LaEsc && Aleasa == null && m_Taste.Count > 0 && (k.escapeKey.wasPressedThisFrame || (mouse != null && mouse.rightButton.wasPressedThisFrame)))
            {
                m_Taste[m_Taste.Count - 1]?.Invoke();
                return;
            }
            if (m_MaiDeparte && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame))
            {
                Gata = true;
                return;
            }
            if (k.escapeKey.wasPressedThisFrame && m_Ui != null)
            {
                m_Ui.DeschideMeniul();   // (over the garrison's painting its button at the top is hidden)
                return;
            }
            for (int i = 0; i < 9 && i < m_Taste.Count; i++)
                if (k[Key.Digit1 + i].wasPressedThisFrame || k[Key.Numpad1 + i].wasPressedThisFrame)
                {
                    m_Taste[i]?.Invoke();
                    return;
                }
        }
    }
}
