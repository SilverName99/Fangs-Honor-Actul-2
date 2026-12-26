using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What the group says while it walks (decided by the author: the face of the one who speaks and the line, without
    /// stopping the walk), at the bottom left: the face in the bronze frame, the name and the line on a slate plate.
    /// Every 8–12 seconds of walking, one of those in the group says something. The lines are PROVISIONAL (proposed by
    /// Claude), two or three for each, until the story writes theirs. Used on the sector's map and on the road.
    /// </summary>
    public class ReplicileGrupului : MonoBehaviour
    {
        static readonly (string cine, string text)[] k_Replici =
        {
            ("Finn", "Mai e mult? Mi s-au tocit tălpile."),
            ("Finn", "Hainele de la Miriam țin cald, dar scârțâie la fiecare pas."),
            ("Finn", "Dacă vedeți ceva strălucitor pe drum, e al meu."),
            ("Finn", "Un oraș mare, Altaris. Lacăte mari, buzunare mari."),
            ("Fratele Elian", "Lumina ne arată drumul. Noi trebuie doar să-l străbatem."),
            ("Fratele Elian", "Altaris trebuie să afle de convoi înaintea primei zăpezi."),
            ("Fratele Elian", "Pas cu pas, frate. Drumul e lung."),
            ("Vale", "Să nu ne oprim până la apus."),
            ("Vale", "Toamna, toate drumurile miros a frunze ude."),
            ("Vale", "Kaia o fi ajuns la hotar. Să nu întârziem nici noi."),
            ("Bram", "Dacă se rupe o cataramă, o repar diseară, la foc."),
            ("Kaia și Ember", "Ember a simțit ceva în pădure. Țineți-vă aproape."),
            ("Roderick", "Țineți ochii pe margini. Drumurile mari au și ele ochi."),
        };

        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);

        RectTransform m_Root, m_Parinte;
        CanvasGroup m_Grup;

        /// <summary>On the road seen up close: where the head of one in the group is on the screen (null = not in
        /// sight). Set, a line shows in a comic bubble over the one who speaks (asked by the author), not at the
        /// bottom left. The bubble is put there when the line comes and stays still (asked by the author).</summary>
        public System.Func<Grupul.Membru, Vector2?> undeCapul;

        RectTransform m_Balon, m_Coada;
        CanvasGroup m_BalonGrup;
        TextMeshProUGUI m_BalonText;
        Grupul.Membru m_Vorbeste;
        Camera m_CamPanza;
        Medalion m_Fata;
        TextMeshProUGUI m_Nume, m_Text;
        int m_Ultima = -1;
        float m_Pana;

        /// <summary>The bubble at the bottom left of <paramref name="parinte"/> (a screen canvas).</summary>
        public static ReplicileGrupului Creeaza(RectTransform parinte, TemaInterfata tema, Forme forme, Vector2 poz)
        {
            var root = Ui.Nou("Replicile grupului", parinte);
            Ui.Pune(root, Vector2.zero, Vector2.zero, new Vector2(640f, 104f), poz);
            var r = root.gameObject.AddComponent<ReplicileGrupului>();
            r.m_Root = root;
            r.m_Parinte = parinte;
            r.Balon(tema);
            r.m_Grup = root.gameObject.AddComponent<CanvasGroup>();
            r.m_Grup.blocksRaycasts = false;
            r.m_Grup.alpha = 0f;
            var f = Pergament.Foaie("Placa", root, 2.6f);   // parchment, as the band under it and the bubble of the close road
            f.raycastTarget = false;
            Ui.Pune(f.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(570f, 92f), new Vector2(66f, 0f));
            r.m_Fata = Medalion.Creeaza(root, tema, forme, 84f, false, false);
            Ui.Pune((RectTransform)r.m_Fata.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(84f, 84f), new Vector2(8f, 0f));
            r.m_Nume = Ui.Text("Nume", f.rectTransform, "", 20f, Pergament.Maro, TextAlignmentOptions.TopLeft, FonturiActul1.GeorgiaBold(tema.font));
            Ui.Pune(r.m_Nume.rectTransform, Vector2.up, Vector2.up, new Vector2(470f, 30f), new Vector2(64f, -12f));
            r.m_Text = Ui.Cerneala(Ui.Text("Text", f.rectTransform, "", 20f, new Color(0.2f, 0.13f, 0.08f), TextAlignmentOptions.TopLeft, tema.font), 0.1f);
            Ui.Pune(r.m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(480f, 50f), new Vector2(64f, -42f));
            r.m_Pana = Random.Range(2.5f, 4.5f);
            return r;
        }

        // Hidden with its view (the sector's map left for the village a moment after getting there): the routine that
        // fades a line out stops with it, so the line and the bubble go out here. Left lit, the line was still on the
        // map days later, when the group came back to it.
        void OnDisable()
        {
            if (m_Grup != null) m_Grup.alpha = 0f;
            if (m_BalonGrup != null) m_BalonGrup.alpha = 0f;
        }

        /// <summary>The line on the screen goes at once (the night's camp opens over it: it covered a row of the camp).</summary>
        public void Taci()
        {
            StopAllCoroutines();
            m_Grup.alpha = m_BalonGrup.alpha = 0f;
        }

        /// <summary>Counts the walking time; now and then someone speaks.</summary>
        public void Merge(float secunde)
        {
            m_Pana -= secunde;
            if (m_Pana > 0f) return;
            if (Convoiul.IaVorba(out var cine, out var vorba)) Spune(cine, vorba);   // of the convoy, once its news was read
            else Spune();
            m_Pana = Random.Range(8f, 12f);
        }

        /// <summary>One of those in the group says something (not the line said last).</summary>
        public void Spune()
        {
            var membri = Grupul.Membri;
            var posibile = new List<int>();
            for (int i = 0; i < k_Replici.Length; i++)
                if (i != m_Ultima && SePotriveste(k_Replici[i].text) && membri.Any(m => m.fisa != null && m.fisa.nume == k_Replici[i].cine)) posibile.Add(i);
            if (posibile.Count == 0) return;
            int ales = posibile[Random.Range(0, posibile.Count)];
            m_Ultima = ales;
            var mb = membri.First(m => m.fisa != null && m.fisa.nume == k_Replici[ales].cine);
            Spune(mb, k_Replici[ales].text);
        }

        // the evening still to come ("până la apus", "diseară, la foc") is spoken of only until it is here: not on the march
        // through the dark
        static bool SePotriveste(string text) => !Calatoria.Mars || !text.Contains("apus") && !text.Contains("diseară");

        // the comic bubble: a light rounded plate with a dark edge, its tail pointing down at the one who speaks
        void Balon(TemaInterfata tema)
        {
            var go = Ui.Nou("Balonul replicii", m_Parinte);
            m_Balon = go;
            m_BalonGrup = go.gameObject.AddComponent<CanvasGroup>();
            m_BalonGrup.blocksRaycasts = false;
            m_BalonGrup.alpha = 0f;
            var p = Ui.Imagine("Placa", go, Rotunjit(), Color.white);
            p.type = Image.Type.Sliced;
            p.raycastTarget = false;
            Ui.Umple(p.rectTransform);
            // the tail over the plate, whose edge it opens where the two meet; the words last, over both
            var coada = Ui.Imagine("Coada", go, Coada(), Color.white);
            coada.type = Image.Type.Sliced;
            coada.raycastTarget = false;
            m_Coada = coada.rectTransform;
            m_BalonText = Ui.Cerneala(Ui.Text("Text", go, "", 22f, new Color(0.2f, 0.13f, 0.08f), TextAlignmentOptions.Center, tema.font), 0.1f);
            m_BalonText.raycastTarget = false;
            Ui.Umple(m_BalonText.rectTransform, 18f, 12f);
            var c = m_Parinte.GetComponentInParent<Canvas>();
            m_CamPanza = c != null && c.renderMode != RenderMode.ScreenSpaceOverlay ? c.worldCamera : null;
        }

        static Sprite s_Rotunjit, s_Coada;
        static readonly Color32 k_Hartie = new Color32(246, 236, 214, 250), k_Margine = new Color32(58, 38, 24, 255);

        // a rounded plate, light, with a dark edge: cut in nine
        static Sprite Rotunjit()
        {
            if (s_Rotunjit != null) return s_Rotunjit;
            const int n = 64;
            const float raza = 22f, margine = 3f;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Balon", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, raza, n - raza), cy = Mathf.Clamp(y + 0.5f, raza, n - raza);
                    float d = raza - Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));   // inside: > 0
                    float a = Mathf.Clamp01(d);
                    var col = Color32.Lerp(k_Margine, k_Hartie, Mathf.Clamp01(d - margine));
                    col.a = (byte)(a * col.a);
                    px[y * n + x] = col;
                }
            tex.SetPixels32(px);
            tex.Apply();
            return s_Rotunjit = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(26f, 26f, 26f, 26f));
        }

        /// <summary>How much of the tail, at its top, has no dark edge: it lies over the plate's own edge and opens it, so that
        /// the two are one shape. As high as it is, however long the tail grows.</summary>
        const int k_FaraMargine = 5;

        // the bubble's tail: a small triangle pointing down, with the same edge
        static Sprite Coada()
        {
            if (s_Coada != null) return s_Coada;
            const int w = 40, h = 30;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "Coada", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    // the tip at the bottom, a little to the left; the top is the plate's edge
                    float t = (y + 0.5f) / h;
                    float st = Mathf.Lerp(12f, 2f, t), dr = Mathf.Lerp(12f, 34f, t);
                    float d = Mathf.Min(x + 0.5f - st, dr - x - 0.5f, (y + 0.5f) * 1.2f);
                    float a = Mathf.Clamp01(d);
                    var col = Color32.Lerp(k_Margine, k_Hartie, Mathf.Clamp01(d - 3f));
                    if (y >= h - k_FaraMargine) col = k_Hartie;   // it joins the plate without an edge
                    col.a = (byte)(a * col.a);
                    px[y * w + x] = col;
                }
            tex.SetPixels32(px);
            tex.Apply();
            return s_Coada = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 100f, 0, SpriteMeshType.FullRect, new Vector4(0f, 0f, 0f, k_FaraMargine));
        }

        // over the head, kept on the screen; the tail stays over the head. Where the plate would lie over the head of
        // another of the group (five walk close to one another), it rises over it and the tail grows as much
        void PuneBalonul(Grupul.Membru mb, Vector2 ecran)
        {
            Vector2 Aici(Vector2 e)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Parinte, e, m_CamPanza, out var l);
                return l;
            }
            const float deasupra = 26f, coada = 24f;
            var p = Aici(ecran);
            var r = m_Parinte.rect;
            var s = m_Balon.sizeDelta;
            float x = Mathf.Clamp(p.x, r.xMin + s.x / 2f + 12f, r.xMax - s.x / 2f - 12f);
            float y = p.y + deasupra;
            foreach (var alt in Grupul.Membri)
            {
                if (alt == mb || !(undeCapul(alt) is Vector2 e)) continue;
                var cap = Aici(e);
                if (Mathf.Abs(cap.x - x) < s.x / 2f + 30f) y = Mathf.Max(y, cap.y + 8f);
            }
            y = Mathf.Min(y, r.yMax - s.y - 12f);
            m_Balon.anchoredPosition = new Vector2(x, y);
            m_Coada.sizeDelta = new Vector2(30f, coada + Mathf.Max(0f, y - p.y - deasupra));
            m_Coada.anchoredPosition = new Vector2(Mathf.Clamp(p.x - x, -s.x / 2f + 30f, s.x / 2f - 30f), k_FaraMargine);   // (that part over the plate's edge)
        }

        /// <summary>Someone of the group says a given line (the events on the road).</summary>
        public void Spune(Grupul.Membru mb, string text)
        {
            text = Ui.Legat(text);   // no word alone on the last row
            var cap = undeCapul?.Invoke(mb);
            if (cap != null)
            {
                // on the road: the bubble over the one who speaks
                m_Vorbeste = mb;
                m_BalonText.text = text;
                var m = m_BalonText.GetPreferredValues(text, 374f, 400f);
                float w = Mathf.Clamp(m.x + 40f, 120f, 414f);
                float h = m_BalonText.GetPreferredValues(text, w - 36f, 400f).y + 26f;
                m_Balon.anchorMin = m_Balon.anchorMax = new Vector2(0.5f, 0.5f);
                m_Balon.pivot = new Vector2(0.5f, 0f);
                m_Balon.sizeDelta = new Vector2(w, h);
                m_Coada.anchorMin = m_Coada.anchorMax = new Vector2(0.5f, 0f);
                m_Coada.pivot = new Vector2(0.5f, 1f);
                PuneBalonul(mb, cap.Value);
                m_Balon.SetAsLastSibling();
                StopAllCoroutines();
                m_Grup.alpha = 0f;
                StartCoroutine(Arata(m_BalonGrup));
                return;
            }
            m_BalonGrup.alpha = 0f;
            m_Fata.ArataMembru(mb);
            m_Nume.text = mb.fisa != null ? mb.fisa.nume : "";
            m_Text.text = text;
            StopAllCoroutines();
            StartCoroutine(Arata(m_Grup));
        }

        IEnumerator Arata(CanvasGroup g)
        {
            for (float a = g.alpha; a < 1f; a += Time.deltaTime / 0.3f)
            {
                g.alpha = a;
                yield return null;
            }
            g.alpha = 1f;
            yield return new WaitForSeconds(4.5f);
            for (float a = 1f; a > 0f; a -= Time.deltaTime / 0.5f)
            {
                g.alpha = a;
                yield return null;
            }
            g.alpha = 0f;
        }
    }
}
