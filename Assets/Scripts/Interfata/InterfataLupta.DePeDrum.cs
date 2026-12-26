using System.Linq;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// What the one shown at the left of the panel came into the fight with, from the road and the camp (tired, courage
    /// from Roderick's story, the edge Bram put on the weapons), on a strip of parchment on the panel's rim over his part,
    /// like the items' rule over theirs (the plan's place for it: in his panel, not on the field). Each by its name and its
    /// number, for they last the whole fight; the mouse on it says where each one comes from. His numbers below are the ones
    /// he fights with, all of it counted.
    /// </summary>
    public partial class InterfataLupta
    {
        const float k_DrumMax = 540f;   // his part is 570 wide
        const string k_Rau = "#96200f", k_Bun = "#3d5f10";   // on parchment

        RectTransform m_DrumRT;
        TextMeshProUGUI m_DrumText;

        void ConstruiesteDrumul()
        {
            m_DrumRT = Hartie("De pe drum", m_Panou, new Rect(0.12f, 0.45f, 0.76f, 0.07f));
            Ui.Pune(m_DrumRT, Vector2.zero, new Vector2(0f, 0.5f), new Vector2(k_DrumMax, 26f), new Vector2(188f, 267f));   // (from his portrait on: in the middle it stood under another one's feet)
            m_DrumText = Ui.Cerneala(Ui.Text("Text", m_DrumRT, "", 15f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);   // (as Pergament.Scrie)
            Ui.Umple(m_DrumText.rectTransform, 8f, 1f);
            m_DrumText.textWrappingMode = TextWrappingModes.NoWrap;
            m_DrumText.enableAutoSizing = true;
            m_DrumText.fontSizeMin = 12f;
            m_DrumText.fontSizeMax = 15f;
            m_DrumRT.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var m = LaMouse.Pe(m_DrumRT.gameObject);
            m.intra = ArataDrumul;
            m.iese = AscundeCarte;
            m_DrumRT.gameObject.SetActive(false);
        }

        void ActualizeazaDrumul(InLupta l)
        {
            bool are = l != null && l.dePeDrum.Count > 0;
            m_DrumRT.gameObject.SetActive(are);
            if (!are) return;
            string text = PeFasie(l, false);
            float lat = m_DrumText.GetPreferredValues(text).x + 30f;
            if (lat > k_DrumMax)   // three or four of them: the numbers alone
            {
                text = PeFasie(l, true);
                lat = Mathf.Min(k_DrumMax, m_DrumText.GetPreferredValues(text).x + 30f);
            }
            m_DrumText.text = text;
            m_DrumRT.sizeDelta = new Vector2(lat, 26f);
        }

        static string PeFasie(InLupta l, bool scurt) =>
            string.Join(" · ", l.dePeDrum.Select(d => $"{NumeDrum(d.fel)} <color={(Greu(d) ? k_Rau : k_Bun)}>{CatDrum(d, scurt)}</color>"));

        /// <summary>The card at the mouse: one of them, or all, a row for each.</summary>
        void ArataDrumul()
        {
            var l = Selectat;
            if (l == null || l.dePeDrum.Count == 0 || m_Intunecat) return;
            var d = l.dePeDrum[0];
            if (l.dePeDrum.Count == 1)
                ArataCarte(Numele(d), $"{CatDrum(d)}, toată lupta\n<color={k_Gri}>{d.deUnde}</color>", m_DrumRT, 8f, 340f);
            else
                ArataCarte("De pe drum", string.Join("\n", l.dePeDrum.Select(x => $"{Numele(x)}: {CatDrum(x)} <color={k_Gri}>· {x.deUnde}</color>"))
                                         + $"\n<color={k_Gri}>Țin toată lupta.</color>", m_DrumRT, 8f, 490f);
        }

        /// <summary>His damage as he strikes now (the edge on the weapons, Avânt, Groază), as on the abilities' cards.</summary>
        static string DauneAcum(InLupta l)
        {
            int Cat(int d) => Mathf.Max(1, Mathf.RoundToInt(d * (1f + l.AtacInPlus / 100f)));
            return Interval(Cat(l.DauneMin), Cat(l.DauneMax));
        }

        /// <summary>A number of the panel: green when what is on him (the road, the states, the weather) makes it more than on his
        /// sheet, red when it makes it less.</summary>
        static string Cifra(int acum, int peFisa, string scris = null) =>
            acum == peFisa ? scris ?? acum.ToString() : $"<color={(acum > peFisa ? k_Verde : k_Rosu)}>{scris ?? acum.ToString()}</color>";

        static string Numele(DePeDrum d) => $"<color={(Greu(d) ? k_Rosu : k_Verde)}>{NumeDrum(d.fel)}</color>";

        static bool Greu(DePeDrum d) => d.precizie < 0 || d.critic < 0 || d.atac < 0;

        static string NumeDrum(FelDrum f) => f switch
        {
            FelDrum.RanaGrea => "Rană grea",
            FelDrum.Oboseala => "Oboseală",
            FelDrum.Curaj => "Curaj",
            _ => "Arme ascuțite",
        };

        /// <summary>What it does, in numbers: "+5 precizie, +5% critic"; in short, the first number alone.</summary>
        static string CatDrum(DePeDrum d, bool scurt = false)
        {
            var l = new[] { (cat: d.precizie, "", " precizie"), (cat: d.critic, "%", " critic"), (cat: d.atac, "%", " daune") }.Where(x => x.cat != 0);
            return string.Join(", ", l.Take(scurt ? 1 : 3).Select(x => $"{x.cat:+0;−0}{x.Item2}{(scurt ? "" : x.Item3)}"));
        }
    }
}
