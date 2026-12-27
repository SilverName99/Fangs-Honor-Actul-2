using System.Collections.Generic;
using System.Text.RegularExpressions;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The card on Act 1's parchment: of someone or of a thing under the mouse only the name, beside him, never over him; of a
    /// place none, but the faces of whoever is there (<see cref="FeteleLocului"/>), as the author decided on 27 December 2026.
    /// The short messages and what the road's band explains stand on it too.
    /// </summary>
    public partial class InterfataSat
    {
        const float k_FisaLat = 372f, k_FisaX = 26f, k_FisaY = 20f;   // its widest; the paper round what is written

        FeteleLocului m_Fete;       // the faces over the place under the mouse
        TintaSat m_FisaTinta;       // what the card stands beside (null: beside the mouse)
        readonly List<TintaSat> m_FisaVecini = new List<TintaSat>();   // the others one can speak with there: not over them either

        void FaFisa()
        {
            var f = Pergament.Foaie("Fisa", m_Canvas, 2.6f);
            f.raycastTarget = false;
            m_Fisa = f.rectTransform;
            m_FisaGrup = f.gameObject.AddComponent<CanvasGroup>();
            m_FisaGrup.blocksRaycasts = false;
            m_FisaGrup.alpha = 0f;
            Ui.Pune(m_Fisa, Vector2.zero, new Vector2(0f, 1f), new Vector2(280f, 100f), Vector2.zero);
            m_FisaTitlu = Pergament.Scrie(m_Fisa, tema, "Titlu", "", 24f, Pergament.Maro, Pergament.Litera.Groasa, k_FisaX, k_FisaY, 100f, 30f);
            m_FisaText = Pergament.Scrie(m_Fisa, tema, "Text", "", 17f, Pergament.Maro, Pergament.Litera.Dreapta, k_FisaX, k_FisaY, 100f, 30f);
            m_FisaText.lineSpacing = -4f;
        }

        // the plain card: a title and a text, as large as they ask
        void ScrieFisa(string titlu, string text)
        {
            m_FisaTinta = null;
            text = Pergament.Legat(Cerneala(text));
            m_FisaTitlu.text = titlu;
            m_FisaText.text = text;
            const float lat = k_FisaLat - 2f * k_FisaX, litera = 24f;
            // a title a little too long for one row is set smaller, not broken in two ("Miercuri, 17 / Brumărel 1112")
            m_FisaTitlu.fontSize = litera;
            float rand = m_FisaTitlu.GetPreferredValues(titlu, 2000f, 200f).x;
            if (rand > lat && rand * 20f < lat * litera) m_FisaTitlu.fontSize = litera * (lat - 2f) / rand;
            var mt = m_FisaTitlu.GetPreferredValues(titlu, lat, 200f);
            var mx = string.IsNullOrEmpty(text) ? Vector2.zero : m_FisaText.GetPreferredValues(text, lat, 600f);
            float w = Mathf.Clamp(Mathf.Max(mt.x, mx.x) + 4f, string.IsNullOrEmpty(text) ? 30f : 110f, lat);
            m_FisaTitlu.rectTransform.sizeDelta = new Vector2(w, mt.y + 4f);
            m_FisaText.rectTransform.sizeDelta = new Vector2(w, mx.y + 4f);
            m_FisaText.rectTransform.anchoredPosition = new Vector2(k_FisaX, -k_FisaY - mt.y - 5f);
            m_Fisa.sizeDelta = new Vector2(w + 2f * k_FisaX, 2f * k_FisaY + mt.y + (mx.y > 0f ? 5f + mx.y : 0f));
        }

        // the inks that others put in their texts were picked for a dark card: on parchment the pale ones are made darker,
        // until they can be read, in their own colour
        static string Cerneala(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf("<color=#") < 0) return s ?? "";
            return Regex.Replace(s, "<color=#([0-9a-fA-F]{6})(?:[0-9a-fA-F]{2})?>", m =>
            {
                ColorUtility.TryParseHtmlString("#" + m.Groups[1].Value, out var c);
                float l = 0.2126f * c.linear.r + 0.7152f * c.linear.g + 0.0722f * c.linear.b;
                if (l <= 0.11f) return m.Value;
                Color.RGBToHSV(c, out _, out float sat, out _);
                if (sat < 0.35f) return $"<color=#{Pergament.Hex(Pergament.MaroStins)}>";   // a pale grey: the thinner ink
                var d = (c.linear * (0.09f / l)).gamma;
                return $"<color=#{Pergament.Hex(d)}>";
            });
        }

        // ---------------------------------------------------------------- someone, a thing

        void FisaTintei(TintaSat t)
        {
            m_FisaTinta = t;
            m_FisaVecini.Clear();
            var v = SatNavigare.Instanta != null ? SatNavigare.Instanta.Curenta : null;
            if (v == null) return;
            foreach (var x in v.GetComponentsInChildren<TintaSat>())
            {
                var p = x.GetComponent<PersonajSat>();
                if (x != t && p != null && p.Aici) m_FisaVecini.Add(x);
            }
        }

        // ---------------------------------------------------------------- where it stands

        readonly Vector3[] m_Colturi = new Vector3[4];

        // a rectangle of the canvas, from its bottom left corner
        Rect PePanza(RectTransform rt)
        {
            rt.GetWorldCorners(m_Colturi);
            Vector2 a = m_Canvas.InverseTransformPoint(m_Colturi[0]), b = m_Canvas.InverseTransformPoint(m_Colturi[2]);
            return new Rect(a - m_Canvas.rect.min, b - a);
        }

        Rect PePanza(Bounds b)
        {
            var cam = SatNavigare.Instanta.cam;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, cam.WorldToScreenPoint(b.min), null, out var p);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, cam.WorldToScreenPoint(b.max), null, out var q);
            return new Rect(p - m_Canvas.rect.min, q - p);
        }

        /// <summary>The faces, or the name, on the screen now are this one's.</summary>
        public bool FisaPe(TintaSat t) => t != null && (m_Fete.Pe(t) || m_FisaTinta == t && m_FisaGrup.alpha > 0f);

        /// <summary>The pieces of the interface that a card or a plate over the picture would rather not cover.</summary>
        public IEnumerable<RectTransform> Piesele()
        {
            foreach (var p in m_Patrate) yield return p;
            yield return m_Placa;
            yield return m_Inapoi;
            if (m_Harta != null) yield return m_Harta;
            if (m_Bara != null)
                foreach (Transform c in m_Bara.transform)
                    if (c.name != "Fetele") yield return (RectTransform)c;
                    else foreach (Transform f in c) if (f.Find("Rama") is RectTransform rama) yield return rama;   // (the faces stand on a wide empty layer)
            if (m_Semne == null) yield break;
            foreach (Transform c in m_Semne.transform) yield return (RectTransform)c;
            yield return m_Semne.Ora;
        }

        static float Comun(Rect a, Rect b) =>
            Mathf.Max(0f, Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin)) * Mathf.Max(0f, Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin));

        // beside its target: under a building or at its side; beside someone; where it fits whole and covers the least of the
        // interface. False: no room anywhere (a zone as large as the screen), so it goes to the mouse as before
        bool LangaTinta(Rect ecran)
        {
            var nav = SatNavigare.Instanta;
            if (m_FisaTinta == null || nav == null || nav.cam == null || !m_FisaTinta.isActiveAndEnabled) return false;
            var t = PePanza(m_FisaTinta.Margini);
            var s = m_Fisa.sizeDelta;
            const float gol = 16f, margine = 8f;
            float w = ecran.width, h = ecran.height;
            // (a target that goes out of the screen: only what is seen of it)
            t = Rect.MinMaxRect(Mathf.Max(t.xMin, 0f), Mathf.Max(t.yMin, 0f), Mathf.Min(t.xMax, w), Mathf.Min(t.yMax, h));
            bool om = m_FisaTinta.GetComponent<PersonajSat>() != null;
            float mx = Mathf.Clamp(t.center.x - s.x / 2f, margine, w - margine - s.x);
            float my = Mathf.Clamp(om ? t.yMax : t.center.y + s.y / 2f, margine + s.y, h - margine);   // the top edge, at its sides
            var jos = new Vector2(mx, t.yMin - gol);
            var sus = new Vector2(mx, t.yMax + gol + s.y);
            var dreapta = new Vector2(t.xMax + gol, my);
            var stanga = new Vector2(t.xMin - gol - s.x, my);
            // (the last two only when each of the four stands over something: under it still, but toward one of its ends)
            float X(float x) => Mathf.Clamp(x, margine, w - margine - s.x);
            var alese = om ? new[] { dreapta, stanga, sus, jos } : new[] { jos, dreapta, stanga, sus, new Vector2(X(t.xMax - s.x), jos.y), new Vector2(X(t.xMin), jos.y) };
            var semne = m_Canvas.Find("Semnele misiunilor");   // (the "!" and "?" over heads and roofs)
            float bun = float.MaxValue;
            var unde = Vector2.zero;
            foreach (var a in alese)
            {
                if (a.x < margine || a.x + s.x > w - margine || a.y > h - margine || a.y - s.y < margine) continue;
                var fisa = new Rect(a.x, a.y - s.y, s.x, s.y);
                float peste = 0f;
                foreach (var p in Piesele())
                {
                    if (p == null || !p.gameObject.activeInHierarchy) continue;
                    peste += Comun(fisa, PePanza(p));
                }
                foreach (var x in m_FisaVecini)
                {
                    if (x == null) continue;
                    var r = PePanza(x.Margini);
                    r.yMin += 0.4f * r.height;   // (from the waist up: the rest is often behind a table)
                    peste += 0.5f * Comun(fisa, r);
                }
                if (semne != null)
                    foreach (Transform x in semne) if (x.gameObject.activeSelf) peste += 0.5f * Comun(fisa, PePanza((RectTransform)x));
                if (peste >= bun) continue;
                bun = peste;
                unde = a;
                if (peste <= 0f) break;
            }
            if (bun == float.MaxValue) return false;
            m_Fisa.anchoredPosition = unde;
            return true;
        }
    }
}
