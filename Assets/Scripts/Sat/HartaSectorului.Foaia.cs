using System;
using System.Collections;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road sheet (accepted by the author, 23 December 2026; made plainer by them on the 28th): what the player reads of a place
    /// before setting out, on one parchment sheet always in the same spot, at the bottom left of the map, where there are only
    /// fields. On its left the place: its painting, its name, what is written about it. On its right the way there: how long it
    /// takes, and the road by its nights with what each of them asks for (<see cref="BandaZilelor"/>). To a place beyond the garrison's
    /// bridge, the two ways one under the other, drawn at one scale, each with its own button. No hour of arrival, no days of the
    /// convoy, no list of the places on the way, no keys: decided by the author. It closes with the X on its corner, a click beside
    /// it, Esc or the right button; another place clicked while it is open only changes what is written.
    /// </summary>
    public partial class HartaSectorului
    {
        const float k_LatFoaie = 1288f, k_InaltFoaie = 276f;
        // the sheet's left edge and its bottom, in the picture's pixels
        const float k_FoaieX = 24f, k_FoaieJos = 1066f;
        // where its two halves are: one way, or two
        const float k_Text = 352f, k_LatText = 380f, k_Drum = 772f, k_LatDrum = 478f;
        const float k_Randuri = 356f, k_LatRanduri = 898f, k_InaltRand = 99f, k_SusFoaie = 36f;

        RectTransform m_Card, m_Unul, m_Doua, m_CardRama;
        CanvasGroup m_CardGrup;
        Image m_CardImagine, m_Voal;
        TextMeshProUGUI m_CardTitlu, m_CardText, m_CardDrum, m_CardTimp, m_FaraDrum;
        RectTransform m_BtnPorneste, m_BtnOcolis;
        TextMeshProUGUI m_BtnPornesteText;
        BandaZilelor m_Banda;
        Plan m_Plan, m_Arata;
        Loc m_CardLoc;
        float m_CardApare = 1f;

        // one of the two ways to a place beyond the garrison's bridge
        class RandDrum
        {
            public RectTransform cutie, buton;
            public Image chenar;
            public TextMeshProUGUI nume, timp, butonText;
            public BandaZilelor banda;
            public Plan plan;      // the way it lights on the map under the mouse
            public Action clic;
        }

        readonly RandDrum[] m_Drumuri = new RandDrum[2];

        /// <summary>How many eat on the way: the rations are counted for them.</summary>
        static int Oameni => Grupul.LaDrum;

        static BandaZilelor.Marimi PeUna => new BandaZilelor.Marimi { drum = 12f, unda = 5f, cort = 46f, litera = 17f, provizii = 31f };
        static BandaZilelor.Marimi PeDoua => new BandaZilelor.Marimi { drum = 9f, unda = 2.5f, cort = 32f, litera = 14.5f, provizii = 23f };

        // ---------------------------------------------------------------- building it

        void CardGol()
        {
            // the map a little darker under it, so that the sheet and the way stand out (past the layer's edges too: on a
            // screen wider than 16:9 the picture goes on at its sides)
            m_Voal = Ui.Imagine("Voalul hartii", m_Strat, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(0.16f)));
            m_Voal.raycastTarget = false;
            Ui.Umple(m_Voal.rectTransform, -1920f, -1080f);
            m_Voal.transform.SetAsFirstSibling();
            m_Voal.gameObject.SetActive(false);

            m_Card = Pergament.Foaie("Cardul locului", m_Fise).rectTransform;
            m_CardGrup = m_Card.gameObject.AddComponent<CanvasGroup>();
            Ui.Pune(m_Card, new Vector2(0.5f, 0.5f), Vector2.up, new Vector2(k_LatFoaie, k_InaltFoaie), Vector2.zero);

            // the place (its painting is cut to the room it has, its middle in sight)
            m_CardRama = Ui.Nou("Rama imaginii", m_Card);
            m_CardRama.gameObject.AddComponent<RectMask2D>();
            m_CardImagine = Ui.Imagine("Imagine", m_CardRama, null);
            m_CardImagine.raycastTarget = false;
            m_CardChenar = Pergament.Chenar(m_Card, new Color(0.3f, 0.18f, 0.08f)).rectTransform;
            m_CardTitlu = Scris("Titlu", 30f, Pergament.Maro, Pergament.Litera.Groasa, m_Card);
            Pergament.Incape(m_CardTitlu, 18f, true);
            m_CardText = Scris("Text", 18f, Pergament.Maro, Pergament.Litera.Dreapta, m_Card);

            UnulGol();
            DoiGol();

            m_BtnPorneste = Buton(m_Card, "Pornește", out m_BtnPornesteText, () => Porneste());
            // on the card of the garrison's bridge: the place beyond it, with its two ways (decided by the author)
            m_BtnOcolis = Buton(m_Card, "Pe ocoliș", out _, () =>
            {
                var b = m_CardLoc != null ? BarieraLa(m_CardLoc) : null;
                var spre = b != null ? Gaseste(b.ocolis) : null;
                if (spre != null) ArataCardul(spre);
            });
            ButonX.Pe(m_Card, m_Tema, 50f, new Vector2(15f, 15f), () => InchideCardul());
            m_Card.gameObject.SetActive(false);
        }

        RectTransform m_CardChenar;

        TextMeshProUGUI Scris(string nume, float marime, Color c, Pergament.Litera fel, Transform p) =>
            Pergament.Scrie(p, m_Tema, nume, "", marime, c, fel, 0f, 0f, 100f, 20f);

        // a button of the sheet, one that sets the group going: the leather strap (Benzi)
        RectTransform Buton(Transform parinte, string text, out TextMeshProUGUI t, Action clic)
        {
            var b = Benzi.Buton(Benzi.Fel.Fapta, parinte, m_Tema, text, clic, litera: 20f, literaMin: 14f, multiplicator: Benzi.MultiplicatorMic, margine: 24f);
            t = b.text;
            return b.rt;
        }

        // one way: from where, how long, and its road
        void UnulGol()
        {
            m_Unul = Ui.Nou("Drumul", m_Card);
            Ui.Pune(m_Unul, Vector2.up, Vector2.up, new Vector2(k_LatDrum, k_InaltFoaie), new Vector2(k_Drum, 0f));
            Pergament.Linie(m_Unul, -20f, 40f, 1.5f, k_InaltFoaie - 80f);
            m_CardDrum = Pergament.Scrie(m_Unul, m_Tema, "Drumul din", "", 17f, Pergament.MaroStins, Pergament.Litera.Groasa, 0f, k_SusFoaie + 4f, k_LatDrum, 24f, TextAlignmentOptions.MidlineLeft);
            Pergament.Incape(m_CardDrum, 14f, true);
            m_CardTimp = Pergament.Scrie(m_Unul, m_Tema, "Timp", "", 25f, Pergament.Maro, Pergament.Litera.Groasa, 0f, k_SusFoaie - 1f, k_LatDrum, 32f, TextAlignmentOptions.MidlineRight);
            m_CardTimp.textWrappingMode = TextWrappingModes.NoWrap;
            m_Banda = BandaZilelor.Creeaza(m_Unul, m_Tema);
            Ui.Pune(m_Banda.Rt, Vector2.up, new Vector2(0f, 0.5f), new Vector2(k_LatDrum, 12f), new Vector2(8f, -121f));
            m_FaraDrum = Pergament.Scrie(m_Unul, m_Tema, "Fara drum", "Nu e drum până acolo.", 18f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 88f, k_LatDrum, 26f);
        }

        // two ways, one under the other (asked by the author): each with its road, how long it takes, its own button; the two roads at
        // one scale, so that the longer one is seen as such
        void DoiGol()
        {
            m_Doua = Ui.Nou("Cele doua drumuri", m_Card);
            Ui.Pune(m_Doua, Vector2.up, Vector2.up, new Vector2(k_LatRanduri, k_InaltFoaie), new Vector2(k_Randuri, 0f));
            for (int i = 0; i < m_Drumuri.Length; i++)
            {
                int care = i;
                var r = new RandDrum();
                var cutie = Pergament.Cutie("Drum", m_Doua, 0f, k_SusFoaie + i * (k_InaltRand + 6f), k_LatRanduri, k_InaltRand);
                r.cutie = cutie.rectTransform;
                r.chenar = Pergament.Chenar(r.cutie, Pergament.Aur);
                r.nume = Pergament.Scrie(r.cutie, m_Tema, "Nume", "", 23f, Pergament.Maro, Pergament.Litera.Groasa, 18f, 0f, k_XBanda - 30f, k_InaltRand, TextAlignmentOptions.MidlineLeft);
                r.nume.textWrappingMode = TextWrappingModes.NoWrap;
                r.banda = BandaZilelor.Creeaza(r.cutie, m_Tema);
                Ui.Pune(r.banda.Rt, Vector2.up, new Vector2(0f, 0.5f), new Vector2(k_LatBanda, 9f), new Vector2(k_XBanda, -43f));
                r.timp = Pergament.Scrie(r.cutie, m_Tema, "Timp", "", 23f, Pergament.Maro, Pergament.Litera.Groasa, k_XTimp, 0f, k_XButon - k_XTimp - 10f, k_InaltRand, TextAlignmentOptions.MidlineLeft);
                r.timp.textWrappingMode = TextWrappingModes.NoWrap;
                r.buton = Buton(r.cutie, "Pornește", out r.butonText, () => r.clic?.Invoke());
                Ui.Pune(r.buton, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(k_LatRanduri - k_XButon - 14f, 48f), new Vector2(-14f, 0f));
                // the row under the mouse lights its way on the map
                var lm = LaMouse.Pe(cutie.gameObject);
                lm.intra += () => Aprinde(care);
                lm.iese += () => Aprinde(-1);
                m_Drumuri[i] = r;
            }
        }

        // the columns of the two ways
        const float k_XBanda = 146f, k_LatBanda = 344f, k_XTimp = 570f, k_XButon = 676f;

        // ---------------------------------------------------------------- a place on it

        /// <summary>A click on a place: going in where the group is, else the way there.</summary>
        public void Clic(TintaSat t)
        {
            if (t != null) Clic(Gaseste(t.loc));
        }

        void Clic(Loc l)
        {
            if (InMers || l == null || PanouEveniment.Deschis) return;
            if (l == Aici && BarieraLa(l) != null)
            {
                InchideCardul();
                StartCoroutine(LaBariera(BarieraLa(l)));
                return;
            }
            if (l == Aici)
            {
                InchideCardul();
                if (string.IsNullOrEmpty(l.vedere)) StartCoroutine(PopasLaLoc(l));
                else SatNavigare.Instanta.Mergi(l.vedere, false);   // (the map was only looked at: every look at it took a quarter of an hour, and nothing said so)
                return;
            }
            ArataCardul(l);
        }

        /// <summary>A click on the map beside every place: the open sheet closes.</summary>
        public void ClicAlaturi()
        {
            if (!InMers) InchideCardul();
        }

        // Where the group stands, with no house to take it in and nothing (more) to happen: the place's painting and a few words of what
        // is written about it (decided by the author, 28 December 2026: the rest is theirs to decide). The night can be spent there; where
        // to next is chosen on the map.
        IEnumerator PopasLaLoc(Loc l)
        {
            string teren = TerenulLocului(l);
            var e = new Calatoria.Eveniment { id = "oprire", titlu = l.nume, text = Pergament.Legat(PeScurt(Descriere(l))) };
            e.optiuni.Add(new Calatoria.Optiune { text = "(Facem tabără aici.)", efecte = k_TabaraLaPod, pret = PretTabara(teren) });
            e.optiuni.Add(new Calatoria.Optiune { text = "(Mergem mai departe.)", pret = "alegi pe hartă" });
            var pan = PanouEveniment.Arata(m_Fise, m_Tema, e, false, true, Imaginea(l));
            while (!pan.Gata) yield return null;
            bool tabara = pan.Aleasa?.efecte == k_TabaraLaPod;
            pan.gameObject.SetActive(false);   // (closed from this very moment, not from the frame's end)
            Destroy(pan.gameObject);
            if (tabara) yield return TabaraLaLoc(teren, l.nod);
        }

        // the land a camp made at a place stands on: the bridge's own, else that of the road that comes there
        string TerenulLocului(Loc l) => bariere.Find(b => b.loc == l.id)?.teren ?? drumuri.Find(d => d.de == l.nod || d.spre == l.nod)?.teren;

        // the first of a text's sentences, or two when the first says too little by itself
        static string PeScurt(string s)
        {
            int i = -1;
            do i = s.IndexOf(". ", i + 1, StringComparison.Ordinal);
            while (i >= 0 && i < 40);
            return i < 0 ? s : s.Substring(0, i + 1);
        }

        /// <summary>The sheet of a place: what is written about it and the way there.</summary>
        void ArataCardul(Loc l)
        {
            m_CardLoc = l;
            SatNavigare.Instanta.interfata?.Fisa(null, null);
            if (!m_Card.gameObject.activeSelf)
            {
                m_CardApare = 0f;
                m_CardGrup.alpha = 0f;
            }
            m_Card.gameObject.SetActive(true);   // (first: a hidden text is measured wrong)
            Ferestre.Deschide(m_Card, Ferestre.Fel.Foaie);
            m_Card.SetAsLastSibling();
            m_Voal.gameObject.SetActive(true);
            AseazaFoaia();
            ScrieFoaia();
        }

        // everything on it, as things are now: where the evening finds them goes by the hour, what each night has by the backpack
        void ScrieFoaia()
        {
            var l = m_CardLoc;
            m_CardCu = CuCe;
            m_Arata = Planifica(l, null, true);
            var bariera = BarieraLa(l);
            bool dincolo = bariera != null && DeDincolo(bariera);   // the garrison's bridge, seen from the hamlet's side
            // a place beyond the garrison's bridge: both ways there. From the hamlet's side there is only the detour (the
            // bridge is gone to, and fought for, on the bank the garrison faces)
            var ocolita = bariera == null && m_Arata != null ? OcolesteBariera(l) : null;
            var prin = ocolita != null && !DeDincolo(ocolita) ? Planifica(l, ocolita, true) : null;
            if (m_Arata != null)
            {
                DrumulPrivit = (l.nume, (prin ?? m_Arata).Nopti, prin != null ? m_Arata.Nopti : 0);
                DambPeDrum = ((prin ?? m_Arata).RatiiDamb(), prin != null ? m_Arata.RatiiDamb() : 0);
            }
            m_Unul.gameObject.SetActive(prin == null);
            m_Doua.gameObject.SetActive(prin != null);

            // what stands in the way, after what is written about the place
            string inPlus = (dincolo ? Pergament.In(Pergament.Rosu, " De pe partea aceasta nu se poate trece: la pod se ajunge doar pe ocoliș, pe malul celălalt.") : "")
                + (bariera != null && !dincolo && Povestea.Are(TextePod.SemnBariera) ? Pergament.In(Pergament.Rosu, " " + TextePod.CardRupta) : "");
            ScrieLocul(l, inPlus, prin != null);
            if (prin != null) DouaDrumuri(l, ocolita, prin);
            else UnDrum(l, bariera, dincolo, ocolita != null);
        }

        // at the bottom left of the picture, kept on the canvas
        void AseazaFoaia()
        {
            var r = m_Panza.rect;
            var colt = PeEcran(new Vector2(k_FoaieX, k_FoaieJos - k_InaltFoaie));
            m_Card.anchoredPosition = new Vector2(Mathf.Clamp(colt.x, r.xMin + 8f, Mathf.Max(r.xMin + 8f, r.xMax - 8f - k_LatFoaie)),
                                                  Mathf.Clamp(colt.y, r.yMin + 8f + k_InaltFoaie, r.yMax - 8f));
        }

        // the sheet's left: the painting, the name, what is written about it (that a mission leads there, the "!" over the place says).
        // Beside two ways the painting is over the name, cut lower
        void ScrieLocul(Loc l, string inPlus, bool ingust)
        {
            float x = Pergament.Margine + 2f, sus = k_SusFoaie + 2f, jos = k_InaltFoaie - k_SusFoaie;
            float w = 292f, h = !ingust ? Mathf.Round(w * 9f / 16f) + 20f : 100f;
            m_CardImagine.sprite = Imaginea(l);
            bool are = m_CardImagine.sprite != null;
            m_CardRama.gameObject.SetActive(are);
            m_CardChenar.gameObject.SetActive(are);
            Ui.Pune(m_CardRama, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -sus));
            Ui.Pune(m_CardChenar, Vector2.up, Vector2.up, new Vector2(w + 6f, h + 6f), new Vector2(x - 3f, -sus + 3f));
            if (are)
            {
                var m = m_CardImagine.sprite.rect.size;
                float k = Mathf.Max(w / m.x, h / m.y);
                Ui.Pune(m_CardImagine.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), m * k, Vector2.zero);
            }

            float xt = ingust ? x : k_Text, yt = ingust ? sus + h + 7f : sus - 5f, lt = ingust ? w : k_LatText;
            m_CardTitlu.text = l.nume;
            Ui.Pune(m_CardTitlu.rectTransform, Vector2.up, Vector2.up, new Vector2(lt, 37f), new Vector2(xt, -yt));
            yt += ingust ? 37f : 46f;

            m_CardText.fontSize = ingust ? 16f : 18f;
            m_CardText.text = CatIncape(m_CardText, Descriere(l), inPlus, lt, jos - yt);
            Ui.Pune(m_CardText.rectTransform, Vector2.up, Vector2.up, new Vector2(lt, jos - yt + 4f), new Vector2(xt, -yt));
        }

        // The whole of a text if it has room, set a little smaller if need be (not under 14.5); else as many of its
        // sentences as have. What was added to it (why the way is closed) always stays.
        static string CatIncape(TextMeshProUGUI t, string text, string inPlus, float lat, float inalt)
        {
            float mare = t.fontSize;
            for (float m = mare; m >= 14.5f; m -= 0.5f)
            {
                t.fontSize = m;
                if (t.GetPreferredValues(Pergament.Legat(text + inPlus), lat, 1000f).y <= inalt + 2f) return Pergament.Legat(text + inPlus);
            }
            string s = text;
            while (true)
            {
                int i = s.TrimEnd('.', ' ').LastIndexOf(". ", StringComparison.Ordinal);
                if (i < 0) return Pergament.Legat(s + inPlus);
                s = s.Substring(0, i + 1);
                if (t.GetPreferredValues(Pergament.Legat(s + inPlus), lat, 1000f).y <= inalt + 2f) return Pergament.Legat(s + inPlus);
            }
        }

        // ---------------------------------------------------------------- one way

        void UnDrum(Loc l, Bariera bariera, bool dincolo, bool ocoleste)
        {
            var p = m_Arata;
            var aici = Aici;
            m_FaraDrum.gameObject.SetActive(p == null);
            m_CardDrum.gameObject.SetActive(p != null);
            m_CardTimp.gameObject.SetActive(p != null);
            m_Banda.gameObject.SetActive(p != null);
            if (p != null)
            {
                string calare = Animale.Calare ? ", călare" : "";
                m_CardTimp.text = Durata(p.sosire - p.pornire);
                float latDrum = k_LatDrum - m_CardTimp.GetPreferredValues(m_CardTimp.text, 1000f, 40f).x - 16f;
                m_CardDrum.rectTransform.sizeDelta = new Vector2(latDrum, 24f);
                m_CardDrum.text = (m_Oprit ? "Drumul de aici" : $"Drumul {(string.IsNullOrEmpty(aici.vedere) ? "de la" : "din")} {aici.FaraArticol}") + calare;
                if (m_CardDrum.GetPreferredValues($"<size=14>{m_CardDrum.text}</size>", 1000f, 24f).x > latDrum) m_CardDrum.text = "Drumul de aici" + calare;   // (a name too long)
                m_Banda.Arata(p, (k_LatDrum - 100f) / p.oreMers, PeUna, p.fel == "pod" ? p.oreMers : -1f);
            }
            float x = k_LatFoaie - Pergament.Margine, y = k_InaltFoaie - 32f;
            m_BtnPornesteText.text = bariera != null ? "Mergi la pod" : ocoleste ? "Ocolește podul" : "Pornește";
            x = PuneButon(m_BtnPorneste, p != null, x, y, ocoleste ? 216f : 190f, 46f);
            // (from the hamlet's side the place beyond is where the group already is: no two ways to show)
            PuneButon(m_BtnOcolis, bariera != null && !dincolo && Gaseste(bariera.ocolis) != null, x - 4f, y, 166f, 46f);
            ArataCalea(p, false);
        }

        // a button by its bottom right corner on the sheet; returns where the next one, at its left, ends
        static float PuneButon(RectTransform b, bool este, float x, float y, float w, float h)
        {
            b.gameObject.SetActive(este);
            if (!este) return x;
            Ui.Pune(b, Vector2.up, new Vector2(1f, 0f), new Vector2(w, h), new Vector2(x, -y));
            return x - w - 6f;
        }

        /// <summary>A day said shortly, for a narrow place: "azi", "mâine", "25 Brumărel".</summary>
        public static string ZiuaScurta(float t, float acum)
        {
            int z = 1 + Mathf.FloorToInt(t / 24f), azi = 1 + Mathf.FloorToInt(acum / 24f);
            if (z == azi) return "azi";
            if (z == azi + 1) return "mâine";
            var d = Calendar.Data(z);
            return $"{d.zi} {d.luna}";
        }

        // ---------------------------------------------------------------- the two ways, on one sheet

        // A place beyond the garrison's bridge (the hamlet): the two ways there, "Pe la pod" and "Pe ocoliș", one under
        // the other with their nights at one scale (decided by the author: the two ways face to face). Both stay in sight on the
        // map, the one of the row under the mouse brighter. The detour goes straight there, past every place on it.
        void DouaDrumuri(Loc l, Bariera b, Plan prin)
        {
            m_BtnPorneste.gameObject.SetActive(false);
            m_BtnOcolis.gameObject.SetActive(false);
            var pod = Gaseste(b.loc);
            bool laPod = pod != null && pod == Aici;   // at the bridge itself: the way through is the piece it holds
            var ocol = m_Arata;
            float peOra = (k_LatBanda - 4f) / Mathf.Max(prin.oreMers, ocol.oreMers);
            PuneDrum(0, "Pe la pod", prin, laPod ? "La garnizoană" : "Mergi la pod",
                     laPod ? (Action)(() => { InchideCardul(); StartCoroutine(LaBariera(b)); }) : () => PornesteLa(pod), peOra, OreLa(prin, PozNod(b.nod)));
            PuneDrum(1, "Pe ocoliș", ocol, "Ocolește podul", () => PornesteLa(l), peOra, -1f);
            Aprinde(m_Aprins);
        }

        // at how many hours of walking a way passes a point of the map (below 0: it doesn't)
        static float OreLa(Plan p, Vector2 poz)
        {
            for (int i = 0; i < p.puncte.Count && i < p.ore.Count; i++)
                if (Vector2.Distance(p.puncte[i], poz) < 1f) return p.ore[i];
            return -1f;
        }

        // one of the two ways: each thing in its column (how long, in two rows: the days, then the hours over them)
        void PuneDrum(int i, string nume, Plan p, string buton, Action clic, float peOra, float oreSabii)
        {
            var r = m_Drumuri[i];
            r.plan = p;
            r.clic = clic;
            r.nume.text = nume;
            r.banda.Arata(p, peOra, PeDoua, oreSabii);
            string tine = Durata(p.sosire - p.pornire);
            int si = tine.IndexOf(" și ", StringComparison.Ordinal);
            r.timp.text = si < 0 ? tine : $"{tine.Substring(0, si)}\n<size=17>{tine.Substring(si + 1)}</size>";
            r.butonText.text = buton;
        }

        // on the sheet with two ways: both drawn on the map, the one of the row under the mouse brighter (-1 = neither)
        void Aprinde(int care)
        {
            // (the row's "the mouse left" also comes when the whole map goes: nothing to draw on any more)
            if (InMers || m_Strat == null || !m_Strat.gameObject.activeInHierarchy || !m_Doua.gameObject.activeInHierarchy) return;
            m_Aprins = care;
            var a = m_Drumuri[care == 1 ? 1 : 0].plan;
            var b = m_Drumuri[care == 1 ? 0 : 1].plan;
            ArataCalea(a, care >= 0, b, care >= 0 ? 0.45f : 1f);
            for (int i = 0; i < m_Drumuri.Length; i++)
                m_Drumuri[i].chenar.color = new Color(Pergament.Aur.r, Pergament.Aur.g, Pergament.Aur.b, i == care ? 1f : 0.35f);
        }

        int m_Aprins = -1;

        Vector2 PeEcran(Vector2 px) => m_Strat.anchoredPosition + new Vector2(px.x, -px.y) * m_Strat.localScale.x;

        /// <summary>Closes the sheet, if it is open (the X, a click beside it, Esc, the right button).</summary>
        public bool InchideCardul()
        {
            if (m_Card == null || !m_Card.gameObject.activeSelf) return false;
            m_Card.gameObject.SetActive(false);
            m_Aprins = -1;
            Ferestre.Inchide(m_Card);
            m_Voal.gameObject.SetActive(false);
            if (m_Oprit) ArataCalea(Calatoria.Plan, true);   // held on the road: the way it is on again
            else if (!Merge) ArataCalea(null, false);
            return true;
        }

        // what it was written with: the backpack, those who eat, and the hour, for where the evening finds them goes by it
        (int ratii, int deFacut, int lemne, int oameni, int minutul) m_CardCu;

        static (int, int, int, int, int) CuCe => (Grupul.Ratii, Ratia.CateSePot, Grupul.Lemne, Grupul.LaDrum, Mathf.FloorToInt((Momentul != null ? Momentul.OraTotala : 9f) * 60f));

        // Rations made since the sheet was written, in the backpack opened over it (counted as that closes) or from the question at
        // departure (acum: at once), or hours that pass while it is open: it is written again, and the tents move
        void FoaiaDinNou(bool acum)
        {
            if ((acum || !InterfataSat.FereastraDeschisa) && m_CardLoc != null && m_Card.gameObject.activeSelf && m_CardCu != CuCe) ScrieFoaia();
        }

        // the sheet comes up softly; Enter sets out, 1 and 2 choose between the two ways (Esc closes it: SatNavigare)
        void FoaiaLaZi()
        {
            if (m_Card == null || !m_Card.gameObject.activeSelf) return;
            FoaiaDinNou(false);
            if (m_CardApare < 1f)
            {
                m_CardApare = Mathf.Min(1f, m_CardApare + Time.unscaledDeltaTime / 0.18f);
                m_CardGrup.alpha = m_CardApare;
            }
            AseazaFoaia();
            var k = Keyboard.current;
            if (k == null || InMers || !Ferestre.Aude(m_Card) || Ferestre.PreaDevreme) return;
            bool enter = k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
            if (!m_Doua.gameObject.activeSelf)
            {
                if (enter && m_BtnPorneste.gameObject.activeSelf) Porneste();
                return;
            }
            int care = k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame ? 0
                : k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame ? 1 : enter ? m_Aprins : -1;
            if (care >= 0) m_Drumuri[care].clic?.Invoke();
        }
    }
}
