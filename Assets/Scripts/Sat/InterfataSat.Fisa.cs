using System.Collections.Generic;
using System.Text.RegularExpressions;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The card on Act 1's parchment: what waits on the road, on the sector's map and on the road's band, and the choice of a way under
    /// the mouse. Of a place, of somebody or of a thing one can click there is none (decided by the author, 27 December 2026):
    /// their outline is lit, and over a place stand the faces of whoever is there (<see cref="FeteleLocului"/>). Why something
    /// cannot be done is said at the foot (InterfataSat.Mesaj.cs).
    /// </summary>
    public partial class InterfataSat
    {
        const float k_FisaLat = 372f, k_FisaX = 26f, k_FisaY = 20f;   // its widest; the paper round what is written

        FeteleLocului m_Fete;       // the faces over the place under the mouse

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

        /// <summary>The faces on the screen now are those of whoever is in this place.</summary>
        public bool FisaPe(TintaSat t) => m_Fete.Pe(t);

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
    }
}
