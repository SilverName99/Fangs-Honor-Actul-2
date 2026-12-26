using System.Text.RegularExpressions;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The time in the village: the card of the dial, of the hour and of the convoy (the day, how long until the evening, how
    /// long until the convoy gets to Altaris), and the day's page, "Ziua de azi", which opens at a click on the dial and by
    /// itself after a night's sleep: the day as a band, the convoy's days beside those of the road, what there is to do in
    /// the village today, with its hours, and waiting where one is, for an hour or until the evening.
    /// </summary>
    public partial class InterfataSat
    {
        /// <summary>The hours the way under the mouse takes (0: none): the plate under the dial shows the hour it leads to.</summary>
        public float OreSub { set { if (m_Semne != null) m_Semne.Spre = value; } }

        /// <summary>A way of so many hours was walked: it rises for a moment from under the hour.</summary>
        public void Trecut(float ore) { if (m_Semne != null) m_Semne.Trecut(ore); }

        // ---------------------------------------------------------------- the parts of the day

        // where each part of the day begins (as TimpSat.Moment tells them apart), its name on the band and after "până"; the
        // band's second one is the whole day between the morning and the evening
        static readonly (float de, string nume, string pana, Color culoare)[] k_Parti =
        {
            (5f, "dimineața", "dimineața", new Color(0.95f, 0.83f, 0.52f)), (11f, "ziua", "la amiază", new Color(0.93f, 0.68f, 0.26f)),
            (17f, "seara", "seara", new Color(0.79f, 0.42f, 0.17f)), (OreleZilei.VineNoaptea, "noaptea", "la noapte", new Color(0.17f, 0.2f, 0.4f)),
        };
        const float k_Seara = 17f;

        // the hour and the day as the clock writes them
        static float OraScrisa => CineEUnde.LaMinut(TimpSat.Ora);
        static int ZiuaScrisa => TimpSat.Momentul != null ? 1 + Mathf.FloorToInt(CineEUnde.LaMinut(TimpSat.Momentul.OraTotala) / 24f) : 1;

        // the part of the day beside the hour, as the road's page writes it (HartaSectorului.Sosire): four o'clock is no noon
        static string Parte(float ora) => ora >= 14f && ora < k_Seara ? "după-amiaza" : TimpSat.Moment(ora);

        /// <summary>"Mai sunt 3 ore până seara": by day until the evening, in the evening until the night, then until the
        /// morning.</summary>
        static string PanaLaParte(float ora)
        {
            var p = ora >= 5f && ora < k_Seara ? k_Parti[2] : ora >= k_Seara && ora < k_Parti[3].de ? k_Parti[3] : k_Parti[0];
            float ore = Mathf.Repeat(p.de - ora, 24f);
            int min = Mathf.RoundToInt(ore * 60f);
            return $"{(min == 1 || min >= 60 && min < 120 ? "Mai e" : "Mai sunt")} {CineEUnde.Ore(ore)} până {p.pana}";
        }

        // ---------------------------------------------------------------- the card

        void FaTimpul()
        {
            if (m_Semne == null) return;
            m_Semne.fisaTimpului = () =>
            {
                int zi = ZiuaScrisa;
                float ora = OraScrisa;
                var d = Calendar.Data(zi);
                string s = $"Ziua {zi} · {CineEUnde.Ceas(ora)}, {Parte(ora)}\n{PanaLaParte(ora)}.\n<size=50%> </size>\n{MaiAreConvoiul(Grupul.ZileConvoi(zi))} {AjungeGrupul(Grupul.ZileConvoi(zi))}";
                if (m_InSat) s += $"\n<size=50%> </size>\n<i>{Pergament.In(Pergament.MaroStins, Un("ziua de azi, cu ce e de făcut"))}</i>";
                return ($"{d.ziSaptamana}, {d.zi} {d.luna} {d.an}", s);
            };
            m_Semne.fisaSub = SubPiesa;
            InSat(null);
        }

        bool m_InSat;

        // the day's page is of a village: on the big maps and on the road the dial has only its card
        void InSat(VedereSat v)
        {
            m_InSat = v != null && Asezarea(v) != null;
            if (m_Placa != null) PrivireDePeNume(m_InSat);
            if (m_Semne != null) m_Semne.ClicPeCeas = m_InSat ? PanoulZilei : (System.Action)null;
        }

        /// <summary>The village a view is in (its map: harta, satuc); null on the maps above.</summary>
        public static VedereSat Asezarea(VedereSat v)
        {
            var nav = SatNavigare.Instanta;
            for (; v != null && nav != null; v = string.IsNullOrEmpty(v.parinte) ? null : nav.Gaseste(v.parinte))
                if (v.parinte == "sector") return v;
            return null;
        }

        // the days the group's road to Altaris takes: from the hamlet, riding; before it, by the main road or by the way round
        // (PROVISIONAL; the convoy's own class has the same sum: step C3, Convoiul.ZileGrup)
        static int ZileDrum => Povestea.Are("ajuns_satuc") ? 26 : 26 + (Povestea.Are("pod_liber") ? 4 : 10);

        static string Zile(int n) => HartaSectorului.Cate(n, "zi", "zile");

        static string MaiAreConvoiul(int z) =>
            z > 0 ? $"Convoiul orcilor mai are cam {Zile(z)} până la Altaris." : "După socoteala zilelor, convoiul orcilor a ajuns la Altaris.";

        static string AjungeGrupul(int z)
        {
            int drum = ZileDrum, rezerva = z - drum;
            return z <= 0 ? "" : $"Grupului îi trebuie cam {Zile(drum)} de drum: {(rezerva > 0 ? $"ajunge cu vreo {(rezerva == 1 ? "zi" : Zile(rezerva))} înaintea lui." : "nu mai ajunge înaintea lui.")}";
        }

        // ---------------------------------------------------------------- "Ziua de azi"

        bool m_DupaSomn;
        float m_ZiuaPeste;

        /// <summary>The group sleeps until the morning: once the hours have passed and nothing else is on the screen, the new
        /// day's page opens by itself. Under the coins the new day begins with the main road's step: a side story's, met the day
        /// before, was all that the note said on the morning they were to leave (the book pins it back).</summary>
        public void ZiuaDupaSomn()
        {
            m_DupaSomn = true;
            Misiunile.Prinde(null);
        }

        void VeziZiua()
        {
            if (!m_DupaSomn) return;
            var mz = TimpSat.Momentul;
            if (mz == null || mz.OraSeMisca || FereastraDeschisa || m_HudAscuns || m_Prinde || PanouEveniment.Deschis)
            {
                m_ZiuaPeste = Time.unscaledTime + 0.4f;
                return;
            }
            if (Time.unscaledTime < m_ZiuaPeste) return;
            m_DupaSomn = false;
            if (m_InSat) PanoulZilei();
        }

        // Act 1's small board, larger: at the left the time (the day, the convoy, waiting), at the right what there is to do
        void PanoulZilei()
        {
            var mz = TimpSat.Momentul;
            var sat = Asezarea(SatNavigare.Instanta != null ? SatNavigare.Instanta.Curenta : null);
            if (mz == null || mz.OraSeMisca || FereastraDeschisa || m_HudAscuns || m_Prinde || sat == null) return;
            m_Mesaj = m_MesajTine = 0f;
            m_FisaGrup.alpha = 0f;
            var p = PanouMic.Arata(m_Canvas, tema.font, "Ziua de azi", null, false);
            const float marit = 1200f / 860f;
            var tabla = (RectTransform)p.transform.Find("Tabla");
            tabla.sizeDelta *= marit;
            var titlu = tabla.Find("Titlu").GetComponent<TextMeshProUGUI>();
            titlu.fontSize *= 1.2f;
            titlu.rectTransform.anchoredPosition *= marit;
            var corp = (RectTransform)tabla.Find("Corp");
            Ui.Pune(corp, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(956f, 604f), new Vector2(0f, -218f));

            const float st = 440f, dr = 490f, latDr = 466f;   // the left column; where the right one begins, how wide it is
            Pergament.Linie(corp, 464f, 6f, 1.5f, 590f, 0.3f);
            Timpul(corp, st);
            var randuri = AziInSat.Randuri(sat, OraScrisa);
            Pergament.Scrie(corp, tema, "Azi", "Azi în " + Regex.Replace(sat.nume, "^Satul ", ""), 23f, Pergament.Maro, Pergament.Litera.Groasa, dr, 0f, latDr, 30f);
            const float sus = 42f, jos = 506f;
            float pas = Mathf.Min(58f, (jos - sus) / Mathf.Max(1, randuri.Count));
            for (int i = 0; i < randuri.Count; i++) RandulZilei(corp, randuri[i], dr, sus + i * pas, latDr, Mathf.Min(46f, pas - 6f));
            if (randuri.Count == 0)
                Pergament.Scrie(corp, tema, "Nimic", Pergament.Legat("Nu știi încă ce e de făcut aici. Stai de vorbă cu oamenii."), 18f, Pergament.MaroStins, Pergament.Litera.Inclinata, dr, sus + 4f, latDr, 60f);
            Pergament.Scrie(corp, tema, "Tab", Pergament.Legat("Ține apăsat Tab ca să vezi cine e unde."), 16f, Pergament.MaroStins, Pergament.Litera.Inclinata, dr, 536f, 220f, 48f);
            var inchide = PanouMic.Buton(corp, "Închide", new Vector2(214f, 86f), 21f, tema.font);
            Ui.Pune(inchide, Vector2.up, Vector2.up, new Vector2(214f, 86f), new Vector2(dr + latDr - 214f, -518f));
            LaMouse.Pe(inchide.gameObject).clic += p.Inchide;
        }

        // the left side of the page
        void Timpul(RectTransform corp, float w)
        {
            float ora = OraScrisa;
            int zi = ZiuaScrisa;
            var d = Calendar.Data(zi);
            TextMeshProUGUI Rand(string s, float marime, Pergament.Litera fel, float y, float h, Color? c = null, float x = 0f)
            {
                s = Pergament.Legat(s);
                return Pergament.Scrie(corp, tema, "Rand", s, marime, c ?? Pergament.Maro, fel, x, y, w - x, h);
            }

            Rand($"{d.ziSaptamana}, {d.zi} {d.luna} {d.an}", 25f, Pergament.Litera.Groasa, 0f, 34f);
            Rand($"Ziua {zi} · {CineEUnde.Ceas(ora)}, {Parte(ora)}", 18.5f, Pergament.Litera.Dreapta, 34f, 26f, Pergament.MaroStins);

            // the day as a band, from its morning to the next, with the hour's mark on it
            const float yb = 74f, hb = 24f;
            Dunga(corp, 0f, yb, w, hb);
            string acum = TimpSat.Moment(ora);
            for (int i = 0; i < k_Parti.Length; i++)
            {
                float de = k_Parti[i].de, pana = i + 1 < k_Parti.Length ? k_Parti[i + 1].de : k_Parti[0].de + 24f;
                float x = (de - 5f) / 24f * w, l = (pana - de) / 24f * w;
                Felie(corp, x, yb, l, hb, k_Parti[i].culoare);
                bool e = TimpSat.Moment(de) == acum;
                var n = Pergament.Scrie(corp, tema, "Parte", k_Parti[i].nume, 15.5f, e ? Pergament.Maro : Pergament.MaroStins, e ? Pergament.Litera.Groasa : Pergament.Litera.Inclinata,
                                        x - 10f, yb + hb + 4f, l + 20f, 22f, TextAlignmentOptions.Top);
                n.textWrappingMode = TextWrappingModes.NoWrap;
            }
            float xo = Mathf.Repeat(ora - 5f, 24f) / 24f * w;
            Felie(corp, xo - 1.5f, yb - 6f, 3f, hb + 8f, Pergament.Rosu);
            var varf = Ui.Imagine("Acum", corp, null, Pergament.Rosu);
            varf.raycastTarget = false;
            Ui.Pune(varf.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(10f, 10f), new Vector2(xo, -yb + 7f));
            varf.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Rand(PanaLaParte(ora) + ".", 18.5f, Pergament.Litera.Dreapta, 128f, 26f);

            // the convoy's days: those the road takes, then those to spare
            Pergament.Linie(corp, 0f, 166f, w, 1.5f);
            float xt = 0f;
            if (tema.iconConvoi != null)
            {
                var ic = Ui.Imagine("Iconita", corp, tema.iconConvoi);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, Vector2.up, Vector2.up, new Vector2(42f, 38f), new Vector2(0f, -178f));
                xt = 52f;
            }
            Rand("Convoiul orcilor", 21f, Pergament.Litera.Groasa, 183f, 30f, null, xt);
            int z = Grupul.ZileConvoi(zi), drum = ZileDrum;
            var t = Rand(z > 0 ? $"Mai are cam {Zile(z)} până la Altaris." : MaiAreConvoiul(z), 18f, Pergament.Litera.Dreapta, 222f, 50f);
            if (z > 0)
            {
                const float yc = 254f, hc = 26f;
                float ld = w * Mathf.Min(1f, drum / (float)z), lr = w - ld;
                Dunga(corp, 0f, yc, w, hc);
                Scris(Felie(corp, 0f, yc, ld, hc, z > drum ? new Color(0.62f, 0.42f, 0.2f) : new Color(0.62f, 0.2f, 0.13f)), $"drumul: ~{Zile(drum)}");
                if (z > drum) Scris(Felie(corp, ld, yc, lr, hc, new Color(0.36f, 0.5f, 0.24f)), lr > 150f ? $"rezerva: ~{Zile(z - drum)}" : lr > 100f ? $"rezerva: ~{z - drum}" : lr > 34f ? $"~{z - drum}" : "");
                Rand(AjungeGrupul(z), 17.5f, Pergament.Litera.Dreapta, 290f, 50f);
                if (z > drum) Rand("Fiecare zi petrecută aici scade rezerva cu o zi.", 16.5f, Pergament.Litera.Inclinata, 340f, 26f, Pergament.MaroStins);
            }

            // waiting, here where one is: an hour, or until the evening
            Pergament.Linie(corp, 0f, 384f, w, 1.5f);
            Rand("Așteaptă aici", 21f, Pergament.Litera.Groasa, 396f, 30f);
            float panaSeara = ora >= 5f && ora < k_Seara - 1.01f ? k_Seara - ora : 0f;
            // (as wide as their longest rows ask, between the nails of the paper: "până la 17:00 · 11:45 ore" by day; "până mâine,
            // la 00:30" at night, when the first one is alone)
            AsteptareaDe(corp, 0f, panaSeara > 0f ? 178f : 244f, "o oră", CineEUnde.PanaLa(ora, 1f), 1f);
            if (panaSeara > 0f) AsteptareaDe(corp, w - 252f, 252f, "până seara", $"{CineEUnde.PanaLa(ora, panaSeara)} · {OreScurt(panaSeara)}", panaSeara);
            Rand("Așteptatul nu vindecă și nu alungă oboseala: pentru asta e patul.", 16f, Pergament.Litera.Inclinata, 524f, 46f, Pergament.MaroStins);
        }

        // "3 ore", "3:45 ore": short, on a button
        static string OreScurt(float ore)
        {
            int m = Mathf.RoundToInt(ore * 60f);
            return m % 60 == 0 ? CineEUnde.Ore(ore) : $"{m / 60}:{m % 60:00} ore";
        }

        void AsteptareaDe(RectTransform corp, float x, float w, string cat, string pana, float ore)
        {
            var b = PanouMic.Buton(corp, cat, new Vector2(w, 86f), 20f, tema.font);
            Ui.Pune(b, Vector2.up, Vector2.up, new Vector2(w, 86f), new Vector2(x, -430f));
            Centrat(b.Find("Text").GetComponent<TextMeshProUGUI>(), 17f, 28f);
            Centrat(Pergament.Scrie(b, tema, "Pana", pana, 16f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, 0f, 0f, 0f, TextAlignmentOptions.Center), 44f, 24f);
            LaMouse.Pe(b.gameObject).clic += () =>
            {
                PanouMic.Deschis?.Inchide();
                var mz = TimpSat.Momentul;
                if (mz == null || mz.OraSeMisca) return;
                float de = mz.OraTotalaTinta;
                mz.AvanseazaOra(CineEUnde.LaMinut(de + ore) - de, Mathf.Clamp(ore * 0.4f, 1f, 2.5f));   // (to the very minute on the button)
                Trecut(ore);
                Salvare.Acum("waited");
            };
        }

        // what there is to do with someone: his face, his name and the hours, then where and what; dimmed, what can no longer
        // be done today
        void RandulZilei(RectTransform corp, AziInSat.Rand r, float x, float y, float w, float d)
        {
            bool stins = r.stare == 2;
            var semn = r.semn == "monede" ? tema.iconMonede : r.semn == "cal" ? tema.iconCal : string.IsNullOrEmpty(r.semn) ? null : Rucsacul.Icon(r.semn);
            var fata = FataOm.Creeaza(corp, tema, r.cine, r.nume, d, stins, semn);
            Ui.Pune(fata, Vector2.up, Vector2.up, new Vector2(d, d), new Vector2(x + 3f, -y));
            float xt = x + 62f, lat = w - 62f;
            var c = stins ? new Color(0.44f, 0.35f, 0.25f) : Pergament.Maro;
            var ore = Pergament.Scrie(corp, tema, "Ore", r.cand, 16f, stins ? c : Pergament.MaroStins, Pergament.Litera.Inclinata, xt, y + 1f, lat, 24f, TextAlignmentOptions.TopRight);
            ore.textWrappingMode = TextWrappingModes.NoWrap;
            Pergament.Scrie(corp, tema, "Nume", r.nume, 18.5f, c, Pergament.Litera.Groasa, xt, y - 2f, lat, 26f).textWrappingMode = TextWrappingModes.NoWrap;
            string s = r.zona != "" && r.zona != r.nume ? $"{Pergament.In(stins ? c : Pergament.MaroStins, r.zona + ":")} {r.ce}" : r.ce;
            Pergament.Incape(Pergament.Scrie(corp, tema, "Ce", s, 17f, c, Pergament.Litera.Dreapta, xt, y + 22f, lat, 24f), 14f, true);
        }

        // the dark edge of a band, and a part of it
        static void Dunga(RectTransform p, float x, float y, float w, float h) => Felie(p, x - 2f, y - 2f, w + 4f, h + 4f, new Color(0.23f, 0.14f, 0.07f));

        static RectTransform Felie(RectTransform p, float x, float y, float w, float h, Color c)
        {
            var im = Ui.Imagine("Felie", p, null, c);
            im.raycastTarget = false;
            Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return im.rectTransform;
        }

        void Scris(RectTransform felie, string s)
        {
            if (s == "") return;
            var t = Ui.Umbra(Ui.Text("Text", felie, s, 15f, new Color(1f, 0.96f, 0.84f), TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 1f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(t.rectTransform);
        }
    }
}
