using System.Collections.Generic;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road seen up close: the waters the way crosses (decided by the author, 28 December 2026: "treci peste apă, pe podul de
    /// piatră sau prin vad"). A way crosses one when it goes by both its banks on the map. The crossing comes in from the right so
    /// that the first of them is at the water when the marker is at it, and while they are on it the hours go as fast as brings
    /// the marker to the other bank together with the last of them. Nobody stops on it: a camp, an event or another land waits for
    /// the far bank.
    /// </summary>
    public partial class DrumulDeAproape
    {
        // the two banks of each on the sector's map (Surse/Sector7/sector_zi.png, in the 1920 x 1080 of sector.txt), where the road
        // goes onto it from the side of Baum and where it comes off
        static readonly (TrecereaApei.Fel fel, Vector2 a, Vector2 b)[] k_Ape =
        {
            (TrecereaApei.Fel.Pod, new Vector2(630f, 705f), new Vector2(525f, 704f)),
            (TrecereaApei.Fel.Vad, new Vector2(772f, 562f), new Vector2(725f, 550f)),
        };
        const float k_LangaMal = 10f;    // how far from a bank a way may be and still go by it, in the map's pixels
        const float k_JumatateGrup = 5f; // from the group's middle to its first and its last, about

        readonly List<(TrecereaApei.Fel fel, float intra, float iese, bool inapoi)> m_Ape = new List<(TrecereaApei.Fel, float, float, bool)>();
        TrecereaApei m_Apa;              // the one on the road now, or in sight
        float m_ApaIntra, m_ApaIese;     // its hours of the way: at the near bank, at the far one
        float m_ApaPana;                 // from its middle to where the group's middle is then

        // from its middle: where the group's middle is when they are on it, or nearly
        float DeLaApa => MijloculGrupului - m_Apa.transform.position.x;
        bool PeApa => m_Apa != null && Mathf.Abs(DeLaApa) < m_ApaPana + 1.5f;

        float MijloculGrupului
        {
            get
            {
                float a = float.MaxValue, b = float.MinValue;
                foreach (var t in m_Grup)
                {
                    a = Mathf.Min(a, t.transform.position.x);
                    b = Mathf.Max(b, t.transform.position.x);
                }
                return (a + b) / 2f;
            }
        }

        // after how many hours of the way it goes by a point of the map (null = it does not)
        static float? OraLa(HartaSectorului.Plan p, Vector2 loc)
        {
            float tot = 0f, unde = 0f, aproape = k_LangaMal;
            bool e = false;
            for (int i = 1; i < p.puncte.Count; i++)
            {
                Vector2 a = p.puncte[i - 1], ab = p.puncte[i] - a;
                float l = ab.magnitude;
                if (l > 0.001f)
                {
                    float t = Mathf.Clamp01(Vector2.Dot(loc - a, ab) / (l * l)), d = Vector2.Distance(loc, a + ab * t);
                    if (d < aproape) (aproape, unde, e) = (d, tot + l * t, true);
                }
                tot += l;
            }
            return e && tot > 0f ? p.OreLaLungime(unde / tot) : (float?)null;
        }

        // the waters of this way, once
        void Apele()
        {
            m_Ape.Clear();
            var p = Calatoria.Plan;
            if (p?.puncte == null || p.puncte.Count < 2) return;
            foreach (var (fel, a, b) in k_Ape)
                if (OraLa(p, a) is float ha && OraLa(p, b) is float hb && Mathf.Abs(ha - hb) > 0.05f)
                    m_Ape.Add((fel, Mathf.Min(ha, hb), Mathf.Max(ha, hb), hb < ha));
        }

        // A water ahead comes onto the road just before it is seen, and leaves it well behind. With the road (laInceput) it may be
        // anywhere on the screen already: where the hours walked say.
        void ApaDinFata(bool laInceput = false)
        {
            var cam = Camera.main;
            if (cam == null || m_Grup.Count == 0) return;
            float c = cam.transform.position.x, margine = cam.orthographicSize * cam.aspect + TrecereaApei.Jumatate;
            if (m_Apa != null)
            {
                if (m_Apa.transform.position.x > c - margine - 6f) return;
                Destroy(m_Apa.gameObject);
                m_Apa = null;
            }
            float mers = Calatoria.Mers, peOra = m_Grup[0].viteza * secundePeOra / Pasul.Viteza, g = MijloculGrupului;
            foreach (var a in m_Ape)
            {
                float pana = TrecereaApei.Capat(a.fel) + k_JumatateGrup, x;
                if (mers < a.intra) x = g + (a.intra - mers) * peOra + pana;
                else if (!laInceput) continue;
                else if (mers < a.iese) x = g + pana - 2f * pana * (mers - a.intra) / (a.iese - a.intra);
                else x = g - pana - (mers - a.iese) * peOra;
                if (x > c + margine + 2f || x < c - margine) continue;
                if (!laInceput) x = Mathf.Max(x, c + margine);   // (at ×2 the banks are suddenly nearer: never in plain sight)
                m_Apa = TrecereaApei.Pune(a.fel, x, a.inapoi, m_Grup, cam.transform);
                if (m_Apa == null) return;
                (m_ApaIntra, m_ApaIese, m_ApaPana) = (a.intra, a.iese, pana);
                if (TryGetComponent<UmbreleGrupului>(out var u)) u.apa = m_Apa;
                return;
            }
        }

        // the hours of this frame, by the water: the marker waits at the near bank for them, then crosses as they do
        float OreLaApa(float ore)
        {
            if (m_Apa == null) return ore;
            float d = DeLaApa;
            if (d >= m_ApaPana) return ore;
            if (d < -m_ApaPana) return Mathf.Min(ore, Mathf.Max(0f, m_ApaIntra - Calatoria.Mers));
            return Mathf.Max(0f, m_ApaIese - Calatoria.Mers) * Mathf.Clamp01(m_Grup[0].viteza * Time.deltaTime / Mathf.Max(0.001f, m_ApaPana - d));
        }
    }
}
