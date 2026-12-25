using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>Small helpers for building uGUI interfaces in code (the project builds its interfaces at run time).</summary>
    public static class Ui
    {
        /// <summary>A new empty UI object under <paramref name="parinte"/>.</summary>
        public static RectTransform Nou(string nume, Transform parinte)
        {
            var go = new GameObject(nume, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parinte, false);
            return rt;
        }

        /// <summary>An image (a sprite, or a plain colour without one), keeping the sprite's proportions only when asked.</summary>
        public static UnityEngine.UI.Image Imagine(string nume, Transform parinte, Sprite sprite, Color? culoare = null)
        {
            var rt = Nou(nume, parinte);
            var im = rt.gameObject.AddComponent<UnityEngine.UI.Image>();
            im.sprite = sprite;
            im.color = culoare ?? Color.white;
            return im;
        }

        /// <summary>A text (TextMeshPro).</summary>
        public static TextMeshProUGUI Text(string nume, Transform parinte, string s, float marime, Color culoare,
                                           TextAlignmentOptions aliniere, TMP_FontAsset font = null)
        {
            var rt = Nou(nume, parinte);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = s;
            t.fontSize = marime;
            t.color = culoare;
            t.alignment = aliniere;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.raycastTarget = false;
            return t;
        }

        static readonly System.Collections.Generic.Dictionary<Material, Material> s_CuUmbra = new System.Collections.Generic.Dictionary<Material, Material>();

        /// <summary>
        /// A soft dark shadow under a text, a little down and to the right (asked by the author: shadows, so the gold
        /// letters stand off the velvet and the slate). One material per font, shared.
        /// </summary>
        public static TextMeshProUGUI Umbra(TextMeshProUGUI t, float tarie = 0.75f)
        {
            if (t == null || t.font == null) return t;
            var baza = t.font.material;
            if (!s_CuUmbra.TryGetValue(baza, out var m) || m == null)
            {
                m = new Material(baza) { name = baza.name + " (umbra)" };
                m.EnableKeyword("UNDERLAY_ON");
                m.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, tarie));
                m.SetFloat("_UnderlayOffsetX", 0.55f);
                m.SetFloat("_UnderlayOffsetY", -0.65f);
                m.SetFloat("_UnderlayDilate", 0.15f);
                m.SetFloat("_UnderlaySoftness", 0.45f);
                s_CuUmbra[baza] = m;
            }
            t.fontSharedMaterial = m;
            return t;
        }

        static readonly System.Collections.Generic.Dictionary<(Material, float), Material> s_Cerneala = new System.Collections.Generic.Dictionary<(Material, float), Material>();

        /// <summary>
        /// Dark letters on a light ground, with a slightly heavier stroke. A browser blends in sRGB, this project in linear
        /// space, where thin dark letters come out paler than they are drawn (the same reason as FonturiActul1.Voal). One
        /// material per font and weight, shared.
        /// </summary>
        public static TextMeshProUGUI Cerneala(TextMeshProUGUI t, float plus = 0.16f)
        {
            if (t == null || t.font == null) return t;
            var cheie = (t.font.material, plus);
            if (!s_Cerneala.TryGetValue(cheie, out var m) || m == null)
            {
                m = new Material(t.font.material) { name = t.font.material.name + " (cerneala)" };
                m.SetFloat("_FaceDilate", plus);
                s_Cerneala[cheie] = m;
            }
            t.fontSharedMaterial = m;
            return t;
        }

        /// <summary>The same text with the last two words of each paragraph kept together, so that no word is left alone on
        /// its last row (a paragraph of only two words is left as it is). A word with a hyphen
        /// ("să-l", "într-o") is not cut at it either.</summary>
        public static string Legat(string s)
        {
            if (string.IsNullOrEmpty(s)) return s ?? "";
            var randuri = s.Split('\n');
            for (int r = 0; r < randuri.Length; r++)
            {
                int i = randuri[r].TrimEnd().LastIndexOf(' ');
                // (not a space inside a tag, nor two long words that would leave a hole before them)
                if (i <= 0 || randuri[r].IndexOf(' ') == i || randuri[r].IndexOf('>', i) > 0 && randuri[r].LastIndexOf('<') < i) continue;
                randuri[r] = randuri[r].Substring(0, i) + "\u00A0" + randuri[r].Substring(i + 1);
                // a short word before the last one ("e deschis.") takes the word before it along too
                int j = i > 0 ? randuri[r].LastIndexOf(' ', i - 1) : -1;
                if (j > 0 && i - j <= 3 && randuri[r].IndexOf(' ') != j && randuri[r].IndexOf('>', j) < 0)
                    randuri[r] = randuri[r].Substring(0, j) + "\u00A0" + randuri[r].Substring(j + 1);
            }
            return System.Text.RegularExpressions.Regex.Replace(string.Join("\n", randuri), @"(?<![<\w/])\p{L}+(?:-\p{L}+)+", "<nobr>$0</nobr>");
        }

        /// <summary>Stretches <paramref name="rt"/> over its parent, inset by the given margins.</summary>
        public static void Umple(RectTransform rt, float x = 0f, float y = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(x, y);
            rt.offsetMax = new Vector2(-x, -y);
        }

        /// <summary>Fixes <paramref name="rt"/> at a point of its parent (0..1 each way), with its own pivot there, at a size and offset.</summary>
        public static void Pune(RectTransform rt, Vector2 ancora, Vector2 pivot, Vector2 marime, Vector2 pozitie)
        {
            rt.anchorMin = rt.anchorMax = ancora;
            rt.pivot = pivot;
            rt.sizeDelta = marime;
            rt.anchoredPosition = pozitie;
        }
    }
}
