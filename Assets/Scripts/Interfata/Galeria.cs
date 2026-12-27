using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// "Galerie" in the start menu (Act 1's, asked for here by the author on 27 December 2026): the paintings the player has
    /// already seen in the game, in any of his journeys, each with its title; a click shows one as large as the screen, the
    /// arrows and the wheel go to its neighbours. Under them, "Recitește cartea". The list and the titles are in
    /// Resources/Evenimente/galerie.txt; what was seen is kept beside the saves (galerie.txt), one name to a row.
    /// </summary>
    public class Galeria : TablaMeniului
    {
        const string k_Fisier = "galerie.txt";

        // ---------------------------------------------------------------- what was seen

        static string Fisierul => Path.Combine(Salvare.Dosar, k_Fisier);

        static HashSet<string> Vazute()
        {
            try { if (File.Exists(Fisierul)) return new HashSet<string>(File.ReadAllLines(Fisierul).Where(r => r != "")); }
            catch (Exception e) { Debug.LogWarning($"The gallery can't be read: {e.Message}"); }
            return new HashSet<string>();
        }

        /// <summary>A painting of Resources/Evenimente is on the screen: said by whoever shows it.</summary>
        public static void Vazuta(string nume)
        {
            if (string.IsNullOrEmpty(nume)) return;
            try
            {
                if (Vazute().Contains(nume)) return;
                Directory.CreateDirectory(Salvare.Dosar);
                File.AppendAllText(Fisierul, nume + "\n");
            }
            catch (Exception e) { Debug.LogWarning($"The gallery can't be written: {e.Message}"); }
        }

        static Sprite Pictura(string nume)
        {
            var mare = Resources.Load<Sprite>("Evenimente/mari/" + nume);
            return mare != null ? mare : Resources.Load<Sprite>("Evenimente/" + nume);
        }

        // ---------------------------------------------------------------- the board

        readonly List<(string nume, string titlu)> m_Toate = new List<(string, string)>();
        Action m_Reciteste;
        Mare m_Mare;

        public static Galeria Arata(RectTransform panza, TMP_FontAsset altfel, Action reciteste)
        {
            var g = Creeaza<Galeria>(panza, altfel, "Galerie");
            g.m_Reciteste = reciteste;
            g.Umple();
            return g;
        }

        void Umple()
        {
            Butoanele(("Recitește cartea", () =>
            {
                Inchide();
                m_Reciteste();
            }));
            var vazute = Vazute();
            // the journeys begun before the gallery was: what happened in them was seen too
            foreach (var s in Salvare.Calatorii().SelectMany(a => a.semne))
                if (s.StartsWith("eveniment:", StringComparison.Ordinal)) vazute.Add(s.Substring("eveniment:".Length));
                else if (s == "pod_bariera") vazute.Add("bariera_pod_piatra");
                else if (s == "pod_liber") vazute.Add(s);
            var lista = Resources.Load<TextAsset>("Evenimente/galerie");
            if (lista != null)
                foreach (var r in lista.text.Split('\n').Select(x => x.Trim()).Where(x => x != "" && !x.StartsWith("#")))
                {
                    var f = r.Split('|');
                    if (vazute.Contains(f[0]) && Pictura(f[0]) != null) m_Toate.Add((f[0], f.Length > 1 ? f[1] : ""));
                }
            if (m_Toate.Count == 0)
            {
                Gol("Aici se strâng picturile pe care le vezi pe drum.");
                return;
            }
            const int peRand = 4;
            const float w = 280f, h = w * 9f / 16f, gol = 26f, sub = 38f;
            var continut = Derulare((m_Toate.Count + peRand - 1) / peRand * (h + sub + 14f) + 8f);
            for (int i = 0; i < m_Toate.Count; i++)
            {
                int care = i;
                var rama = Ui.Imagine("Rama " + m_Toate[i].nume, continut, null, new Color(0.62f, 0.45f, 0.2f));
                Ui.Pune(rama.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(w, h), new Vector2((i % peRand - (peRand - 1) / 2f) * (w + gol), -8f - i / peRand * (h + sub + 14f)));
                var dunga = Ui.Imagine("Dunga", rama.transform, null, new Color(0.09f, 0.055f, 0.03f));
                dunga.raycastTarget = false;
                Ui.Umple(dunga.rectTransform, 2.5f, 2.5f);
                var masca = Ui.Nou("Masca", rama.transform);
                Ui.Umple(masca, 5f, 5f);
                masca.gameObject.AddComponent<RectMask2D>();
                var im = Ui.Imagine("Pictura", masca, Pictura(m_Toate[i].nume));
                im.raycastTarget = false;
                Ui.Umple(im.rectTransform);
                var fit = im.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = im.sprite.rect.width / im.sprite.rect.height;
                var t = Ui.Umbra(Ui.Text("Titlu", rama.transform, m_Toate[i].titlu, 22f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.Georgia(m_Altfel)));
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Pune(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(w, sub), Vector2.zero);
                var lm = LaMouse.Buton(rama.gameObject, 1.03f);
                lm.intra += () => rama.color = new Color(1f, 0.82f, 0.45f);
                lm.iese += () => rama.color = new Color(0.62f, 0.45f, 0.2f);
                lm.clic += () => { if (Ferestre.Aude(this)) m_Mare = Mare.Arata(this, care); };
            }
        }

        protected override void Update()
        {
            if (m_Mare == null) base.Update();
        }

        void OnDestroy() => Resources.UnloadUnusedAssets();

        /// <summary>One painting over the whole screen: a click, Esc or the right button go back to the board.</summary>
        class Mare : MonoBehaviour
        {
            Galeria m_G;
            int m_Care;
            Image m_Im;
            AspectRatioFitter m_Fit;
            TextMeshProUGUI m_Titlu;
            float m_Rotita;

            public static Mare Arata(Galeria g, int care)
            {
                var fond = Ui.Imagine("Pictura mare", g.m_Panza, null, Color.black);
                Ui.Umple(fond.rectTransform, -20f, -20f);
                var m = fond.gameObject.AddComponent<Mare>();
                m.m_G = g;
                m.m_Im = Ui.Imagine("Pictura", fond.transform, null);
                m.m_Im.raycastTarget = false;
                m.m_Fit = m.m_Im.gameObject.AddComponent<AspectRatioFitter>();
                m.m_Fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                m.m_Titlu = Ui.Umbra(Ui.Text("Titlu", fond.transform, "", 34f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.Georgia(g.m_Altfel)), 1f);
                Ui.Pune(m.m_Titlu.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(1200f, 60f), new Vector2(0f, 48f));
                LaMouse.Pe(fond.gameObject).clic = m.Inchide;
                m.Pune(care);
                return m;
            }

            void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
            void OnDisable() => Ferestre.Inchide(this);

            void Pune(int care)
            {
                if (care < 0 || care >= m_G.m_Toate.Count) return;
                m_Care = care;
                m_Im.sprite = Pictura(m_G.m_Toate[care].nume);
                m_Fit.aspectRatio = m_Im.sprite.rect.width / m_Im.sprite.rect.height;
                m_Titlu.text = m_G.m_Toate[care].titlu;
            }

            void Inchide()
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
            }

            void Update()
            {
                if (Ferestre.Inapoi(this))
                {
                    Inchide();
                    return;
                }
                if (!Ferestre.Aude(this)) return;
                var k = Keyboard.current;
                m_Rotita -= Time.unscaledDeltaTime;
                float r = Mouse.current != null && m_Rotita <= 0f ? Mouse.current.scroll.ReadValue().y : 0f;
                if (Mathf.Abs(r) > 0.01f) m_Rotita = 0.2f;
                if (r < 0f || k != null && k.rightArrowKey.wasPressedThisFrame) Pune(m_Care + 1);
                if (r > 0f || k != null && k.leftArrowKey.wasPressedThisFrame) Pune(m_Care - 1);
            }
        }
    }
}
