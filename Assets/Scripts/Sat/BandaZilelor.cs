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
    /// A way drawn by its days (decided by the author, 28 December 2026: with no lands' colours and no list of them): a road of ink
    /// and gold as long as its hours of walking, a tent where each night comes, with its day over it, crossed swords where a danger
    /// is known (the garrison's bridge), a gold diamond at its end. On a place's sheet (one way, or two at one scale), under each tent
    /// stands what its night asks for: the rations and an armful of wood, whole as far as the group's own reach, only their outline
    /// from there on; after the last of them, how many there are of how many. The same road is on the band shown while the group
    /// walks, where the part already walked is ink and a mark stands where the group is.
    /// </summary>
    public class BandaZilelor : MonoBehaviour
    {
        // the lands, as the player reads them
        static readonly (string id, string nume)[] k_Terenuri = { ("lanuri", "lanuri"), ("campie", "câmpie"), ("padure", "pădure"), ("podis", "podiș") };

        public static string Numele(string teren) => k_Terenuri.FirstOrDefault(t => t.id == teren).nume ?? teren;

        /// <summary>How large it is drawn: the road, how far it winds, the tents, the days' letters, and the rations and the wood under it
        /// (0: none).</summary>
        public struct Marimi
        {
            public float drum, unda, cort, litera, provizii;
        }

        // one night: the tent, its day, the rations and the wood it asks for
        class Noapte
        {
            public float ore;
            public RectTransform cort;
            public CanvasGroup grup;
            public TextMeshProUGUI zi;
            public readonly List<RectTransform> ratii = new List<RectTransform>();
            public RectTransform lemne;
        }

        TemaInterfata m_Tema;
        RectTransform m_Rt, m_Grup, m_Sabii, m_Capat;
        DrumDesenat m_Drum;
        float m_PeOra;
        Marimi m_M;
        string m_Cum;   // what it was built for: the same again, and only its things move
        readonly List<Noapte> m_Nopti = new List<Noapte>();
        TextMeshProUGUI m_CateRatii, m_CateLemne;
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

        // ---------------------------------------------------------------- drawing it

        /// <summary>Draws a way, the road's middle on the middle of <see cref="Rt"/>. <paramref name="peOra"/>: how many units an hour of
        /// walking takes. <paramref name="oreSabii"/>: at which hour of walking the known danger is (below 0: none).</summary>
        public void Arata(HartaSectorului.Plan p, float peOra, Marimi m, float oreSabii = -1f)
        {
            m_PeOra = peOra;
            m_M = m;
            m_Rt.sizeDelta = new Vector2(p.oreMers * peOra, m.drum);
            var nopti = p.popasuri.Where(x => x < p.oreMers - 0.01f).ToList();
            // what each night asks for, and what there is (the first nights take theirs first)
            var cere = nopti.Select((x, i) => Grupul.LaDrum + Animale.DinDesagi(p.TerenLaPopas(i))).ToList();
            // (each ration by itself where the nights stand far enough from one another; else one sack for a night, as full as they are)
            float strans = float.MaxValue;
            for (int i = 1; i < nopti.Count; i++) strans = Mathf.Min(strans, (nopti[i] - nopti[i - 1]) * peOra);
            strans = Mathf.Min(strans, 12f * peOra);
            // (on a way of many nights everything is a little smaller, each night by itself)
            if (nopti.Count > 1) (m.cort, m.provizii) = (Mathf.Min(m.cort, strans * 0.94f), Mathf.Min(m.provizii, strans * 0.72f));
            m_M = m;
            bool una = cere.Count > 0 && cere.Max() * k_PasRatie * m.provizii + 12f <= strans;
            string cum = $"{nopti.Count}|{string.Join(",", cere)}|{Grupul.Ratii}|{Ratia.CateSePot}|{Grupul.Lemne}|{una}|{oreSabii >= 0f}|{oreSabii >= p.oreMers - 0.5f}|{m.cort}|{m.provizii}|{strans >= 62f}";
            if (cum != m_Cum) Construieste(cum, nopti.Count, cere, una, strans >= 62f, oreSabii, oreSabii >= p.oreMers - 0.5f);
            for (int i = 0; i < nopti.Count; i++) m_Nopti[i].ore = nopti[i];
            Aseaza(p.oreMers, oreSabii);
        }

        const float k_PasRatie = 0.82f;   // from one ration to the next, of its size

        void Construieste(string cum, int cate, List<int> cere, bool una, bool cuvant, float oreSabii, bool laCapat)
        {
            m_Cum = cum;
            FaraVazute();
            foreach (Transform c in m_Rt)
            {
                c.gameObject.SetActive(false);
                Destroy(c.gameObject);
            }
            m_Nopti.Clear();
            m_Grup = m_Sabii = m_Capat = null;
            m_CateRatii = m_CateLemne = null;

            m_Drum = Ui.Nou("Drum", m_Rt).gameObject.AddComponent<DrumDesenat>();
            m_Drum.raycastTarget = false;
            Ui.Umple(m_Drum.rectTransform);
            m_Drum.Fel(m_M.drum, m_M.unda);
            var inceput = Pergament.Semn("Inceput", m_Rt, m_M.drum + 3f, new Color(0.26f, 0.15f, 0.07f), Pergament.Forme.disc, new Color(1f, 0.89f, 0.6f), 0.24f);
            Ui.Pune(inceput.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), inceput.rectTransform.sizeDelta, Vector2.zero);

            int ratii = Grupul.Ratii;
            for (int i = 0; i < cate; i++)
            {
                var n = new Noapte();
                m_Nopti.Add(n);
                var c = Ui.Imagine("Cort", m_Rt, m_Tema.iconCort);
                c.preserveAspect = true;
                c.raycastTarget = false;
                n.cort = c.rectTransform;
                Ui.Pune(n.cort, new Vector2(0f, 0.5f), new Vector2(0.5f, 0f), new Vector2(m_M.cort, m_M.cort * 0.72f), Vector2.zero);
                n.grup = c.gameObject.AddComponent<CanvasGroup>();
                n.zi = Ui.Cerneala(Ui.Text("Zi", m_Rt, cuvant ? $"ziua {i + 1}" : (i + 1).ToString(), m_M.litera, Pergament.Maro, TextAlignmentOptions.Bottom, FonturiActul1.GeorgiaBold(m_Tema.font)), 0.06f);
                n.zi.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Pune(n.zi.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0f), new Vector2(70f, m_M.litera + 5f), Vector2.zero);
                if (m_M.provizii <= 0f) continue;
                int trebuie = cere[i], sunt = Mathf.Min(ratii, trebuie);
                ratii -= sunt;
                if (una)
                    for (int k = 0; k < trebuie; k++) n.ratii.Add(Provizie("Ratie", m_Tema.iconRatii, "ratii_gol", k < sunt ? 1f : 0f, m_M.provizii));
                else n.ratii.Add(Provizie("Ratii", m_Tema.iconRatii, "ratii_gol", sunt / (float)trebuie, m_M.provizii));
                n.lemne = Provizie("Lemne", m_Tema.iconLemne, "lemne_gol", i < Grupul.Lemne ? 1f : 0f, m_M.provizii * 0.92f);
            }
            if (m_M.provizii > 0f && cate > 0)
            {
                int toate = cere.Sum();
                m_CateRatii = Cate("Cate ratii", Grupul.Ratii, toate, Ratia.CateSePot);
                m_CateLemne = Cate("Cate lemne", Grupul.Lemne, cate, 0);
            }

            if (oreSabii >= 0f)
            {
                m_Sabii = Pergament.Semn("Primejdie", m_Rt, m_M.cort * 0.72f, Pergament.Rosu, Pictograme.Sabii, FonturiActul1.Crem).rectTransform;
                Ui.Pune(m_Sabii, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), m_Sabii.sizeDelta, Vector2.zero);
            }
            if (laCapat) return;   // (the danger is where it ends: the swords are its end)
            var capat = Ui.Imagine("Capat", m_Rt, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament);
            capat.preserveAspect = true;
            capat.raycastTarget = false;
            m_Capat = capat.rectTransform;
            Ui.Pune(m_Capat, new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.one * (m_M.cort * 0.98f), Vector2.zero);
        }

        // a ration or an armful: the outline of what is missing, and over it, from its foot up, as much of the thing as there is
        RectTransform Provizie(string nume, Sprite plin, string gol, float cat, float marime)
        {
            var g = Ui.Imagine(nume, m_Rt, cat >= 1f ? plin : Resources.Load<Sprite>("Interfata/" + gol));
            g.preserveAspect = true;
            g.raycastTarget = false;
            Ui.Pune(g.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 1f), Vector2.one * marime, Vector2.zero);
            if (cat <= 0f || cat >= 1f) return g.rectTransform;
            var p = Ui.Imagine("Cat e", g.rectTransform, plin);
            p.preserveAspect = true;
            p.raycastTarget = false;
            p.type = Image.Type.Filled;
            p.fillMethod = Image.FillMethod.Vertical;
            p.fillOrigin = (int)Image.OriginVertical.Bottom;
            p.fillAmount = cat;
            Ui.Umple(p.rectTransform);
            return g.rectTransform;
        }

        // how many there are of how many: green when they are enough, red when not (brown: the food in the backpack makes the rest)
        TextMeshProUGUI Cate(string nume, int sunt, int trebuie, int deFacut)
        {
            var c = sunt >= trebuie ? Pergament.Verde : sunt + deFacut >= trebuie ? Pergament.MaroStins : Pergament.Rosu;
            var t = Ui.Cerneala(Ui.Text(nume, m_Rt, $"{Mathf.Min(sunt, trebuie)}/{trebuie}", m_M.provizii * 0.78f, c, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(m_Tema.font)), 0.06f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(70f, m_M.provizii), Vector2.zero);
            return t;
        }

        // everything at its hour of walking, on the road as it winds
        void Aseaza(float oreMers, float oreSabii)
        {
            float jos = -m_M.drum / 2f - m_M.unda - 3f, ultima = 0f;
            foreach (var n in m_Nopti)
            {
                float x = n.ore * m_PeOra, y = m_Drum.La(x);
                n.cort.anchoredPosition = new Vector2(x, y - 1f);
                n.zi.rectTransform.anchoredPosition = new Vector2(x, y + m_M.cort * 0.72f - 2f);
                if (m_M.provizii <= 0f) continue;
                float pas = m_M.provizii * k_PasRatie;
                x = Mathf.Max(x, (n.ratii.Count - 1) / 2f * pas + 2f);   // (a camp at the very beginning: not past the road's end)
                for (int k = 0; k < n.ratii.Count; k++) n.ratii[k].anchoredPosition = new Vector2(x + (k - (n.ratii.Count - 1) / 2f) * pas, jos);
                n.lemne.anchoredPosition = new Vector2(x, jos - m_M.provizii - 1f);
                ultima = x;
            }
            if (m_CateRatii != null)
            {
                float lat = m_Nopti[m_Nopti.Count - 1].ratii.Count;
                m_CateRatii.rectTransform.anchoredPosition = new Vector2(ultima + (lat - 1f) / 2f * m_M.provizii * k_PasRatie + m_M.provizii * 0.62f + 3f, jos - m_M.provizii / 2f);
                m_CateLemne.rectTransform.anchoredPosition = new Vector2(ultima + m_M.provizii * 0.62f + 3f, jos - m_M.provizii * 1.5f);
            }
            if (m_Sabii == null) return;
            // (a night just before the bridge: the swords stand beside its tent, not over it)
            float la = oreSabii * m_PeOra, liber = (m_M.cort + m_Sabii.sizeDelta.x) * 0.46f;
            foreach (var n in m_Nopti)
                if (oreSabii < oreMers - 0.5f && Mathf.Abs(n.ore * m_PeOra - la) < liber) la = n.ore * m_PeOra + (n.ore <= oreSabii ? liber : -liber);
            m_Sabii.anchoredPosition = new Vector2(la, m_Drum.La(la));
        }

        // ---------------------------------------------------------------- while they walk

        /// <summary>The group has walked so many hours of the way: that part is ink, the tents slept at fade, and the mark stands at its
        /// end.</summary>
        public void Mers(float ore)
        {
            if (m_Drum == null) return;
            if (m_Grup == null)
            {
                var g = Pergament.Semn("Grupul", m_Rt, m_M.cort + 10f, new Color(0.17f, 0.09f, 0.04f), Animale.SemnMers(m_Tema), Color.white, 0.14f);
                var inel = Ui.Imagine("Inel", g.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : Pergament.Forme.inel, new Color(1f, 0.84f, 0.5f));
                inel.raycastTarget = false;
                Ui.Umple(inel.rectTransform, -2f, -2f);
                m_Grup = g.rectTransform;
                Ui.Pune(m_Grup, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), m_Grup.sizeDelta, Vector2.zero);
            }
            float la = ore * m_PeOra;
            m_Drum.Trecut = la;
            m_Grup.anchoredPosition = new Vector2(la, m_Drum.La(la));
            foreach (var n in m_Nopti)
            {
                n.grup.alpha = n.ore <= ore + 0.01f ? 0.4f : 1f;
                n.zi.alpha = n.grup.alpha;
            }
        }

        /// <summary>What is known of the road ahead (step C3; HartaSectorului.CeSeStie), with the card it has on the map: a disc
        /// where what was seen will come, a green edge under the piece of a day seen clear.</summary>
        public void Vazute(List<(float de, float pana, Sprite icon, string titlu, string text)> stiute, InterfataSat ui)
        {
            if (m_Drum == null) return;
            string ce = string.Join("|", stiute.Select(s => $"{s.de:0.0}-{s.pana:0.0} {s.titlu} {s.text}"));
            if (ce == m_Stiute) return;
            FaraVazute();
            m_Stiute = ce;
            foreach (var s in stiute)
            {
                RectTransform rt;
                if (s.icon != null)
                {
                    rt = Pergament.Semn("Știut pe bandă", m_Rt, m_M.cort + 4f, new Color(0.24f, 0.14f, 0.07f), s.icon, Color.white, 0.1f).rectTransform;
                    var inel = Ui.Imagine("Inel", rt, m_Tema.inelAur != null ? m_Tema.inelAur : Pergament.Forme.inel, new Color(1f, 0.84f, 0.5f));
                    inel.raycastTarget = false;
                    Ui.Umple(inel.rectTransform, -1.5f, -1.5f);
                    Ui.Pune(rt, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), rt.sizeDelta, new Vector2(s.de * m_PeOra, m_Drum.La(s.de * m_PeOra)));   // (over the group's mark, near the end)
                }
                else
                {
                    // the whole piece takes the mouse; its green edge runs under the road
                    var im = Ui.Imagine("Zi liberă", m_Rt, null, Color.clear);
                    rt = im.rectTransform;
                    Ui.Pune(rt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2((s.pana - s.de) * m_PeOra, m_M.drum + 18f), new Vector2(s.de * m_PeOra, 0f));
                    var dunga = Ui.Imagine("Dunga", rt, Pergament.Forme.rotunjit, new Color(0.33f, 0.6f, 0.22f));
                    dunga.type = Image.Type.Sliced;
                    dunga.pixelsPerUnitMultiplier = 8f;
                    dunga.raycastTarget = false;
                    Ui.Pune(dunga.rectTransform, Vector2.zero, Vector2.zero, new Vector2(rt.sizeDelta.x, 4f), Vector2.zero);
                    rt.SetSiblingIndex(m_Drum.transform.GetSiblingIndex());
                }
                rt.GetComponent<Image>().raycastTarget = true;
                var lm = LaMouse.Pe(rt.gameObject);
                lm.intra += () => ui.Fisa(s.titlu, s.text, (RectTransform)m_Rt.parent);   // (over the road's band)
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
    }
}
