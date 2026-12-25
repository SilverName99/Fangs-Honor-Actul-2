using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// "Dormi", with what each button brings (the sums are those of <see cref="Somn"/>): over the buttons the hour it is and
    /// what sleep does; on each, until when it lasts and the health it gives back; under them, for the one under the mouse,
    /// the day and the hour one wakes at and whether that takes a day off the convoy's.
    /// </summary>
    public partial class InterfataSat
    {
        const float k_ViataPeOra = 2f, k_OreOdihna = 6f;

        void PanoulDormi(float ora, float ore, bool ziua)
        {
            var p = PanouMic.Arata(m_Canvas, tema.font, "Dormi", null, false,
                ("Dormi 2 ore", () => Somn(2f)),
                ("Dormi 6 ore", () => Somn(6f)),
                (ziua ? "Dormi până noaptea" : "Dormi până dimineața", () => Somn(ore, !ziua)),
                ("Închide", null));
            var corp = (RectTransform)p.transform.Find("Tabla/Corp");
            var mz = TimpSat.Momentul;
            int azi = 1 + Mathf.FloorToInt((mz.OraTotala + 0.01f) / 24f);

            TextMeshProUGUI Rand(Transform unde, string text, float marime, Color c, Pergament.Litera fel, float y, float h) =>
                Centrat(Pergament.Scrie(unde, tema, "Rand", text, marime, c, fel, 0f, 0f, 0f, h, TextAlignmentOptions.Center), y, h);

            Rand(corp, $"{Calendar.Data(azi).ziSaptamana}, {CineEUnde.Ceas(ora)}", 25f, Pergament.Maro, Pergament.Litera.Groasa, 6f, 34f);
            Rand(corp, $"Fiecare oră de somn dă {k_ViataPeOra:0} viață. De la {k_OreOdihna:0} ore în sus trece și oboseala.", 18.5f, Pergament.MaroStins, Pergament.Litera.Inclinata, 42f, 28f);
            var jos1 = Rand(corp, "", 22f, Pergament.Maro, Pergament.Litera.Groasa, 349f, 30f);
            var jos2 = Rand(corp, "", 18.5f, Pergament.Maro, Pergament.Litera.Dreapta, 381f, 28f);
            void Jos(float cat)
            {
                int trezire = 1 + Mathf.FloorToInt((mz.OraTotala + cat + 0.01f) / 24f);
                int z = Grupul.ZileConvoi(trezire);
                jos1.text = cat <= 0f ? "" : $"Te trezești {Calendar.Data(trezire).ziSaptamana.ToLowerInvariant()}, la {CineEUnde.Ceas(ora + cat)}.";
                jos2.text = z <= 0 ? "După socoteala zilelor, convoiul orcilor a ajuns la Altaris."
                          : $"Convoiul mai are {(cat > 0f && trezire == azi ? "tot " : "")}cam {HartaSectorului.Cate(z, "zi", "zile")} până la Altaris{(trezire > azi ? ", cu una mai puțin" : "")}.";
            }
            Jos(0f);

            float[] cate = { 2f, 6f, ore };
            var butoane = corp.Cast<Transform>().Where(x => x.name.StartsWith("Buton ")).ToList();
            for (int i = 0; i < cate.Length && i < butoane.Count; i++)
            {
                float cat = cate[i];
                var b = (RectTransform)butoane[i];
                var nume = b.Find("Text").GetComponent<TextMeshProUGUI>();
                nume.textWrappingMode = TextWrappingModes.NoWrap;
                nume.fontSize = 18.5f;   // (the longest one, between the nails of the paper)
                Centrat(nume, 25f, 26f);
                Rand(b, CineEUnde.PanaLa(ora, cat), 17f, Pergament.Maro, Pergament.Litera.Dreapta, 50f, 22f);
                Rand(b, CeDaSomnul(cat, i == 2 && !ziua, 1 + Mathf.FloorToInt((mz.OraTotala + cat + 0.01f) / 24f)), 17f, Pergament.Maro, Pergament.Litera.Dreapta, 71f, 22f);
                // (the number of its key, once buttons have one, stands beside the two shorter rows)
                if (b.Find("Tasta") is RectTransform tasta) tasta.anchoredPosition += new Vector2(0f, -7f);
                var lm = LaMouse.Pe(b.gameObject);
                lm.intra += () => Jos(cat);
                lm.iese += () => Jos(0f);
            }
        }

        static TextMeshProUGUI Centrat(TextMeshProUGUI t, float y, float h)
        {
            t.rectTransform.anchorMin = new Vector2(0f, 1f);
            t.rectTransform.anchorMax = new Vector2(1f, 1f);
            t.rectTransform.pivot = new Vector2(0.5f, 1f);
            t.rectTransform.sizeDelta = new Vector2(-24f, h);
            t.rectTransform.anchoredPosition = new Vector2(0f, -y);
            return t;
        }

        // what a sleep gives back to whoever of the group lacks the most; until the morning, all: the armour too, and only then
        // does a heavy wound close
        static string CeDaSomnul(float ore, bool panaDimineata, int trezire)
        {
            if (panaDimineata && Grupul.Membri.Any(m => m.noptiRanaGrea > 0)) return "trec toate rănile";
            int viata = Grupul.Membri.Max(m => m.ViataMax - m.viata), da = Mathf.RoundToInt(ore * k_ViataPeOra);
            bool armura = panaDimineata && Grupul.Membri.Any(m => m.armura < m.ArmuraMax);
            if (viata > 0) return (panaDimineata || da >= viata ? "toată viața" : $"+{da} viață") + (armura ? " și armura" : "");
            if (armura) return "toată armura";
            return ore >= k_OreOdihna && Grupul.Membri.Any(m => m.obosit && m.obositPanaInZiua < trezire) ? "trece oboseala" : "viața e plină";
        }
    }
}
