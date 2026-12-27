using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// „Dormi” (as the author asked, 27 December 2026): on the buttons only for how long; under them, for the one under the mouse,
    /// the day and the hour one wakes at and, by a heart, the health it gives back. Then Vale asleep over the whole screen
    /// (<see cref="ImagineaFaptei"/>), by day or by night as it is when he lies down, while the hours run.
    /// </summary>
    public partial class InterfataSat
    {
        const float k_ViataPeOra = 2f, k_OreOdihna = 6f;

        void PanoulDormi(float ora, float ore, bool ziua)
        {
            var p = PanouMic.Arata(m_Canvas, tema.font, "Dormi", null, false,
                ("2 ore", () => Somn(2f)),
                ("6 ore", () => Somn(6f)),
                (ziua ? "Dormi până noaptea" : "Dormi până dimineața", () => Somn(ore, !ziua)),
                ("Închide", null));
            var corp = (RectTransform)p.transform.Find("Tabla/Corp");
            corp.anchoredPosition += new Vector2(0f, 24f);
            float acum = TimpSat.Momentul.OraTotala;

            // the row under the buttons: when, and the heart with what it gives
            var rand = Ui.Nou("La trezire", corp);
            Ui.Pune(rand, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(600f, 44f), new Vector2(0f, -379f));
            TextMeshProUGUI Scrie(string nume)
            {
                var t = Ui.Cerneala(Ui.Text(nume, rand, "", 28f, Pergament.Maro, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                return t;
            }
            var cand = Scrie("Cand");
            var cat = Scrie("Cat");
            var inima = Ui.Imagine("Inima", rand, tema.inima);
            inima.preserveAspect = true;
            inima.raycastTarget = false;
            rand.gameObject.SetActive(false);
            void Arata(float ceas, bool panaDimineata)
            {
                rand.gameObject.SetActive(true);
                int da = CatVindeca(ceas, panaDimineata);
                cand.text = $"{Calendar.Data(1 + Mathf.FloorToInt((acum + ceas + 0.01f) / 24f)).ziSaptamana}, {CineEUnde.Ceas(ora + ceas)}";
                cat.text = $"+{da}";
                inima.color = new Color(1f, 1f, 1f, da > 0 ? 1f : 0.4f);   // (nothing to heal: the heart is out)
                cat.alpha = da > 0 ? 1f : 0.55f;
                float a = cand.GetPreferredValues(cand.text, 1000f, 60f).x, b = cat.GetPreferredValues(cat.text, 1000f, 60f).x;
                const float h = 34f, gol = 34f, lipit = 9f;
                float x = -(a + gol + h + lipit + b) / 2f;
                void La(RectTransform r, float w, float inalt) => Ui.Pune(r, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, inalt), new Vector2(x, 0f));
                La(cand.rectTransform, a + 4f, 44f);
                x += a + gol;
                La(inima.rectTransform, h, h);
                x += h + lipit;
                La(cat.rectTransform, b + 4f, 44f);
            }

            float[] cate = { 2f, 6f, ore };
            var butoane = corp.Cast<Transform>().Where(x => x.name.StartsWith("Buton ")).ToList();
            for (int i = 0; i < butoane.Count; i++)
            {
                // (the keys 1 to 4 still press them, but the numbers are not written)
                if (butoane[i].Find("Tasta") is { } tasta) tasta.gameObject.SetActive(false);
                var scris = butoane[i].Find("Text").GetComponent<TextMeshProUGUI>();
                scris.fontSize = i == 2 ? 25f : 30f;
                if (i == 2) scris.text = ziua ? "Dormi până\nnoaptea" : "Dormi până\ndimineața";
                if (i >= cate.Length) continue;
                float ceas = cate[i];
                bool panaDimineata = i == 2 && !ziua;
                var lm = LaMouse.Pe(butoane[i].gameObject);
                lm.intra += () => Arata(ceas, panaDimineata);
                lm.iese += () => rand.gameObject.SetActive(false);
            }
        }

        // what a sleep gives back to whoever of the group lacks the most
        static int CatVindeca(float ore, bool panaDimineata)
        {
            int lipsa = Mathf.Max(0, Grupul.Membri.Max(m => m.ViataMax - m.viata));
            return panaDimineata ? lipsa : Mathf.Min(lipsa, Mathf.RoundToInt(ore * k_ViataPeOra));
        }

        /// <summary>The picture of Vale asleep: at home or at an inn, by the hour he lies down.</summary>
        public static string PozaSomnului(bool acasa) => $"somn_{(acasa ? "casa" : "taverna")}_{(TimpSat.Ora >= 6f && TimpSat.Ora < 18f ? "zi" : "noapte")}";

        /// <summary>The heart and the health given back, for the foot of the picture (none lacked any: nothing).</summary>
        public List<(Sprite, string)> CuInima(int viata) => viata > 0 ? new List<(Sprite, string)> { (tema.inima, "+" + viata) } : null;

        // the hours pass (each day spent in Baum is one off the convoy's clock); sleep heals: a little an hour, and a whole
        // night, "Dormi până dimineața", everything (the armour and the wounds carried too)
        void Somn(float ore, bool panaDimineata = false)
        {
            var mz = TimpSat.Momentul;
            if (mz == null || mz.OraSeMisca) return;
            bool acasa = SatNavigare.Instanta == null || SatNavigare.Instanta.Curenta == null || SatNavigare.Instanta.Curenta.id == "camera_vale";
            ImagineaFaptei.Arata(this, PozaSomnului(acasa), () =>
            {
                int viata = CatVindeca(ore, panaDimineata), trezire = 1 + Mathf.FloorToInt((mz.OraTotala + ore + 0.01f) / 24f);
                foreach (var m in Grupul.Membri)
                {
                    if (panaDimineata)
                    {
                        m.DormitInSat(trezire);
                        continue;
                    }
                    m.viata = Mathf.Min(m.ViataMax, m.viata + Mathf.RoundToInt(ore * k_ViataPeOra));
                    if (ore >= k_OreOdihna) m.Odihnit(trezire);
                }
                mz.AvanseazaOra(ore, Mathf.Clamp(1.6f + ore * 0.16f, 2f, 3.6f));
                Salvare.Acum("slept");
                return CuInima(viata);
            });
        }
    }
}
