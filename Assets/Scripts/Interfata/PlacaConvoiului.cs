using FangsHonor.Lumina;
using FangsHonor.Lupta;
using FangsHonor.Sat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The orcs' convoy at the top right, under the buttons (accepted by the author, 23 December 2026; the study's Î12):
    /// about how many days it still has to Altaris, and six diamonds, one more lit at each step of its way (at 50, 40,
    /// 30, 20 and 10 days). Under the mouse, a parchment card: the step by its name, and its days as a strip, how many of
    /// them the group's own road takes and how many are left to spare. The same on the map, in the village, on the road.
    /// Its steps, the days of the group's road and the words are the convoy's own (Sat/Convoiul.cs).
    /// </summary>
    public class PlacaConvoiului : MonoBehaviour
    {
        TemaInterfata m_Tema;
        MomentulZilei m_Timp;
        RectTransform m_Root, m_Placa, m_Fisa;
        TextMeshProUGUI m_Text;
        readonly Image[] m_Romburi = new Image[6];
        int m_Aratate = -1;

        static Color Auriu => Pergament.Maro;
        static Color Galben => new Color(0.55f, 0.29f, 0.03f);
        static Color Rosu => Pergament.Rosu;
        static Color Crem => Pergament.MaroStins;

        /// <summary>The plate, its right end at (<paramref name="dreapta"/>, <paramref name="sus"/>) from the top right
        /// corner of <paramref name="parinte"/> (a whole-screen object).</summary>
        public static PlacaConvoiului Creeaza(RectTransform parinte, TemaInterfata tema, float dreapta, float sus)
        {
            var im = Pergament.Placuta("Convoiul", parinte, 50f);   // as the provisions' plates on the left
            var p = im.gameObject.AddComponent<PlacaConvoiului>();
            p.m_Tema = tema;
            p.m_Root = parinte;
            p.m_Placa = im.rectTransform;
            Ui.Pune(p.m_Placa, Vector2.one, Vector2.one, new Vector2(330f, 50f), new Vector2(-dreapta, -sus));
            if (tema.iconConvoi != null)
            {
                var ic = Ui.Imagine("Iconita", p.m_Placa, tema.iconConvoi);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(38f, 36f), new Vector2(36f, 0f));
            }
            p.m_Text = Ui.Cerneala(Ui.Text("Text", p.m_Placa, "", 22f, Auriu, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            p.m_Text.textWrappingMode = TextWrappingModes.NoWrap;
            p.m_Text.richText = true;
            for (int i = 0; i < p.m_Romburi.Length; i++)
            {
                var r = Ui.Imagine("Treapta", p.m_Placa, tema.diamant != null ? tema.diamant : tema.ornament);
                r.preserveAspect = true;
                r.raycastTarget = false;
                p.m_Romburi[i] = r;
            }
            var lm = LaMouse.Pe(im.gameObject);
            lm.intra = p.Arata;
            lm.iese = p.Ascunde;
            p.Actualizeaza();
            return p;
        }

        void Update() => Actualizeaza();

        void Actualizeaza()
        {
            if (m_Timp == null) m_Timp = FindAnyObjectByType<MomentulZilei>();
            int z = Grupul.ZileConvoi(m_Timp != null ? m_Timp.Ziua : 1);
            if (z == m_Aratate) return;
            m_Aratate = z;
            string crem = ColorUtility.ToHtmlStringRGB(Crem);
            int treapta = Convoiul.Treapta(z);
            m_Text.text = z > 0 ? $"~{z} <size=72%><color=#{crem}>{HartaSectorului.Unitatea(z, "zi", "zile")}</color></size>" : "a ajuns";
            m_Text.color = z <= 0 ? Crem : treapta >= 3 ? Rosu : treapta == 2 ? Galben : Auriu;   // (from its third step on, from the fourth)
            // as long as what is on it: the days, then the six steps
            float w = m_Text.GetPreferredValues(m_Text.text, 1000f, 50f).x + 1f, x = 80f;
            Ui.Pune(m_Text.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, 44f), new Vector2(x, 1f));
            x += w + 14f;
            for (int i = 0; i < m_Romburi.Length; i++)
            {
                m_Romburi[i].color = i <= treapta ? Color.white : new Color(0.33f, 0.25f, 0.17f, 0.55f);
                float d = i == treapta ? 20f : 15f;
                Ui.Pune(m_Romburi[i].rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(x + 8f + i * 17f, 0f));
            }
            m_Placa.sizeDelta = new Vector2(x + 6 * 17f + 34f, 50f);
        }

        void OnDisable() => Ascunde();

        void Ascunde()
        {
            if (m_Fisa != null) Destroy(m_Fisa.gameObject);
            m_Fisa = null;
        }

        // the card under the plate: the step by its name, the days as a strip up to Altaris, and what they mean
        void Arata()
        {
            Ascunde();
            int z = Mathf.Max(0, m_Aratate), drum = Convoiul.ZileGrup, rezerva = z - drum, treapta = Convoiul.Treapta(z);
            const float lat = 460f, px = 30f, w = lat - 2f * px;
            var f = Pergament.Foaie("Fisa convoiului", m_Root, 2.2f);
            f.raycastTarget = false;
            m_Fisa = f.rectTransform;
            m_Fisa.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            Ui.Pune(m_Fisa, Vector2.one, Vector2.one, new Vector2(lat, 200f), new Vector2(m_Placa.anchoredPosition.x, m_Placa.anchoredPosition.y - 56f));
            m_Fisa.SetAsLastSibling();

            var titlu = Pergament.Scrie(m_Fisa, m_Tema, "Titlu", "Convoiul orcilor", 20f, Pergament.Maro, Pergament.Litera.Groasa, px, 26f, w, 26f);
            titlu.textWrappingMode = TextWrappingModes.NoWrap;
            string pas = Convoiul.k_Trepte[treapta].nume + (z > 0 ? $" ({treapta + 1} din {m_Romburi.Length})" : "");
            Pergament.Scrie(m_Fisa, m_Tema, "Treapta", pas, 15f, treapta >= 2 ? Pergament.Rosu : Pergament.MaroStins, Pergament.Litera.Inclinata, px, 30f, w - (z > 0 ? 34f : 0f), 22f, TextAlignmentOptions.TopRight);

            float y = 58f;
            if (z > 0)
            {
                // the strip: the days the road takes, then those left to spare; a red flag at its end, the convoy's
                float lung = w - 30f, drumPx = lung * Mathf.Min(z, drum) / z;
                var rama = Ui.Imagine("Rama", m_Fisa, null, new Color(0.23f, 0.14f, 0.07f));
                Ui.Pune(rama.rectTransform, Vector2.up, Vector2.up, new Vector2(lung + 4f, 28f), new Vector2(px - 2f, -y + 2f));
                Felie(px, y, drumPx, new Color(0.62f, 0.42f, 0.2f), rezerva < 0 ? $"drumul nostru: ~{drum}" : $"drumul: ~{Zile(drum)}");
                if (rezerva > 0) Felie(px + drumPx, y, lung - drumPx, new Color(0.36f, 0.5f, 0.24f), lung - drumPx > 148f ? $"rezerva: ~{Zile(rezerva)}" : lung - drumPx > 102f ? $"rezerva: ~{rezerva}" : lung - drumPx > 34f ? $"~{rezerva}" : "");
                var steag = Ui.Imagine("Steag", m_Fisa, Pictograme.Steag, Pergament.Rosu);
                steag.preserveAspect = true;
                Ui.Pune(steag.rectTransform, Vector2.up, Vector2.zero, new Vector2(44f, 48f), new Vector2(px + lung - 9f, -y - 26f));
                y += 34f;
            }
            string ajunge = Convoiul.Ajunge(z, out bool tarziu);
            string text = z <= 0 ? Convoiul.AAjuns + ". Grupul merge mai departe."
                : "Cam câte zile mai are convoiul orcilor până la Altaris. " + (tarziu ? Pergament.In(Pergament.Rosu, ajunge) : ajunge)
                  + (Convoiul.Intarziat is { } fapte ? " " + fapte : "");
            text = Pergament.Legat(text);
            var t = Pergament.Scrie(m_Fisa, m_Tema, "Text", text, 15.5f, Pergament.Maro, Pergament.Litera.Dreapta, px, y, w, 80f);
            float h = t.GetPreferredValues(text, w, 400f).y + 2f;
            t.rectTransform.sizeDelta = new Vector2(w, h);
            m_Fisa.sizeDelta = new Vector2(lat, y + h + 26f);
            // in a village a click on the plate opens the day's page, as one on the clock does: said here too
            if (GetComponent<LaMouse>().clic == null) return;
            Pergament.Scrie(m_Fisa, m_Tema, "Clic", "Un clic: ziua de azi.", 15f, Pergament.MaroStins, Pergament.Litera.Inclinata, px, y + h + 6f, w, 22f);
            m_Fisa.sizeDelta += new Vector2(0f, 26f);
        }

        static string Zile(int n) => HartaSectorului.Cate(n, "zi", "zile");

        void Felie(float x, float y, float w, Color c, string scris)
        {
            var im = Ui.Imagine("Felie", m_Fisa, null, c);
            Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 24f), new Vector2(x, -y));
            if (string.IsNullOrEmpty(scris)) return;
            var t = Ui.Umbra(Ui.Text("Text", im.rectTransform, scris, 14.5f, new Color(1f, 0.96f, 0.84f), TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Tema.font)), 1f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(t.rectTransform);
        }
    }
}
