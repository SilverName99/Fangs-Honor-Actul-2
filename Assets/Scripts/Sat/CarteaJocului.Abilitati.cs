using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The book's tab of the abilities: chosen on the left page, read on the right one. On the left the four one enters a
    /// fight with and, under them, all of his: the mouse over one opens it on the right, a click makes it active or puts it
    /// aside (<see cref="AbilitatiActive"/>, the same rule as before a fight). On the right its picture, its numbers for this
    /// very person, whom it reaches and what it leaves; each is explained at the foot of the page. What he does not know yet
    /// is there too, under a lock, with where it is learned (asked by the author).
    /// </summary>
    public partial class CarteaJocului
    {
        const float k_Casuta = 92f, k_CasutaPas = 111f, k_IcoanaPas = 130f;

        // up to four, all of his are the ones he can enter a fight with: one row of them, larger, instead of the same four twice
        bool m_UnRand;
        float m_LatIcoana, m_IcoaneY, m_IcoanaRand;

        // one of the abilities on the left page
        class Icoana
        {
            public Abilitate a;
            public Image fond, chenar, buton;
        }

        readonly List<Icoana> m_Icoane = new List<Icoana>();
        readonly List<Abilitate> m_Active = new List<Abilitate>();
        RectTransform m_LocActive, m_LocAbilitate;
        TextMeshProUGUI m_CateActive, m_Indrumare;
        Abilitate m_Citita, m_DeCitit;
        float m_CandCitesc;

        void Abilitati()
        {
            Fete();
            m_Citita = m_DeCitit = null;
            m_Icoane.Clear();
            m_Active.Clear();
            var f = m_Ales?.fisa;
            if (f == null) return;
            m_Active.AddRange(f.ActiveLaInceput());   // with what he has learned since
            m_UnRand = f.abilitati.Count <= AbilitatiActive.CelMult;
            (m_LatIcoana, m_IcoaneY, m_IcoanaRand) = m_UnRand ? (112f, 284f, 186f) : (81f, 478f, 150f);

            float mijloc = k_St + k_StLat / 2f;
            if (!m_UnRand) Scrie("Cele active", 44f, k_St, 212f, 300f, 52f, TextAlignmentOptions.TopLeft, true);
            m_CateActive = Scrie("", 31f, k_St + k_StLat - 200f, 221f, 200f, 40f, TextAlignmentOptions.TopRight);
            m_CateActive.color = CernealaMaro;
            m_LocActive = Ui.Nou("Active", m_Pagina);
            Ui.Pune(m_LocActive, Vector2.up, Vector2.up, new Vector2(k_CasutaPas * 3f + k_Casuta, k_Casuta), new Vector2(mijloc - (k_CasutaPas * 3f + k_Casuta) / 2f, -268f));
            m_LocActive.gameObject.SetActive(!m_UnRand);
            m_Indrumare = Scrie("", 29f, k_St - 6f, m_UnRand ? 474f : 368f, k_StLat + 12f, 38f, TextAlignmentOptions.Top);
            m_Indrumare.name = "Indrumare";
            m_Indrumare.textWrappingMode = TextWrappingModes.NoWrap;
            m_Indrumare.enableAutoSizing = true;
            m_Indrumare.fontSizeMax = 29f;
            m_Indrumare.fontSizeMin = 24f;

            Scrie("Toate abilitățile", 44f, k_St, m_UnRand ? 212f : 412f, 400f, 52f, TextAlignmentOptions.TopLeft, true);
            for (int i = 0; i < Mathf.Min(8, f.abilitati.Count); i++) FaIcoana(f, f.abilitati[i], i);
            // where the locked ones are learned
            int randuri = (Mathf.Min(8, f.abilitati.Count) + 3) / 4;
            float y = m_IcoaneY + randuri * m_IcoanaRand + (m_UnRand ? 50f : 6f);
            var c = Coloana("De invatat", k_St, y, k_StLat, k_JosPagina - y);
            foreach (var a in f.abilitati.Where(a => !f.Stie(a) && !string.IsNullOrEmpty(a.seInvata)))
            {
                var l = Ui.Imagine("Lacat", c.cont, m_Tema.lacat);
                l.preserveAspect = true;
                l.raycastTarget = false;
                Ui.Pune(l.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(30f, 30f), new Vector2(17f, -c.y - 21f));
                Rand(c, $"<b>{a.nume}</b>: {char.ToLower(a.seInvata[0])}{a.seInvata.Substring(1)}", FonturiActul1.Caveat, 33f, CernealaMaro, 1.2f, stanga: 42f, jos: 8f);
            }
            c.Gata();

            m_LocAbilitate = Ui.Nou("Abilitatea", m_Pagina);
            Ui.Umple(m_LocAbilitate);
            Lamurire("Ține mouse-ul pe un rând: aici scrie ce înseamnă.");
            var noua = f.abilitati.FirstOrDefault(a => Noutati.E(Noutati.Abilitatea(f.nume, a)));   // (just learned: the one to read)
            Noutati.Vazut(Noutati.Abilitatile(f.nume));
            ImprospateazaActive();
            Indruma(null);
            Citeste(noua != null ? noua : m_Active.Count > 0 ? m_Active[0] : f.abilitati.FirstOrDefault());
        }

        // a text of the page, at x and y (from the page's top), in the book's pixels
        TextMeshProUGUI Scrie(string s, float marime, float x, float y, float w, float h, TextAlignmentOptions al, bool titlu = false) =>
            Text(s, marime, new Vector2(x, -y), new Vector2(w, h), al, titlu);

        // one of all his abilities: its picture on the wooden button, its name under it
        void FaIcoana(FisaLuptator f, Abilitate a, int i)
        {
            bool stie = f.Stie(a);
            float x = k_St + k_StLat / 2f + (i % 4 - (Mathf.Min(4, f.abilitati.Count) - 1) / 2f) * k_IcoanaPas, y = m_IcoaneY + i / 4 * m_IcoanaRand;
            var fond = Ui.Imagine("Abilitate " + a.nume, m_Pagina, m_Forme.rotunjit, Color.clear);   // the ground under the one read; takes the mouse
            fond.type = Image.Type.Sliced;
            fond.pixelsPerUnitMultiplier = 16f / 10f;
            Ui.Pune(fond.rectTransform, Vector2.up, new Vector2(0.5f, 1f), new Vector2(k_IcoanaPas - 4f, m_IcoanaRand - 4f), new Vector2(x, -(y - 8f)));
            var b = Ui.Imagine("Buton", fond.transform, m_Tema.buton);
            Ui.Pune(b.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(m_LatIcoana, m_LatIcoana), new Vector2(0f, -8f));
            b.raycastTarget = false;
            b.color = stie ? Color.white : new Color(0.6f, 0.55f, 0.5f, 1f);
            b.gameObject.AddComponent<CanvasGroup>();
            // a gold line round the active ones
            var chenar = Ui.Imagine("Chenar", b.transform, m_Forme.chenar, new Color(0.93f, 0.67f, 0.16f));
            chenar.type = Image.Type.Sliced;
            chenar.pixelsPerUnitMultiplier = 1.6f;
            chenar.raycastTarget = false;
            Ui.Umple(chenar.rectTransform, -2f, -2f);
            var ic = Ui.Imagine("Iconita", b.transform, a.iconita);
            Ui.Umple(ic.rectTransform, m_LatIcoana * 0.16f, m_LatIcoana * 0.16f);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            ic.color = stie ? Color.white : new Color(0.55f, 0.5f, 0.45f, 0.75f);
            if (!stie)
            {
                var l = Ui.Imagine("Lacat", b.transform, m_Tema.lacat);
                Ui.Pune(l.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), new Vector2(-6f, 8f));
                l.preserveAspect = true;
                l.raycastTarget = false;
            }
            var n = Scris(fond.transform, a.nume, 27f, stie ? Cerneala : CernealaStinsa, TextAlignmentOptions.Top);
            n.name = "Nume";
            Linie(n, 0.92f);
            // (a word longer than its place would be cut in two: its letters are smaller instead)
            const float lat = k_IcoanaPas - 2f;
            while (n.fontSize > 22f && a.nume.Split(' ').Any(c => n.GetPreferredValues(c, 1000f, 60f).x > lat - 1f)) n.fontSize -= 0.5f;
            Ui.Pune(n.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(lat, 54f), new Vector2(0f, -(8f + m_LatIcoana + 2f)));
            if (Noutati.E(Noutati.Abilitatea(f.nume, a))) SemnNou.Pune(b.transform, m_Tema, 28f, Vector2.one, new Vector2(-6f, -6f));
            var o = new Icoana { a = a, fond = fond, chenar = chenar, buton = stie ? b : null };
            m_Icoane.Add(o);
            var lm = LaMouse.Pe(fond.gameObject);
            lm.intra = () => { DeCitit(a); b.transform.localScale = Vector3.one * 1.05f; };
            lm.iese = () => { DeCitit(null); b.transform.localScale = Vector3.one; };
            lm.clic = () => Comuta(a);
        }

        // the mouse over an ability opens it, but only once it has stopped there: on its way to the right page it passes over
        // the others
        void DeCitit(Abilitate a)
        {
            if (m_Foaie != null) a = null;   // (a leaf turns: under the mouse is still the one before)
            m_DeCitit = a;
            m_CandCitesc = Time.unscaledTime + 0.1f;
        }

        void CitesteCandEVremea()
        {
            if (m_DeCitit == null || Time.unscaledTime < m_CandCitesc) return;
            var a = m_DeCitit;
            m_DeCitit = null;
            if (a != m_Citita) Citeste(a);
        }

        float m_Schimbate = -1f;   // when the active ones last changed
        Vector2 m_UndeSchimbate;   // and where the mouse was then

        /// <summary>Opened during a fight: the active ones are only read, they are chosen before it.</summary>
        public bool DoarDeCitit;

        // makes it active or puts it aside, or says why not
        void Comuta(Abilitate a)
        {
            if (DoarDeCitit)
            {
                if (m_Foaie == null) Citeste(a);
                return;
            }
            // (the second click of a double one, in the same place: by then another of the active ones has come under the mouse)
            if (m_Foaie != null || Time.unscaledTime < m_Schimbate + 0.3f && (InterfataSat.Mouse - m_UndeSchimbate).sqrMagnitude < 64f) return;
            m_DeCitit = null;
            string deCeNu = AbilitatiActive.Comuta(m_Ales.fisa, m_Active, a);
            Indruma(deCeNu);
            if (deCeNu == null)
            {
                m_Schimbate = Time.unscaledTime;
                m_UndeSchimbate = InterfataSat.Mouse;
                ImprospateazaActive();
            }
            Citeste(a);
        }

        // the row under the active ones: what a click does, or why the last one did nothing
        void Indruma(string deCeNu)
        {
            if (deCeNu == null && !DoarDeCitit && m_Ales?.fisa != null && m_Active.Count > 0 && !m_Active.Exists(a => a != null && a.Loveste && a.PeInamici))
                deCeNu = $"Fără nicio lovitură, {FoileRucsacului.Prenume(m_Ales)} nu poate răni pe nimeni.";
            m_Indrumare.text = deCeNu ?? (DoarDeCitit ? "Se aleg înainte de luptă. Acum doar se citesc." : m_UnRand ? "Un clic o lasă deoparte sau o ia iar în luptă." : "Un clic pe una știută o pune aici sau o scoate.");
            m_Indrumare.color = deCeNu != null ? CernealaRosie : CernealaMaro;
        }

        void ImprospateazaActive()
        {
            m_CateActive.text = $"{m_Active.Count} din {AbilitatiActive.CelMult}{(m_UnRand ? " active" : "")}";
            foreach (Transform c in m_LocActive) Destroy(c.gameObject);
            for (int i = 0; i < AbilitatiActive.CelMult; i++)
            {
                var a = i < m_Active.Count ? m_Active[i] : null;
                var b = Ui.Imagine(a != null ? "Activa " + a.nume : "Liber", m_LocActive, a != null ? m_Tema.buton : m_Forme.chenar, a != null ? Color.white : new Color(90f / 255f, 62f / 255f, 34f / 255f, 0.4f));
                Ui.Pune(b.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(k_Casuta, k_Casuta), new Vector2(k_Casuta / 2f + i * k_CasutaPas, -k_Casuta / 2f));
                if (a == null)
                {
                    b.type = Image.Type.Sliced;
                    b.pixelsPerUnitMultiplier = 2f;
                    b.raycastTarget = false;
                    var l = Scris(b.transform, "liber", 28f, CernealaStinsa, TextAlignmentOptions.Center);
                    Ui.Umple(l.rectTransform);
                    continue;
                }
                var ic = Ui.Imagine("Iconita", b.transform, a.iconita);
                Ui.Umple(ic.rectTransform, 15f, 15f);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                var lm = LaMouse.Buton(b.gameObject, 1.05f);
                lm.intra = () => DeCitit(a);
                lm.iese = () => DeCitit(null);
                lm.clic = () => Comuta(a);
            }
            foreach (var o in m_Icoane)
            {
                bool da = m_Active.Contains(o.a);
                o.chenar.enabled = da;
                if (m_UnRand && o.buton != null) o.buton.GetComponent<CanvasGroup>().alpha = da ? 1f : 0.55f;   // (put aside: nothing else says it here)
            }
        }

        // ---------------------------------------------------------------- the one read, on the right page

        void Citeste(Abilitate a)
        {
            m_Citita = a;
            foreach (var o in m_Icoane) o.fond.color = o.a == a ? new Color(140f / 255f, 86f / 255f, 26f / 255f, FonturiActul1.Voal(0.2f)) : Color.clear;
            foreach (Transform c in m_LocAbilitate) Destroy(c.gameObject);
            var f = m_Ales?.fisa;
            if (a == null || f == null) return;
            const float x = k_Dr + 14f, lat = k_DrLat - 28f, susPoza = 176f, latPoza = 274f, inPoza = 380f;

            var titlu = Pe(Scris(m_LocAbilitate, a.nume, 62f, Cerneala, TextAlignmentOptions.TopLeft, true), x, 56f, lat, 74f);
            titlu.name = "Titlu";
            titlu.textWrappingMode = TextWrappingModes.NoWrap;
            titlu.enableAutoSizing = true;
            titlu.fontSizeMax = 62f;
            titlu.fontSizeMin = 40f;
            bool stie = f.Stie(a), activa = m_Active.Contains(a);
            Pe(Scris(m_LocAbilitate, $"{InterfataLupta.FelAbilitate(a)} · {(activa ? "<b>activă</b>" : stie ? (m_UnRand ? "lăsată deoparte" : "știută") : "de învățat")}", 32f, CernealaMaro, TextAlignmentOptions.TopLeft), x, 128f, lat, 42f).name = "Fel";

            // he stands on the ground, as in the fight (asked by the author: not a sticker on the velvet)
            var rama = Rama(new Vector2(x, -susPoza), new Vector2(latPoza, inPoza), m_LocAbilitate);
            var img = a.imagine != null && a.imagine.sprite != null ? a.imagine.sprite : f.imagini != null ? f.imagini.lovitura.sprite : null;
            if (img != null) PePamant(rama, img);

            // beside it, in short lines, what it does in his hands
            float xc = x + latPoza + 20f, latC = lat - latPoza - 20f;
            const float celula = 22f, grilaH = celula * 1.18f * 2f + 34f;
            var col = Coloana("Cifre", xc, susPoza - 4f, latC, inPoza - grilaH - 10f);
            col.viz.SetParent(m_LocAbilitate, false);
            foreach (var (text, ce, cul) in Randurile(a, f))
            {
                var t = Rand(col, text, FonturiActul1.Caveat, 33f, cul, 1.12f, jos: 5f);
                Lamureste(t, ce);
            }
            col.Gata();
            var g = MiniGrila.Creeaza(m_LocAbilitate, celula, FonturiActul1.Caveat != null ? FonturiActul1.Caveat : m_Tema.font, Cerneala, scris: 27f);
            var gr = (RectTransform)g.transform;
            Ui.Pune(gr, Vector2.up, Vector2.up, gr.sizeDelta, new Vector2(xc + (latC - gr.sizeDelta.x) / 2f, -(susPoza + inPoza - grilaH)));
            g.Arata(a);
            var peGrila = Ui.Imagine("Pe grila", gr, null, Color.clear);
            Ui.Umple(peGrila.rectTransform, 0f, -16f);
            var lm = LaMouse.Pe(peGrila.gameObject);
            string grila = $"Cu galben, locurile din care o poate folosi. {(a.peSine ? Lui == "ei" ? "O folosește pe ea însăși" : "O folosește pe el însuși" : a.peAliati ? "Cu verde, aliații la care ajunge" : "Cu roșu, inamicii la care ajunge")}{(a.toateDeodata || a.peLinie ? ", toți deodată" : "")}.";
            lm.intra = () => ScrieLamurirea(grila);
            lm.iese = ArataIndemnul;

            // what it is, in words
            var d = Pe(Scris(m_LocAbilitate, Pergament.Legat(a.descriere), 36f, Cerneala, TextAlignmentOptions.TopLeft), x, susPoza + inPoza + 10f, lat, 184f);
            d.name = "Descriere";
            Linie(d, 1.18f);
            Potriveste(d, 36f, 26f);
        }

        // the largest letters, from <mare> down to <mic>, with which the text fits in its place
        static void Potriveste(TextMeshProUGUI t, float mare, float mic)
        {
            var loc = t.rectTransform.sizeDelta;
            for (t.fontSize = mare; t.fontSize > mic; t.fontSize -= 1f)
                if (t.GetPreferredValues(t.text, loc.x, 10000f).y <= loc.y) return;
        }

        static TextMeshProUGUI Pe(TextMeshProUGUI t, float x, float y, float w, float h)
        {
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return t;
        }

        static Color Verde => new Color(47f / 255f, 90f / 255f, 34f / 255f);
        static Color Otel => new Color(44f / 255f, 66f / 255f, 98f / 255f);
        static Color Auriu => new Color(128f / 255f, 82f / 255f, 8f / 255f);

        // "lui", or "ei" for Kaia
        string Lui => SocotealaNoptii.A(m_Ales) != "" ? "ei" : "lui";

        /// <summary>The ability in short lines, for the one whose sheet it is: his own numbers with what it adds, whom it reaches
        /// and what it leaves (as on the fight's card, InterfataLupta.RanduriAbilitate), each with its meaning.</summary>
        List<(string text, string ce, Color cul)> Randurile(Abilitate a, FisaLuptator f)
        {
            var r = new List<(string, string, Color)>();
            string lui = Lui;
            string Schimba(int cat, string unde) => cat == 0 ? "" : $" Abilitatea {(cat > 0 ? "adaugă" : "scade")} {Mathf.Abs(cat)} {unde}.";
            if (a.PeInamici && a.sigur) r.Add(("Nu ratează", "Nimerește de fiecare dată.", Cerneala));
            else if (a.PeInamici) r.Add(($"Precizie <b>{f.precizie + a.precizie}</b>", "Șansa să nimerească, din 100. Eschiva țintei se scade din ea." + Schimba(a.precizie, $"la precizia {lui}"), Cerneala));
            if (a.Loveste)
            {
                int min = Mathf.Max(1, Mathf.RoundToInt(f.dauneMin * a.daune)), max = Mathf.Max(1, Mathf.RoundToInt(f.dauneMax * a.daune));
                int mod = Mathf.RoundToInt((a.daune - 1f) * 100f);
                r.Add(($"Daune <b>{min}–{max}</b>", mod == 0 ? $"Câtă armură și viață ia: cât o lovitură obișnuită de-a\u00A0{lui}." : $"Câtă armură și viață ia: cu {Mathf.Abs(mod)}% mai {(mod > 0 ? "mult" : "puțin")} decât o lovitură obișnuită de-a\u00A0{lui}.", Cerneala));
                r.Add(($"Critic <b>{f.critic + a.critic}%</b>", "Șansa să iasă de o dată și jumătate mai tare." + Schimba(a.critic, $"la criticul {lui}"), Cerneala));
            }
            if (a.Vindeca) r.Add(($"Vindecă <b>{a.vindecareMin}–{a.vindecareMax}</b>", "Câtă viață dă înapoi.", Verde));
            if (a.ridica) r.Add(("Ridică un căzut", "Un aliat ajuns la 0 se ridică în picioare, cu viața dată înapoi.", Verde));
            if (a.RefaceArmura) r.Add(($"Armură <b>+{a.armuraMin}–{a.armuraMax}</b>", "Câtă armură pune la loc, cel mult până la cea întreagă.", Otel));
            if (a.peLinie) r.Add(("Toată linia țintei", "Îi lovește pe toți cei de pe linia ei, sus sau jos.", Cerneala));
            if (a.peColoana) r.Add(("Toată coloana țintei", "Îi lovește pe amândoi cei din coloana ei, sus și jos.", Cerneala));
            if (a.toateDeodata && a.PeInamici) r.Add(("Toți deodată", "Îi atinge pe toți cei la care ajunge.", Cerneala));
            if (a.strapunge) r.Add(("Și pe cel din spate", "Trece prin țintă și îl lovește și pe cel din spatele ei, de pe aceeași linie.", Cerneala));
            if (a.ricoseuri > 0) r.Add(($"Ricoșează de {a.ricoseuri} ori", $"Sare la cel mai apropiat inamic, de fiecare dată cu {Mathf.RoundToInt(a.scadeRicoseu * 100f)}% mai slab.", Cerneala));
            Efectul(a, r);
            if (a.contraMortiVii > 1f) r.Add(($"×{a.contraMortiVii:0.#} pe morții vii", "Lumina îi arde mai tare pe morții vii.", Auriu));
            if (a.inainte > 0) r.Add(("Apoi un pas în față", $"După ea schimbă locul cu cel din fața {lui}.", CernealaMaro));
            if (a.laFata) r.Add(("Apoi pe primul loc", "După ea ajunge în față și schimbă locul cu cel de acolo.", CernealaMaro));
            if (a.inapoi > 0) r.Add(("Apoi un pas înapoi", "După ea se retrage o coloană.", CernealaMaro));
            return r;
        }

        // what it leaves on the one it reaches
        static void Efectul(Abilitate a, List<(string, string, Color)> r)
        {
            string runde = $"{a.efectRunde} {(a.efectRunde == 1 ? "rundă" : "runde")}";
            string rana = $"{string.Join(", apoi ", Enumerable.Range(1, Mathf.Max(1, a.efectTarie)).Reverse())} viață";
            switch (a.efect)
            {
                case Efect.Sangerare: r.Add(($"Sângerare <b>{a.efectTarie}</b>", $"La începutul turei lui pierde {rana}. Se prinde doar dacă lovitura i-a luat din viață.", CernealaRosie)); break;
                case Efect.Otrava: r.Add(($"Otravă <b>{a.efectTarie}</b>", $"La începutul turei lui pierde {rana}. Trece prin armură.", Verde)); break;
                case Efect.Ametire: r.Add(("Amețeală", "Cel lovit își pierde tura următoare.", Auriu)); break;
                case Efect.Orbit: r.Add(("Orbire", "Cel orbit își pierde tura următoare.", Auriu)); break;
                case Efect.Aparat: r.Add(($"Pavăză, <b>+{a.efectTarie}</b> armură", "Până la tura lui următoare primește el loviturile celui apărat, cu armura asta în plus.", Otel)); break;
                case Efect.Garda: r.Add(($"<b>+{a.efectTarie}</b> armură, {runde}", "Armură în plus, care se duce prima.", Otel)); break;
                case Efect.Riposta: r.Add(($"Ripostă, {runde}", "Cine îl lovește de aproape primește înapoi o lovitură de-a lui.", Auriu)); break;
                case Efect.Atac: r.Add(($"Avânt <b>+{a.efectTarie}%</b> daune{(a.toateDeodata ? ", toți" : "")}{(a.efectRunde < Socoteala.FaraTermen ? $", {runde}" : "")}", "Loviturile lor sunt mai tari cât ține.", Auriu)); break;
                case Efect.ScutLumina: r.Add(("Oprește o lovitură", "Scutul oprește de tot următoarea lovitură, apoi se sparge.", Auriu)); break;
                case Efect.Zid: r.Add(($"Zid, <b>+{a.efectTarie}</b> armură, {runde}", "Loviturile spre cei din spatele lui, de pe linia lui, le primește el.", Otel)); break;
                case Efect.Ingrozit: r.Add(($"Groază, {runde}", $"Cei speriați au cu {a.efectTarie} mai puțină precizie și cu {a.efectTarie}% mai puține daune.", CernealaRosie)); break;
                case Efect.Vanat: r.Add(($"Semnul vânătoarei, {runde}", $"Cine îl lovește pe cel însemnat are cu {a.efectTarie} mai multă precizie și cu {a.efectTarie}% mai multe daune.", CernealaRosie)); break;
                case Efect.Marcat: r.Add(($"<b>+{a.efectTarie}%</b> daune primite", "Cel atins primește lovituri mai tari cât ține.", CernealaRosie)); break;
                case Efect.Incurajare: r.Add(($"Curaj, {runde}", $"Are cu {a.efectTarie} mai multă precizie și cu {a.efectTarie}% mai mult critic.", Auriu)); break;
                case Efect.Umbra:
                    r.Add(($"Umbră, <b>+{a.efectTarie}</b> eschivă", "Până la tura lui următoare e greu de nimerit.", Otel));
                    r.Add(("Următorul cuțit: critic sigur", "Primul lui cuțit de după aceea iese de o dată și jumătate mai tare.", Auriu));
                    break;
            }
        }

        // ---------------------------------------------------------------- the picture

        /// <summary>
        /// A picture framed (asked by the author: the pictures sat badly in their frames): the velvet backdrop, the
        /// picture over it, cut to the frame's opening, and the thin gold frame of the fight's portraits on top.
        /// Returns where the picture goes.
        /// </summary>
        RectTransform Rama(Vector2 pos, Vector2 marime, Transform parinte = null)
        {
            var c = Ui.Nou("Rama", parinte != null ? parinte : m_Pagina);
            Ui.Pune(c, new Vector2(0f, 1f), new Vector2(0f, 1f), marime, pos);
            var interior = Ui.Nou("Interior", c);
            Ui.Umple(interior, 7f, 7f);
            interior.gameObject.AddComponent<RectMask2D>();
            var fond = Ui.Imagine("Fond", interior, m_Tema.fundalPortret, m_Tema.fundalPortret != null ? Color.white : new Color(0.1f, 0.12f, 0.22f));
            fond.raycastTarget = false;
            var fit = fond.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 0.75f;
            var continut = Ui.Nou("Continut", interior);
            Ui.Umple(continut);
            var r = Ui.Imagine("Chenar", c, m_Tema.ramaAbilitate != null ? m_Tema.ramaAbilitate : m_Tema.rama);
            r.type = Image.Type.Sliced;
            r.pixelsPerUnitMultiplier = 4f;
            r.raycastTarget = false;
            Ui.Umple(r.rectTransform);
            return continut;
        }

        // the picture in its frame, fitted and kept in proportion, set low so his feet stand a little above the
        // frame's bottom, on a pool of warm light with a short dark shadow under them
        void PePamant(RectTransform rama, Sprite sp)
        {
            var lumina = Ui.Imagine("Lumina", rama, m_Forme.pata, new Color(1f, 0.84f, 0.58f, 0.3f));
            lumina.raycastTarget = false;
            var umbra = Ui.Imagine("Umbra", rama, m_Forme.pata, new Color(0f, 0f, 0f, 0.85f));
            umbra.raycastTarget = false;
            var om = Ui.Imagine("Imagine", rama, sp);
            om.preserveAspect = true;
            om.raycastTarget = false;
            var cont = rama.rect.size;
            float asp = sp.rect.width / sp.rect.height;
            Vector2 d = asp > cont.x / cont.y ? new Vector2(cont.x, cont.x / asp) : new Vector2(cont.y * asp, cont.y);
            var t = Talpi(sp);
            const float sol = 34f;   // how high the feet stand above the frame's bottom
            float jos = Mathf.Min(sol - t.z * d.y, cont.y - d.y);
            Ui.Pune(om.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), d, new Vector2(0f, jos));
            float x0 = -d.x / 2f + t.x * d.x, x1 = -d.x / 2f + t.y * d.x, y = jos + t.z * d.y;
            float w = Mathf.Max(d.x * 0.3f, (x1 - x0) * 1.1f);
            Ui.Pune(umbra.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(w, Mathf.Max(12f, w * 0.13f)), new Vector2((x0 + x1) / 2f, y + 3f));
            Ui.Pune(lumina.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(Mathf.Max(cont.x * 0.9f, w * 1.6f), 70f), new Vector2((x0 + x1) / 4f, y + 4f));
        }

        [Uitat("worked out again when it is asked for")] static readonly Dictionary<EntityId, Vector3> s_Talpi = new Dictionary<EntityId, Vector3>();

        /// <summary>
        /// Where a figure's feet are on its picture (read back once from a small copy): x from where to where across, z how
        /// high the lowest is; all in parts of the picture.
        /// </summary>
        static Vector3 Talpi(Sprite sp)
        {
            if (s_Talpi.TryGetValue(sp.GetEntityId(), out var v)) return v;
            v = new Vector3(0.3f, 0.7f, 0.02f);
            if (sp.texture != null)
            {
                const int w = 96;
                int h = Mathf.Clamp(Mathf.RoundToInt(w * sp.rect.height / sp.rect.width), 8, 400);
                var px = PortretInCerneala.Citeste(sp, w, h);
                int jos = -1;
                for (int y = 0; y < h && jos < 0; y++)
                    for (int x = 0; x < w; x++)
                        if (px[y * w + x].a > 110) { jos = y; break; }
                if (jos >= 0)
                {
                    int banda = Mathf.Max(2, h * 12 / 100), xm = w, xM = -1;
                    for (int y = jos; y < Mathf.Min(h, jos + banda); y++)
                        for (int x = 0; x < w; x++)
                            if (px[y * w + x].a > 110) { xm = Mathf.Min(xm, x); xM = Mathf.Max(xM, x); }
                    if (xM >= xm) v = new Vector3(xm / (float)w, (xM + 1) / (float)w, jos / (float)h);
                }
            }
            s_Talpi[sp.GetEntityId()] = v;
            return v;
        }
    }
}
