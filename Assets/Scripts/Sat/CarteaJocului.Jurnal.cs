using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road's journal, written by Vale. First what has been up to now, so that it is never empty; then the road, stage by
    /// stage (<see cref="Etapa"/>): the stage's title and its way, with the nights on it, its days, each line with the hour in
    /// the margin, and at its end the way back to its page. The stages are a small contents at the foot of the left page. The
    /// lines are laid on the pages two by two: a title never stands last on one, and a day that goes on overleaf says so.
    /// </summary>
    public partial class CarteaJocului
    {
        // where the lines of a page begin and end (the left one has the contents under them), the hours' margin
        const float k_JurnalSus = 62f, k_JurnalJosSt = 788f, k_JurnalJosDr = 834f, k_Ora = 70f, k_DupaOra = 86f, k_LitRand = 33f;

        /// <summary>What has been up to now, on the first page (PROVISIONAL, proposed by Claude, from the author's story of
        /// Act 1; the beginning's cards on black tell the same).</summary>
        static readonly string[] k_PanaAici =
        {
            "Mă cheamă Vale Lightfinder și sunt din Baum, un sat de plugari de la marginea regatului.",
            "Primăvara trecută au venit orcii. Oamenii satului le-au ieșit înainte la copacul mare. Douăzeci și trei n-au mai venit acasă. Printre ei, tata.",
            "O jumătate de an am plătit taxa și ne-am uitat în pământ. Apoi ne-am ridicat: Fratele Elian, Finn, Kaia, unchiul Roderick, domnul Bram și eu. De câteva zile, poarta e iar a noastră.",
            "Dar nu cu mult înainte am văzut de pe deal, noaptea, cu Kaia, un convoi al orcilor trecând pe drumul mare, spre capitală. Merge încet, dar merge.",
        };

        // a piece of the journal, as high as it is
        class Bloc
        {
            public float inalt, inainte;               // its height, and the room before it when it isn't the first on its page
            public bool leaga;                         // a title: kept together with what follows it
            public int zi, capitol;                    // its day (0: none) and its chapter (0: what was before the road)
            public Action<RectTransform, float> scrie; // writes it on a page, at a height
        }

        readonly List<List<(Bloc b, float y)>> m_Foi = new List<List<(Bloc, float)>>();
        readonly List<Etapa.Capitol> m_Capitole = new List<Etapa.Capitol>();   // the stages (chapter 1 is the first of them)
        Etapa.Capitol m_EtapaCitita;                                           // whose page is open instead (null: none)
        TextMeshProUGUI m_Masura;

        void Jurnal()
        {
            if (m_EtapaCitita != null)
            {
                PaginaEtapei(m_EtapaCitita);
                return;
            }
            if (m_Foi.Count == 0) Aseaza();
            int perechi = (m_Foi.Count + 1) / 2;
            if (m_PaginaJurnal < 0 || m_PaginaJurnal >= perechi) m_PaginaJurnal = perechi - 1;   // the newest
            for (int k = 0; k < 2; k++)
            {
                int i = m_PaginaJurnal * 2 + k;
                if (i >= m_Foi.Count) break;
                var foaie = Ui.Nou(k == 0 ? "Pagina stanga" : "Pagina dreapta", m_Pagina);
                Ui.Pune(foaie, Vector2.up, Vector2.up, new Vector2(k_StLat, k_H), new Vector2(k == 0 ? k_St : k_Dr + 10f, 0f));
                foreach (var (b, y) in m_Foi[i]) b.scrie(foaie, y);
            }
            Cuprinsul();
            if (perechi > 1)
            {
                var n = Text($"{m_PaginaJurnal + 1} / {perechi}", 30f, new Vector2(k_Dr + k_DrLat - 120f, -838f), new Vector2(120f, 38f), TextAlignmentOptions.TopRight);
                n.name = "Numarul paginii";
                n.color = CernealaMaro;
            }
            Noutati.Vazut("j|");   // (opened at its end, all of it is known)
        }

        // ---------------------------------------------------------------- the pages laid out, once for each opening of the book

        void Aseaza()
        {
            m_Capitole.Clear();
            m_Capitole.AddRange(Etapa.Capitole());
            var intrari = JurnalulDrumului.Intrari;
            var l = new List<Bloc>();
            Bloc Pune(int capitol, int zi, Bloc b)
            {
                b.capitol = capitol;
                b.zi = zi;
                l.Add(b);
                return b;
            }
            int de = 0;
            for (int k = 0; k <= m_Capitole.Count; k++)
            {
                // the lines of this chapter: up to the one with which the next begins
                int pana = k < m_Capitole.Count ? Mathf.Clamp(m_Capitole[k].inceput, de, intrari.Count) : intrari.Count;
                var etapa = k > 0 ? m_Capitole[k - 1] : null;
                if (etapa != null) Pune(k, 0, TitlulEtapei(etapa, k));
                else
                {
                    Pune(0, 0, TitlulInceputului());
                    foreach (var p in k_PanaAici) Pune(0, 0, Paragraf(p));
                    Pune(0, 0, Desenul(Resources.Load<Sprite>("Locuri/baum")));
                }
                int zi = 0;
                for (int i = de; i < pana; i++)
                {
                    var e = intrari[i];
                    if (e.ziua != zi) Pune(k, zi = e.ziua, TitlulZilei(zi, Noutati.E(Noutati.Ziua(zi))));
                    Pune(k, zi, etapa != null && i == etapa.sfarsit ? Sfarsitul(etapa) : Randul(e));
                }
                de = pana;
            }

            m_Foi.Clear();
            m_Foi.Add(new List<(Bloc, float)>());
            float y = k_JurnalSus;
            for (int i = 0; i < l.Count; i++)
            {
                var foaie = m_Foi[m_Foi.Count - 1];
                float jos = m_Foi.Count % 2 == 1 ? k_JurnalJosSt : k_JurnalJosDr, cere = (foaie.Count > 0 ? l[i].inainte : 0f) + l[i].inalt;
                for (int j = i; l[j].leaga && j + 1 < l.Count; j++) cere += l[j + 1].inainte + l[j + 1].inalt;
                if (foaie.Count > 0 && y + cere > jos)
                {
                    m_Foi.Add(foaie = new List<(Bloc, float)>());
                    y = k_JurnalSus;
                    if (!l[i].leaga && l[i].zi > 0)   // in the middle of a day
                    {
                        var c = Continuarea(l[i].zi);
                        c.capitol = l[i].capitol;
                        foaie.Add((c, y));
                        y += c.inalt;
                    }
                }
                if (foaie.Count > 0) y += l[i].inainte;
                foaie.Add((l[i], y));
                y += l[i].inalt;
            }
        }

        // the height a text takes in a width, in the book's hand
        float Inaltimea(string s, float marime, float linie, float lat, bool titlu = false)
        {
            if (m_Masura == null)
            {
                m_Masura = Scris(m_Carte, "", marime, Color.clear, TextAlignmentOptions.TopLeft);
                m_Masura.name = "Masura";
                Ui.Pune(m_Masura.rectTransform, Vector2.up, Vector2.up, new Vector2(k_StLat, 100f), Vector2.zero);
            }
            var font = titlu ? FonturiActul1.Dancing : FonturiActul1.Caveat;
            m_Masura.font = font != null ? font : m_Tema.font;
            m_Masura.fontStyle = titlu ? FontStyles.Bold : FontStyles.Normal;
            m_Masura.fontSize = marime;
            Linie(m_Masura, linie);
            return m_Masura.GetPreferredValues(s, lat, 10000f).y;
        }

        // a text on a page, from its top left corner
        TextMeshProUGUI ScrisLa(RectTransform p, string s, float marime, Color cul, float x, float y, float lat, float h, float linie = 1.2f,
                                TextAlignmentOptions al = TextAlignmentOptions.TopLeft, bool titlu = false)
        {
            var t = Scris(p, s, marime, cul, al, titlu);
            Linie(t, linie);
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, h), new Vector2(x, -y));
            return t;
        }

        // the same on one line, in letters as large as it has room for
        TextMeshProUGUI PeUnRand(RectTransform p, string s, float mare, float mic, Color cul, float x, float y, float lat, bool titlu = false,
                                 TextAlignmentOptions al = TextAlignmentOptions.TopLeft)
        {
            var t = ScrisLa(p, s, mare, cul, x, y, lat, mare * 1.35f, 1.2f, al, titlu);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            while (t.fontSize > mic && t.GetPreferredValues(s, 10000f, 200f).x > lat) t.fontSize -= 1f;
            return t;
        }

        // ---------------------------------------------------------------- the pieces

        Bloc TitlulInceputului() => new Bloc
        {
            inalt = 76f, leaga = true,
            scrie = (p, y) => PeUnRand(p, "Până aici", 58f, 40f, Cerneala, 0f, y, k_StLat, true),
        };

        Bloc Paragraf(string s)
        {
            s = Pergament.Legat(s);
            float h = Inaltimea(s, k_LitRand + 1f, 1.22f, k_StLat);
            return new Bloc { inalt = h, inainte = 10f, scrie = (p, y) => ScrisLa(p, s, k_LitRand + 1f, Cerneala, 0f, y, k_StLat, h, 1.22f) };
        }

        // a place drawn in the book with the pen
        Bloc Desenul(Sprite loc)
        {
            float h = loc == null ? 0f : Mathf.Round(k_StLat * loc.rect.height / loc.rect.width);
            return new Bloc
            {
                inalt = h, inainte = 8f,
                scrie = (p, y) =>
                {
                    if (loc == null) return;
                    var im = Ui.Imagine("Desen", p, PortretInCerneala.Al(loc, true));
                    im.raycastTarget = false;
                    Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(k_StLat, h), new Vector2(0f, -y));
                },
            };
        }

        static string Data(int zi)
        {
            var d = Calendar.Data(zi);
            return $"Ziua {zi} · {d.ziSaptamana.ToLowerInvariant()}, {d.zi} {d.luna}";
        }

        Bloc TitlulZilei(int zi, bool nou) => new Bloc
        {
            inalt = 50f, inainte = 12f, leaga = true,
            scrie = (p, y) =>
            {
                var t = PeUnRand(p, Data(zi), 40f, 30f, Cerneala, 0f, y, k_StLat - 40f, true);
                if (nou) SemnNou.Pune(p, m_Tema, 28f, Vector2.up, new Vector2(Mathf.Min(k_StLat - 16f, t.GetPreferredValues(t.text, 10000f, 100f).x + 26f), -y - 26f));
            },
        };

        Bloc Continuarea(int zi) => new Bloc
        {
            inalt = 42f, zi = zi,
            scrie = (p, y) => PeUnRand(p, $"Ziua {zi}, mai departe", 32f, 26f, CernealaMaro, 0f, y, k_StLat, true),
        };

        Bloc Randul(JurnalulDrumului.Intrare e)
        {
            int min = Mathf.Min(24 * 60 - 1, Mathf.FloorToInt(e.ora * 60f + 0.5f));   // as the clock shows it (CeasZiNoapte), on its own day
            string s = Pergament.Legat(e.text), ora = $"{min / 60:00}:{min % 60:00}";
            float lat = k_StLat - k_DupaOra, h = Inaltimea(s, k_LitRand, 1.2f, lat);
            return new Bloc
            {
                inalt = h, inainte = 4f,
                scrie = (p, y) =>
                {
                    ScrisLa(p, ora, k_LitRand - 4f, CernealaStinsa, 0f, y + 3f, k_Ora, 40f, 1.2f, TextAlignmentOptions.TopRight).name = "Ora";
                    ScrisLa(p, s, k_LitRand, e.rau ? CernealaRosie : Cerneala, k_DupaOra, y, lat, h).name = "Rand";
                },
            };
        }

        static string ACata(int nr) => nr switch
        {
            1 => "întâi", 2 => "a doua", 3 => "a treia", 4 => "a patra", 5 => "a cincea", 6 => "a șasea", 7 => "a șaptea", 8 => "a opta", 9 => "a noua", 10 => "a zecea",
            _ => $"a {nr}-a",
        };

        // a stage's title, which one it is and its days, and its way drawn: a tent for each night. A title too long for one line
        // goes on under it from where the way does ("la", "spre")
        Bloc TitlulEtapei(Etapa.Capitol e, int nr)
        {
            var l = JurnalulDrumului.Intrari;
            int de = e.inceput < l.Count ? l[e.inceput].ziua : 1, pana = e.sfarsit >= 0 && e.sfarsit < l.Count ? l[e.sfarsit].ziua : 0;
            string zile = pana == 0 ? $"din ziua {de}, încă pe drum" : pana == de ? $"ziua {de}" : $"zilele {de}–{pana}";
            string titlu = e.titlu, restul = null;
            int rupt = Mathf.Max(titlu.LastIndexOf(" la ", StringComparison.Ordinal), titlu.LastIndexOf(" spre ", StringComparison.Ordinal));
            Inaltimea("", 44f, 1.2f, k_StLat, true);   // (sets the letters it is measured in)
            if (rupt > 0 && m_Masura.GetPreferredValues(titlu, 10000f, 100f).x > k_StLat) (titlu, restul) = (titlu.Substring(0, rupt), titlu.Substring(rupt + 1));
            float mare = restul == null ? 56f : 48f, plus = restul == null ? 0f : 42f;
            return new Bloc
            {
                inalt = 186f + plus, inainte = 26f, leaga = true,
                scrie = (p, y) =>
                {
                    PeUnRand(p, titlu, mare, 36f, Cerneala, 0f, y, k_StLat, true);
                    if (restul != null) PeUnRand(p, restul, mare, 36f, Cerneala, 0f, y + 50f, k_StLat, true);
                    PeUnRand(p, $"etapa {ACata(nr)} · {zile}", 31f, 25f, CernealaMaro, 2f, y + 66f + plus, k_StLat);
                    Drumul(p, y + 124f + plus, e);
                },
            };
        }

        void Drumul(RectTransform p, float y, Etapa.Capitol e)
        {
            const float st = 14f, dr = k_StLat - 14f;
            bool gata = e.sfarsit >= 0;
            int nopti = e.nopti + e.ramase;
            float aici = gata ? 1f : (e.nopti + 0.5f) / (nopti + 1f);
            var stins = CernealaMaro;
            stins.a = 0.42f;
            Color La(float u) => u <= aici ? CernealaMaro : stins;
            void Pune(string nume, Sprite s, float u, float d, Color c, float sus = 0f)
            {
                var im = Ui.Imagine(nume, p, s, c);
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(Mathf.Lerp(st, dr, u), -y + sus));
            }
            float cort = Mathf.Clamp((dr - st) / (nopti + 1f) * 0.62f, 14f, 34f), pas = 11f / (dr - st);
            for (float u = pas * 1.6f; u < 1f - pas * 1.4f; u += pas)
            {
                float langa = Mathf.Abs(u * (nopti + 1f) - Mathf.Round(u * (nopti + 1f))) / (nopti + 1f) * (dr - st);   // (no dot under a tent)
                bool laCort = nopti > 0 && Mathf.Round(u * (nopti + 1f)) >= 1f && Mathf.Round(u * (nopti + 1f)) <= nopti && langa < cort * 0.62f;
                if (!laCort && (gata || Mathf.Abs(u - aici) * (dr - st) > 18f)) Pune("Punct", m_Forme.disc, u, 4.5f, La(u));
            }
            for (int i = 1; i <= nopti; i++) Pune("Cort", Pictograme.Cort, i / (nopti + 1f), cort, La(i / (nopti + 1f)), cort * 0.18f);
            Pune("Capat", m_Forme.inel, 0f, 20f, CernealaMaro);
            Pune("Capat", m_Forme.inel, 1f, 20f, La(1f));
            if (!gata) Romb(p, 26f, new Vector2(Mathf.Lerp(st, dr, aici), -y));   // (where they are now)
            float jumatate = k_StLat / 2f - 6f;
            PeUnRand(p, e.deLa, 29f, 22f, CernealaMaro, 0f, y + 15f, jumatate);
            if (!string.IsNullOrEmpty(e.la)) PeUnRand(p, e.la, 29f, 22f, gata ? CernealaMaro : CernealaStinsa, k_StLat - jumatate, y + 15f, jumatate, false, TextAlignmentOptions.TopRight);
        }

        // the end of a stage: how long, how many nights and fights, and the way to its page
        Bloc Sfarsitul(Etapa.Capitol e) => new Bloc
        {
            inalt = 80f, inainte = 12f,
            scrie = (p, y) =>
            {
                var fond = Ui.Imagine("Sfarsit de etapa", p, m_Forme.rotunjit, new Color(120f / 255f, 80f / 255f, 30f / 255f, FonturiActul1.Voal(0.12f)));
                fond.type = Image.Type.Sliced;
                fond.pixelsPerUnitMultiplier = 2f;
                fond.raycastTarget = false;
                Ui.Pune(fond.rectTransform, Vector2.up, Vector2.up, new Vector2(k_StLat, 76f), new Vector2(0f, -y));
                ScrisLa(p, "<b>Sfârșit de etapă</b>", 32f, Cerneala, 14f, y + 2f, 280f, 40f);
                var s = new List<string> { HartaSectorului.Durata(e.ore) };
                if (e.nopti > 0) s.Add(HartaSectorului.Cate(e.nopti, "noapte", "nopți"));
                if (e.lupte > 0) s.Add(HartaSectorului.Cate(e.lupte, "luptă", "lupte"));
                PeUnRand(p, string.Join(" · ", s), 28f, 22f, CernealaMaro, 14f, y + 38f, k_StLat - 28f);
                if (e.fila == null) return;
                var t = ScrisLa(p, "<u>Pagina etapei ›</u>", 31f, CernealaMaro, k_StLat - 194f, y + 3f, 180f, 40f, 1.2f, TextAlignmentOptions.TopRight);
                t.name = "Pagina etapei";
                t.raycastTarget = true;
                var lm = LaMouse.Pe(t.gameObject);
                lm.clic = () => { m_EtapaCitita = e; Fila(Noutati.Jurnal); };
                lm.intra = () => t.color = Rosu;
                lm.iese = () => t.color = CernealaMaro;
            },
        };

        // ---------------------------------------------------------------- the contents, and a stage's page

        // the chapters, at the foot of the left page: those on the open pages are darker, a click turns to one's beginning
        void Cuprinsul()
        {
            if (m_Capitole.Count == 0) return;
            var p = Ui.Nou("Cuprins", m_Pagina);
            Ui.Pune(p, Vector2.up, Vector2.up, new Vector2(k_StLat, 60f), new Vector2(k_St, -800f));
            var linie = Ui.Imagine("Linie", p, null, Dunga);
            linie.raycastTarget = false;
            Ui.Pune(linie.rectTransform, Vector2.up, Vector2.up, new Vector2(k_StLat, 2f), Vector2.zero);
            int Foaia(int capitol) => m_Foi.FindIndex(f => f.Any(x => x.b.capitol == capitol));
            bool Deschis(int capitol) => m_Foi.Where((_, i) => i / 2 == m_PaginaJurnal).Any(f => f.Any(x => x.b.capitol == capitol));
            string Lung(int k) => k == 0 ? "Până aici" : $"{k}  {m_Capitole[k - 1].deLa} – {(m_Capitole[k - 1].sfarsit < 0 ? "…" : m_Capitole[k - 1].la)}";
            // with their names if there is room for all, else only the open ones, else only their numbers, and of too many of
            // these the ones nearest to the open pages
            const float intre = 10f, margine = 12f;
            var care = Enumerable.Range(0, m_Capitole.Count + 1).ToList();
            int deschis = care.Find(Deschis);
            var nume = new List<string>();
            var lat = new List<float>();
            for (int fel = 0; ; fel++)
            {
                nume.Clear();
                lat.Clear();
                foreach (int k in care)
                {
                    nume.Add(fel == 0 || fel == 1 && Deschis(k) ? Lung(k) : k.ToString());
                    Inaltimea("", 28f, 1.2f, k_StLat);   // (sets the letters it is measured in)
                    lat.Add(m_Masura.GetPreferredValues(nume[nume.Count - 1], 10000f, 100f).x + 2f * margine + 4f);
                }
                if (lat.Sum() + (lat.Count - 1) * intre <= k_StLat || care.Count == 1) break;
                if (fel >= 2) care.RemoveAt(deschis - care[0] > care[care.Count - 1] - deschis ? 0 : care.Count - 1);
            }
            float x = 0f;
            for (int i = 0; i < care.Count; i++)
            {
                int k = care[i], pereche = Foaia(k) / 2;
                bool aici = Deschis(k);
                var b = Ui.Imagine("Etapa " + k, p, m_Forme.rotunjit, new Color(120f / 255f, 80f / 255f, 30f / 255f, FonturiActul1.Voal(aici ? 0.26f : 0.08f)));
                b.type = Image.Type.Sliced;
                b.pixelsPerUnitMultiplier = 2.4f;
                Ui.Pune(b.rectTransform, Vector2.up, Vector2.up, new Vector2(lat[i], 36f), new Vector2(x, -12f));
                var t = Scris(b.transform, nume[i], 28f, aici ? Cerneala : CernealaMaro, TextAlignmentOptions.Center);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Umple(t.rectTransform);
                var c = b.color;
                var lm = LaMouse.Pe(b.gameObject);
                lm.clic = () => { if (pereche != m_PaginaJurnal) Intoarce(pereche > m_PaginaJurnal ? 1 : -1, () => m_PaginaJurnal = pereche); };
                lm.poate = () => pereche != m_PaginaJurnal;
                lm.intra = () => { if (pereche != m_PaginaJurnal) b.color = new Color(c.r, c.g, c.b, FonturiActul1.Voal(0.18f)); };
                lm.iese = () => b.color = c;
                x += lat[i] + intre;
            }
        }

        // the page that closed a stage, on the book's own two pages (PaginaDrumului wrote it there first)
        void PaginaEtapei(Etapa.Capitol e)
        {
            var m = PaginaDrumului.Marimea;
            var foaie = Ui.Nou("Pagina etapei", m_Pagina);
            Ui.Pune(foaie, Vector2.up, Vector2.up, m, new Vector2(17f, 2f));
            foaie.localScale = Vector3.one * 1.105f;   // (its columns over the book's)
            PaginaDrumului.InCarte(foaie, m_Tema, e);
            Legatura("‹ Înapoi la jurnal", new Vector2(k_St, -806f), 230f, () => { m_EtapaCitita = null; Fila(Noutati.Jurnal); }, 34f);
        }
    }
}
