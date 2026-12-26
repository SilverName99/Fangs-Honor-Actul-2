using System.Collections;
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
    /// What is said, and by whom: VorbeleDrumului (a line of one every 8–12 seconds of walking, the talks between two, the
    /// sky's news); of the convoy, Convoiul. Used on the sector's map and on the road.
    /// </summary>
    public class ReplicileGrupului : MonoBehaviour
    {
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
        RectTransform m_Placa;
        float m_Pana;           // until the next line of one
        float m_Ragaz = 2f;     // how long the line on the screen is left alone (or the group, once it sets off)
        float m_DeCitit;        // how long it must still stay to count as read (a glance is enough)

        /// <summary>The parchment with somebody's words, while it is on the screen (null: nobody speaks there).</summary>
        public RectTransform Foaia => m_Grup != null && m_Grup.alpha > 0.05f ? m_Placa : null;

        /// <summary>The bubble at the bottom left of <paramref name="parinte"/> (a screen canvas). <paramref name="ragaz"/>: how long the
        /// group is left alone once it sets off, in seconds.</summary>
        public static ReplicileGrupului Creeaza(RectTransform parinte, TemaInterfata tema, Forme forme, Vector2 poz, float ragaz = 2f)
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
            r.m_Placa = f.rectTransform;
            r.m_Fata = Medalion.Creeaza(root, tema, forme, 84f, false, false);
            r.m_Fata.CuCerulDeAfara();
            Ui.Pune((RectTransform)r.m_Fata.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(84f, 84f), new Vector2(8f, 0f));
            r.m_Nume = Ui.Text("Nume", f.rectTransform, "", 20f, Pergament.Maro, TextAlignmentOptions.TopLeft, FonturiActul1.GeorgiaBold(tema.font));
            Ui.Pune(r.m_Nume.rectTransform, Vector2.up, Vector2.up, new Vector2(470f, 30f), new Vector2(64f, -15f));
            r.m_Text = Ui.Cerneala(Ui.Text("Text", f.rectTransform, "", 20f, new Color(0.2f, 0.13f, 0.08f), TextAlignmentOptions.TopLeft, tema.font), 0.1f);
            Ui.Pune(r.m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(480f, 50f), new Vector2(64f, -43f));
            r.m_Pana = Random.Range(2.5f, 4.5f);
            r.m_Ragaz = ragaz;
            return r;
        }

        // Hidden with its view (the sector's map left for the village a moment after getting there): the routine that
        // fades a line out stops with it, so the line and the bubble go out here. Left lit, the line was still on the
        // map days later, when the group came back to it. One of a talk is said again in the view that comes.
        void OnDisable()
        {
            if (m_Grup != null) m_Grup.alpha = 0f;
            if (m_BalonGrup != null) m_BalonGrup.alpha = 0f;
            VorbeleDrumului.DinNou(m_DeCitit <= 0f);
        }

        /// <summary>The line on the screen goes at once (the night's camp opens over it: it covered a row of the camp), and
        /// nobody speaks for a moment after; one of a talk is then said again.</summary>
        public void Taci()
        {
            StopAllCoroutines();
            m_Grup.alpha = m_BalonGrup.alpha = 0f;
            VorbeleDrumului.DinNou(m_DeCitit <= 0f);
            m_Ragaz = k_DupaTacere;
        }

        const float k_DupaTacere = 0.8f, k_OPrivire = 1.5f;

        /// <summary>Two of the group are talking: a line is still to come, or the last one is still being read. Nothing of the
        /// road's comes meanwhile, nor the camp, nor the arrival.</summary>
        public bool InSchimb => VorbeleDrumului.InSchimb;

        /// <summary>Counts the walking time and says what comes next: the lines of a talk between two, one after the other; the
        /// sky's news; a word about the convoy, once its news was read; a talk that fits the moment; else, every 8–12 seconds, a
        /// line of one.</summary>
        public void Merge(float secunde)
        {
            m_Ragaz -= secunde;
            m_DeCitit -= secunde;
            if (InSchimb)
            {
                if (m_Ragaz <= 0f && VorbeleDrumului.Urmatoarea(out var c, out var t)) Spune(c, t);
                return;
            }
            if (VorbeleDrumului.Vestea(out var cv, out var tv))
            {
                Spune(cv, tv);
                return;
            }
            if (m_Ragaz <= 0f)
            {
                if (!Calatoria.AjungeLaCeva(VorbeleDrumului.OreDeUna) && Convoiul.IaVorba(out var cc, out var tc))
                {
                    VorbeleDrumului.DeAuzit(cc, tc);
                    return;   // the next frame, as a talk
                }
                if (VorbeleDrumului.Incepe()) return;   // its first line, the next frame
                m_Ragaz = 0.2f;                         // else looked for again five times a second
            }
            m_Pana -= secunde;
            if (m_Pana <= 0f) Spune();
        }

        /// <summary>One of those in the group says a line that fits now (none left on this way: nobody speaks).</summary>
        public void Spune()
        {
            m_Pana = Random.Range(8f, 12f);
            if (VorbeleDrumului.Replica(out var cine, out var text)) Spune(cine, text);
        }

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
            // how long it is left alone (a talk goes on after it): as long as the game's short messages stay. PROVISIONAL
            m_Ragaz = Mathf.Clamp(1.2f + 0.06f * text.Length, 2.5f, 4.8f);
            m_DeCitit = k_OPrivire;
            m_Pana = Random.Range(8f, 12f);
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
            // (two rows: the plate is as much taller, or the second would lie over its gold edge)
            float inalt = Mathf.Max(27f, m_Text.GetPreferredValues(text, 480f, 400f).y);
            m_Text.rectTransform.sizeDelta = new Vector2(480f, inalt);
            m_Placa.sizeDelta = new Vector2(570f, 65f + inalt);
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
            // (under the book or the backpack it waits, as the walk does)
            for (float s = 4.5f; s > 0f; s -= InterfataSat.FereastraDeschisa ? 0f : Time.deltaTime) yield return null;
            for (float a = 1f; a > 0f; a -= Time.deltaTime / 0.5f)
            {
                g.alpha = a;
                yield return null;
            }
            g.alpha = 0f;
        }
    }
}
