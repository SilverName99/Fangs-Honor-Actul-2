using System;
using System.Collections;
using System.Collections.Generic;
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
    /// The road sheet (accepted by the author, 23 December 2026; the study's Î1 and Î2): what the player reads of a place
    /// before setting out, on one parchment sheet always in the same spot, at the bottom left of the map, where there are
    /// only fields. On its left the place: its painting, what it is, what is written about it. On its right the way
    /// there, by its days, and what it costs, always in the same order: the time, the nights, the rations, the wood, the
    /// days the convoy still has then. To a place beyond the garrison's bridge, the two ways one under the other, drawn
    /// at one scale, each with its own button. Another place clicked while it is open only changes what is written.
    /// </summary>
    public partial class HartaSectorului
    {
        const float k_LatFoaie = 1288f, k_InaltFoaie = 268f;
        // the sheet's left edge and its bottom, in the picture's pixels
        const float k_FoaieX = 24f, k_FoaieJos = 1066f;
        // where its two halves are: one way, or two
        const float k_Text = 352f, k_LatText = 392f, k_Drum = 776f, k_LatDrum = 476f;
        const float k_Randuri = 358f, k_LatRanduri = 894f, k_InaltRand = 71f;

        RectTransform m_Card, m_Unul, m_Doua, m_Legenda1, m_Legenda2;
        CanvasGroup m_CardGrup;
        Image m_CardImagine, m_Voal;
        TextMeshProUGUI m_CardTitlu, m_CardFel, m_CardText, m_CardJos, m_CardDrum, m_CardNota, m_CardTaste, m_FaraDrum;
        RectTransform m_CardMisiune;
        TextMeshProUGUI m_CardMisiuneText;
        RectTransform m_BtnPorneste, m_BtnInchide, m_BtnOcolis;
        TextMeshProUGUI m_BtnPornesteText;
        BandaZilelor m_Banda;
        Plan m_Plan, m_Arata;
        Loc m_CardLoc;
        int m_CardCadru;       // the frame it was opened in: the key that opened it is not one of its own
        float m_CardApare = 1f;

        // one of the numbers of a way: what it is, how much, what goes with it
        class Casuta
        {
            public TextMeshProUGUI valoare, jos;
        }

        // (no box for the nights: the band over them has a tent for each)
        static readonly (string cap, float x, float lat)[] k_Casute =
        {
            ("TIMP", 0f, 160f), ("NOPȚI", 0f, 0f), ("RAȚII", 160f, 112f), ("LEMNE", 272f, 68f), ("CONVOIUL", 340f, 136f),
        };
        readonly Casuta[] m_Casute = new Casuta[k_Casute.Length];

        // one of the two ways to a place beyond the garrison's bridge
        class RandDrum
        {
            public RectTransform cutie, buton;
            public Image chenar;
            public TextMeshProUGUI nume, pericol, timp, nopti, butonText;
            public string tot;     // what the row does not say: on the card over the sheet, under the mouse
            public BandaZilelor banda;
            public Plan plan;      // the way it lights on the map under the mouse
            public Action clic;
        }

        readonly RandDrum[] m_Drumuri = new RandDrum[2];

        /// <summary>How many eat on the way: the rations are counted for them.</summary>
        static int Oameni => Grupul.LaDrum;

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

            // the place
            m_CardImagine = Ui.Imagine("Imagine", m_Card, null);
            m_CardImagine.raycastTarget = false;
            Pergament.Chenar(m_CardImagine.transform, new Color(0.3f, 0.18f, 0.08f), 3f);
            m_CardTitlu = Scris("Titlu", 28f, Pergament.Maro, Pergament.Litera.Groasa, m_Card);
            Pergament.Incape(m_CardTitlu, 18f, true);
            m_CardFel = Scris("Fel", 16f, Pergament.MaroStins, Pergament.Litera.Inclinata, m_Card);
            m_CardText = Scris("Text", 16.5f, Pergament.Maro, Pergament.Litera.Dreapta, m_Card);
            m_CardJos = Scris("Pe drum", 15f, Pergament.MaroStins, Pergament.Litera.Inclinata, m_Card);
            m_CardJos.alignment = TextAlignmentOptions.BottomLeft;
            Pergament.Incape(m_CardJos, 14f);
            m_CardMisiune = Ui.Nou("Misiunea", m_Card);
            var semn = Pergament.SemnMisiune(m_CardMisiune, m_Tema, 22f);
            Ui.Pune(semn.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(22f, 22f), Vector2.zero);
            m_CardMisiuneText = Pergament.Scrie(m_CardMisiune, m_Tema, "Text", "", 15f, Pergament.Maro, Pergament.Litera.Groasa, 30f, 0f, 100f, 22f, TextAlignmentOptions.MidlineLeft);
            Pergament.Incape(m_CardMisiuneText, 14f);

            UnulGol();
            DoiGol();

            m_BtnPorneste = Buton(m_Card, "Pornește", out m_BtnPornesteText, () => Porneste());
            m_BtnInchide = Buton(m_Card, "Închide", out _, () => InchideCardul(), Benzi.Fel.Inchide);
            // on the card of the garrison's bridge: the place beyond it, with its two ways (decided by the author)
            m_BtnOcolis = Buton(m_Card, "Pe ocoliș", out _, () =>
            {
                var b = m_CardLoc != null ? BarieraLa(m_CardLoc) : null;
                var spre = b != null ? Gaseste(b.ocolis) : null;
                if (spre != null) ArataCardul(spre);
            });
            m_Card.gameObject.SetActive(false);
        }

        TextMeshProUGUI Scris(string nume, float marime, Color c, Pergament.Litera fel, Transform p) =>
            Pergament.Scrie(p, m_Tema, nume, "", marime, c, fel, 0f, 0f, 100f, 20f);

        // a button of the sheet: one that sets the group going on the leather strap, "Închide" on Act 1's wooden
        // plaque, as "Înapoi" (Benzi)
        RectTransform Buton(Transform parinte, string text, out TextMeshProUGUI t, Action clic, Benzi.Fel fel = Benzi.Fel.Fapta)
        {
            var b = Benzi.Buton(fel, parinte, m_Tema, text, clic, litera: 19f, literaMin: 14f, multiplicator: Benzi.MultiplicatorMic, margine: 24f);
            t = b.text;
            return b.rt;
        }

        // one way: its days, and its numbers
        void UnulGol()
        {
            m_Unul = Ui.Nou("Drumul", m_Card);
            Ui.Pune(m_Unul, Vector2.up, Vector2.up, new Vector2(k_LatDrum, k_InaltFoaie), new Vector2(k_Drum, 0f));
            Pergament.Linie(m_Unul, -18f, 40f, 1.5f, k_InaltFoaie - 80f);
            m_CardDrum = Pergament.Scrie(m_Unul, m_Tema, "Drumul din", "", 17f, Pergament.Maro, Pergament.Litera.Groasa, 0f, 34f, k_LatDrum, 24f, TextAlignmentOptions.MidlineLeft);
            Pergament.Incape(m_CardDrum, 14f, true);
            m_Legenda1 = Ui.Nou("Terenuri", m_Unul);
            Ui.Pune(m_Legenda1, Vector2.up, Vector2.up, new Vector2(k_LatDrum, 20f), Vector2.zero);
            m_Banda = BandaZilelor.Creeaza(m_Unul, m_Tema);
            Ui.Pune(m_Banda.Rt, Vector2.up, Vector2.up, new Vector2(k_LatDrum, 24f), new Vector2(0f, -88f));
            for (int i = 0; i < k_Casute.Length; i++)
            {
                var (cap, x, lat) = k_Casute[i];
                if (lat <= 0f) continue;
                if (i > 0) Pergament.Linie(m_Unul, x - 7f, 126f, 1.5f, 54f, 0.25f);
                var t = Pergament.Scrie(m_Unul, m_Tema, "Cap", cap, 14f, Pergament.MaroStins, Pergament.Litera.Groasa, x, 122f, lat - 6f, 18f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                m_Casute[i] = new Casuta
                {
                    valoare = Pergament.Incape(Pergament.Scrie(m_Unul, m_Tema, "Valoare", "", 22f, Pergament.Maro, Pergament.Litera.Groasa, x, 138f, lat - 9f, 27f, TextAlignmentOptions.MidlineLeft), 14f, true),
                    jos = Pergament.Incape(Pergament.Scrie(m_Unul, m_Tema, "Jos", "", 16f, Pergament.MaroStins, Pergament.Litera.Dreapta, x, 163f, lat - 8f, 21f, TextAlignmentOptions.MidlineLeft), 14f, true),
                };
            }
            m_FaraDrum = Pergament.Scrie(m_Unul, m_Tema, "Fara drum", "Nu e drum până acolo.", 18f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 88f, k_LatDrum, 26f);
            m_CardTaste = Pergament.Scrie(m_Unul, m_Tema, "Taste", "Enter: pornești\nEsc: închizi", 14f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 191f, 140f, 40f, TextAlignmentOptions.MidlineLeft);
        }

        // two ways, one under the other (asked by the author): what waits on each, its days, how long and the convoy then, the
        // rations, its own button; no more than that, in letters that are read from afar (25 December 2026: it was a table of some
        // forty small texts). The hour of the arrival, the nights and the places on the way: on the card, under the mouse
        void DoiGol()
        {
            m_Doua = Ui.Nou("Cele doua drumuri", m_Card);
            Ui.Pune(m_Doua, Vector2.up, Vector2.up, new Vector2(k_LatRanduri, k_InaltFoaie), new Vector2(k_Randuri, 0f));
            Pergament.Linie(m_Doua, -13f, 40f, 1.5f, k_InaltFoaie - 80f);
            for (int i = 0; i < m_Drumuri.Length; i++)
            {
                int care = i;
                var r = new RandDrum();
                var cutie = Pergament.Cutie("Drum", m_Doua, 0f, 52f + i * (k_InaltRand + 5f), k_LatRanduri, k_InaltRand);
                r.cutie = cutie.rectTransform;
                r.chenar = Pergament.Chenar(r.cutie, Pergament.Aur);
                var disc = Pergament.Semn("Care", r.cutie, 26f, Pergament.Maro, null, Color.white);
                Ui.Pune(disc.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f, 26f), new Vector2(9f, 0f));
                var nr = Ui.Text("Text", disc.rectTransform, (i + 1).ToString(), 16f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Tema.font));
                Ui.Umple(nr.rectTransform);
                r.nume = Randul(r, "Nume", 22f, Pergament.Maro, Pergament.Litera.Groasa, 44f, 8f, k_XBanda - 50f, 28f);
                r.pericol = Randul(r, "Primejdie", 16f, Pergament.Rosu, Pergament.Litera.Inclinata, 44f, 37f, k_XBanda - 50f, 22f);
                Pergament.Incape(r.pericol, 14f, true);
                r.banda = BandaZilelor.Creeaza(r.cutie, m_Tema);
                Ui.Pune(r.banda.Rt, Vector2.up, Vector2.up, new Vector2(k_LatBanda, 22f), new Vector2(k_XBanda, -34f));
                r.timp = Coloana(r, "Timp", k_XTimp, k_XNopti - k_XTimp - 8f);
                r.nopti = Coloana(r, "Nopti", k_XNopti, k_XButon - k_XNopti - 6f);
                r.buton = Buton(r.cutie, "Pornește", out r.butonText, () => r.clic?.Invoke());
                Ui.Pune(r.buton, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(k_LatRanduri - k_XButon - 7f, 44f), new Vector2(-7f, 0f));
                // the row under the mouse lights its way on the map
                var lm = LaMouse.Pe(cutie.gameObject);
                lm.intra += () => { Aprinde(care); SatNavigare.Instanta.interfata?.Fisa(r.nume.text, r.tot, m_Card); };
                lm.iese += () => { Aprinde(-1); SatNavigare.Instanta.interfata?.Fisa(null, null); };
                m_Drumuri[i] = r;
            }
            m_CardNota = Pergament.Scrie(m_Doua, m_Tema, "Nota", "", 14.5f, Pergament.MaroStins, Pergament.Litera.Inclinata, 2f, 205f, 420f, 38f, TextAlignmentOptions.TopLeft);
            m_CardNota.lineSpacing = -6f;
            m_Legenda2 = Ui.Nou("Terenuri", m_Doua);
            m_Legenda2.gameObject.SetActive(false);   // (the colours of the lands are on the map itself)
            Ui.Pune(m_Legenda2, Vector2.up, Vector2.up, new Vector2(k_LatRanduri, 20f), Vector2.zero);
        }

        // the columns of the two ways
        const float k_XBanda = 214f, k_LatBanda = 186f, k_XTimp = 426f, k_XNopti = 598f, k_XButon = 728f;

        TextMeshProUGUI Randul(RandDrum r, string nume, float marime, Color c, Pergament.Litera fel, float x, float y, float w, float h)
        {
            var t = Pergament.Scrie(r.cutie, m_Tema, nume, "", marime, c, fel, x, y, w, h, TextAlignmentOptions.MidlineLeft);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }

        TextMeshProUGUI Coloana(RandDrum r, string nume, float x, float w)
        {
            var t = Pergament.Scrie(r.cutie, m_Tema, nume, "", 16f, Pergament.Maro, Pergament.Litera.Dreapta, x, 9f, w, k_InaltRand - 10f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.lineSpacing = 32f;
            return t;
        }

        // ---------------------------------------------------------------- a place on it

        /// <summary>A click on a place: going in where the group is, else the way there.</summary>
        public void Clic(TintaSat t)
        {
            if (t != null) Clic(Gaseste(t.loc));
        }

        void Clic(Loc l)
        {
            if (InMers || l == null || PanouEveniment.Deschis) return;
            var ui = SatNavigare.Instanta.interfata;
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

        // Where the group stands, with no house to take it in (the bridge once it is free, a place with nothing to do yet): the
        // night can be spent there, as before the garrison. (Until 25 December 2026 the camp was offered only on arriving, in the
        // evening: after the bridge's fight one had to set out and stop.)
        IEnumerator PopasLaLoc(Loc l)
        {
            var pod = bariere.Find(b => b.loc == l.id);
            string teren = pod != null ? pod.teren : drumuri.Find(d => d.de == l.nod || d.spre == l.nod)?.teren;
            float ora = Mathf.Repeat(Momentul != null ? Momentul.OraTotala : 12f, 24f);
            var e = new Calatoria.Eveniment
            {
                id = "oprire", titlu = l.nume,
                text = $"{(pod != null ? "Podul e liber: drumul mare e deschis." : k_Gol)} {(ora >= plecare && ora < popas ? $"Până seara mai avem {BandaDrumului.Sferturi(popas - ora)}." : "E noapte.")}",
            };
            e.optiuni.Add(new Calatoria.Optiune { text = "(Facem tabără aici.)", efecte = k_TabaraLaPod, pret = PretTabara(teren) });
            e.optiuni.Add(new Calatoria.Optiune { text = "(Mergem mai departe.)", pret = "alegi pe hartă" });
            var pan = PanouEveniment.Arata(m_Fise, m_Tema, e, false, true);
            while (!pan.Gata) yield return null;
            bool tabara = pan.Aleasa?.efecte == k_TabaraLaPod;
            pan.gameObject.SetActive(false);   // (closed from this very moment, not from the frame's end)
            Destroy(pan.gameObject);
            if (tabara) yield return TabaraLaLoc(teren, l.nod);
        }

        /// <summary>The sheet of a place: what is written about it and the way there. <paramref name="nota"/>: a line
        /// more under what is written (why this sheet was opened: the detour starts from here).</summary>
        void ArataCardul(Loc l, string nota = null)
        {
            m_CardLoc = l;
            m_Arata = Planifica(l);
            SatNavigare.Instanta.interfata?.Fisa(null, null);
            var bariera = BarieraLa(l);
            bool dincolo = bariera != null && DeDincolo(bariera);   // the garrison's bridge, seen from the hamlet's side
            // a place beyond the garrison's bridge: both ways there. From the hamlet's side there is only the detour (the
            // bridge is gone to, and fought for, on the bank the garrison faces): one way, and the sheet says why
            var ocolita = bariera == null && m_Arata != null ? OcolesteBariera(l) : null;
            var prin = ocolita != null && !DeDincolo(ocolita) ? Planifica(l, ocolita) : null;
            if (m_Arata != null)
            {
                DrumulPrivit = (l.nume, (prin ?? m_Arata).Nopti, prin != null ? m_Arata.Nopti : 0);
                DambPeDrum = ((prin ?? m_Arata).RatiiDamb(), prin != null ? m_Arata.RatiiDamb() : 0);
            }

            if (!m_Card.gameObject.activeSelf)
            {
                m_CardApare = 0f;
                m_CardGrup.alpha = 0f;
            }
            m_CardCadru = Time.frameCount;
            m_Card.gameObject.SetActive(true);   // (first: a hidden text is measured wrong)
            m_Card.SetAsLastSibling();
            m_Voal.gameObject.SetActive(true);
            AseazaFoaia();
            m_Unul.gameObject.SetActive(prin == null);
            m_Doua.gameObject.SetActive(prin != null);

            // what stands in the way, or why the sheet was opened, after what is written about the place
            string inPlus = (dincolo ? Pergament.In(Pergament.Rosu, " De pe partea aceasta nu se poate trece: la pod se ajunge doar pe ocoliș, pe malul celălalt.") : "")
                + (bariera != null && !dincolo && Povestea.Are(TextePod.SemnBariera) ? Pergament.In(Pergament.Rosu, " " + TextePod.CardRupta) : "")
                + (ocolita != null && prin == null ? Pergament.In(Pergament.Rosu, $" Drumul mare e închis la {Gaseste(ocolita.loc)?.FaraArticol ?? "pod"}: îl ține garnizoana orcilor. Drumul arătat e ocolișul.") : "")
                + (nota != null ? $" <b>{nota}</b>" : "");
            (m_CardNotaLui, m_CardCu) = (nota, CuCe);
            ScrieLocul(l, bariera, inPlus, prin != null);
            if (prin != null) DouaDrumuri(l, ocolita, prin);
            else UnDrum(l, bariera, dincolo);
        }

        // at the bottom left of the picture, kept on the canvas
        void AseazaFoaia()
        {
            var r = m_Panza.rect;
            var colt = PeEcran(new Vector2(k_FoaieX, k_FoaieJos - k_InaltFoaie));
            m_Card.anchoredPosition = new Vector2(Mathf.Clamp(colt.x, r.xMin + 8f, Mathf.Max(r.xMin + 8f, r.xMax - 8f - k_LatFoaie)),
                                                  Mathf.Clamp(colt.y, r.yMin + 8f + k_InaltFoaie, r.yMax - 8f));
        }

        // the sheet's left: the painting, the name, what kind of place it is, what is written about it, and whether the
        // mission's step of now leads there
        void ScrieLocul(Loc l, Bariera bariera, string inPlus, bool ingust)
        {
            float x = Pergament.Margine + 2f, sus = 40f;
            float w = ingust ? 152f : 296f, h = Mathf.Round(w * 9f / 16f), jos = k_InaltFoaie - 36f;
            m_CardImagine.sprite = Imaginea(l);
            m_CardImagine.gameObject.SetActive(m_CardImagine.sprite != null);
            Ui.Pune(m_CardImagine.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -sus));

            float xt = ingust ? x + w + 14f : k_Text, lt = ingust ? k_Randuri - 26f - xt : k_LatText;
            // the name on one row, set smaller if need be; in the narrow half, one still too long ("Castelul de pe stâncă") on two
            float ht = 36f;
            bool peDoua = ingust && m_CardTitlu.GetPreferredValues($"<size=18>{l.nume}</size>", 1000f, 36f).x > lt;
            m_CardTitlu.enableAutoSizing = !peDoua;
            m_CardTitlu.textWrappingMode = peDoua ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            if (peDoua)
            {
                m_CardTitlu.fontSize = 18f;
                ht = m_CardTitlu.GetPreferredValues(l.nume, lt, 200f).y + 2f;
            }
            m_CardTitlu.text = l.nume;
            Ui.Pune(m_CardTitlu.rectTransform, Vector2.up, Vector2.up, new Vector2(lt, ht), new Vector2(xt, -(sus - 6f)));
            m_CardFel.text = Felul(l, bariera);
            Ui.Pune(m_CardFel.rectTransform, Vector2.up, Vector2.up, new Vector2(lt, ingust ? 46f : 22f), new Vector2(xt, -(sus + ht - 4f)));

            // the mission's step, if it leads here
            var pas = LoculMisiunii() == l ? Misiunile.Principala?.Acum : null;
            m_CardMisiune.gameObject.SetActive(pas != null);
            if (ingust)
            {
                xt = x;
                lt = k_Randuri - 26f - x;
            }
            if (pas != null)
            {
                m_CardMisiuneText.text = pas.text;
                float hm = ingust ? 36f : 22f;
                Ui.Pune(m_CardMisiune, Vector2.up, Vector2.up, new Vector2(lt, hm), new Vector2(xt, -(jos - hm)));
                Ui.Pune(m_CardMisiuneText.rectTransform, Vector2.up, Vector2.up, new Vector2(lt - 30f, hm), new Vector2(30f, 0f));
                jos -= hm + 4f;
            }
            float yt = ingust ? sus + h + 8f : sus + 56f;
            m_CardText.fontSize = ingust ? 15f : 16.5f;
            // the line at the bottom of the wide half (the places on the way) has its own room
            float loc = jos - yt - (ingust ? 0f : 40f);
            string ce = Descriere(l);
            if (ingust && ce.IndexOf(". ", StringComparison.Ordinal) is var i && i > 0) ce = ce.Substring(0, i + 1);   // (how far it is, the two rows say)
            m_CardText.text = CatIncape(m_CardText, ce, inPlus, lt, loc);
            Ui.Pune(m_CardText.rectTransform, Vector2.up, Vector2.up, new Vector2(lt, loc + 4f), new Vector2(xt, -yt));
            Ui.Pune(m_CardJos.rectTransform, Vector2.up, Vector2.up, new Vector2(lt, 36f), new Vector2(xt, -(jos - 36f)));
            m_CardJos.gameObject.SetActive(!ingust);
        }

        // what kind of place it is, in one line
        string Felul(Loc l, Bariera bariera)
        {
            if (bariera != null) return Pergament.In(Pergament.Rosu, "Primejdie: garnizoana orcilor ține podul.");
            if (Gol(l)) return Pergament.In(Pergament.Rosu, k_Gol);
            if (!string.IsNullOrEmpty(l.vedere)) return l == Gaseste(start) ? "Acasă. Poți intra." : "Sat. Poți intra.";
            return bariere.Exists(b => b.loc == l.id) ? "Podul e liber." : "";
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

        void UnDrum(Loc l, Bariera bariera, bool dincolo)
        {
            var p = m_Arata;
            var aici = Aici;
            m_FaraDrum.gameObject.SetActive(p == null);
            m_CardDrum.gameObject.SetActive(p != null);
            m_Banda.gameObject.SetActive(p != null);
            m_CardTaste.gameObject.SetActive(p != null && bariera == null);
            foreach (Transform c in m_Unul)
                if (c.name == "Cap" || c.name == "Valoare" || c.name == "Jos" || c.name == "Linie") c.gameObject.SetActive(p != null);
            string jos = "";
            if (p == null) foreach (Transform c in m_Legenda1) Destroy(c.gameObject);
            else
            {
                string calare = Animale.Calare ? ", călare" : "";
                m_CardDrum.text = (m_Oprit ? "Drumul de aici" : $"Drumul {(string.IsNullOrEmpty(aici.vedere) ? "de la" : "din")} {aici.FaraArticol}") + calare;
                float leg = BandaZilelor.Legenda(m_Legenda1, m_Tema, BandaZilelor.Bucati(p).Select(b => b.teren), k_LatDrum, 38f, true);
                float latDrum = k_LatDrum - leg - 16f;
                m_CardDrum.rectTransform.sizeDelta = new Vector2(latDrum, 24f);
                // (a name too long for the room beside the lands' list: they stand there, it can do without)
                if (m_CardDrum.GetPreferredValues($"<size=14>{m_CardDrum.text}</size>", 1000f, 24f).x > latDrum) m_CardDrum.text = "Drumul de aici" + calare;
                m_Banda.Arata(p, (k_LatDrum - 14f) / p.oreMers, 24f, 24f, p.fel == "pod" ? p.oreMers : -1f);
                ScrieCifrele(p);
                // at night they wait for the dawn; what lies on the way; at the bridge, what is left beyond it
                if (p.pornire > p.acum + 0.01f) jos = $"Pornești {Ziua(p.pornire, p.acum)} în zori, la {Ora(p.pornire)}. ";
                if (Animale.AreZimbrac && Animale.AreCal && !Animale.Calare) jos += "Pe jos: nu au toți loc în șa. ";
                int damb = p.RatiiDamb();
                if (damb > 0) jos += $"Prin pădure mănâncă și {Animale.Zimbrac}: {Cate(damb, "rație", "rații")}. ";
                var pe = LocuriPeCale(aici.nod, l.nod).Select(x => x.nume).ToList();
                if (bariera != null) jos += Dincolo(bariera, p, dincolo);
                // (a name is never cut in two, and the last one never stands alone on its row)
                else if (pe.Count > 0) jos += "Pe drum: " + string.Join("\u00A0· ", pe.Skip(Mathf.Max(0, pe.Count - (damb > 0 ? 2 : 4))).Select(n => n.Replace(' ', '\u00A0'))) + ".";
            }
            jos = Pergament.Legat(jos);
            // (sooner a name in two than a third row, up in the place's words)
            var loc = m_CardJos.rectTransform.sizeDelta;
            m_CardJos.text = m_CardJos.GetPreferredValues(jos, loc.x, 100f).y > loc.y + 2f ? jos.Replace('\u00A0', ' ') : jos;

            float x = k_LatFoaie - Pergament.Margine, y = k_InaltFoaie - 36f;
            x = PuneButon(m_BtnInchide, true, x, y, 128f, 44f);
            // (from the hamlet's side the place beyond is where the group already is: no two ways to show)
            x = PuneButon(m_BtnOcolis, bariera != null && !dincolo && Gaseste(bariera.ocolis) != null, x, y, 158f, 44f);
            m_BtnPornesteText.text = bariera != null ? "Mergi la pod" : "Pornește";
            PuneButon(m_BtnPorneste, p != null, x, y, 178f, 44f);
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

        // the numbers of a way, always in the same places
        void ScrieCifrele(Plan p)
        {
            void Pune(int i, string valoare, string jos)
            {
                if (m_Casute[i] == null) return;
                m_Casute[i].valoare.text = valoare;
                m_Casute[i].jos.text = jos;
            }
            Pune(0, Durata(p.sosire - p.pornire), $"{ZiuaScurta(p.sosire, p.acum)}, ~{Ora(p.sosire)}");
            int lipsa = p.Ratii - Grupul.Ratii;
            Pune(1, p.Nopti > 0 ? p.Nopti.ToString() : "–", p.Nopti > 0 ? Unitatea(p.Nopti, "tabără", "tabere") : "fără");
            Pune(2, p.Nopti > 0 ? p.Ratii.ToString() : "–", p.Nopti == 0 ? "nu trebuie"
                : CateLipsesc(lipsa));
            // an armful for each night's fire; the rest is gathered on the way
            Pune(3, p.Nopti > 0 ? p.Nopti.ToString() : "–", p.Nopti == 0 ? "" : Grupul.Lemne > 0 ? $"ai {Grupul.Lemne}" : Pergament.In(Pergament.Rosu, "n-ai"));
            int z = Grupul.ZileConvoi(1 + Mathf.FloorToInt(p.sosire / 24f));
            bool putine = Convoiul.PreaPutine(z, p.spre.id);
            if (z <= 0) Pune(4, "a ajuns", "până atunci");
            else Pune(4, putine ? Pergament.In(Pergament.Rosu, $"~{z}") : $"~{z}",
                      putine ? Pergament.In(Pergament.Rosu, "prea puține zile") : $"{Unitatea(z, "zi", "zile")}, la sosire");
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

        // on the bridge's sheet: what is left of the way beyond the bridge (the nights and the rations), and that at the
        // bridge one still chooses; seen from beyond it (the hamlet's side), only the choice
        string Dincolo(Bariera b, Plan panaLaPod, bool deDincolo)
        {
            const string ales = "La pod alegi: lupți sau pleci pe ocoliș.";
            var tinta = Gaseste(b.ocolis);
            var intreg = !deDincolo && tinta != null ? Planifica(tinta, b) : null;
            if (intreg == null) return ales;
            int nopti = Mathf.Max(0, intreg.Nopti - panaLaPod.Nopti);
            return (nopti > 0
                ? $"Apoi, până la {tinta.FaraArticol}: încă {(nopti == 1 ? "o noapte" : Cate(nopti, "noapte", "nopți"))}, {Cate(nopti * Oameni + intreg.RatiiDamb(panaLaPod.Nopti), "rație", "rații")}."
                : $"Apoi, până la {tinta.FaraArticol}, ajungi înainte de noapte.") + " " + ales;
        }

        // ---------------------------------------------------------------- the two ways, on one sheet

        // A place beyond the garrison's bridge (the hamlet): the two ways there, "Pe la pod" and "Pe ocoliș", one under
        // the other with the same columns and their days at one scale (decided by the author: the two ways face to
        // face). Both stay in sight on the map, the one of the row under the mouse brighter.
        void DouaDrumuri(Loc l, Bariera b, Plan prin)
        {
            m_BtnPorneste.gameObject.SetActive(false);
            m_BtnOcolis.gameObject.SetActive(false);
            var pod = Gaseste(b.loc);
            var aici = Aici;
            bool laPod = pod != null && pod == aici;   // at the bridge itself: the way through is the piece it holds
            var ocol = m_Arata;
            var inapoi = laPod ? Intoarcere(b) : null;
            float peOra = k_LatBanda / Mathf.Max(prin.oreMers, ocol.oreMers);
            // (how long each takes in letters of one size, the largest that has room: "10 zile și 23 de ore")
            m_LiteraTimp = 21;
            while (m_LiteraTimp > 14 && Mathf.Max(LatTimp(prin), LatTimp(ocol)) > k_XNopti - k_XTimp - 8f) m_LiteraTimp--;

            PuneDrum(0, "Pe la pod", prin, "drumul mare, spre apus", "garnizoana orcilor",
                     laPod ? "La garnizoană" : "Mergi la pod",
                     laPod ? (Action)(() => { InchideCardul(); StartCoroutine(LaBariera(b)); }) : () => PornesteLa(pod), peOra, OreLa(prin, PozNod(b.nod)));
            // (what waits on the detour is only what is said about it in Baum: beasts, in its forests)
            bool padure = ocol.terenuri != null && ocol.terenuri.Contains("padure");
            PuneDrum(1, "Pe ocoliș", ocol, inapoi != null ? $"întâi înapoi la {inapoi.FaraArticol}, de unde pornește ocolișul" : PeLa(LocuriPeCale(aici.nod, l.nod)),
                     padure ? "fiare, prin păduri" : "fiare", inapoi != null ? $"Înapoi la {inapoi.FaraArticol}" : "Pornește",
                     inapoi != null ? (Action)(() => ArataCardul(inapoi, NotaIntoarcerii(l))) : () => PornesteLa(l), peOra, -1f);

            // (the way through the bridge is shown as it would be with the bridge open: that it has to be fought for
            // is said in words, so that nobody reads its hours as a way past the garrison)
            string pornire = ocol.pornire > ocol.acum + 0.01f ? $"Pornești {Ziua(ocol.pornire, ocol.acum)} în zori, la {Ora(ocol.pornire)}. " : "";
            // (both animals, but more people than places in the saddles: why it is counted on foot, as the sheet of one way says)
            bool pedestri = Animale.AreZimbrac && Animale.AreCal && !Animale.Calare;
            string Nota(string cine) => Pergament.Legat(pornire + (laPod
                ? $"Podul îl treci doar dacă învingi garnizoana. Altfel, de aici se pleacă doar înapoi{(inapoi != null ? ", spre " + inapoi.FaraArticol : "")}."
                : "Podul îl treci doar dacă învingi garnizoana. La pod alegi: lupți sau pleci pe ocoliș." + cine
                  // (its places ask for a night there; with the hour of the setting out before it there is no room left)
                  + (pornire.Length == 0 && !Animale.Calare && !pedestri ? " Pe ocoliș te poți opri: ia rații și pentru o noapte în plus." : ""))   // (nor with what follows: whoever rides has been round it once)
                + (pedestri ? ocol.RatiiDamb() > 0 ? $" Pe jos: nu au toți loc în șa; rațiile sunt și pentru {Animale.Zimbrac}." : " Pe jos: nu au toți loc în șa."
                   : !Animale.Calare ? "" : pornire.Length == 0 && ocol.RatiiDamb() > 0 ? $" Socotit călare, cu rațiile lui {Animale.Zimbrac}." : " Timpul e socotit călare."));
            m_CardNota.text = Nota("");
            float leg = BandaZilelor.Legenda(m_Legenda2, m_Tema, BandaZilelor.Bucati(prin).Concat(BandaZilelor.Bucati(ocol)).Select(t => t.teren), k_LatRanduri - 140f, 214f, true);
            m_CardNota.rectTransform.sizeDelta = new Vector2(k_LatRanduri - 164f, 38f);
            PuneButon(m_BtnInchide, true, k_LatFoaie - Pergament.Margine, k_InaltFoaie - 27f, 124f, 38f);
            // who of the group would do what at the bridge (their words are heard there), while the note's two rows have room for it
            string cu = laPod ? "" : CineArVrea(b);
            if (cu != "" && m_CardNota.GetPreferredValues(Nota(cu), m_CardNota.rectTransform.sizeDelta.x, 1000f).y <= 41f) m_CardNota.text = Nota(cu);
            Aprinde(-1);
        }

        // " Roderick ar lupta, Elian și Finn ar ocoli.": the counsel's rows of the barrier's panel, by those in the group
        static string CineArVrea(Bariera b)
        {
            string Cei(int nr, string ce)
            {
                var l = PanouEveniment.Sfatuitori("bariera_" + b.nod, nr, null);
                return l.Count == 0 ? null : $"{TreburiTabara.Nume(Grupul.Membri.Where(m => l.Exists(s => s.cine == m.fisa.nume)))} ar {ce}";
            }
            var parti = new[] { Cei(1, "lupta"), Cei(2, "ocoli") }.Where(x => x != null).ToList();
            return parti.Count == 0 ? "" : $" {string.Join(", ", parti)}.";
        }

        // "pe la A, B și C": the places a way goes past (the last three, the nearest to its end)
        static string PeLa(List<Loc> peCale)
        {
            if (peCale.Count == 0) return "";
            var nume = peCale.Skip(Mathf.Max(0, peCale.Count - 3)).Select(x => x.FaraArticol).ToList();
            if (nume.Count == 1) return "pe la " + nume[0];
            return "pe la " + string.Join(", ", nume.Take(nume.Count - 1)) + " și " + nume[nume.Count - 1];
        }

        static string NotaIntoarcerii(Loc tinta) => $"Ocolișul spre {tinta.FaraArticol} pornește de aici.";

        // at how many hours of walking a way passes a point of the map (below 0: it doesn't)
        static float OreLa(Plan p, Vector2 poz)
        {
            for (int i = 0; i < p.puncte.Count && i < p.ore.Count; i++)
                if (Vector2.Distance(p.puncte[i], poz) < 1f) return p.ore[i];
            return -1f;
        }

        int m_LiteraTimp = 21;

        string CatTine(Plan p) => $"<size={m_LiteraTimp}><b>{Durata(p.sosire - p.pornire)}</b></size>";
        float LatTimp(Plan p) => m_Drumuri[0].timp.GetPreferredValues(CatTine(p), 1000f, 30f).x;

        // one of the two ways: each thing in its column
        void PuneDrum(int i, string nume, Plan p, string peUnde, string pericol, string buton, Action clic, float peOra, float oreSabii)
        {
            var r = m_Drumuri[i];
            r.plan = p;
            r.clic = clic;
            r.nume.text = nume;
            r.pericol.text = pericol;
            r.banda.Arata(p, peOra, 20f, 20f, oreSabii);
            // how long, when there, and how many days the convoy still has then
            int z = Grupul.ZileConvoi(1 + Mathf.FloorToInt(p.sosire / 24f));
            bool putine = Convoiul.PreaPutine(z, p.spre.id);
            string convoi = z <= 0 ? "convoiul a ajuns" : $"convoiul: ~{Cate(z, "zi", "zile")}";
            r.timp.text = $"{CatTine(p)}\n{ZiuaScurta(p.sosire, p.acum)}, ~{Ora(p.sosire)}\n"
                        + (putine ? Pergament.In(Pergament.Rosu, convoi) : Pergament.In(Pergament.MaroStins, convoi));
            // the nights in the camp and the rations they take (one a night for each)
            int lipsa = p.Ratii - Grupul.Ratii;
            r.nopti.text = p.Nopti == 0 ? $"<size={m_LiteraTimp}><b>fără tabără</b></size>" : $"<size={m_LiteraTimp}><b>{Cate(p.Ratii, "rație", "rații")}</b></size>\n{CateLipsesc(lipsa)}";
            // the places on the way, the day of the arrival and the nights are told on the card, under the mouse: here, two short lines
            // in each column
            var rand = r.timp.text.Split('\n');
            r.timp.text = $"{rand[0]}\n{rand[2]}";
            string zi = ZiuaScurta(p.sosire, p.acum);
            r.tot = $"{(peUnde == "" ? "" : char.ToUpper(peUnde[0]) + peUnde.Substring(1) + ".\n")}Ajungi {(char.IsDigit(zi[0]) ? "pe " : "")}{zi}, pe la {Ora(p.sosire)}, {(p.Nopti == 0 ? "fără tabără" : $"după {(p.Nopti == 1 ? "o noapte" : Cate(p.Nopti, "noapte", "nopți"))} în tabără")}.";
            r.butonText.text = buton;
        }

        // the rations there are for a way, or how many it still wants: in red only when the food in the backpack does not make them
        static string CateLipsesc(int lipsa) => lipsa <= 0 ? Pergament.In(Pergament.Verde, $"ai {Grupul.Ratii}")
            : Ratia.CateSePot >= lipsa ? Pergament.In(Pergament.MaroStins, $"+{lipsa} de făcut") : Pergament.In(Pergament.Rosu, $"mai trebuie {lipsa}");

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
        int m_FoaieOcupat = -9;   // the last frame in which something stood over the sheet

        Vector2 PeEcran(Vector2 px) => m_Strat.anchoredPosition + new Vector2(px.x, -px.y) * m_Strat.localScale.x;

        /// <summary>Closes the sheet, if it is open (Esc, the right button).</summary>
        public bool InchideCardul()
        {
            if (m_Card == null || !m_Card.gameObject.activeSelf) return false;
            m_Card.gameObject.SetActive(false);
            m_Voal.gameObject.SetActive(false);
            if (m_Oprit) ArataCalea(Calatoria.Plan, true);   // held on the road: the way it is on again
            else if (!Merge) ArataCalea(null, false);
            return true;
        }

        string m_CardNotaLui;                                          // the line more it was opened with
        (int ratii, int deFacut, int lemne, int oameni) m_CardCu;      // what it was written with
        bool m_CardSub;                                                // something stood over it in the last frame

        static (int, int, int, int) CuCe => (Grupul.Ratii, Ratia.CateSePot, Grupul.Lemne, Grupul.LaDrum);

        // rations made since the sheet was written, in the backpack opened over it (counted as that closes) or from the question at
        // departure (acum: at once): what is still missing is written again
        void FoaiaDinNou(bool acum)
        {
            bool sub = InterfataSat.FereastraDeschisa;
            if ((acum || m_CardSub && !sub) && m_CardLoc != null && m_Card.gameObject.activeSelf && m_CardCu != CuCe) ArataCardul(m_CardLoc, m_CardNotaLui);
            m_CardSub = sub;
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
            // under a question, a piece of news or the backpack the keys are theirs, the one that closes them too (they may
            // have heard it before the sheet, in this very frame)
            if (InterfataSat.FereastraDeschisa || PanouEveniment.Deschis) m_FoaieOcupat = Time.frameCount;
            var k = Keyboard.current;
            if (k == null || InMers || Time.frameCount == m_CardCadru || Time.frameCount <= m_FoaieOcupat + 1) return;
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
