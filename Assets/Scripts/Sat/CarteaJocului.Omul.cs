using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The book's pages about people (as in Act 1's book: the words on the left, the face large on the right). On top of the
    /// left page the faces of the group, each with its name and how it is, the same on the tab of the abilities. Under them
    /// what Vale writes about the one picked; on the right his face drawn in the book, his numbers and how he is now. What a
    /// number means is written at the foot of the page while the mouse is over it: nothing stands over the book.
    /// </summary>
    public partial class CarteaJocului
    {
        // the two pages, in the book's own pixels (x of the text, its width) and where a page's text ends
        const float k_St = 165f, k_StLat = 520f, k_Dr = 797f, k_DrLat = 541f, k_JosPagina = 862f;
        const float k_FeteY = 107f, k_SubFete = 200f;

        static Color CernealaRosie => new Color(140f / 255f, 40f / 255f, 20f / 255f);
        static Color Dunga => new Color(60f / 255f, 40f / 255f, 20f / 255f, 0.35f);

        /// <summary>What Vale writes about each: who he is and what brings him along (PROVISIONAL, proposed by Claude, from
        /// what the author decided in jocul_nou.md and from the talks in Surse/Baum/dialoguri.txt).</summary>
        static readonly Dictionary<string, (string cine, string text)> k_Oameni = new Dictionary<string, (string, string)>
        {
            ["Vale"] = ("cel care scrie", "Am douăzeci și șase de ani și am visat un dragon: Osaryon, dragonul primordial al morții. M-a trimis la Altaris, să le spun celor de acolo de convoiul orcilor. Alor mei le-am zis doar că am visat. Restul stă aici, în carte."),
            ["Fratele Elian"] = ("preotul satului", "E și magul satului. Cercul Luminii l-a trimis la Baum acum câțiva ani, să aștepte o trezire. A găsit-o la mine. Zice că la Altaris, la ai lui, o să aflu ce urmează, și mă duce chiar el."),
            ["Finn"] = ("de la Marginea satului", "A furat ca să-și țină în viață mama și sora. Acum sunt bine amândouă, iar mama mea a zis că are grijă de ele. Vine cu mine la capitală, în hainele din piele de mistreț pe care i le-a cusut tot ea."),
            ["Roderick"] = ("unchiul, fost soldat", "Fratele tatei. Douăzeci de ierni a stat la Fortul Străjii, cu ochii pe stepă. Nu mai bea. Vine cu noi până la sătucul cu cai, apoi se întoarce: cineva trebuie să apere satul."),
            ["Bram"] = ("fierarul satului", "Vorbește puțin, dar ce face, face temeinic. Ne ascute armele pe drum, iar de la Rast se întoarce la nicovală: satul are nevoie de fierar."),
            ["Kaia"] = ("vânătoarea de la hotar", "Din Străjerii Sălbăticiei. Știe pădurea mai bine decât oricine și nu face niciun pas fără Ember."),
        };

        /// <summary>What he writes until the first talk with them (its sign): what is told, or settled, only then is not in the
        /// book before it. (Once the group has set out they are on the way with him, asked or not.)</summary>
        static readonly Dictionary<string, (string semn, string text)> k_Inainte = new Dictionary<string, (string, string)>
        {
            ["Vale"] = ("vorbit_elian", "Am douăzeci și șase de ani și am visat un dragon: Osaryon, dragonul primordial al morții. M-a trimis la Altaris, să le spun celor de acolo de convoiul orcilor. Întâi vorbesc cu Fratele Elian: el ar ști ce înseamnă un vis ca ăsta."),
            ["Fratele Elian"] = ("vorbit_elian", "E și magul satului. Cercul Luminii l-a trimis la Baum acum câțiva ani. Dacă știe cineva ce înseamnă un vis ca al meu, el e."),
            ["Finn"] = ("vorbit_finn", "A furat ca să-și țină în viață mama și sora. Acum sunt bine amândouă."),
        };

        /// <summary>The faces on top of the left page, with their names; a click turns to that one's page.</summary>
        void Fete()
        {
            var membri = Oamenii();
            bool multi = membri.Count > 5;   // six of them: a little closer
            float d = multi ? 52f : 58f, pas = multi ? 92f : 104f, start = k_St + k_StLat / 2f - (membri.Count - 1) * pas / 2f;
            for (int i = 0; i < membri.Count; i++)
            {
                var mb = membri[i];
                bool el = mb == m_Ales;
                var loc = Ui.Imagine("Om " + mb.fisa.nume, m_Pagina, null, Color.clear);   // takes the mouse for the face and the name
                Ui.Pune(loc.rectTransform, Vector2.up, new Vector2(0.5f, 1f), new Vector2(pas, 142f), new Vector2(start + i * pas, -(k_FeteY - 50f)));
                var med = Medalion.Creeaza(loc.transform, m_Tema, m_Forme, d, true, true);
                med.ArataMembru(mb);
                Cer?.Invoke(med);
                med.Marcheaza(el ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                Ui.Pune((RectTransform)med.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(0f, -50f));
                // the marks of how he is sit on the ring's lower edge, in the middle, so that the name fits under it
                var semne = med.transform.Cast<Transform>().Where(t => t.name == "Stare").Select(t => (RectTransform)t).ToList();
                int cate = semne.Count(t => t.GetComponent<UnityEngine.UI.Image>().enabled);
                for (int s = 0; s < semne.Count; s++) semne[s].anchoredPosition = new Vector2((s - (cate - 1) / 2f) * d * 0.378f, semne[s].anchoredPosition.y + d * 0.26f);
                var nume = Scris(loc.transform, FoileRucsacului.Prenume(mb), multi ? 26f : 28f, el ? Cerneala : CernealaMaro, TextAlignmentOptions.Top);
                nume.name = "Nume";
                nume.textWrappingMode = TextWrappingModes.NoWrap;
                if (el) nume.fontStyle = FontStyles.Bold;
                Ui.Pune(nume.rectTransform, Vector2.up, Vector2.up, new Vector2(pas, 38f), new Vector2(0f, -(50f + d * 0.76f + 4f)));
                var lm = LaMouse.Pe(loc.gameObject);
                lm.clic = () => ArataOmul(mb);
                lm.poate = () => mb != m_Ales;
                var mt = med.transform;
                lm.intra = () => { if (mb != m_Ales) mt.localScale = Vector3.one * 1.07f; };
                lm.iese = () => mt.localScale = Vector3.one;
                string n = mb.fisa.nume;
                if (m_Fila == Noutati.Abilitati ? Noutati.E(Noutati.Abilitatile(n)) : Noutati.E(Noutati.Omul(n)) || Noutati.E(Noutati.Increderea(n)))
                    SemnNou.Pune(mt, m_Tema, 26f, Vector2.one, new Vector2(-4f, -2f));
            }
        }

        static List<Grupul.Membru> Oamenii() => Grupul.Membri.Where(x => x.fisa != null).ToList();

        // ---------------------------------------------------------------- one's own page

        void Omul()
        {
            Fete();
            var m = m_Ales;
            var f = m?.fisa;
            if (f == null) return;
            string n = f.nume;
            Noutati.Vazut(Noutati.Omul(n));
            Noutati.Vazut(Noutati.Increderea(n));
            // the left page: all of it in sight, in slightly smaller letters when there is much to say
            foreach (float k in new[] { 1f, 0.92f, 0.84f })
            {
                var c = Coloana("Omul", k_St, k_SubFete, k_StLat, k_JosPagina - k_SubFete);
                DespreEl(c, f, k);
                if (c.y <= c.viz.rect.height || k < 0.85f)
                {
                    c.Gata();
                    break;
                }
                DestroyImmediate(c.viz.gameObject);
            }
            // the right page: his face, drawn in the book, over his numbers
            var desen = Ui.Imagine("Portret", m_Pagina, PortretInCerneala.Al(Portretul(f)));
            desen.preserveAspect = true;
            desen.raycastTarget = false;
            Ui.Pune(desen.rectTransform, Vector2.up, new Vector2(0.5f, 0f), new Vector2(496f, 496f), new Vector2(k_Dr + k_DrLat / 2f, -552f));
            Cifrele(m, f);
            Starea(m);
            Lamurire("Ține mouse-ul pe o cifră: aici scrie ce înseamnă.");
        }

        static Sprite Portretul(FisaLuptator f) => f.portret != null ? f.portret : f.fata;

        bool m_FeteDesenate;

        // while one page is read, the others' faces are drawn, one at a time: the leaf that turns to them does not wait
        void DeseneazaInainte()
        {
            if (m_FeteDesenate || m_Fila != Noutati.Grup || m_Foaie != null || Time.frameCount % 12 != 0) return;
            var sp = Oamenii().Select(m => Portretul(m.fisa)).FirstOrDefault(s => !PortretInCerneala.Are(s));
            m_FeteDesenate = sp == null;
            if (sp != null) PortretInCerneala.Al(sp);
        }

        void DespreEl(Col c, FisaLuptator f, float k)
        {
            string n = f.nume;
            var (cine, text) = k_Oameni.TryGetValue(f.Persoana, out var om) ? om : ("", f.descriere);
            bool inainte = k_Inainte.TryGetValue(f.Persoana, out var inca) && !Povestea.Are(inca.semn) && !Calatoria.Activa && HartaSectorului.LoculGrupului == null;
            if (inainte) text = inca.text;
            Rand(c, f.Persoana, FonturiActul1.Dancing, 68f, Cerneala, 1.1f, gros: true);   // (Kaia, on foot or on Ember: the page is hers)
            string pana = n == "Vale" || !Grupul.InGrup(n) || inainte ? "" : Grupul.PanaUnde(n) == "satuc" ? "vine până la Rast" : "vine până la Altaris";   // (of Vale it is the whole story)
            Rand(c, string.Join(" · ", new[] { cine, pana }.Where(s => s != "")), FonturiActul1.Caveat, 35f, CernealaMaro, 1.2f, jos: 14f);
            if (n != "Vale")
            {
                // how much he trusts Vale: five gold rhombs
                int inc = Grupul.IncredereaLui(n);
                float y = c.y;
                Rand(c, "Încrederea", FonturiActul1.Dancing, 42f, Cerneala, 1.2f, gros: true);
                for (int i = 0; i < Grupul.IncredereMax; i++)
                {
                    var r = Romb(c.cont, 28f, new Vector2(202f + i * 36f, -y - 26f));
                    if (r != null && i >= inc) r.color = new Color(0.25f, 0.18f, 0.12f, 0.28f);
                }
                c.y = y + 6f;
                Rand(c, $"{inc} din {Grupul.IncredereMax}", FonturiActul1.Caveat, 34f, CernealaMaro, 1.2f, stanga: (202f + Grupul.IncredereMax * 36f - 6f) / k_K);
                c.y = y + 52f;
                foreach (var r in GrupulPeDrum.InCarte(n)) Rand(c, r, FonturiActul1.Caveat, 34f * k, CernealaMaro, 1.15f, jos: 3f);
                Pragurile(c, n, inc);
            }
            Subliniaza(c, 8f, 18f);
            Rand(c, text, FonturiActul1.Caveat, 40f * k, Cerneala, 1.3f);
        }

        // what his trust opens in a fight, at 3 and at 5, side by side, fainter until then; what each does is told at the foot of the
        // right page, under the mouse
        void Pragurile(Col c, string n, int inc)
        {
            var l = GrupulPeDrum.Praguri(n).Select(p => (p, t: Scris(c.cont, $"La {p.la} · <b>{p.nume}</b>", 31f, inc >= p.la ? CernealaMaro : CernealaStinsa, TextAlignmentOptions.TopLeft))).ToList();
            if (l.Count == 0) return;
            float Lat(TextMeshProUGUI t) => t.GetPreferredValues(t.text, 10000f, 100f).x + 4f;
            float marime = 31f * Mathf.Min(1f, (c.lat - 20f * (l.Count - 1)) / l.Sum(x => Lat(x.t))), x = 0f;
            foreach (var (p, t) in l)
            {
                t.name = "Prag " + p.la;
                t.fontSize = marime;
                t.textWrappingMode = TextWrappingModes.NoWrap;
                float w = Lat(t);
                Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 38f), new Vector2(x, -c.y));
                Lamureste(t, p.ce);
                x += w + 20f;
            }
            c.y += 39f;
        }

        // a thin line across a column
        void Subliniaza(Col c, float sus, float jos)
        {
            c.y += sus;
            var l = Ui.Imagine("Linie", c.cont, null, Dunga);
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, Vector2.up, Vector2.up, new Vector2(c.lat, 2f), new Vector2(0f, -c.y));
            c.y += 2f + jos;
        }

        // what keeps him standing, how he strikes, how he moves: three columns
        void Cifrele(Grupul.Membru m, FisaLuptator f)
        {
            string haina = string.IsNullOrEmpty(f.numeArmura) ? "" : $" Poartă {f.numeArmura}{(f.armuraPeNivel > 0 ? $", nivelul {f.NivelArmura}" : "")}.";
            Cifra(0, 0, "Viață", $"{m.viata}/{m.ViataMax}", "Când ajunge la 0, cade. Se reface noaptea: în tabără o parte, într-un pat toată.", m.viata * 3 <= m.ViataMax);
            Cifra(0, 1, "Armură", m.ArmuraMax > 0 ? $"{m.armura}/{m.ArmuraMax}" : $"{m.armura}", (m.ArmuraMax > 0 ? "Primește lovitura întâi, iar viața abia după ea." : "Lovitura ajunge direct la viață.") + haina, m.ArmuraMax > 0 && m.armura == 0);
            Cifra(1, 0, "Daune", $"{f.dauneMin}–{f.dauneMax}", $"Câtă armură și viață ia o lovitură obișnuită de-a\u00A0{Lui}. Abilitățile o fac mai tare sau mai slabă.");
            Cifra(1, 1, "Precizie", $"{f.precizie}", "Șansa să nimerească, din 100. Eschiva țintei se scade din ea.");
            Cifra(1, 2, "Critic", $"{f.critic}%", "Câte lovituri din 100 ies de o dată și jumătate mai tari.");
            Cifra(2, 0, "Viteză", $"{f.viteza}", "Cine e mai iute lovește, de obicei, mai devreme în rundă.");
            Cifra(2, 1, "Eschivă", $"{f.eschiva}", $"Se scade din precizia inamicului care lovește în {(Lui == "ei" ? "ea" : "el")}.");
        }

        void Cifra(int col, int rand, string nume, string cat, string ce, bool rau = false)
        {
            var t = Scris(m_Pagina, $"{nume} <b>{cat}</b>", 35f, rau ? CernealaRosie : Cerneala, TextAlignmentOptions.TopLeft);
            t.name = nume;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            float w = t.GetPreferredValues(t.text, 10000f, 100f).x + 4f;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 42f), new Vector2(k_Dr + 14f + col * 190f, -(562f + rand * 41f)));
            Lamureste(t, ce);
        }

        /// <summary>How he is now, in words, each with what it does to him and its sign: hungry, wounded, tired, or nothing at
        /// all.</summary>
        List<(string cum, string ce, Sprite semn, bool rau)> Starile(Grupul.Membru m)
        {
            var l = new List<(string, string, Sprite, bool)>();
            string a = SocotealaNoptii.A(m);
            string Nopti(int n) => n == 1 ? "încă o noapte" : $"încă {n} nopți";
            if (m.noptiFlamand > 0)
                l.Add((m.noptiFlamand == 1 ? $"flămând{a}" : $"flămând{a} de {m.noptiFlamand} nopți",
                       $"Fiecare noapte fără mâncare îi ia {TreburiTabara.Flamand} viață, iar de la a doua la rând e și obosit{a}. Trece cu o rație.",
                       m_Tema.stareFlamand != null ? m_Tema.stareFlamand : m_Tema.iconRatii, true));
            if (m.noptiRanaGrea > 0)
                l.Add(("rană grea", $"Are cu {Socoteala.RanaGreaPrecizie} mai puțină precizie și nu poate sta de strajă. Trece "
                                    + (m.noptiRanaGrea > 1 ? $"cu Oblojirea, cu o noapte în pat sau după {m.noptiRanaGrea} nopți." : "după încă o noapte."), m_Tema.RanaGrea, true));
            if (m.noptiSangerare > 0)
                l.Add(("sângerează", $"Începe lupta sângerând, iar noaptea pierde {TreburiTabara.RanaUrataPeNoapte} viață, {Nopti(m.noptiSangerare)}. Ceaiul de mușețel o oprește.", m_Tema.stareSangerare, true));
            if (m.noptiOtrava > 0)
                l.Add(($"otrăvit{a}", $"Începe lupta otrăvit{a}, iar noaptea pierde {TreburiTabara.RanaUrataPeNoapte} viață, {Nopti(m.noptiOtrava)}. Ceaiul de mușețel scoate otrava.", m_Tema.stareOtrava, true));
            if (m.obosit)
                l.Add(($"obosit{a}", $"E obosit{a} {TreburiTabara.DeCeObosit(m)}: are cu {TreburiTabara.ObositPrecizie} mai puțină precizie în luptă, până se odihnește.", m_Tema.iconObosit, true));
            if (l.Count == 0) l.Add(($"odihnit{a}", DoarDeCitit ? "N-avea nimic când a început lupta." : "N-are nimic: în luptă intră cu cifrele de mai sus.", null, false));
            return l;
        }

        void Starea(Grupul.Membru m)
        {
            const float sus = 690f, rand = 37f;   // two rows at most, all of them on him
            var stari = Starile(m);
            float marime = stari.Count > 2 ? 31f : 34f, inceput = k_Dr + 14f, x = inceput, y = sus;
            // (in a fight: how he came to it; what he got since then is on him and on his card, not in the book)
            var t = Scris(m_Pagina, DoarDeCitit ? "La început:" : "Starea:", marime, CernealaMaro, TextAlignmentOptions.TopLeft);
            float w = t.GetPreferredValues(t.text, 10000f, 100f).x;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w + 4f, 40f), new Vector2(x, -y));
            x += w + 10f;
            foreach (var (cum, ce, icon, rau) in stari)
            {
                var s = Scris(m_Pagina, cum, marime, rau ? CernealaRosie : Cerneala, TextAlignmentOptions.TopLeft);
                s.name = "Stare " + cum;
                s.fontStyle = FontStyles.Bold;
                s.textWrappingMode = TextWrappingModes.NoWrap;
                w = s.GetPreferredValues(cum, 10000f, 100f).x + 4f;
                float cu = icon != null ? 34f : 0f;
                if (x + cu + w > k_Dr + k_DrLat)
                {
                    x = inceput;
                    y += rand;
                }
                if (icon != null)
                {
                    var ic = Ui.Imagine("Semn", m_Pagina, icon);
                    ic.preserveAspect = true;
                    ic.raycastTarget = false;
                    Ui.Pune(ic.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(30f, 30f), new Vector2(x, -(y + marime * 0.6f)));
                }
                Ui.Pune(s.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 40f), new Vector2(x + cu, -y));
                Lamureste(s, ce);
                x += cu + w + 12f;
            }
        }

        // ---------------------------------------------------------------- the words at the foot of the page

        TextMeshProUGUI m_Lamurire;
        string m_Indemn;

        /// <summary>The line and the place at the foot of the right page where what is under the mouse is explained;
        /// <paramref name="indemn"/> stands there until then.</summary>
        void Lamurire(string indemn)
        {
            var l = Ui.Imagine("Linie", m_Pagina, null, Dunga);
            l.raycastTarget = false;
            Ui.Pune(l.rectTransform, Vector2.up, Vector2.up, new Vector2(k_DrLat - 28f, 2f), new Vector2(k_Dr + 14f, -770f));
            m_Lamurire = Scris(m_Pagina, "", 31f, Cerneala, TextAlignmentOptions.TopLeft);
            m_Lamurire.name = "Lamurire";
            Linie(m_Lamurire, 1.15f);
            Ui.Pune(m_Lamurire.rectTransform, Vector2.up, Vector2.up, new Vector2(k_DrLat - 28f, 76f), new Vector2(k_Dr + 14f, -778f));
            m_Indemn = Pergament.Legat(indemn);
            ArataIndemnul();
        }

        void ArataIndemnul()
        {
            if (m_Lamurire == null) return;
            m_Lamurire.text = m_Indemn;
            m_Lamurire.color = CernealaStinsa;
            Potriveste(m_Lamurire, 31f, 25f);
        }

        void ScrieLamurirea(string ce)
        {
            if (m_Lamurire == null) return;
            m_Lamurire.text = Pergament.Legat(ce);
            m_Lamurire.color = Cerneala;
            Potriveste(m_Lamurire, 31f, 25f);
        }

        /// <summary>A word or a number that is explained at the foot of the page while the mouse is over it.</summary>
        void Lamureste(TextMeshProUGUI t, string ce)
        {
            if (string.IsNullOrEmpty(ce)) return;
            string s = t.text;
            t.raycastTarget = true;
            var lm = LaMouse.Pe(t.gameObject);
            lm.intra = () =>
            {
                t.text = $"<u>{s}</u>";
                ScrieLamurirea(ce);
            };
            lm.iese = () =>
            {
                t.text = s;
                ArataIndemnul();
            };
        }
    }
}
