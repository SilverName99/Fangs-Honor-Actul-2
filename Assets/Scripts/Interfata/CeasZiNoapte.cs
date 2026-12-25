using FangsHonor.Lumina;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The day/night clock, with no hands and no numbers, like the old day/night dials of wall clocks: a half-round
    /// window in the interface's frame, behind which a disc turns slowly, the day (blue sky, the sun) on one half and
    /// the night (dark sky, the moon, stars) on the other, with morning and evening passing between them. At noon the
    /// sun stands at the top of the window, at midnight the moon; the sun rises on the left and sets on the right. It
    /// follows the hour of <see cref="MomentulZilei"/>. Next to it, small, the round (in a fight). Made in code
    /// (<see cref="Creeaza"/>), so it can sit in any interface: the fight's or the road's (<see cref="CeasPeEcran"/>).
    /// </summary>
    public class CeasZiNoapte : MonoBehaviour
    {
        [Tooltip("Momentul zilei, de unde ia ora (gol = cel din scenă).")]
        public MomentulZilei timp;

        RectTransform m_Disc;
        TextMeshProUGUI m_Runda, m_Ora, m_Moment;
        int m_MinutAratat = -1;
        GameObject m_Placuta;
        bool m_Atarnat;

        /// <summary>
        /// Builds the clock under <paramref name="parinte"/>, <paramref name="latime"/> wide (in canvas units); with a
        /// small round plaque on its right when <paramref name="cuRunda"/>. <paramref name="atarnat"/>: turned upside
        /// down (asked by the author), its arch hanging from the top edge of the screen; then the sun stands at the bottom
        /// of the window at noon and passes from the left to the right through the day.
        /// </summary>
        public static CeasZiNoapte Creeaza(Transform parinte, TemaInterfata tema, float latime, bool cuRunda, bool atarnat = false, bool cuOra = false,
                                           float latimeOra = 0f)
        {
            var rama = tema.ceasRama;
            float inaltime = latime * rama.rect.height / rama.rect.width;
            var root = Ui.Nou("Ceas", parinte);
            root.sizeDelta = new Vector2(latime, inaltime);
            var ceas = root.gameObject.AddComponent<CeasZiNoapte>();
            ceas.m_Atarnat = atarnat;
            var arc = Ui.Nou("Arc", root);   // the frame and its window, turned when hanging
            Ui.Umple(arc);
            if (atarnat) arc.localRotation = Quaternion.Euler(0f, 0f, 180f);

            // the window: the hole of the frame, as a mask; the disc turns behind it
            var fereastra = Ui.Imagine("Fereastra", arc, tema.ceasFereastra);
            Ui.Umple(fereastra.rectTransform);
            fereastra.raycastTarget = false;
            fereastra.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = false;
            var disc = Ui.Imagine("Disc", fereastra.transform, tema.ceasDisc);
            disc.raycastTarget = false;
            float d = 2f * tema.ceasRaza * latime * 1.02f;   // a little over, so no edge shows at the window's corners
            ceas.m_Disc = disc.rectTransform;
            ceas.m_Disc.anchorMin = ceas.m_Disc.anchorMax = tema.ceasOrizont;
            ceas.m_Disc.pivot = new Vector2(0.5f, 0.5f);
            ceas.m_Disc.sizeDelta = new Vector2(d, d);
            ceas.m_Disc.anchoredPosition = Vector2.zero;

            var r = Ui.Imagine("Rama", arc, rama);
            Ui.Umple(r.rectTransform);
            r.raycastTarget = false;

            if (cuRunda)
            {
                // the round, on the blue and gold plaque, at the right of the clock's straight edge
                var placa = tema.butonActiune != null ? tema.butonActiune : tema.placa != null ? tema.placa : tema.placuta;
                var p = Ui.Imagine("Runda", root, placa);
                p.type = UnityEngine.UI.Image.Type.Sliced;
                p.pixelsPerUnitMultiplier = 2.8f;
                p.raycastTarget = false;
                var pr = p.rectTransform;
                pr.anchorMin = pr.anchorMax = atarnat ? new Vector2(1f, 1f) : new Vector2(1f, 0f);
                pr.pivot = atarnat ? new Vector2(0f, 1f) : new Vector2(0f, 0f);
                pr.sizeDelta = new Vector2(latime * 0.66f, latime * 0.22f);
                pr.anchoredPosition = atarnat ? new Vector2(latime * 0.0f, -inaltime * 0.06f) : new Vector2(latime * 0.03f, inaltime * 0.03f);
                ceas.m_Runda = Ui.Text("Text", pr, "Runda 1", latime * 0.088f, new Color(0.96f, 0.88f, 0.7f), TextAlignmentOptions.Center, tema.FontTitlu);
                Ui.Umple(ceas.m_Runda.rectTransform, 8f, 2f);
                ceas.m_Placuta = p.gameObject;
            }
            if (cuOra && !atarnat)
            {
                // the exact hour, on a small plaque hanging under the clock's straight edge: the hour in gold, and under
                // it, small, the date (Calendar: the day of the week, the day, the month, the year; provisional)
                // (the navy cartouche with the gold diamonds, whole; without it the old plate, sliced)
                var placa = tema.placaOra != null ? tema.placaOra : tema.placa != null ? tema.placa : tema.placuta;
                var p = Ui.Imagine("Ora", root, placa);
                if (tema.placaOra == null)
                {
                    p.type = UnityEngine.UI.Image.Type.Sliced;
                    p.pixelsPerUnitMultiplier = 1.6f;
                }
                p.raycastTarget = false;
                var pr = p.rectTransform;
                pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0f);
                pr.pivot = new Vector2(0.5f, 1f);
                // the plaque as wide as asked (the dial can be small and the hour still readable), else as the dial
                float pw = latimeOra > 0f ? latimeOra : latime * 0.96f, k = latimeOra > 0f ? 1.07f : 1f;
                pr.sizeDelta = new Vector2(pw, pw * (tema.placaOra != null ? placa.rect.height / placa.rect.width : 0.375f));
                pr.anchoredPosition = new Vector2(0f, inaltime * 0.06f);
                ceas.m_Ora = Ui.Umbra(Ui.Text("Ora", pr, "", pw * 0.1354f, new Color(0.95f, 0.8f, 0.48f), TextAlignmentOptions.Center, tema.FontTitlu));
                Ui.Pune(ceas.m_Ora.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(pw * 0.625f, pw * 0.1667f), new Vector2(0f, -pw * 0.0469f));
                ceas.m_Moment = Ui.Text("Data", pr, "", pw * 0.0667f * k, new Color(0.93f, 0.87f, 0.74f), TextAlignmentOptions.Center, tema.font);
                Ui.Pune(ceas.m_Moment.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(pw * 0.8125f * k, pw * 0.09375f * k), new Vector2(0f, pw * 0.0729f));
                ceas.m_Moment.textWrappingMode = TextWrappingModes.NoWrap;
            }
            ceas.Actualizeaza();
            return ceas;
        }

        /// <summary>The round shown next to the clock (0 or less hides it).</summary>
        public int Runda
        {
            set
            {
                if (m_Runda == null) return;
                m_Placuta.SetActive(value > 0);
                m_Runda.text = $"Runda {value}";
            }
        }

        TextMeshProUGUI m_Val;

        /// <summary>Which wave of the foes it is ("Valul 1 din 2"), or the respite between two of them, on a plaque beside the
        /// round's, made as that one; null or empty hides it.</summary>
        public string Val
        {
            set
            {
                if (m_Placuta == null || (m_Val == null && string.IsNullOrEmpty(value))) return;
                if (m_Val == null)
                {
                    var langa = (RectTransform)m_Placuta.transform;
                    var p = Instantiate(m_Placuta, langa.parent);
                    p.name = "Val";
                    var pr = (RectTransform)p.transform;
                    pr.sizeDelta = new Vector2(langa.sizeDelta.x * 1.42f, langa.sizeDelta.y);
                    pr.anchoredPosition = langa.anchoredPosition + new Vector2(langa.sizeDelta.x * 1.04f, 0f);
                    m_Val = p.GetComponentInChildren<TextMeshProUGUI>(true);
                }
                m_Val.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(value));
                m_Val.text = value;
            }
        }

        void Update() => Actualizeaza();

        void Actualizeaza()
        {
            if (timp == null) timp = FindAnyObjectByType<MomentulZilei>();
            if (timp == null || m_Disc == null) return;
            // standing: the disc turns clockwise through the day, the sun at the left horizon at 6, at the top at 12, at
            // the right at 18; hanging (the frame turned upside down), it turns the other way inside the turned frame, so
            // on the screen the sun comes in at the left at 6, stands at the bottom at 12 and leaves at the right at 18
            float u = (timp.Ora - 12f) * 15f;
            m_Disc.localRotation = Quaternion.Euler(0f, 0f, m_Atarnat ? u : -u);
            if (m_Ora != null)
            {
                // the nearest minute: on the road seen up close, dusk stops the walk a few seconds before 19:00 (and the last
                // seconds before midnight are already the next day's, in the date too)
                int cheie = timp.Ziua * 1440 + Mathf.FloorToInt(timp.Ora * 60f + 0.5f);
                if (cheie != m_MinutAratat)
                {
                    m_MinutAratat = cheie;
                    int minut = cheie % 1440;
                    m_Ora.text = $"{minut / 60:00}:{minut % 60:00}";
                    var d = Calendar.Data(cheie / 1440);
                    m_Moment.text = $"{d.ziSaptamana}, {d.zi} {d.luna} · {d.an}";
                }
            }
        }

        /// <summary>The part of the day at a minute of the day, as Act 1 names them (src/timp.js: 5–10, 10–18, 18–23, 23–5).</summary>
        public static string Partea(int minut)
        {
            if (minut >= 300 && minut < 600) return "dimineața";
            if (minut >= 600 && minut < 1080) return "la amiază";
            if (minut >= 1080 && minut < 1380) return "seara";
            return "noaptea";
        }
    }
}
