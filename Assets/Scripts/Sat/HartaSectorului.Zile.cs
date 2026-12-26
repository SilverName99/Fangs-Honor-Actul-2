using System.Collections.Generic;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The way on the map, drawn by its days (accepted by the author, 23 December 2026; the study's Î10): a dotted line
    /// whose first day (today's, once on the way) is bright gold and the next ones paler, a tent with the night's number
    /// where each night comes, what is already walked faded, and a gold diamond in its ring on the place it leads to.
    /// </summary>
    public partial class HartaSectorului
    {
        static Color PunctRama => new Color(0.16f, 0.09f, 0.04f);
        static Color PunctAzi => new Color(1f, 0.78f, 0.22f);
        static Color PunctApoi => new Color(1f, 0.93f, 0.74f);

        // the other way of a sheet with two (the hamlet's: through the bridge, on the detour), drawn with the first
        readonly List<Image> m_PuncteAlte = new List<Image>();
        readonly List<RectTransform> m_PopasuriAlte = new List<RectTransform>();
        // of the way shown first: at how many hours of walking each dot is, and each tent (the last of its nights)
        readonly List<float> m_OrePuncte = new List<float>(), m_OrePopasuri = new List<float>();

        // the ring with the gold diamond, on the place the way leads to
        void CreeazaTinta()
        {
            m_Tinta = Ui.Nou("Tinta", m_Strat);
            Ui.Pune(m_Tinta, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(46f, 46f), Vector2.zero);
            m_Tinta.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            var fond = Ui.Imagine("Fond", m_Tinta, m_Forme.disc, new Color(0.23f, 0.13f, 0.06f, 0.75f));
            Ui.Umple(fond.rectTransform, 3f, 3f);
            var inel = Ui.Imagine("Inel", m_Tinta, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, Auriu);
            Ui.Umple(inel.rectTransform);
            var romb = Ui.Imagine("Romb", m_Tinta, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament);
            romb.preserveAspect = true;
            Ui.Umple(romb.rectTransform, 9f, 9f);
            m_Tinta.gameObject.SetActive(false);
        }

        Image Punct()
        {
            var p = Ui.Imagine("Punct", m_Strat, m_Forme.disc, PunctRama);
            p.raycastTarget = false;
            var mij = Ui.Imagine("Mijloc", p.rectTransform, m_Forme.disc, PunctAzi);
            mij.raycastTarget = false;
            Ui.Umple(mij.rectTransform, 2.5f, 2.5f);
            return p;
        }

        RectTransform Popas()
        {
            var d = Ui.Imagine("Popas", m_Strat, m_Forme.disc, new Color(0.24f, 0.14f, 0.07f, 0.97f));
            d.raycastTarget = false;
            var inel = Ui.Imagine("Inel", d.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, Auriu);
            inel.raycastTarget = false;
            Ui.Umple(inel.rectTransform, -2f, -2f);
            var ic = Ui.Imagine("Cort", d.rectTransform, m_Tema.iconCort);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            Ui.Umple(ic.rectTransform, 5f, 5f);
            // which nights these are (several at one spot when a long way is drawn short: "2–10"), in a small badge
            var b = Ui.Imagine("Cate", d.rectTransform, m_Forme.rotunjit, new Color(0.965f, 0.91f, 0.79f, 0.98f));   // (red is for danger)
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1.4f;
            b.raycastTarget = false;
            Ui.Pune(b.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(24f, 24f), new Vector2(-1f, 2f));
            var bt = Ui.Text("Text", b.rectTransform, "", 16f, Pergament.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Tema.font));
            bt.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(bt.rectTransform);
            d.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;   // the tents of a way not under the mouse are fainter
            return d.rectTransform;
        }

        // the dots of the way and its nights (a little paler on the sheet, whole once set out); on a sheet with two ways,
        // the other one too (<paramref name="alta"/>), as bright as the first or fainter (<paramref name="tarieAlta"/>)
        void ArataCalea(Plan p, bool pornit, Plan alta = null, float tarieAlta = 1f)
        {
            if (m_Strat == null) return;
            Deseneaza(alta, m_PuncteAlte, m_PopasuriAlte, 0.85f * tarieAlta, Mathf.Lerp(0.45f, 1f, Mathf.InverseLerp(0.45f, 1f, tarieAlta)), null, null, false);
            Deseneaza(p, m_Puncte, m_Popasuri, pornit ? 1f : 0.85f, 1f, m_OrePuncte, m_OrePopasuri, alta == null || pornit);   // (with two ways, the numbers of the one under the mouse: two tents with a "2" were read as the way 2)
            m_Plan = p;
            m_Tinta.gameObject.SetActive(p != null);
            if (p != null) m_Tinta.anchoredPosition = new Vector2(p.spre.poz.x, -p.spre.poz.y);
            // over the dots: the target, the flames of the places' stops under it, the names (they keep clear of both), the
            // mission's sign, the marker
            m_Tinta.SetAsLastSibling();
            ArataFlacarile(p, alta);
            AseazaNumele();
            foreach (var n in m_Nume) n.rt.SetAsLastSibling();
            m_Misiune.SetAsLastSibling();
            m_Indicator.SetAsLastSibling();
            if (p != null && p == Calatoria.Plan) StingeTrecute(p, Calatoria.Parte);
            else ArataVazutele(null);
        }

        // how many days of a way are behind at an hour of walking (0 = its first day)
        static int ZiuaLa(Plan p, float ore)
        {
            int z = 0;
            while (z < p.popasuri.Count && p.popasuri[z] <= ore) z++;
            return z;
        }

        // a way's dots, each with the colour of its day, and its tents, out of their pools; the hours of each into
        // <paramref name="orePuncte"/> and <paramref name="orePopasuri"/>, when asked for
        void Deseneaza(Plan p, List<Image> puncte, List<RectTransform> popasuri, float tarie, float corturi, List<float> orePuncte, List<float> orePopasuri, bool numere)
        {
            orePuncte?.Clear();
            orePopasuri?.Clear();
            int n = 0, k = 0;
            if (p != null)
            {
                int azi = Calatoria.Activa && p == Calatoria.Plan ? ZiuaLa(p, Calatoria.Mers) : 0;
                // at equal steps along the line; the hours as the ways count them (each piece has its own)
                const float pas = 17f;
                int cate = Mathf.Max(2, Mathf.FloorToInt(p.lungime / pas));
                float drum = 0f;
                int i = 1;
                for (int c = 1; c < cate; c++)
                {
                    float d = p.lungime * c / cate;
                    while (i < p.puncte.Count - 1 && drum + Vector2.Distance(p.puncte[i - 1], p.puncte[i]) < d)
                    {
                        drum += Vector2.Distance(p.puncte[i - 1], p.puncte[i]);
                        i++;
                    }
                    float u = Mathf.Clamp01((d - drum) / Mathf.Max(0.01f, Vector2.Distance(p.puncte[i - 1], p.puncte[i])));
                    var poz = Vector2.Lerp(p.puncte[i - 1], p.puncte[i], u);
                    float ore = Mathf.Lerp(p.ore[i - 1], p.ore[i], u);
                    bool ziuaAsta = ZiuaLa(p, ore) == azi;
                    if (n >= puncte.Count) puncte.Add(Punct());
                    var pct = puncte[n++];
                    pct.gameObject.SetActive(true);
                    float marime = ziuaAsta ? 11f : 9f;
                    Ui.Pune(pct.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(marime, marime), new Vector2(poz.x, -poz.y));
                    var c1 = PunctRama;
                    var c2 = ziuaAsta ? PunctAzi : PunctApoi;
                    pct.color = new Color(c1.r, c1.g, c1.b, 0.9f * tarie);
                    pct.transform.GetChild(0).GetComponent<Image>().color = new Color(c2.r, c2.g, c2.b, (ziuaAsta ? 1f : 0.85f) * tarie);
                    orePuncte?.Add(ore);
                }

                // the nights close together (a way of many days drawn short) as one tent in their middle, with how many
                var grupe = new List<(List<Vector2> locuri, float ore)>();
                foreach (var ore in p.popasuri)
                {
                    var poz = p.La(ore / p.oreMers);
                    if (grupe.Count > 0 && Vector2.Distance(poz, grupe[grupe.Count - 1].locuri[grupe[grupe.Count - 1].locuri.Count - 1]) < 46f)
                    {
                        grupe[grupe.Count - 1].locuri.Add(poz);
                        grupe[grupe.Count - 1] = (grupe[grupe.Count - 1].locuri, ore);
                    }
                    else grupe.Add((new List<Vector2> { poz }, ore));
                }
                int noapte = 0;
                foreach (var (g, ore) in grupe)
                {
                    var poz = Vector2.zero;
                    foreach (var q in g) poz += q;
                    poz /= g.Count;
                    if (k >= popasuri.Count) popasuri.Add(Popas());
                    var r = popasuri[k++];
                    r.gameObject.SetActive(true);
                    r.GetComponent<CanvasGroup>().alpha = corturi;
                    // the badge: which nights (the first one is 1), so the tents together add up to all of them
                    var b = (RectTransform)r.Find("Cate");
                    int prima = noapte + 1, ultima = noapte + g.Count;
                    noapte += g.Count;
                    string cate2 = prima == ultima ? prima.ToString() : $"{prima}–{ultima}";
                    b.GetComponentInChildren<TextMeshProUGUI>(true).text = cate2;   // (hidden the last time, perhaps)
                    b.sizeDelta = new Vector2(cate2.Length <= 1 ? 24f : 12f + 9.5f * cate2.Length, 24f);
                    b.gameObject.SetActive(numere);
                    Ui.Pune(r, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(38f, 38f), new Vector2(poz.x, -poz.y));
                    r.SetAsLastSibling();
                    orePopasuri?.Add(ore);
                }
            }
            for (int i = n; i < puncte.Count; i++) puncte[i].gameObject.SetActive(false);
            for (int i = k; i < popasuri.Count; i++) popasuri[i].gameObject.SetActive(false);
        }

        int m_ZiuaPunctelor = -1;

        // what is behind the group fades; a new day's dots turn gold when it begins; then what is known of the road ahead
        void StingeTrecute(Plan p, float parte)
        {
            float mers = parte * p.oreMers;
            int azi = ZiuaLa(p, mers);
            for (int i = 0; i < m_OrePuncte.Count && i < m_Puncte.Count; i++)
            {
                bool trecut = m_OrePuncte[i] <= mers, ziuaAsta = ZiuaLa(p, m_OrePuncte[i]) == azi;
                float a = trecut ? 0.38f : 1f;
                var c = trecut || ziuaAsta ? PunctAzi : PunctApoi;
                m_Puncte[i].color = new Color(PunctRama.r, PunctRama.g, PunctRama.b, 0.9f * a);
                m_Puncte[i].transform.GetChild(0).GetComponent<Image>().color = new Color(c.r, c.g, c.b, (trecut ? 0.45f : ziuaAsta ? 1f : 0.85f));
                if (m_ZiuaPunctelor != azi) m_Puncte[i].rectTransform.sizeDelta = Vector2.one * (ziuaAsta ? 11f : 9f);
            }
            m_ZiuaPunctelor = azi;
            for (int i = 0; i < m_OrePopasuri.Count && i < m_Popasuri.Count; i++)
                m_Popasuri[i].GetComponent<CanvasGroup>().alpha = m_OrePopasuri[i] <= mers + 0.01f ? 0.5f : 1f;
            ArataVazutele(p);
        }

        // the diamond breathes a little, so that the eye finds where the way ends
        void TintaLaZi()
        {
            if (m_Tinta.gameObject.activeSelf) m_Tinta.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(Time.unscaledTime * 3f));
        }
    }
}
