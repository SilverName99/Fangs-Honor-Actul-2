using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    // The group as it is drawn behind the plank. The row is always the group's own order; the chosen one takes 700 of it, the
    // others as much as their drawing (at least 300, or 200 when there are five or six), and what is left is shared between
    // them (deseneaza.py: scena, banda; the numbers are its own).
    public partial class EchipamentulGrupului
    {
        const float k_Zona = 700f, k_LatAles = 400f, k_InaltAles = 612f, k_JosAles = 640f, k_Jos = 614f, k_Loc = 112f;

        static readonly (Echipamentul.Loc loc, bool dreapta, float y)[] k_Locuri =
        {
            (Echipamentul.Loc.Cap, false, 46f), (Echipamentul.Loc.Arma, false, 236f), (Echipamentul.Loc.Pantaloni, false, 426f),
            (Echipamentul.Loc.Haina, true, 46f), (Echipamentul.Loc.Mana, true, 236f),
        };

        static Color InRand => Tava.Rgb(196, 196, 196);   // those at rest, a little out of the light

        class Om
        {
            public Grupul.Membru m;
            public bool ales, intors;
            public float x, inalt;
            public RectTransform corp;
            public Image desen, contur;
        }

        readonly List<Om> m_Oameni = new List<Om>();
        readonly List<(Tava.Casuta c, Echipamentul.Loc loc, bool gol)> m_Locuri = new List<(Tava.Casuta, Echipamentul.Loc, bool)>();
        RectTransform m_Benzi;
        List<Grupul.Membru> m_Membri;
        float m_Golul;

        // ---------------------------------------------------------------- their pictures

        // his name in the pictures' names: "Elian", "Kaia"
        static string Cheie(FisaLuptator f) => f.Persoana.Replace("Fratele ", "");

        // how tall each one is beside Vale
        static float Statura(FisaLuptator f) => Cheie(f) switch { "Vale" => 1f, "Elian" => 1f, "Finn" => 0.98f, "Roderick" => 1.02f, _ => 0.97f };

        // how he stands in the row, and how he stands when he is chosen, facing us. Who has no such pictures yet stands as he
        // does in the fight
        static Sprite Poza(FisaLuptator f, bool ales)
        {
            var s = Tava.Piesa((ales ? "apoza_" : "odihna_") + Cheie(f));
            return s != null ? s : f.imagini != null && f.imagini.stat?.sprite != null ? f.imagini.stat.sprite : f.portret;
        }

        /// <summary>The drawing of an empty place.</summary>
        public static string DesenGol(Echipamentul.Loc loc) => loc switch
        {
            Echipamentul.Loc.Cap => "ui_slot_cap",
            Echipamentul.Loc.Haina => "ui_slot_haina",
            Echipamentul.Loc.Pantaloni => "ui_slot_pantaloni",
            Echipamentul.Loc.Arma => "ui_slot_arma_primara",
            _ => "ui_slot_arma_secundara",
        };

        /// <summary>The picture of a piece worn. A weapon without one of its own has the one on his sheet (Vale's sword), or
        /// none, when there is only the general sign of a blow there.</summary>
        public static Sprite DesenPurtat(Grupul.Membru m, Echipamentul.Piesa p)
        {
            if (p == null) return null;
            var s = p.Sprite;
            if (s != null || !p.fixa) return s;
            var arma = m.fisa.arma;
            return arma != null && arma.name != "Lovitura" ? arma : null;
        }

        // ---------------------------------------------------------------- the row

        /// <summary>The group is not on the screen now: nobody is remembered where he stood.</summary>
        public void Goleste()
        {
            m_Oameni.Clear();
            m_Locuri.Clear();
        }

        /// <summary>Draws the group, with this one chosen. When it was somebody else until now, he steps forward and the
        /// other one back.</summary>
        public void Deseneaza(Grupul.Membru ales, List<Grupul.Membru> membri)
        {
            var inainte = m_Oameni.ToList();
            Goleste();
            m_Membri = membri;
            if (ales == null) return;
            int n = membri.Count, care = membri.IndexOf(ales);
            bool ingust = n > 4;
            float inalt = ingust ? 432f : 524f;
            var lat = new float[n];
            for (int i = 0; i < n; i++)
            {
                var f = membri[i].fisa;
                lat[i] = i == care ? k_Zona : Mathf.Max(Tava.Potrivit(Poza(f, false), 0f, 0f, 460f, inalt * Statura(f)).width, ingust ? 200f : 300f);
            }
            float pana = care == n - 1 ? 1748f : ingust ? 1880f : 1790f;   // (in the corner hangs the cloth sign)
            // (two or three of them: near one another, in the middle, not each at an end of the screen)
            m_Golul = Mathf.Min(110f, (pana - 22f - lat.Sum()) / Mathf.Max(1, n - 1));
            float tot = lat.Sum() + m_Golul * (n - 1), x = Mathf.Min((1920f - tot) / 2f, pana - tot);
            var corpuri = Tava.Zona(m_Tava.spate, "Oamenii");
            for (int i = 0; i < n; i++)
            {
                m_Oameni.Add(new Om { m = membri[i], ales = i == care, intors = i > care, x = x + lat[i] / 2f, inalt = inalt });
                x += lat[i] + m_Golul;
            }
            var el = m_Oameni[care];
            Tava.LuminaMare(corpuri, el.x, 330f, 500f, 440f, Tava.Rgb(255, 178, 96, 0.242f));
            foreach (var o in m_Oameni.Where(o => o != el)) Corpul(corpuri, o);
            Corpul(corpuri, el);

            var aleLui = Tava.Zona(m_Tava.spate, "Ale lui");
            aleLui.gameObject.AddComponent<TintaPiesa>().om = ales;   // (a piece let go on his abilities is his too)
            foreach (var (loc, dreapta, y) in k_Locuri) Locul(aleLui, ales, loc, dreapta ? el.x + 220f : el.x - 220f - k_Loc, y);
            Abilitatile(aleLui, ales, el.x + 220f, 432f);
            Benzile(m_Foi.PiesaAleasa);

            var celDinainte = inainte.FirstOrDefault(o => o.ales);
            if (celDinainte != null && celDinainte.m != ales && inainte.Count == n && inainte.All(o => membri.Contains(o.m)))
                corpuri.gameObject.AddComponent<Pasul>().Porneste(inainte, m_Oameni, aleLui, m_Benzi);
        }

        // one of them on his feet, with his shadow and his outline, and where a click or a piece finds him
        void Corpul(RectTransform p, Om o)
        {
            var f = o.m.fisa;
            float k = Statura(f), jos = o.ales ? k_JosAles : k_Jos;
            var s = Poza(f, o.ales);
            var la = Tava.Potrivit(s, 0f, 0f, o.ales ? k_LatAles : 460f, (o.ales ? k_InaltAles : o.inalt) * k, 1f);
            o.inalt = la.height;
            o.corp = Ui.Nou("Om " + f.nume, p);
            Ui.Pune(o.corp, Vector2.up, new Vector2(0.5f, 0f), new Vector2(la.width, la.height), new Vector2(o.x, -jos));
            Tava.Umbra(o.corp, la.width / 2f, la.height + (o.ales ? 0f : -2f), la.width * (o.ales ? 0.6f : 0.72f), o.ales ? 24f : 20f, 0.8f);
            if (o.ales) Tava.Pune(o.corp, "inel", la.width / 2f - 165f, la.height - 8f - 31f, 330f, 62f);
            // (turned towards the chosen one: all of them are drawn looking to the right)
            var chip = Ui.Nou("Chip", o.corp);
            Ui.Umple(chip);
            if (o.intors) chip.localScale = new Vector3(-1f, 1f, 1f);
            var r = new Rect(0f, 0f, la.width, la.height);
            o.contur = Tava.Contur(chip, (o.ales ? "contur_apoza_" : "contur_odihna_") + Cheie(f), r, Color.clear);
            o.desen = Tava.Desen(chip, s, r);
            Lumineaza(o);

            var zona = Ui.Imagine("Zona", p, null, Color.clear);
            float w = o.ales ? 2f * (220f + k_Loc) : Mathf.Max(la.width, 150f);   // (the chosen one with his places, and what is between them)
            Tava.La(zona.rectTransform, o.x - w / 2f, jos - la.height, w, la.height + 8f);
            zona.gameObject.AddComponent<TintaPiesa>().om = o.m;
            if (o.ales) return;
            var lm = LaMouse.Pe(zona.gameObject);
            lm.intra = () => { if (!SeTrage && o.desen != null) o.desen.color = Tava.Rgb(232, 232, 232); };
            lm.iese = () => { if (!SeTrage && o.desen != null) o.desen.color = InRand; };
            lm.clic = () => m_Inventar.Alege(o.m);
        }

        // the outline of the chosen one; of the one under a dragged piece, brighter, or red when he can't wear it
        void Lumineaza(Om o)
        {
            bool tinta = m_Tras != null && o.m == m_Peste, poate = m_Tras == null || PoatePurta(m_Tras.piesa);
            o.desen.color = o.ales || tinta ? Color.white : InRand;
            if (o.contur == null) return;
            o.contur.enabled = o.ales || tinta;
            o.contur.color = !tinta ? Tava.Rgb(255, 206, 120, 0.297f) : poate ? Tava.Rgb(255, 196, 92, 0.814f) : Tava.Rgb(214, 62, 36, 0.85f);
        }

        void Lumineaza()
        {
            foreach (var o in m_Oameni) Lumineaza(o);
        }

        // ---------------------------------------------------------------- the chosen one's places and abilities

        // one of his places, with its piece, which can be dragged. A click picks it (the words at the left say what it is), a
        // double click takes the piece off
        void Locul(RectTransform p, Grupul.Membru m, Echipamentul.Loc loc, float x, float y)
        {
            var piesa = Echipamentul.Purtat(m, loc);
            var s = DesenPurtat(m, piesa);
            // lit: picked, or the place of the piece picked in the tray
            bool ales = m_Foi.LocAles == loc || m_Foi.PiesaAleasa?.loc == loc;
            var gol = FonturiActul1.Piesa(DesenGol(loc));
            // (a weapon with no picture of its own: the general drawing, in a place that is lit, not an empty one)
            var c = m_Tava.Loc(p, "Caseta", x, y, k_Loc, s != null ? s : gol, s != null ? 0.8f : 0.62f, piesa != null || ales, ales, s != null ? 1f : piesa != null ? 0.8f : 0.34f);
            m_Locuri.Add((c, loc, piesa == null));
            m_Tava.Rand(p, Echipamentul.NumeLoc[(int)loc], m_Tava.f, 21f, Tava.Crem, x + k_Loc / 2f, y + k_Loc + 19f, 0.5f);
            var t = c.rt.gameObject.AddComponent<TintaPiesa>();
            t.loc = loc;
            t.om = m;
            var lm = LaMouse.Pe(c.rt.gameObject);
            lm.intra = () =>
            {
                if (SeTrage) return;
                c.Rama(true);
                if (m_Foi.LocAles == loc) return;   // (the words at the left say more)
                if (piesa == null) m_Tava.Fisa(Echipamentul.NumeLoc[(int)loc], "Loc gol. Un clic: ce i se potrivește.");
                else m_Tava.Fisa(piesa.nume, piesa.fixa ? piesa.descriere : FoileRucsacului.TextFisa(Rucsacul.DinPiesa(piesa), m));
            };
            lm.iese = () =>
            {
                c.Rama(false);
                m_Tava.FaraFisa();
            };
            lm.clic = () => m_Foi.ClicPeLoc(loc);
            FaDeTras(c, piesa, loc, s != null ? s : gol);
        }

        // while a piece is dragged: its place on the chosen one is a lit hollow, not picked any more
        void Potriveste(Echipamentul.Piesa piesa)
        {
            foreach (var (c, loc, gol) in m_Locuri) c.Stinge(!gol || loc == piesa.loc);
        }

        // his four active abilities, with the fight's card under the mouse; a click: the book, at them
        void Abilitatile(RectTransform p, Grupul.Membru m, float x, float y)
        {
            const float q = 52f;
            var active = m.fisa.ActiveLaInceput();   // with what he has learned since
            for (int i = 0; i < 4; i++)
            {
                var a = i < active.Count ? active[i] : null;
                var c = Ui.Nou("Activa", p);
                Ui.Pune(c, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(q, q), new Vector2(x + i % 2 * (q + 8f) + q / 2f, -y - i / 2 * (q + 8f) - q / 2f));
                var r = new Rect(0f, 0f, q, q);
                if (a == null)
                {
                    Tava.Pune(c, "loc_mic_gol", 0f, 0f, q, q);
                    continue;
                }
                Tava.Contur(c, "umbra_abilitate", r, new Color(0f, 0f, 0f, 0.9f), 2f);
                (a.iconita != null ? Tava.Desen(c, a.iconita, r) : Tava.Pune(c, "loc_mic_plin", 0f, 0f, q, q)).raycastTarget = true;
                var lm = LaMouse.Buton(c.gameObject, 1.08f);
                lm.intra = () => { if (!SeTrage) m_Tava.FisaAbilitatii(a, m.fisa); };
                lm.iese = () => m_Tava.FaraFisa();
                lm.clic = () => m_Tava.ui.DeschideCartea(1, m);
            }
            m_Tava.Rand(p, "Abilități", m_Tava.f, 21f, Tava.Crem, x + k_Loc / 2f, y + k_Loc + 19f, 0.5f);
        }

        // ---------------------------------------------------------------- at their feet

        /// <summary>Each one's name, health and armour, with what his armour would become with this piece on him.</summary>
        public void Benzile(Echipamentul.Piesa piesa)
        {
            if (m_Oameni.Count == 0) return;
            if (m_Benzi != null) Destroy(m_Benzi.gameObject);
            m_Benzi = Tava.Zona(m_Tava.spate, "Benzile");
            foreach (var o in m_Oameni)
            {
                var m = o.m;
                string acum = ArmuraLui(m), apoi = null;
                bool maiBine = true;
                if (PoatePurta(piesa) && Echipamentul.Purtat(m, piesa.loc) != piesa)
                {
                    int cu = ArmuraCu(m, piesa.loc, piesa);
                    if (cu != m.ArmuraMax)
                    {
                        acum = m.ArmuraMax.ToString();
                        apoi = cu.ToString();
                        maiBine = cu > m.ArmuraMax;
                    }
                }
                if (o.ales) BandaAles(o, acum, apoi, maiBine);
                else Banda(o, acum, apoi, maiBine);
            }
        }

        // "1 / 4" when some of it was broken
        static string ArmuraLui(Grupul.Membru m) => m.armura < m.ArmuraMax ? $"{m.armura} / {m.ArmuraMax}" : m.ArmuraMax.ToString();

        // little health left: the number is red, as in the fight
        static Color CuloareaVietii(Grupul.Membru m) => m.viata * 3 < m.ViataMax ? Tava.Rosu : Tava.Crem;

        static string Numele(Grupul.Membru m) => m.fisa.Persoana;

        void Banda(Om o, string acum, string apoi, bool maiBine)
        {
            var t = m_Tava;
            var m = o.m;
            bool ingust = m_Oameni.Count > 4;
            float litere = 24f, bara = ingust ? 46f + Mathf.Min(0f, 2f * m_Golul) : 118f, gol = ingust ? 10f : 20f;
            float tot = bara + 9f + t.Lat(m.viata.ToString(), t.fb, litere) + gol + t.Armura(null, 0f, 0f, acum, apoi, maiBine, litere, 25f), x = o.x - tot / 2f;
            const float y = 672f;
            t.Rand(m_Benzi, Numele(m), t.titlu, ingust ? 25f : 29f, Tava.Crem, o.x, 638f, 0.5f);
            Tava.Bara(m_Benzi, x, y - 5f, bara, 11f, m.viata / (float)Mathf.Max(1, m.ViataMax));
            x += bara + 9f;
            x += Tava.Lat(t.Rand(m_Benzi, m.viata.ToString(), t.fb, litere, CuloareaVietii(m), x, y - 1f)) + gol;
            t.Armura(m_Benzi, x, y, acum, apoi, maiBine, litere, 25f);
            Cardul(m, o.x - tot / 2f, tot);
        }

        void BandaAles(Om o, string acum, string apoi, bool maiBine)
        {
            var t = m_Tava;
            var m = o.m;
            const float y = 671f;
            string viata = $"{m.viata} / {m.ViataMax}", nume = Numele(m);
            float litere = 27f, mare = t.Lat(nume, t.titlu, 40f) > 220f ? 32f : 40f, latNume = t.Lat(nume, t.titlu, mare);
            float rest = latNume + 24f + 12f + t.Lat(viata, t.fb, litere) + 24f + t.Armura(null, 0f, 0f, acum, apoi, maiBine, litere, 32f) + 24f + 54f;
            float bara = Mathf.Min(168f, k_Zona - 28f - rest), x = o.x - (rest + bara) / 2f, x0 = x;
            t.Rand(m_Benzi, nume, t.titlu, mare, Tava.Aur, x, y - 1f);
            x += latNume + 24f;
            Tava.Bara(m_Benzi, x, y - 7f, bara, 15f, m.viata / (float)Mathf.Max(1, m.ViataMax));
            x += bara + 12f;
            x += Tava.Lat(t.Rand(m_Benzi, viata, t.fb, litere, CuloareaVietii(m), x, y - 1f)) + 24f;
            x += t.Armura(m_Benzi, x, y, acum, apoi, maiBine, litere, 32f) + 26f;
            Tava.Romburi(m_Benzi, x, y, Mathf.Clamp(m.fisa.NivelArmura, 1, FisaLuptator.NivelMaxim), FisaLuptator.NivelMaxim);
            Cardul(m, x0, rest + bara);
        }

        // over the numbers: all of them, and where his armour comes from
        void Cardul(Grupul.Membru m, float x, float lat)
        {
            var z = Ui.Imagine("Numerele", m_Benzi, null, Color.clear);
            Tava.La(z.rectTransform, x - 6f, 622f, lat + 12f, 72f);
            z.gameObject.AddComponent<TintaPiesa>().om = m;
            int ech = Echipamentul.Armura(m);
            string text = $"Viață {m.viata} / {m.ViataMax}\nArmură {ArmuraLui(m)}{(ech > 0 ? $", din care {ech} din echipament" : "")}\n" +
                          $"Nivelul armurii: {Mathf.Clamp(m.fisa.NivelArmura, 1, FisaLuptator.NivelMaxim)} din {FisaLuptator.NivelMaxim}";
            var lm = LaMouse.Pe(z.gameObject);
            lm.intra = () => m_Tava.Fisa(m.fisa.nume, text);
            lm.iese = () => m_Tava.FaraFisa();
            lm.clic = () => m_Inventar.Alege(m);
            lm.poate = () => m != m_Inventar.Ales;
        }

        // ---------------------------------------------------------------- the step

        /// <summary>A fifth of a second of real time in which each goes from where he stood to where he stands: the one chosen
        /// now comes forward, the one before him steps back into the row, each fading from one drawing into the other.</summary>
        class Pasul : MonoBehaviour
        {
            const float k_Cat = 0.2f;
            readonly List<(RectTransform rt, Vector2 de, Vector2 la, float scara)> m_Misca = new List<(RectTransform, Vector2, Vector2, float)>();
            readonly List<(Image vechi, Image nou, Color culoare)> m_Schimba = new List<(Image, Image, Color)>();
            readonly List<CanvasGroup> m_Apare = new List<CanvasGroup>();
            float m_Cat;

            public void Porneste(List<Om> inainte, List<Om> acum, params RectTransform[] apar)
            {
                foreach (var o in acum)
                {
                    var v = inainte.First(x => x.m == o.m);
                    var la = o.corp.anchoredPosition;
                    m_Misca.Add((o.corp, new Vector2(v.x, v.ales ? -k_JosAles : -k_Jos), la, v.inalt / Mathf.Max(1f, o.inalt)));
                    if (v.ales == o.ales) continue;
                    // his other drawing, over the new one, as tall as he was
                    var s = Poza(o.m.fisa, v.ales);
                    var r = Tava.Potrivit(s, o.corp.sizeDelta.x / 2f, o.inalt, 9999f, o.inalt, 1f);
                    var vechi = Tava.Desen(o.corp, s, r);
                    if (v.intors)
                    {
                        vechi.rectTransform.pivot = new Vector2(0.5f, 1f);
                        vechi.rectTransform.anchoredPosition += new Vector2(vechi.rectTransform.sizeDelta.x / 2f, 0f);
                        vechi.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
                    }
                    m_Schimba.Add((vechi, o.desen, o.desen.color));
                }
                foreach (var z in apar) m_Apare.Add(z.gameObject.AddComponent<CanvasGroup>());
                Pune(0f);
            }

            void Update()
            {
                m_Cat += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f) / k_Cat;   // (the frame that drew everything anew is a long one)
                Pune(Mathf.Clamp01(m_Cat));
                if (m_Cat < 1f) return;
                foreach (var (vechi, _, _) in m_Schimba) if (vechi != null) Destroy(vechi.gameObject);
                Destroy(this);
            }

            void Pune(float t)
            {
                float k = Mathf.SmoothStep(0f, 1f, t);
                foreach (var (rt, de, la, scara) in m_Misca)
                {
                    if (rt == null) continue;
                    rt.anchoredPosition = Vector2.Lerp(de, la, k);
                    rt.localScale = Vector3.one * Mathf.Lerp(scara, 1f, k);
                }
                // quickly, in the middle of the way, the new one almost whole before the old one goes: nobody turns to glass
                foreach (var (vechi, nou, c) in m_Schimba)
                {
                    if (vechi == null || nou == null) continue;
                    nou.color = new Color(c.r, c.g, c.b, Mathf.Clamp01((t - 0.3f) * 4f));
                    vechi.color = new Color(c.r, c.g, c.b, Mathf.Clamp01((0.7f - t) * 4f));
                }
                foreach (var g in m_Apare) if (g != null) g.alpha = t * t;
            }
        }
    }
}
