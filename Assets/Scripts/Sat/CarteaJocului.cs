using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The book outside the fight (interfata_actul2.md: as in Act 1, the missions and the characters, with their
    /// description and trust, and now each one's abilities, the ones not learned too, and the road's journal, day by
    /// day). The open book of Act 1, as the group's panel in the fight, with four bookmarks over it: the group, the
    /// abilities, the missions, the journal. Opened from the book's button, the key C or a face of the group; closed
    /// with "Închide", Esc, C or a click beside it. While it is open, the walk waits. What was not read yet carries a small
    /// sign, on the tab and on the row (<see cref="Noutati"/>). Its pages: Omul.cs, Abilitati.cs, Jurnal.cs, the missions here;
    /// how one leafs through it: Foaia.cs.
    /// </summary>
    public partial class CarteaJocului : MonoBehaviour
    {
        const float k_L = 1500f, k_H = 939f;
        static Color Rosu => new Color(0.55f, 0.15f, 0.08f);

        static readonly string[] k_Semne = { "Grup", "Abilități", "Misiuni", "Jurnal" };   // (in the order of Noutati's numbers)
        public static string[] File => k_Semne;
        const float k_SemnX = 267f, k_SemnPas = 250f, k_SemnL = 216f, k_SemnH = 54f, k_SemnDeschis = 86f;

        /// <summary>The book is open somewhere (the walk waits, Esc closes it).</summary>
        public static bool Deschisa => Ferestre.Deschisa<CarteaJocului>();

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra, estompat: true);

        TemaInterfata m_Tema;
        Forme m_Forme;
        RectTransform m_Carte, m_Pagina;
        readonly List<Image> m_SemneImg = new List<Image>();
        readonly List<TextMeshProUGUI> m_SemneText = new List<TextMeshProUGUI>();
        readonly List<RectTransform> m_SemneNoi = new List<RectTransform>();
        int m_Fila;
        Grupul.Membru m_Ales;
        int m_PaginaJurnal = -1;

        Action<Grupul.Membru> m_Echipament;
        Action<string> m_PeHarta;

        /// <summary>The book, hidden; <paramref name="echipament"/> opens one's gear in its own window (asked by the author:
        /// not in the book), <paramref name="peHarta"/> shows the place of a mission's step (<see cref="LoculMisiunii"/>).</summary>
        public static CarteaJocului Creeaza(RectTransform canvas, TemaInterfata tema, Action<Grupul.Membru> echipament = null, Action<string> peHarta = null)
        {
            var root = Ui.Nou("Cartea", canvas);
            Ui.Umple(root);
            var c = root.gameObject.AddComponent<CarteaJocului>();
            c.m_Tema = tema;
            c.m_Echipament = echipament;
            c.m_PeHarta = peHarta;
            c.m_Forme = new Forme();
            MiniGrila.Chenar = tema.celula;   // the fine gold frame round each little square (asked by the author)
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.35f));   // over the blurred screen
            Ui.Umple(umbra.rectTransform, -10f, -10f);
            LaMouse.Pe(umbra.gameObject).clic = () => c.Arata(false);
            c.Construieste();
            root.gameObject.SetActive(false);
            return c;
        }

        public bool Deschis => gameObject.activeSelf;

        /// <summary>The sky behind the faces, where the hour of the village is not the one to go by (before a fight).</summary>
        public Action<Medalion> Cer;

        /// <summary>The open tab.</summary>
        public int FilaDeschisa => m_Fila;

        void Construieste()
        {
            var carte = Ui.Imagine("Carte", transform, m_Tema.cartea);
            m_Carte = carte.rectTransform;
            // as in Act 1 (asked by the author, 20 December 2026): the book a little smaller and higher (1440 wide, its
            // top at 69), so that "Închide" stands under it, not over the cover
            Ui.Pune(m_Carte, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_L, k_H), new Vector2(0f, 20.5f));
            m_Carte.localScale = Vector3.one * 0.96f;
            // the bookmarks: whole buttons of navy velvet with a gold braid all round (asked by the author: buttons, not
            // halves of buttons), standing on the book's top edge, their names in the book's own hand; the open one is lit and
            // comes down to the page, the others stand back (AsazaSemnele)
            bool intreg = m_Tema.semnButon != null;
            for (int i = 0; i < k_Semne.Length; i++)
            {
                int k = i;
                var s = Ui.Imagine("Semn " + k_Semne[i], m_Carte, intreg ? m_Tema.semnButon : m_Tema.semnCarte != null ? m_Tema.semnCarte : m_Tema.eticheta);
                s.type = Image.Type.Sliced;
                s.pixelsPerUnitMultiplier = intreg ? 2.6f : m_Tema.semnCarte != null ? 4.2f : 1f;
                Ui.Pune(s.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0f), new Vector2(k_SemnL, k_SemnH), new Vector2(k_SemnX + k_SemnL / 2f + i * k_SemnPas, -8f));
                if (!intreg) s.transform.SetAsFirstSibling();   // the old half: behind the book
                var t = Ui.Umbra(Ui.Text("Text", s.rectTransform, k_Semne[i], 32f, new Color(1f, 0.84f, 0.5f), TextAlignmentOptions.Center, FonturiActul1.Dancing != null ? FonturiActul1.Dancing : m_Tema.FontTitlu));
                t.fontStyle = FontStyles.Bold;
                Ui.Umple(t.rectTransform, 12f, 2f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                m_SemneText.Add(t);
                var lm = LaMouse.Buton(s.gameObject, 1.05f);
                lm.clic = () => Fila(k);
                lm.poate = () => m_Fila != k;   // (the open page's own mark does nothing)
                lm.intra = () => { if (m_Fila != k) s.color = new Color(1f, 0.94f, 0.82f); };
                lm.iese = () => s.color = m_Fila == k ? Color.white : new Color(0.68f, 0.64f, 0.62f);
                m_SemneImg.Add(s);
                m_SemneNoi.Add(SemnNou.Pune(s.transform, m_Tema, 32f, Vector2.one, new Vector2(-12f, -6f)));
            }
            m_Pagina = Ui.Nou("Pagini", m_Carte);
            Ui.Umple(m_Pagina);

            // "Închide" under the book, in the middle: Act 1's parchment button (Georgia 700 28), lit under the mouse
            m_BtnInchide = PanouMic.Buton(transform, "Închide", new Vector2(230f, 74f), 28f, m_Tema.font);
            Ui.Pune(m_BtnInchide, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(230f, 74f), new Vector2(0f, 22f));
            LaMouse.Pe(m_BtnInchide.gameObject).clic += () => Arata(false);
            FaRasfoitul();
        }

        void AsazaSemnele()
        {
            for (int k = 0; k < m_SemneImg.Count; k++)
            {
                bool da = k == m_Fila;
                var r = m_SemneImg[k].rectTransform;
                m_SemneImg[k].color = da ? Color.white : new Color(0.68f, 0.64f, 0.62f);
                r.sizeDelta = new Vector2(k_SemnL, da ? k_SemnDeschis : k_SemnH);
                r.anchoredPosition = new Vector2(k_SemnX + k_SemnL / 2f + k * k_SemnPas, da ? -36f : -8f);
                m_SemneText[k].fontSize = da ? 37f : 31f;
            }
        }

        /// <summary>Opens the book at a bookmark (and a member of the group, or a mission), or closes it. With nothing asked for,
        /// at what is new, if there is anything.</summary>
        public void Arata(bool da, int fila = -1, Grupul.Membru pe = null, string misiune = null)
        {
            if (!da && Deschis) Noutati.Rasfoita(m_Fila);
            gameObject.SetActive(da);
            if (!da) return;
            transform.SetAsLastSibling();
            Noutati.Cauta();
            Noutati.CarteaDeschisa();
            if (fila < 0 && pe == null && misiune == null && Noutati.Unde(out int f, out var om, out var mi)) (fila, pe, misiune) = (f, om, mi);
            if (pe != null) m_Ales = pe;
            if (m_Ales == null || !Grupul.Membri.Contains(m_Ales)) m_Ales = Grupul.Membri.FirstOrDefault(x => x.fisa != null);
            m_FeteDesenate = false;
            m_PaginaJurnal = -1;
            m_Foi.Clear();          // (what was written meanwhile)
            m_EtapaCitita = null;
            m_DinCadrul = Time.frameCount;
            m_Misiunea = misiune;   // null: at the mission followed on the screen, else at the main road
            Fila(fila >= 0 ? fila : m_Fila);
        }

        void OnDisable() => Ferestre.Inchide(this);

        void Update()
        {
            MiscaFoaia(Mathf.Min(Time.unscaledDeltaTime, 0.034f));   // (the frame that wrote the new pages was a long one)
            CitesteCandEVremea();
            DeseneazaInainte();
            Tastele();
        }

        void Fila(int i)
        {
            GataFoaia();
            if (i != m_Fila && Time.frameCount != m_DinCadrul) Noutati.Rasfoita(m_Fila);   // (not the tab of the last time, when the book opens)
            m_Fila = i;
            if (i != Noutati.Jurnal) m_EtapaCitita = null;
            AsazaSemnele();
            foreach (Transform c in m_Pagina) Destroy(c.gameObject);
            switch (i)
            {
                case 0: Omul(); break;
                case 1: Abilitati(); break;
                case 2: Misiuni(); break;
                default: Jurnal(); break;
            }
            // what the page has shown is no longer new
            for (int k = 0; k < m_SemneNoi.Count; k++) m_SemneNoi[k].gameObject.SetActive(Noutati.La(k));
            ArataRasfoitul();
        }

        // ---------------------------------------------------------------- helpers

        // the book is written by hand on every page, as on Act 1's missions page (asked in the review, 25 December 2026):
        // Dancing Script for the titles, Caveat for the rest (its letters are small: 26 px reads as 18 of a printed one)
        TextMeshProUGUI Text(string s, float marime, Vector2 pos, Vector2 size, TextAlignmentOptions al, bool titlu = false)
        {
            var t = Scris(m_Pagina, s, marime, Cerneala, al, titlu);
            Ui.Pune(t.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), size, pos);
            return t;
        }

        TextMeshProUGUI Scris(Transform parinte, string s, float marime, Color cul, TextAlignmentOptions al, bool titlu = false)
        {
            var font = titlu ? FonturiActul1.Dancing : FonturiActul1.Caveat;
            var t = Ui.Text("Text", parinte, s, marime, cul, al, font != null ? font : titlu ? m_Tema.FontTitlu : m_Tema.font);
            t.richText = true;
            if (titlu) t.fontStyle = FontStyles.Bold;
            return t;
        }

        // the gold rhomb of the interface, as a small mark on the page
        Image Romb(Transform parinte, float marime, Vector2 pos)
        {
            if (m_Tema.diamant == null) return null;
            var d = Ui.Imagine("Romb", parinte, m_Tema.diamant);
            d.preserveAspect = true;
            d.raycastTarget = false;
            Ui.Pune(d.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(marime, marime), pos);
            return d;
        }

        // words one can click, underlined, darker brown under the mouse
        void Legatura(string text, Vector2 pos, float lat, Action clic, float marime = 34f)
        {
            var t = Text($"<u>{text}</u>", marime, pos, new Vector2(lat, marime * 1.35f), TextAlignmentOptions.Center);
            t.raycastTarget = true;
            var lm = LaMouse.Pe(t.gameObject);
            lm.clic = clic;
            lm.intra = () => t.color = Rosu;
            lm.iese = () => t.color = Cerneala;
        }

        // ---------------------------------------------------------------- the missions

        string m_Misiunea;   // the one open on the right page, by its id (null: the one followed on the screen, else the main road)

        // Act 1's missions page (asked by the author, 20 December 2026: "Așa vreau și aici"): on the left "Misiuni" and
        // the list, "În lucru" then "Terminate", in the book's handwriting (Dancing Script for the titles, Caveat for the
        // rest); on the right the mission picked: its title, who gave it, what it is, the steps done (✓, struck through)
        // and the one of now (▸, with its advice under it); the ones after it don't show yet. Sizes are Act 1's book's
        // (1600 wide) at this book's 1500: × 0.9375.
        const float k_K = 1500f / 1600f;
        static Color Cerneala => new Color(20f / 255f, 16f / 255f, 16f / 255f);
        static Color CernealaStinsa => new Color(90f / 255f, 74f / 255f, 58f / 255f);
        static Color CernealaMaro => new Color(90f / 255f, 62f / 255f, 34f / 255f);

        void Misiuni()
        {
            m_OrdineaMisiunilor.Clear();
            var lista = Misiunile.Incepute();
            if (lista.Count == 0) return;
            var ms = lista.FirstOrDefault(m => m.misiune.id == m_Misiunea) ?? Misiunile.Urmarita ?? Misiunile.Principala ?? lista[0];
            m_MisiuneaDeschisa = ms.misiune.id;
            float josAles = 0f;   // how far down the list the open one is

            // the left page: x 176–696 of Act 1's book; from as high as the other tabs' pages
            var st = Coloana("Lista", 176f * k_K, 76f * k_K, 520f * k_K, 830f * k_K);
            Rand(st, "Misiuni", FonturiActul1.Dancing, 76f, Cerneala, 1.1f, jos: 28f, gros: true);
            void Titlu(string titlu)
            {
                Rand(st, titlu, FonturiActul1.Dancing, 44f, new Color(58f / 255f, 42f / 255f, 26f / 255f), 1.15f, sus: 18f, jos: 0f, gros: true);
                var linie = Ui.Imagine("Linie", st.cont, null, new Color(60f / 255f, 40f / 255f, 20f / 255f, 0.35f));
                linie.raycastTarget = false;
                Ui.Pune(linie.rectTransform, Vector2.up, Vector2.up, new Vector2(st.lat, 2f), new Vector2(0f, -st.y));
                st.y += 2f + 8f * k_K;
            }
            // the main road apart from what lies beside it (asked by the author: told apart at a glance): bigger letters. The
            // rhomb before each one that goes on: a click on it turns it yellow and brings its step on the screen, another
            // takes it away (decided by the author, 27 December 2026)
            void Grupa(string titlu, List<Misiunile.Stare> l, bool terminate)
            {
                if (l.Count == 0) return;
                if (titlu != null) Rand(st, titlu, FonturiActul1.Dancing, 32f, CernealaMaro, 1.15f, sus: 6f, jos: 2f);
                foreach (var m in l)
                {
                    string id = m.misiune.id, text = terminate ? $"<s>{m.misiune.titlu}</s>" : m.misiune.titlu;
                    bool drumul = m.misiune.principala;
                    var r = RandMisiune(st, text, m == ms, terminate ? CernealaStinsa : drumul ? Cerneala : CernealaMaro, drumul && !terminate, Noutati.E(Noutati.Misiunea(id)), terminate ? null : id);
                    m_OrdineaMisiunilor.Add(id);
                    if (m == ms) josAles = st.y;
                    if (m != ms) LaMouse.Pe(r.gameObject).clic = () => { m_Misiunea = id; Fila(2); };
                }
            }
            Titlu("În lucru");
            Grupa("Drumul", lista.Where(m => !m.gata && m.misiune.principala).ToList(), false);
            Grupa("Pe lângă drum", lista.Where(m => !m.gata && !m.misiune.principala).ToList(), false);
            if (lista.Any(m => m.gata))
            {
                Titlu("Terminate");
                Grupa(null, lista.Where(m => m.gata).ToList(), true);
            }
            st.Gata();
            st.cont.anchoredPosition = new Vector2(0f, Mathf.Max(0f, josAles - st.viz.rect.height));   // (a long list: down to the open one)
            Noutati.Vazut(Noutati.Misiunea(ms.misiune.id));

            // the right page: x 850–1410 of Act 1's book
            // all of it on the page: long pages in slightly smaller letters, before they have to scroll
            foreach (float m in new[] { 1f, 0.92f, 0.84f })
            {
                var dr = Coloana("Misiunea", 850f * k_K, 76f * k_K, 560f * k_K, 810f * k_K);
                PaginaMisiunii(dr, ms, lista, m);
                if (dr.y <= dr.viz.rect.height || m < 0.85f)
                {
                    dr.Gata();
                    break;
                }
                DestroyImmediate(dr.viz.gameObject);
            }
        }

        // a title on one line, in letters as big as that allows (book px)
        float MarimeTitlu(string s, float lat)
        {
            var t = Scris(m_Pagina, s, 68f * k_K, Cerneala, TextAlignmentOptions.TopLeft, true);
            float w = t.GetPreferredValues(s, 10000f, 1000f).x;
            DestroyImmediate(t.gameObject);
            return Mathf.Clamp(68f * (lat - 4f) / Mathf.Max(1f, w), 46f, 68f);
        }

        const float k_DupaSemn = 34f * k_K;   // where a step's words begin, after its tick or its arrow: as the counsel under it (stanga: 34)

        void PaginaMisiunii(Col dr, Misiunile.Stare ms, List<Misiunile.Stare> lista, float m)
        {
            var mi = ms.misiune;
            // what kind it is, over the title: the main road with its rhomb and the chapter, or who and where
            if (mi.principala)
            {
                Romb(dr.cont, 26f, new Vector2(14f, -20f));
                Rand(dr, $"Drumul spre Altaris · {mi.dela}", FonturiActul1.Caveat, 34f, CernealaMaro, 1.2f, stanga: 34f, jos: 4f);
            }
            else Rand(dr, $"Pe lângă drum{(string.IsNullOrEmpty(mi.dela) ? "" : $" · {mi.dela}")}", FonturiActul1.Caveat, 34f, CernealaMaro, 1.2f, jos: 4f);
            Rand(dr, mi.titlu, FonturiActul1.Dancing, MarimeTitlu(mi.titlu, dr.lat), Cerneala, 1.1f, jos: 16f, gros: true);
            Rand(dr, ms.text, FonturiActul1.Caveat, 37f * m, Cerneala, 1.25f);
            dr.y += 22f * k_K;
            foreach (var p in ms.pasi)
            {
                if (p.gata) Rand(dr, $"✓<indent={k_DupaSemn:0}px><s>{p.text}</s>", FonturiActul1.Caveat, 36f * m, CernealaStinsa, 1.3f);
                else if (p.acum)
                {
                    Rand(dr, $"▸<indent={k_DupaSemn:0}px>{p.text}", FonturiActul1.Caveat, 37f * m, Cerneala, 1.25f, gros: true);
                    if (!string.IsNullOrEmpty(p.sfat)) Rand(dr, p.sfat, FonturiActul1.Caveat, 32f * Mathf.Max(m, 0.9f), CernealaMaro, 1.3f, sus: 2f, stanga: 34f);
                    if (!string.IsNullOrEmpty(p.ajutor)) Rand(dr, p.ajutor, FonturiActul1.Caveat, 32f * Mathf.Max(m, 0.9f), CernealaStinsa, 1.3f, sus: 8f, stanga: 34f);
                    if (m_PeHarta != null && LoculMisiunii.Al(ms) != null)
                        LegaturaRand(dr, "Arată pe hartă ›", 34f * Mathf.Max(m, 0.9f), 12f, 34f, () => m_PeHarta(mi.id));
                }   // (the steps after the one of now don't show yet)
            }
            if (ms.gata)
            {
                var verde = new Color(47f / 255f, 90f / 255f, 34f / 255f);
                Rand(dr, "Gata!", FonturiActul1.Dancing, 48f, verde, 1.1f, sus: 18f, gros: true);
                if (!string.IsNullOrEmpty(ms.incheiere)) Rand(dr, ms.incheiere, FonturiActul1.Caveat, 36f * m, verde, 1.25f);
            }
            if (!string.IsNullOrEmpty(ms.ramas)) Rand(dr, ms.ramas, FonturiActul1.Caveat, 34f * m, CernealaMaro, 1.25f, sus: 14f);
            if (!string.IsNullOrEmpty(ms.ales)) Rand(dr, $"<b>Ce s-a ales:</b> {ms.ales}", FonturiActul1.Caveat, 34f * m, CernealaMaro, 1.25f, sus: 10f);
        }

        // words of a column one can click: underlined, red under the mouse
        void LegaturaRand(Col c, string text, float marime, float sus, float stanga, Action clic)
        {
            var t = Rand(c, $"<u>{text}</u>", FonturiActul1.Caveat, marime, CernealaStinsa, 1.3f, sus: sus, stanga: stanga);
            t.raycastTarget = true;
            var r = t.rectTransform;
            r.sizeDelta = new Vector2(Mathf.Min(r.sizeDelta.x, t.GetPreferredValues(t.text, 10000f, 100f).x + 4f), r.sizeDelta.y);   // (only the words)
            var lm = LaMouse.Pe(t.gameObject);
            lm.clic = clic;
            lm.intra = () => t.color = Rosu;
            lm.iese = () => t.color = CernealaStinsa;
        }

        // a column of a page, written from the top down; it scrolls when it doesn't fit, beside a thin bar in the ink's colour
        // (as in Act 1)
        class Col
        {
            public RectTransform viz, cont;
            public float y, lat;

            public void Gata()
            {
                cont.sizeDelta = new Vector2(0f, y);
                if (y <= viz.rect.height + 1f) return;
                var sr = viz.gameObject.AddComponent<ScrollRect>();
                sr.horizontal = false;
                sr.movementType = ScrollRect.MovementType.Clamped;
                sr.scrollSensitivity = 30f;
                sr.viewport = viz;
                sr.content = cont;
                var bara = Ui.Imagine("Bara", viz.parent, null, Color.clear);
                Ui.Pune(bara.rectTransform, Vector2.up, Vector2.up, new Vector2(6f, viz.rect.height), viz.anchoredPosition + new Vector2(viz.rect.width + 10f, 0f));
                var maner = Ui.Imagine("Maner", bara.rectTransform, null, new Color(70f / 255f, 45f / 255f, 20f / 255f, FonturiActul1.Voal(0.5f)));
                Ui.Umple(maner.rectTransform);
                var sb = bara.gameObject.AddComponent<Scrollbar>();
                sb.transition = Selectable.Transition.None;
                sb.direction = Scrollbar.Direction.BottomToTop;
                sb.targetGraphic = maner;
                sb.handleRect = maner.rectTransform;
                sr.verticalScrollbar = sb;
            }
        }

        Col Coloana(string nume, float x, float y, float w, float h)
        {
            var viz = Ui.Nou(nume, m_Pagina);
            Ui.Pune(viz, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            viz.gameObject.AddComponent<RectMask2D>();
            var gol = viz.gameObject.AddComponent<Image>();   // takes the wheel for the scrolling
            gol.color = new Color(0f, 0f, 0f, 0f);
            var cont = Ui.Nou("Continut", viz);
            cont.anchorMin = new Vector2(0f, 1f);
            cont.anchorMax = new Vector2(1f, 1f);
            cont.pivot = new Vector2(0.5f, 1f);
            cont.anchoredPosition = Vector2.zero;
            cont.sizeDelta = Vector2.zero;
            return new Col { viz = viz, cont = cont, lat = w };
        }

        // one paragraph in Act 1's sizes (book px, × k_K) and line height (in ems); no word alone on its last row, nor a
        // number apart from what it counts
        TextMeshProUGUI Rand(Col c, string s, TMP_FontAsset f, float marime, Color cul, float linie, float sus = 0f, float jos = 0f, float stanga = 0f, bool gros = false)
        {
            marime *= k_K;
            s = Pergament.Legat(s);
            c.y += sus * k_K;
            float x = stanga * k_K, w = c.lat - x;
            var t = Ui.Text("Rand", c.cont, s, marime, cul, TextAlignmentOptions.TopLeft, f != null ? f : m_Tema.font);
            t.richText = true;
            if (gros) t.fontStyle = FontStyles.Bold;
            t.raycastTarget = false;
            Linie(t, linie);
            float h = t.GetPreferredValues(s, w, 10000f).y;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -c.y));
            c.y += h + jos * k_K;
            return t;
        }

        // a row of the list: Caveat 40/1.3, 2 × 12 px of room, rounded; lighter under the mouse, darker when picked; what is
        // new in it has the sign at its end
        RectTransform RandMisiune(Col c, string s, bool ales, Color cul, bool drumul, bool nou, string deUrmarit)
        {
            float pv = 2f * k_K, po = 12f * k_K, st = deUrmarit != null ? po + 34f : po;   // the rhomb before it
            float dr = nou ? po + 34f : po;
            var fond = Ui.Imagine("Misiune", c.cont, m_Forme.rotunjit, new Color(120f / 255f, 80f / 255f, 30f / 255f, ales ? FonturiActul1.Voal(0.22f) : 0f));
            fond.type = Image.Type.Sliced;
            fond.pixelsPerUnitMultiplier = 16f / 6f;   // a 6 px rounding
            var t = Ui.Text("Text", fond.rectTransform, s, (drumul ? 44f : 38f) * k_K, cul, TextAlignmentOptions.TopLeft, FonturiActul1.Caveat != null ? FonturiActul1.Caveat : m_Tema.font);
            t.richText = true;
            t.raycastTarget = false;
            if (drumul) t.fontStyle = FontStyles.Bold;
            Linie(t, 1.3f);
            float h = t.GetPreferredValues(s, c.lat - st - dr, 10000f).y;
            Ui.Pune(fond.rectTransform, Vector2.up, Vector2.up, new Vector2(c.lat, h + 2f * pv), new Vector2(0f, -c.y));
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(c.lat - st - dr, h), new Vector2(st, -pv));
            if (deUrmarit != null) RombDeUrmarit(fond.rectTransform, deUrmarit, new Vector2(po + 13f, -pv - (drumul ? 27f : 23f)));
            if (nou) SemnNou.Pune(fond.transform, m_Tema, 28f, Vector2.one, new Vector2(-po - 14f, -pv - (drumul ? 27f : 23f)));
            var lm = LaMouse.Pe(fond.gameObject);
            lm.intra = () => { if (!ales) fond.color = new Color(120f / 255f, 80f / 255f, 30f / 255f, FonturiActul1.Voal(0.12f)); };
            lm.iese = () => { if (!ales) fond.color = new Color(120f / 255f, 80f / 255f, 30f / 255f, 0f); };
            c.y += h + 2f * pv;
            return fond.rectTransform;
        }

        // the rhomb before a mission: yellow while its step is on the screen
        void RombDeUrmarit(RectTransform rand, string id, Vector2 poz)
        {
            bool urmarita = Misiunile.Urmarita?.misiune.id == id;
            var loc = Ui.Imagine("Romb " + id, rand, null, Color.clear);   // (easier to press than the small picture)
            Ui.Pune(loc.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(44f, 46f), poz);
            var mijloc = new Vector2(22f, -23f);
            if (urmarita)
            {
                var lumina = Ui.Imagine("Lumina", loc.rectTransform, Pergament.Forme.pata, new Color(1f, 0.74f, 0.12f, 0.75f));
                lumina.raycastTarget = false;
                Ui.Pune(lumina.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(60f, 60f), mijloc);
            }
            Romb(loc.rectTransform, urmarita ? 32f : 28f, mijloc);
            if (urmarita)
            {
                var galben = Ui.Imagine("Galben", loc.rectTransform, null, new Color(1f, 0.83f, 0.18f));
                galben.raycastTarget = false;
                Ui.Pune(galben.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(12.5f, 12.5f), mijloc);
                galben.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
            LaMouse.Buton(loc.gameObject, 1.18f).clic = () =>
            {
                Misiunile.Urmareste(id);
                m_Misiunea = m_MisiuneaDeschisa;   // (the page open at the right stays)
                Fila(Noutati.Misiuni);
            };
        }

        // CSS's line-height (in ems) on a text: TMP adds its lineSpacing (1/100 em) to the font's own line
        static void Linie(TextMeshProUGUI t, float em)
        {
            var fi = t.font != null ? t.font.faceInfo : default;
            float natural = fi.pointSize > 0 ? fi.lineHeight / fi.pointSize : 1.2f;
            t.lineSpacing = (em - natural) * 100f;
        }
    }
}
