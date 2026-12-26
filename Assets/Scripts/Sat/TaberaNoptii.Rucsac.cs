using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    // One thing out of the backpack for this evening (honey, an ointment, chamomile, candles: TreburiTabara.Rucsac.cs), beside
    // "Dormi": a small square that is there only when the group carries any. A click, or R, takes the next one, then none. The game
    // never chooses one by itself; what it would do tonight stands on its card and in the night's short account.
    public partial class TaberaNoptii
    {
        const float k_DRucsac = 52f, k_GolRucsac = 12f;

        string m_DinRucsac;     // the one chosen (null: none)
        bool m_FaraRabdare;     // the square was just pressed: its new card comes at once

        static List<Ratia.Lucru> DeSeara => Ratia.Lucruri.Where(l => l.Seara && Ratia.Cate(l.id) > 0).ToList();

        void AltulDinRucsac()
        {
            var l = DeSeara;
            int i = l.FindIndex(x => x.id == m_DinRucsac) + 1;   // (none chosen: the first)
            m_DinRucsac = i < l.Count ? l[i].id : null;
            Seara();
        }

        // the square; how much room it takes from the button beside it
        float DinRucsac(RectTransform p, SocotealaNoptii s)
        {
            var l = DeSeara;
            if (l.Count == 0) return 0f;
            var ales = l.Find(x => x.id == m_DinRucsac);
            int i = l.IndexOf(ales) + 1;
            string altul = i < l.Count ? $"Un clic: {Mic(l[i].nume)}." : "Un clic: nimic din rucsac.";
            var loc = Ui.Nou("Din rucsac", p);
            Ui.Pune(loc, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(k_DRucsac, k_DRucsac), new Vector2(k_XNoapte + k_DRucsac / 2f, -1002f - k_DRucsac / 2f));
            var c = m_T.Loc(loc, "Loc", 0f, 0f, k_DRucsac, ales?.Imagine ?? m_Tema.iconRucsac, ales != null ? 0.86f : 0.74f, ales != null, ales != null && s.Foloseste, ales != null && s.Foloseste ? 1f : 0.45f);
            string titlu = ales?.nume ?? "Din rucsac, pentru seara asta";
            string text = ales == null ? $"{string.Join(", ", l.Select(x => x.nume))}. Unul singur pe seară.\n<i>{altul}</i>"
                : $"{TreburiTabara.Rostul(ales.id)}\n{(s.Foloseste ? "În seara asta: " + s.CeFace : char.ToUpper(s.CeFace[0]) + s.CeFace.Substring(1) + ": rămâne în rucsac")}.\n<i>{altul}</i>";
            var lm = LaMouse.Buton(loc.gameObject, 1.05f);
            lm.intra = () => { c.Rama(true); Explica(titlu, text); if (m_FaraRabdare) m_ExplicaLa = Time.unscaledTime; m_FaraRabdare = false; };
            lm.iese = () => { c.Rama(false); FaraExplicatie(); };
            lm.clic = () => { m_FaraRabdare = true; AltulDinRucsac(); };
            return k_DRucsac + k_GolRucsac;
        }

        static string Mic(string s) => char.ToLower(s[0]) + s.Substring(1);

        // the picture of the one a row of the night is about (null: of none)
        static Sprite DinRucsac(string rand) =>
            Ratia.Al(rand.Contains("de miere") ? "miere" : rand.StartsWith("Alifia") ? "alifie" : rand.Contains("ușețel") ? "musetel" : rand.Contains("umânăr") ? "lumanari" : "")?.Imagine;
    }
}
