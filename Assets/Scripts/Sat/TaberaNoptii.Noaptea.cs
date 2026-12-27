using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The night, told where the evening was planned (in parts: accepted by the author, 23 December 2026; on the tray: with
    /// the look he chose, 25 December). After "Dormi" the tags go, and the tray tells how it went, one part at a time, with
    /// "Mai departe" where "Dormi" was, and at the left the day's clock, whose moon and sun turn as the hours pass.
    /// "Seara": what each one did and brought, the supper, a few words at the fire; they still sit round it. "Noaptea": they
    /// have lain down where they sat, but whoever keeps the watch stays awake. "Dimineața": the dawn over the camp, how each
    /// one woke, what the night left for the day. When the wolves come, the clock stops at their hour, and from that page
    /// one goes to the fight. The sentences are those of <see cref="TreburiTabara.Treci"/>, whatever it writes: here they only
    /// get their place, the face of the one they begin with, and at the row's end what it brought or cost.
    /// </summary>
    public partial class TaberaNoptii
    {
        /// <summary>The night has passed with the camp still on the screen: whoever opened it has no more hours to let
        /// pass.</summary>
        public bool EDimineata { get; private set; }

        // how long the hours of the night take on the clock, and how long before the dawn it stops for the night's own part
        // (PROVISIONAL)
        const float k_SecundeNoapte = 2f, k_SecundeLupi = 1.4f, k_SecundeZori = 2f, k_InainteDeZori = 4f;

        bool m_Culcati, m_SpreZori;   // they lie asleep; the light goes to the dawn
        RectTransform m_Pagina;
        CanvasGroup m_PaginaGrup;
        Action<RectTransform> m_Scrie;
        bool m_Departe;
        readonly List<CanvasGroup> m_Apar = new List<CanvasGroup>();   // the page's rows, which come one after another

        IEnumerator TreceNoaptea(TreburiTabara.Noapte n, Dictionary<Grupul.Membru, int> aseara, string poveste)
        {
            // the evening's words and the tags go; the tray stays
            m_PanouGrup.blocksRaycasts = false;
            var stinse = new[] { m_Seara, m_EticheteLa }.Select(x => x.gameObject.AddComponent<CanvasGroup>()).ToList();
            for (float a = 1f; a > 0f; a -= Time.deltaTime / 0.35f)
            {
                foreach (var g in stinse) g.alpha = a;
                yield return null;
            }
            m_Etaj.gameObject.SetActive(false);
            Destroy(m_Seara.gameObject);
            Cadranul();
            var parti = new Parti(this, n);
            yield return Pagina(p => PaginaSerii(p, parti, poveste));

            var mz = TimpSat.Momentul;
            float seara = mz != null ? mz.OraTotalaTinta : 0f, ora = Mathf.Repeat(seara, 24f), zori = Calatoria.ZoriDupa(seara);
            m_Culcati = true;
            StartCoroutine(Adorm());
            yield return Ceasul(!n.atac ? zori - k_InainteDeZori : ora < 12f ? seara : seara - ora + UrmariLupta.OraLupilor, n.atac ? k_SecundeLupi : k_SecundeNoapte);
            while (m_LaFoc.Count > 0 && m_Culcat < 1f) yield return null;
            DataDeAcum("noapte adâncă");
            if (n.atac)
            {
                m_Lupi = n;
                yield return new WaitForSeconds(0.5f);
                m_Culcati = n.surprinsi;   // seen in time: on their feet
                yield return Pagina(p => PaginaLupilor(p, parti));
                LuptaCuLupii();
                yield break;
            }
            yield return Pagina(p => PaginaNoptii(p, parti));

            ZoriiVin();
            m_Culcati = false;
            yield return Ceasul(zori, k_SecundeZori);
            VremeaDrumului.Tine(mz);   // (the clock may have stood still in the very frame in which it passed the dawn)
            EDimineata = mz != null;
            DataDeAcum("dimineața");
            yield return Pagina(p => PaginaZorilor(p, parti, aseara), true);
            Gata = true;
        }

        // the clock goes on to this hour (counted from the first day's midnight), never back
        IEnumerator Ceasul(float pana, float secunde)
        {
            var mz = TimpSat.Momentul;
            secunde /= Pasul.Viteza;
            if (mz == null)
            {
                yield return new WaitForSeconds(secunde);
                yield break;
            }
            float acum = mz.OraTotalaTinta;
            if (pana > acum) mz.AvanseazaOra(pana - acum, secunde);
            while (mz.OraSeMisca) yield return null;
        }

        // the day's clock, its moon in the window; it stays on the tray from one part to another
        void Cadranul()
        {
            if (m_Tema.ceasRama == null) return;
            var c = (RectTransform)CeasZiNoapte.Creeaza(m_T.fata, m_Tema, 232f, false).transform;
            Ui.Pune(c, Vector2.up, new Vector2(0.5f, 1f), c.sizeDelta, new Vector2(k_XCine + k_LatCine / 2f, -826f));
            var umbra = Tava.Umbra(m_T.fata, k_XCine + k_LatCine / 2f, 900f, 176f, 104f, 0.55f);
            umbra.transform.SetSiblingIndex(c.GetSiblingIndex());
        }

        // ---------------------------------------------------------------- a page

        // a page on the tray, until its button is pressed; the last one stays (the camp goes with it)
        IEnumerator Pagina(Action<RectTransform> scrie, bool ultima = false)
        {
            m_Scrie = scrie;
            m_Departe = false;
            Rescrie();
            m_LaTasta = Departe_;
            m_TastaDe = Time.unscaledTime + 0.6f;
            Ferestre.Schimbat();   // (nor is it closed by a hand that goes on clicking there: Ferestre.Apasat)
            for (float t = 0f; !m_Departe; t += Time.deltaTime)
            {
                // the mouse is heard when the keys are: the button stands where "Dormi" was, and a hurried second click closed a
                // page that nobody had seen yet
                m_PanouGrup.blocksRaycasts = Time.unscaledTime >= m_TastaDe;
                m_PaginaGrup.alpha = Mathf.Clamp01(t / 0.3f);
                for (int i = 0; i < m_Apar.Count; i++) m_Apar[i].alpha = Mathf.Clamp01((t - 0.12f - i * 0.16f) / 0.4f);
                yield return null;
            }
            m_LaTasta = null;
            if (ultima) yield break;
            m_PanouGrup.blocksRaycasts = false;
            for (float a = m_PaginaGrup.alpha; a > 0f; a -= Time.deltaTime / 0.25f)
            {
                m_PaginaGrup.alpha = a;
                yield return null;
            }
            m_Scrie = null;
            Destroy(m_Pagina.gameObject);
        }

        void Departe_() => m_Departe = true;

        // the page drawn (again: what was done in the backpack meanwhile is seen on it)
        void Rescrie()
        {
            if (m_Pagina != null) Destroy(m_Pagina.gameObject);
            m_Apar.Clear();
            m_Pagina = Ui.Nou("Raportul noptii", m_Panou);
            Ui.Pune(m_Pagina, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(1920f, 1080f), Vector2.zero);
            m_PaginaGrup = m_Pagina.gameObject.AddComponent<CanvasGroup>();
            m_Scrie(m_Pagina);
        }

        // a part of the page that comes after the one before it
        RectTransform Apare(RectTransform p, string nume)
        {
            var z = Tava.Zona(p, nume);
            m_Apar.Add(z.gameObject.AddComponent<CanvasGroup>());
            return z;
        }

        // ---------------------------------------------------------------- what the night's sentences hold

        // a sentence: whose it is (his face), or a small picture; the words; what it brought or cost
        class Rand
        {
            public Grupul.Membru cine;
            public Sprite semn;
            public string text, pret;
            public bool bine, rau;   // the price a gain; the words a trouble
        }

        // the night's sentences, each in its part (TreburiTabara.Noapte says where the fire, the night and the morning begin)
        class Parti
        {
            public readonly TreburiTabara.Noapte n;
            public readonly Rand cina, focul;
            public readonly List<Rand> fapte, noaptea, zorii;

            public Parti(TaberaNoptii t, TreburiTabara.Noapte n)
            {
                this.n = n;
                int foc = Mathf.Clamp(n.foc, 0, n.linii.Count), noapte = Mathf.Clamp(n.noaptea, foc, n.linii.Count), dimineata = Mathf.Clamp(n.dimineata, noapte, n.linii.Count);
                var linii = n.linii.Select(t.DinLinie).ToList();
                focul = foc < noapte ? linii[foc] : new Rand { text = "" };
                cina = foc + 1 < noapte ? linii[foc + 1] : new Rand { text = "" };
                fapte = linii.Take(foc).ToList();
                if (cina.cine != null)
                {
                    // the supper cooked by one of them is among what they did
                    fapte.Add(new Rand { cine = cina.cine, text = cina.text });
                    cina.text = n.arde ? "Cina în jurul focului." : "Cina pe întuneric, fără foc.";
                }
                fapte.AddRange(linii.Take(noapte).Skip(foc + 2));
                noaptea = linii.Take(dimineata).Skip(noapte).ToList();
                if (!n.atac) noaptea.Insert(0, t.Straja());
                if (!n.atac && t.m_Ploua) noaptea.Insert(1, new Rand { semn = t.m_Tema.Vreme(VremeaDrumului.Ploaie), text = "A plouat toată noaptea." });
                zorii = linii.Skip(dimineata).ToList();
            }
        }

        // in the quiet of the night: who kept watch
        Rand Straja()
        {
            var straja = m_Membri.Where(DeStraja).ToList();
            bool caini = TreburiTabara.PazaLa(0, m_Popas) > 0;
            if (straja.Count == 0 && !caini && Animale.DambLaFoc(m_ArdeAzi)) return new Rand { semn = m_Tema.iconZimbrac, text = $"{Animale.Zimbrac} a dormit lângă foc: noaptea a fost liniștită." };
            return straja.Count == 0 ? new Rand { semn = Iconita("Straja"), text = caini ? "Au vegheat câinii stânei: noaptea a fost liniștită." : "Nimeni n-a vegheat, dar noaptea a fost liniștită." }
                : new Rand { cine = straja[0], text = $"{TreburiTabara.Nume(straja)} {(TreburiTabara.MaiMulti(straja) ? "au" : "a")} vegheat. Nicio fiară nu s-a apropiat." };
        }

        static readonly Regex k_Colorat = new Regex(@"^(.*?)\s*<color=#(8CF273|FF735C)>(.*?)</color>\s*$", RegexOptions.Singleline);

        // a row out of the night's words
        Rand DinLinie(string l)
        {
            var r = new Rand { text = l };
            var p = k_Colorat.Match(l);   // (what stands at the end in green or in red)
            if (p.Success)
            {
                bool verde = p.Groups[2].Value == "8CF273";
                if (p.Groups[1].Length == 0) (r.text, r.rau) = (p.Groups[3].Value, !verde);
                else (r.text, r.pret, r.bine) = (p.Groups[1].Value, p.Groups[3].Value.Trim('(', ')'), verde);
            }
            r.text = FaraOra(r.text);
            r.cine = m_Membri.FirstOrDefault(m => r.text.StartsWith(Numele(m) + " ") || r.text.StartsWith(Numele(m) + ",") || r.text.StartsWith($"Cuvântul dat lui {Numele(m)} "));
            if (r.cine == null)
                r.semn = DinRucsac(r.text) is { } luat ? luat : r.text.Contains(Animale.Zimbrac) ? m_Tema.iconZimbrac : r.text.StartsWith("Pătura de șa") ? Animale.Lucrul("PaturaDeSa") : r.text.Contains("păstrăvi") ? m_Tema.iconRatii : r.text.Contains("ploștile") ? Ratia.Al("apa")?.Imagine : Iconita(r.text.Contains("brațe") || r.text.Contains("un braț") ? "Lemne" : r.text.Contains("lup") ? "Straja" : r.text.Contains("armur") ? "Nicovala" : r.text.Contains("Somnul") ? "Odihna" : r.text.Contains("mâncare") || r.text.Contains("Cina") ? "LaCeaun" : "Straja");
            return r;
        }

        // (over them stands already which part of the night it is)
        static string FaraOra(string text)
        {
            foreach (var ora in new[] { "Noaptea, ", "Dimineața, " })
                if (text.StartsWith(ora)) return char.ToUpper(text[ora.Length]) + text.Substring(ora.Length + 1);
            return text;
        }

        // ---------------------------------------------------------------- the three parts, and the wolves' page

        void PaginaSerii(RectTransform p, Parti n, string poveste)
        {
            // (beside a few words at the fire, or with many rows, they keep to the left of the button and go down as far as it does)
            // (who rested and who stays awake too: the page says what each did)
            var randuri = new List<Rand>(n.fapte);
            var odihna = m_Membri.Where(m => m_Treburi[m] == Treaba.Odihna && m.noptiFlamand == 0).ToList();
            var straja = m_Membri.Where(DeStraja).ToList();
            var ceai = m_Membri.FirstOrDefault(m => m_Treburi[m] == Treaba.Musetel);   // (his tea is told of in the morning, when it is drunk)
            if (ceai != null) randuri.Add(new Rand { cine = ceai, text = $"{Numele(ceai)} a pregătit mușețelul pentru ceaiul de dimineață." });
            if (odihna.Count > 0) randuri.Add(new Rand { cine = odihna.Count == 1 ? odihna[0] : null, semn = Iconita("Odihna"), text = odihna.Count == m_Membri.Count ? "Fiecare s-a odihnit la locul lui." : $"{TreburiTabara.Nume(odihna)} {(TreburiTabara.MaiMulti(odihna) ? "s-au" : "s-a")} odihnit." });
            if (straja.Count > 0) randuri.Add(new Rand { cine = straja[0], text = $"{TreburiTabara.Nume(straja)} {(TreburiTabara.MaiMulti(straja) ? "au" : "a")} rămas de strajă." });
            bool vorbe = poveste.Length > 0, ingust = vorbe || randuri.Count > 5;
            Stanga(p, "Seara", n.cina, m_Tema.iconRatii);
            Desparte(p, 394f);
            m_T.Rand(p, "Ce a făcut fiecare", m_T.titlu, 28f, Tava.Aur, k_XCarti, 790f);
            Insira(p, randuri, k_XCarti, (ingust ? 1408f : 1880f) - k_XCarti, 822f, ingust ? 1052f : 990f, 25f);
            if (vorbe) LaFoc(p, poveste);
            Fapta(p, "Mai departe", null, Departe_);
        }

        void PaginaNoptii(RectTransform p, Parti n)
        {
            Stanga(p, "Noaptea", n.focul, m_Tema.iconFoc);
            Desparte(p, 394f);
            // (from the fourth row on they come down beside the button, and all keep to its left)
            Insira(p, n.noaptea, k_XCarti + 20f, (n.noaptea.Count > 3 ? 1456f : 1880f) - k_XCarti - 20f, 784f, 1030f, 29f, true);
            Fapta(p, "Mai departe", null, Departe_);
        }

        void PaginaLupilor(RectTransform p, Parti n)
        {
            Stanga(p, "Noaptea", n.focul, m_Tema.iconFoc);
            Desparte(p, 394f);
            // the wolves first, large; then what counts in the fight that comes; what stays for tomorrow apart, under its own name
            var lupi = n.noaptea.Take(1).ToList();
            var acum = n.noaptea.Skip(1).ToList();
            if (!n.n.surprinsi) acum.Insert(0, new Rand { semn = Iconita("Straja"), text = "Suntem pregătiți.", pret = $"+{TreburiTabara.PregatitiPrecizie} precizie, primele {TreburiTabara.PregatitiRunde} runde", bine = true });
            var maine = n.zorii.Concat(n.n.maine.Select(x => new Rand { text = x, rau = Rau(x), semn = Semnul(x) })).ToList();
            bool singuri = acum.Count + maine.Count == 0;
            float jos = Insira(p, lupi, k_XCarti, 1408f - k_XCarti, 780f, singuri ? 1040f : 860f, 28f, singuri);
            jos = Insira(p, acum, k_XCarti, 1408f - k_XCarti, jos + 14f, Mathf.Min(jos + 14f + 44f * acum.Count, 1052f - (maine.Count > 0 ? 44f + 22f * maine.Count : 0f)), 21f);
            if (maine.Count > 0)
            {
                m_T.Rand(p, "Pentru mâine", m_T.fi, 21f, Tava.CremStins, k_XCarti, jos + 26f);
                Insira(p, maine, k_XCarti, 1408f - k_XCarti, jos + 44f, 1052f, 21f);
            }
            Desparte(p, 1456f);
            m_T.Rand(p, "Acum", m_T.titlu, 28f, Tava.Aur, k_XNoapte, 790f);
            for (int i = 0; i < m_LaRand.Count; i++)
            {
                var m = m_LaRand[i];
                float x = k_XNoapte + i % 2 * 204f, y = 820f + i / 2 * 58f, d = 46f;
                Fata(p, m, x, y, d, false);
                m_T.Rand(p, $"{m.viata} din {m.ViataMax}", m_T.fb, 20f, m.viata * 4 < m.ViataMax ? Rosu : Tava.Crem, x + d + 12f, y + 13f, 0f, 136f);
                Tava.Bara(p, x + d + 13f, y + 30f, 130f, 9f, (float)m.viata / Mathf.Max(1, m.ViataMax));
            }
            Fapta(p, "La luptă", Pictograme.Sabii, Departe_);
        }

        // what is bad among the things left for the day (its rows have no colour of their own), and the picture of each
        static bool Rau(string x) => !InSa(x) && x.Contains("obosi") || x.Contains("flămân") || x.Contains("rana încă");

        // (the one who sleeps in the saddle is tired no more)
        static bool InSa(string x) => x.Contains(" în șa, ");

        Sprite Semnul(string x) => InSa(x) ? m_Tema.iconCal : x.Contains("obosi") ? m_Tema.iconObosit : x.Contains("flămân") ? m_Tema.stareFlamand : x.Contains("rana încă e grea") ? m_Tema.RanaGrea : x.Contains("rana încă") ? m_Tema.stareSangerare
            : Iconita(x.Contains("iscoada") ? "Iscoada" : x.Contains("urmele") ? "Urmele" : x.Contains("scuțite") ? "Ascutirea" : x.Contains("vegheat") ? "Straja" : "Povestea");

        void PaginaZorilor(RectTransform p, Parti n, Dictionary<Grupul.Membru, int> aseara)
        {
            // at the left what the dawn has brought, and the tea then among the day's rows; on a dawn like the night, the tea
            string vremea = VremeaDrumului.Dimineata(m_Ploua);
            var ceai = n.zorii.FirstOrDefault();
            Stanga(p, "Dimineața", vremea != null ? new Rand { text = vremea } : ceai, null);
            Desparte(p, 394f);
            const float mijloc = 925f;   // (between the lines at 394 and 1456)
            m_T.Rand(p, "Cum s-au trezit", m_T.titlu, 28f, Tava.Aur, mijloc, 790f, 0.5f);
            int cati = m_LaRand.Count;
            float lat = Mathf.Min(k_LatCarte, (1408f - k_XCarti - k_Gol * (cati - 1)) / cati);
            for (int i = 0; i < cati; i++) Trezit(Apare(p, "Trezit " + Numele(m_LaRand[i])), m_LaRand[i], aseara, mijloc - (cati * lat + (cati - 1) * k_Gol) / 2f + i * (lat + k_Gol), lat);
            ZiuaPeScurt(p, vremea != null && ceai != null, n.n.inSa);
            bool drum = Calatoria.Activa;   // (at the garrison's bridge: no road yet)
            Fapta(p, drum ? "La drum" : "Mai departe", drum ? Animale.SemnMers(m_Tema) : null, Departe_);
        }

        // ---------------------------------------------------------------- the pieces

        // the part's name over the clock; under it what the camp used up
        void Stanga(RectTransform p, string titlu, Rand r, Sprite semn)
        {
            const float mijloc = k_XCine + k_LatCine / 2f;
            m_T.Rand(p, titlu, m_T.titlu, 34f, Tava.Aur, mijloc, 796f, 0.5f);
            if (r == null || r.text.Length == 0) return;
            float y = 983f, lat = k_LatCine;
            var f = r.rau ? m_T.fb : m_T.f;
            var randuri = Randurile(r.text, f, 20f, lat);
            // (its rows about as long as one another)
            for (var l = randuri; lat > 100f && l.Count == randuri.Count; l = Randurile(r.text, f, 20f, lat -= 10f)) randuri = l;
            foreach (var rand in randuri)
            {
                m_T.Rand(p, rand, f, 20f, r.rau ? Rosu : Tava.Crem, mijloc, y, 0.5f);
                y += 25f;
            }
            if (r.pret == null) return;
            y += 5f;
            float w = Mathf.Min(k_LatCine, m_T.Lat(r.pret, m_T.fb, 21f)), x = mijloc - w / 2f;
            if (semn != null)
            {
                Tava.Umbra(p, x - 6f, y + 3f, 20f, 18f, 0.6f);
                Tava.Desen(p, semn, Tava.Potrivit(semn, x - 6f, y, 30f, 30f));
                x += 20f;
            }
            m_T.Rand(p, r.pret, m_T.fb, 21f, r.bine ? Verde : Tava.CremStins, x, y, 0f, k_LatCine);
        }

        // rows one under another: whose each is, his words, and after them what they brought; the letters as large as fit, then the
        // faces beside them (on a night with many rows these give way first), and what is left free shared out between the rows,
        // or (la_mijloc) over and under them. Where the last one ends
        float Insira(RectTransform p, List<Rand> randuri, float x, float lat, float sus, float jos, float litera, bool la_mijloc = false)
        {
            if (randuri.Count == 0) return sus;
            List<(Rand r, List<string> t, float h)> Rupte(float fata) => randuri.Select(r =>
            {
                float loc = lat - fata - 14f - (r.pret != null ? Latul(r.pret, m_T.fb, litera) + litera : 0f);
                var t = Randurile(r.text, r.rau ? m_T.fb : m_T.f, litera, loc);
                return (r, t, Mathf.Max(t.Count * litera * 1.2f, fata));
            }).ToList();
            float Inalt(float fata) => Rupte(fata).Sum(q => q.h) + 3f * (randuri.Count - 1);
            float Mic() => Mathf.Round(litera * 1.2f);
            while (litera > 14f && Inalt(Mic()) > jos - sus) litera -= 1f;
            float d = Mathf.Round(litera * 1.75f);
            while (d > Mic() && Inalt(d) > jos - sus) d -= 1f;
            var rupte = Rupte(d);

            float intre = 3f + Mathf.Clamp((jos - sus - Inalt(d)) / randuri.Count, 0f, litera * 0.5f);
            float y = la_mijloc ? (sus + jos - rupte.Sum(q => q.h) - intre * (randuri.Count - 1)) / 2f : sus;
            foreach (var (r, t, h) in rupte)
            {
                var z = Apare(p, "Rand");
                float mijloc = y + h / 2f;
                if (r.cine != null) Fata(z, r.cine, x, mijloc - d / 2f, d, false);
                else if (r.semn != null)
                {
                    Tava.Umbra(z, x + d / 2f, mijloc + 3f, d * 0.62f, d * 0.56f, 0.6f);
                    Tava.Desen(z, r.semn, Tava.Potrivit(r.semn, x + d / 2f, mijloc, d, d), Tava.Rgb(221, 224, 232));
                }
                float Linia(int i) => mijloc + (i - (t.Count - 1) / 2f) * litera * 1.2f - 1f;
                float pana = 0f;
                for (int i = 0; i < t.Count; i++) pana = Tava.Lat(m_T.Rand(z, t[i], r.rau ? m_T.fb : m_T.f, litera, r.rau ? Rosu : Tava.Crem, x + d + 14f, Linia(i)));
                if (r.pret != null) m_T.Rand(z, r.pret, m_T.fb, litera, r.bine ? Verde : Rosu, x + d + 14f + pana + litera, Linia(t.Count - 1));
                y += h + intre;
            }
            return y - intre;
        }

        // a few words at the fire: who says them, and beside his name what he says
        void LaFoc(RectTransform p, string poveste)
        {
            Desparte(p, 1456f);
            m_T.Rand(p, "La foc", m_T.titlu, 28f, Tava.Aur, k_XNoapte, 790f);
            var replici = Ui.Legat(poveste).Split('\n').Select(x => x.Split('|')).Where(x => x.Length == 2).ToList();   // (no word alone on a last row)
            float nume = replici.Max(x => m_T.Lat(x[0], m_T.fb, 19f)) + 14f, m = 20f, lat = k_LatNoapte - nume;
            while (m > 15f && replici.Sum(x => m_T.Randuri(x[1], m_T.fi, m, lat)) * m * 1.25f + 7f * replici.Count > 176f) m -= 1f;
            float y = 826f;
            foreach (var r in replici)
            {
                var z = Apare(p, "Vorba");
                m_T.Rand(z, r[0], m_T.fb, 19f, Tava.Aur, k_XNoapte, y);
                y += m_T.Paragraf(z, r[1], m_T.fi, m, m * 1.25f, Tava.Crem, k_XNoapte + nume, y, lat) * m * 1.25f + 7f;
            }
        }

        // how one of them woke, on his card: his face, his health, what the night gave or took, what still weighs on him
        void Trezit(RectTransform p, Grupul.Membru m, Dictionary<Grupul.Membru, int> aseara, float x, float lat)
        {
            var c = Ui.Nou("Card", p);
            Tava.La(c, x, k_YCarti, lat, k_InaltCarte);
            Tava.Pune(c, "Tabara/cartonas", 0f, 0f, lat, k_InaltCarte);
            float d = 88f, mijloc = lat / 2f;
            Fata(c, m, mijloc - d / 2f, 14f, d, false);
            m_T.Rand(c, Numele(m), m_T.fb, 22f, Tava.Crem, mijloc, 122f, 0.5f, lat - 10f);
            Tava.Bara(c, 20f, 139f, lat - 40f, 11f, (float)m.viata / Mathf.Max(1, m.ViataMax));
            m_T.Rand(c, $"{m.viata} din {m.ViataMax}", m_T.fb, 20f, m.viata * 4 < m.ViataMax ? Rosu : Tava.Crem, mijloc, 167f, 0.5f);
            int cat = aseara.TryGetValue(m, out int v) ? m.viata - v : 0;
            var randuri = new List<(string, Color)>();
            if (cat != 0) randuri.Add(($"{(cat > 0 ? "+" : "−")}{Mathf.Abs(cat)} viață", cat > 0 ? Verde : Rosu));
            string greu = Apasa(m);
            if (greu.Length > 0) randuri.Add((greu, Rosu));
            for (int i = 0; i < randuri.Count; i++) m_T.Rand(c, randuri[i].Item1, m_T.f, 20f, randuri[i].Item2, mijloc, 191f + 23f * i, 0.5f, lat - 8f);
        }

        // what still weighs on him in the morning, in a word or two
        static string Apasa(Grupul.Membru m)
        {
            string a = SocotealaNoptii.A(m);
            var l = new List<string>();
            if (m.noptiOtrava > 0) l.Add("otrăvit" + a);
            if (m.noptiSangerare > 0) l.Add("sângerează");
            if (m.noptiRanaGrea > 0) l.Add("rană grea");
            if (m.noptiFlamand > 0) l.Add("flămând" + a);
            if (m.obosit) l.Add("obosit" + a);
            return string.Join(", ", l.Take(2));
        }

        // what the night left for the day, and how far they still have to go
        void ZiuaPeScurt(RectTransform p, bool ceai, Grupul.Membru inSa)
        {
            Desparte(p, 1456f);
            m_T.Rand(p, "Ziua, pe scurt", m_T.titlu, 28f, Tava.Aur, k_XNoapte, 790f);
            var l = new List<(Sprite semn, string text, bool rau, string cat, Color c)>();
            if (Calatoria.Activa) l.Add((Animale.SemnMers(m_Tema), "Drumul", false, $"încă {HartaSectorului.Durata(OreRamase)}", Tava.Crem));
            l.Add((m_Tema.iconRatii, "Rații · lemne", false, $"{Grupul.Ratii} · {Grupul.Lemne}", Grupul.Ratii < m_Membri.Count ? Rosu : Tava.Crem));   // (red: no supper for everybody)
            if (TreburiTabara.Pregatiti) l.Add((Iconita("Iscoada"), "Gata de orice luptă", false, $"+{TreburiTabara.PregatitiPrecizie} precizie", Verde));
            else if (TreburiTabara.PregatitiFiare) l.Add((Iconita("Urmele"), "Gata de fiare", false, $"+{TreburiTabara.PregatitiPrecizie} precizie", Verde));
            if (TreburiTabara.Curaj) l.Add((Iconita("Povestea"), "Curaj", false, $"+{TreburiTabara.CurajPrecizie} precizie, +{TreburiTabara.CurajPrecizie}% critic", Verde));
            if (TreburiTabara.Ascutit) l.Add((Iconita("Ascutirea"), "Arme ascuțite", false, $"+{TreburiTabara.AscutitDauna}% daune", Verde));
            if (ceai) l.Add((Iconita("Musetel"), m_Treburi.ContainsValue(Treaba.Musetel) ? "Ceaiul lui Elian" : "Ceaiul de mușețel", false, m_Membri.Any(m => m.obosit) ? "fără otravă" : "fără oboseală", Verde));   // (hunger's tiredness stays)
            if (inSa != null) l.Add((m_Tema.iconCal, $"{Numele(inSa)} doarme în șa", false, "fără oboseală", Verde));
            int vreme = VremeaDrumului.Acum;
            if (vreme != VremeaDrumului.Senin)
            {
                var (ce, cat) = VremeaDrumului.PeScurt(vreme);
                l.Add((m_Tema.Vreme(vreme), ce, true, cat, Rosu));
            }
            // (who they are is on their cards)
            void Greu(Sprite semn, List<Grupul.Membru> cine, string unul, string mai, string cat)
            {
                if (cine.Count == 0) return;
                l.Add((semn, cine.Count == 1 ? $"{Numele(cine[0])} e {unul}{SocotealaNoptii.A(cine[0])}" : (cine.Count == m_Membri.Count ? "Toți" : cine.Count.ToString()) + " sunt " + mai, true, cat, Rosu));
            }
            Greu(m_Tema.iconObosit, m_Membri.Where(m => m.obosit).ToList(), "obosit", "obosiți", $"−{TreburiTabara.ObositPrecizie} precizie");
            Greu(m_Tema.stareFlamand, m_Membri.Where(m => m.noptiFlamand > 0).ToList(), "flămând", "flămânzi", "întâi la cină");
            Greu(m_Tema.RanaGrea, m_Membri.Where(m => m.noptiRanaGrea > 0).ToList(), "greu rănit", "greu răniți", $"−{Lupta.Socoteala.RanaGreaPrecizie} precizie");
            Greu(m_Tema.stareSangerare, m_Membri.Where(m => m.noptiSangerare > 0 || m.noptiOtrava > 0).ToList(), "tot rănit", "tot răniți", "");
            float pas = Mathf.Min(k_Rand, 176f / l.Count);
            for (int i = 0; i < l.Count; i++)
            {
                // (its colour is about the rations: the wood after them keeps its own)
                int lemne = l[i].semn == m_Tema.iconRatii ? l[i].cat.IndexOf(" · ") : -1;
                RandScurt(Apare(p, "Rand"), k_YRand + pas * i, l[i].semn, l[i].text, l[i].rau, pas,
                    lemne < 0 ? new[] { (l[i].cat, l[i].c) } : new[] { (l[i].cat.Substring(0, lemne), l[i].c), (l[i].cat.Substring(lemne), Tava.Crem) });
            }
        }
    }
}
