using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A way drawn by its days: a strip as long as its hours of walking, coloured by the lands it goes through, a tent
    /// where each night comes, the days counted on it, a gold diamond at its end and crossed swords where a danger is
    /// known (the garrison's bridge). The same on the road sheet (one way, or two at one scale) and on the band shown
    /// while the group walks, where the part already walked darkens and a mark stands where the group is.
    /// </summary>
    public class BandaZilelor : MonoBehaviour
    {
        // the lands, in the inks of the map (the names as the player reads them)
        static readonly (string id, string nume, Color culoare)[] k_Terenuri =
        {
            ("lanuri", "lanuri", new Color(0.80f, 0.58f, 0.20f)), ("campie", "câmpie", new Color(0.56f, 0.62f, 0.30f)),
            ("padure", "pădure", new Color(0.25f, 0.38f, 0.20f)), ("podis", "podiș", new Color(0.55f, 0.41f, 0.29f)),
        };

        public static string Numele(string teren) => k_Terenuri.FirstOrDefault(t => t.id == teren).nume ?? teren;

        static Color Culoarea(string teren) => k_Terenuri.Any(t => t.id == teren) ? k_Terenuri.First(t => t.id == teren).culoare : new Color(0.5f, 0.42f, 0.3f);

        TemaInterfata m_Tema;
        RectTransform m_Rt, m_Trecut, m_Grup;
        float m_PeOra;
        readonly List<(float ore, CanvasGroup cort)> m_Corturi = new List<(float, CanvasGroup)>();
        readonly List<(float x, float jumatate, TextMeshProUGUI text)> m_Zile = new List<(float, float, TextMeshProUGUI)>();
        readonly List<RectTransform> m_Vazute = new List<RectTransform>();   // what is known of the road ahead
        string m_Stiute;

        public RectTransform Rt => m_Rt;

        public static BandaZilelor Creeaza(Transform parinte, TemaInterfata tema, string nume = "Banda zilelor")
        {
            var rt = Ui.Nou(nume, parinte);
            var b = rt.gameObject.AddComponent<BandaZilelor>();
            b.m_Rt = rt;
            b.m_Tema = tema;
            return b;
        }

        /// <summary>The pieces of a way by land: from which hour of walking, up to which, what land.</summary>
        public static List<(float de, float pana, string teren)> Bucati(HartaSectorului.Plan p)
        {
            var r = new List<(float de, float pana, string teren)>();
            if (p?.ore == null || p.terenuri == null) return r;
            for (int i = 1; i < p.ore.Count && i < p.terenuri.Count; i++)
            {
                if (p.ore[i] <= p.ore[i - 1]) continue;
                if (r.Count > 0 && r[r.Count - 1].teren == p.terenuri[i]) r[r.Count - 1] = (r[r.Count - 1].de, p.ore[i], p.terenuri[i]);
                else r.Add((p.ore[i - 1], p.ore[i], p.terenuri[i]));
            }
            return r;
        }

        /// <summary>Draws a way, <paramref name="inaltime"/> high. <paramref name="peOra"/>: how many px an hour of
        /// walking takes. <paramref name="oreSabii"/>: at which hour of walking the known danger is (below 0: none).
        /// <paramref name="cort"/>: how large the tents are, over the strip.</summary>
        public void Arata(HartaSectorului.Plan p, float peOra, float inaltime, float cort, float oreSabii = -1f, bool cuvinte = true)
        {
            FaraVazute();
            foreach (Transform c in m_Rt) Destroy(c.gameObject);
            m_Corturi.Clear();
            m_Zile.Clear();
            m_PeOra = peOra;
            float lat = p.oreMers * peOra;
            m_Rt.sizeDelta = new Vector2(lat, inaltime);

            var rama = Ui.Imagine("Rama", m_Rt, null, new Color(0.23f, 0.14f, 0.07f));
            rama.raycastTarget = false;
            Ui.Umple(rama.rectTransform, -2f, -2f);
            foreach (var (de, pana, teren) in Bucati(p)) Bucata("Teren", de * peOra, (pana - de) * peOra, inaltime, Culoarea(teren));
            // a little light on its upper half, so that it reads as a painted strip, not as a flat bar
            var lumina = Bucata("Lumina", 0f, lat, inaltime * 0.45f, new Color(1f, 0.93f, 0.7f, 0.16f));
            lumina.SetAsLastSibling();

            m_Trecut = Bucata("Trecut", 0f, 0f, inaltime, new Color(0.13f, 0.07f, 0.03f, 0.6f));

            // the days: a line where each one ends, and its number in the middle of it ("ziua 1" where there is room)
            var capete = new List<float> { 0f };
            capete.AddRange(p.popasuri.Where(x => x < p.oreMers - 0.01f));
            capete.Add(p.oreMers);
            float sabii = oreSabii * peOra, disc = inaltime / 2f + 4f, romb = inaltime / 2f + 4f;
            for (int i = 0; i + 1 < capete.Count; i++)
            {
                float x0 = capete[i] * peOra, x1 = capete[i + 1] * peOra;
                if (i > 0) Bucata("Noapte", x0 - 1f, 2f, inaltime, new Color(0.98f, 0.92f, 0.74f, 0.9f));
                // (the number in what the swords and the diamond at the end leave free of its day)
                x1 = Mathf.Min(x1, lat - romb);
                if (oreSabii >= 0f && sabii + disc > x0 && sabii - disc < x1)
                {
                    if (sabii - disc - x0 > x1 - sabii - disc) x1 = sabii - disc;
                    else x0 = sabii + disc;
                }
                float w = x1 - x0;
                string scris = !cuvinte ? null : w >= 56f ? $"ziua {i + 1}" : w >= (i < 9 ? 11f : 19f) ? (i + 1).ToString() : null;
                if (scris == null) continue;
                var t = Ui.Umbra(Ui.Text("Zi", m_Rt, scris, 14.5f, new Color(1f, 0.96f, 0.84f), TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Tema.font)), 1f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, inaltime), new Vector2(x0, 0f));
                m_Zile.Add((x0 + w / 2f, t.GetPreferredValues(scris, 1000f, 40f).x / 2f, t));
            }

            for (int i = 1; i + 1 < capete.Count; i++)
            {
                var c = Ui.Imagine("Cort", m_Rt, m_Tema.iconCort);
                c.preserveAspect = true;
                c.raycastTarget = false;
                Ui.Pune(c.rectTransform, Vector2.up, new Vector2(0.5f, 0f), new Vector2(cort, cort), new Vector2(capete[i] * peOra, 0f));
                m_Corturi.Add((capete[i], c.gameObject.AddComponent<CanvasGroup>()));
            }

            if (oreSabii >= 0f)
            {
                var s = Pergament.Semn("Primejdie", m_Rt, inaltime + 4f, Pergament.Rosu, Pictograme.Sabii, FonturiActul1.Crem);
                Ui.Pune(s.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), s.rectTransform.sizeDelta, new Vector2(oreSabii * peOra, 0f));
            }

            m_Grup = null;
            if (oreSabii >= p.oreMers - 0.5f) return;   // (the danger is where it ends: the swords are its end)
            var capat = Ui.Imagine("Capat", m_Rt, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament);
            capat.preserveAspect = true;
            capat.raycastTarget = false;
            Ui.Pune(capat.rectTransform, new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(inaltime + 8f, inaltime + 8f), Vector2.zero);
        }

        /// <summary>The group has walked so many hours of the way: that part darkens, the tents slept at fade, and the
        /// mark stands at its end.</summary>
        public void Mers(float ore)
        {
            if (m_Trecut == null) return;
            if (m_Grup == null)
            {
                var g = Pergament.Semn("Grupul", m_Rt, m_Rt.sizeDelta.y + 10f, new Color(0.17f, 0.09f, 0.04f), Animale.SemnMers(m_Tema), Color.white, 0.14f);
                var inel = Ui.Imagine("Inel", g.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : Pergament.Forme.inel, new Color(1f, 0.84f, 0.5f));
                inel.raycastTarget = false;
                Ui.Umple(inel.rectTransform, -2f, -2f);
                m_Grup = g.rectTransform;
                Ui.Pune(m_Grup, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), m_Grup.sizeDelta, Vector2.zero);
            }
            m_Trecut.sizeDelta = new Vector2(ore * m_PeOra, m_Trecut.sizeDelta.y);
            m_Grup.anchoredPosition = new Vector2(ore * m_PeOra, 0f);
            foreach (var (la, cort) in m_Corturi) cort.alpha = la <= ore + 0.01f ? 0.4f : 1f;
            // (the number of a day hides while the mark passes over it, and where the disc of what comes that day stands)
            foreach (var (x, jumatate, text) in m_Zile)
                text.enabled = Mathf.Abs(ore * m_PeOra - x) > jumatate + m_Grup.sizeDelta.x / 2f
                    && !m_Vazute.Exists(v => v.pivot.x == 0.5f && Mathf.Abs(v.anchoredPosition.x - x) < jumatate + v.sizeDelta.x / 2f);
        }

        /// <summary>What is known of the road ahead (step C3; HartaSectorului.CeSeStie), with the card it has on the map: a disc
        /// where what was seen will come, a green edge under the piece of a day seen clear.</summary>
        public void Vazute(List<(float de, float pana, Sprite icon, string titlu, string text)> stiute, InterfataSat ui)
        {
            if (m_Trecut == null) return;
            string ce = string.Join("|", stiute.Select(s => $"{s.de:0.0}-{s.pana:0.0} {s.titlu} {s.text}"));
            if (ce == m_Stiute) return;
            FaraVazute();
            m_Stiute = ce;
            float h = m_Rt.sizeDelta.y;
            foreach (var s in stiute)
            {
                RectTransform rt;
                if (s.icon != null)
                {
                    rt = Pergament.Semn("Știut pe bandă", m_Rt, h + 6f, new Color(0.24f, 0.14f, 0.07f), s.icon, Color.white, 0.1f).rectTransform;
                    var inel = Ui.Imagine("Inel", rt, m_Tema.inelAur != null ? m_Tema.inelAur : Pergament.Forme.inel, new Color(1f, 0.84f, 0.5f));
                    inel.raycastTarget = false;
                    Ui.Umple(inel.rectTransform, -1.5f, -1.5f);
                    Ui.Pune(rt, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), rt.sizeDelta, new Vector2(s.de * m_PeOra, 0f));   // (over the group's mark, near the end)
                }
                else
                {
                    // the whole piece takes the mouse; what is walked of it darkens with the rest
                    rt = Bucata("Zi liberă", s.de * m_PeOra, (s.pana - s.de) * m_PeOra, h, Color.clear);
                    var dunga = Ui.Imagine("Dunga", rt, null, new Color(0.55f, 0.95f, 0.45f));
                    dunga.raycastTarget = false;
                    Ui.Pune(dunga.rectTransform, Vector2.zero, Vector2.zero, new Vector2(rt.sizeDelta.x, 5f), Vector2.zero);
                    rt.SetSiblingIndex(m_Trecut.GetSiblingIndex());
                }
                rt.GetComponent<Image>().raycastTarget = true;
                var lm = LaMouse.Pe(rt.gameObject);
                lm.intra += () => ui.Fisa(s.titlu, s.text, (RectTransform)m_Rt.parent);   // (over the road's band, as its buttons' cards)
                lm.iese += () => ui.Fisa(null, null);
                m_Vazute.Add(rt);
            }
        }

        void FaraVazute()
        {
            foreach (var v in m_Vazute)
            {
                v.gameObject.SetActive(false);   // (its card leaves with it)
                Destroy(v.gameObject);
            }
            m_Vazute.Clear();
            m_Stiute = null;
        }

        // a plain piece of the strip, from its top
        RectTransform Bucata(string nume, float x, float w, float h, Color c)
        {
            var im = Ui.Imagine(nume, m_Rt, null, c);
            im.raycastTarget = false;
            Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, 0f));
            return im.rectTransform;
        }

        /// <summary>What the colours of the strip are: the lands' names, each after a small square, on one line from
        /// (x, y) of <paramref name="p"/> (its top left); with <paramref name="dreapta"/>, ending there. In the order they
        /// are met. Returns how long it is.</summary>
        public static float Legenda(RectTransform p, TemaInterfata tema, IEnumerable<string> terenuri, float x, float y, bool dreapta)
        {
            foreach (Transform c in p) Destroy(c.gameObject);
            var parti = new List<RectTransform>();
            float la = 0f;
            foreach (var teren in terenuri.Where(t => !string.IsNullOrEmpty(t)).Distinct())
            {
                if (la > 0f) la += 14f;
                var q = Ui.Imagine("Culoare", p, null, new Color(0.23f, 0.14f, 0.07f));
                q.raycastTarget = false;
                Ui.Pune(q.rectTransform, Vector2.up, Vector2.up, new Vector2(12f, 12f), new Vector2(la, -y - 3f));
                var m = Ui.Imagine("Mijloc", q.rectTransform, null, Culoarea(teren));
                m.raycastTarget = false;
                Ui.Umple(m.rectTransform, 1.5f, 1.5f);
                var t = Pergament.Scrie(p, tema, "Teren", Numele(teren), 14f, Pergament.MaroStins, Pergament.Litera.Dreapta, la + 17f, y, 100f, 19f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                float w = t.GetPreferredValues(t.text, 1000f, 40f).x + 1f;
                t.rectTransform.sizeDelta = new Vector2(w, 19f);
                parti.Add(q.rectTransform);
                parti.Add(t.rectTransform);
                la += 17f + w;
            }
            foreach (var r in parti) r.anchoredPosition += new Vector2(dreapta ? x - la : x, 0f);
            return la;
        }
    }
}
