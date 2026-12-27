using System;
using System.Collections.Generic;
using System.Globalization;
using FangsHonor.Sat;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// "Încarcă joc" in the start menu (asked by the author, 27 December 2026): every journey once, by its latest save, the last
    /// played first: the faces of the group, the place, the day and the hour, and when it was saved. A click on a row takes that
    /// journey up; "Șterge" asks first. The wheel moves the list when it is longer than the board.
    /// </summary>
    public class IncarcaJoc : TablaMeniului
    {
        const float k_Rand = 118f, k_Gol = 12f;

        TemaInterfata m_Tema;
        Func<string, Sprite> m_Fata;
        Action<Salvare.Antet> m_Incarca;
        Action m_Schimbat;
        RectTransform m_Lista;

        /// <summary><paramref name="fata"/>: someone's round face. <paramref name="incarca"/>: that journey was chosen. <paramref name="schimbat"/>: one was deleted.</summary>
        public static IncarcaJoc Arata(RectTransform panza, TemaInterfata tema, TMP_FontAsset altfel, Func<string, Sprite> fata, Action<Salvare.Antet> incarca, Action schimbat)
        {
            var j = Creeaza<IncarcaJoc>(panza, altfel, "Încarcă joc");
            (j.m_Tema, j.m_Fata, j.m_Incarca, j.m_Schimbat) = (tema, fata, incarca, schimbat);
            j.Butoanele();
            j.m_Lista = j.Derulare(0f);
            j.Randurile();
            return j;
        }

        void Randurile()
        {
            foreach (Transform t in m_Lista)
            {
                t.gameObject.SetActive(false);
                Destroy(t.gameObject);
            }
            var toate = Salvare.Calatorii();
            m_Lista.sizeDelta = new Vector2(0f, Mathf.Max(0f, toate.Count * (k_Rand + k_Gol) - k_Gol));
            if (toate.Count == 0) Gol("Nicio călătorie salvată.");
            for (int i = 0; i < toate.Count; i++) Rand(toate[i], -i * (k_Rand + k_Gol));
        }

        void Rand(Salvare.Antet a, float y)
        {
            var r = Ui.Imagine("Calatorie", m_Lista, FonturiActul1.Piesa("ui_foaie_lata"));
            Ui.Pune(r.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_Latime - 40f, k_Rand), new Vector2(0f, y));
            r.color = new Color(0.93f, 0.91f, 0.88f);
            var lm = LaMouse.Pe(r.gameObject);
            lm.intra += () => r.color = Color.white;
            lm.iese += () => r.color = new Color(0.93f, 0.91f, 0.88f);
            lm.clic += () => { if (Ferestre.Aude(this)) m_Incarca(a); };

            const float d = 62f;
            float x = 48f;
            foreach (var cine in a.grup)
            {
                var f = FataOm.Creeaza(r.transform, m_Tema, cine, cine, d, fata: m_Fata(cine));
                Ui.Pune(f, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(d, d), new Vector2(x, 2f));
                x += d + 14f;
            }
            x = 48f + 5f * (d + 14f) + 20f;   // (as many as the group can be: the words stand in one column)
            Scris(r.transform, "Unde", a.UndeSiCand(), 29f, true, x, 17f);
            Scris(r.transform, "Salvata", Data(a.scrisa), 22f, false, x, -19f);

            var s = PanouMic.Buton(r.transform, "Șterge", new Vector2(146f, 60f), 20f, m_Altfel);
            Ui.Pune(s, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(146f, 60f), new Vector2(-46f, 2f));
            LaMouse.Pe(s.gameObject).clic += () =>
            {
                if (!Ferestre.Aude(this)) return;
                PanouMic.Arata(m_Panza, m_Altfel, "Șterge", $"Ștergi călătoria asta?\n{a.UndeSiCand(true)}.\nNu mai poate fi adusă înapoi.", false,
                    ("Șterge", () =>
                    {
                        Salvare.Sterge(a);
                        m_Schimbat?.Invoke();
                        Randurile();
                    }),
                    ("Renunță", null));
            };
        }

        void Scris(Transform parinte, string nume, string text, float litera, bool gros, float x, float y)
        {
            var t = Ui.Cerneala(Ui.Text(nume, parinte, text, litera, FonturiActul1.Maro, TextAlignmentOptions.MidlineLeft, gros ? FonturiActul1.GeorgiaBold(m_Altfel) : FonturiActul1.Georgia(m_Altfel)), gros ? 0.02f : 0.1f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis;
            Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(k_Latime - 40f - x - 200f, 44f), new Vector2(x, y));
        }

        static readonly string[] k_Luni = { "ianuarie", "februarie", "martie", "aprilie", "mai", "iunie", "iulie", "august", "septembrie", "octombrie", "noiembrie", "decembrie" };

        static string Data(DateTime d) => $"{d.Day} {k_Luni[d.Month - 1]} {d.Year}, {d.ToString("HH:mm", CultureInfo.InvariantCulture)}";
    }
}
