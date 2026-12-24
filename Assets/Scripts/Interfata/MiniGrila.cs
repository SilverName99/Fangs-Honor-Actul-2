using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The small 2×3 grids of an ability, as the two sides stand in the fight: on the left our places (front towards the
    /// middle), the gold ones are those it can be used from; on the right theirs (or ours again, for an ability on
    /// allies), the red (or green) ones are those it reaches. A bracket under the right grid when it reaches all at once.
    /// </summary>
    public class MiniGrila : MonoBehaviour
    {
        UnityEngine.UI.Image[] m_Noi = new UnityEngine.UI.Image[AsezareLupta.Locuri], m_Ei = new UnityEngine.UI.Image[AsezareLupta.Locuri];
        TextMeshProUGUI m_EtichetaEi;
        string m_PeCine;
        UnityEngine.UI.Image m_Toti;
        readonly UnityEngine.UI.Image[] m_Aici = new UnityEngine.UI.Image[AsezareLupta.Locuri];   // the dot where he stands now

        static Color Gol => new Color(0.35f, 0.28f, 0.2f, 0.55f);

        /// <summary>The fine gold frame round each little square (asked by the author; TemaInterfata.celula); null = none.</summary>
        public static Sprite Chenar;

        /// <summary>The two grids side by side, with their labels under them (by default "de unde" and "pe cine").</summary>
        public static MiniGrila Creeaza(Transform parinte, float celula, TMP_FontAsset font, Color text, string deUnde = "de unde", string peCine = "pe cine", float scris = 0f)
        {
            float pas = celula * 1.18f, gap = celula * 1.2f;
            if (scris <= 0f) scris = celula * 0.78f;   // the labels' letters
            var root = Ui.Nou("MiniGrila", parinte);
            root.sizeDelta = new Vector2(pas * 6f + gap, pas * 2f + celula * 0.9f);
            var g = root.gameObject.AddComponent<MiniGrila>();
            g.m_PeCine = peCine;
            for (int rand = 0; rand < 2; rand++)
                for (int col = 0; col < 3; col++)
                {
                    int loc = Abilitate.LocDinGrila(rand, col);
                    float y = -rand * pas;
                    // ours: back on the left, front on the right (next to theirs); theirs: front on the left
                    g.m_Noi[loc] = Celula(root, new Vector2((2 - col) * pas, y), celula);
                    var aici = g.m_Aici[loc] = Ui.Imagine("Aici", g.m_Noi[loc].rectTransform, InterfataLupta.Punct);
                    Ui.Umple(aici.rectTransform, celula * 0.2f, celula * 0.2f);
                    aici.raycastTarget = false;
                    aici.enabled = false;
                    g.m_Ei[loc] = Celula(root, new Vector2(pas * 3f + gap + col * pas, y), celula);
                }
            var dinT = Ui.Text("De unde", root, deUnde, scris, text, TextAlignmentOptions.Center, font);
            Ui.Pune(dinT.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(pas * 5f, Mathf.Max(celula, scris * 1.3f)), new Vector2(pas * 1.5f, -pas * 2f));
            dinT.textWrappingMode = TextWrappingModes.NoWrap;
            g.m_EtichetaEi = Ui.Text("Pe cine", root, peCine, scris, text, TextAlignmentOptions.Center, font);
            Ui.Pune(g.m_EtichetaEi.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(pas * 5f, Mathf.Max(celula, scris * 1.3f)), new Vector2(pas * 4.5f + gap, -pas * 2f));
            g.m_EtichetaEi.textWrappingMode = TextWrappingModes.NoWrap;
            g.m_Toti = Ui.Imagine("Toti", root, null, new Color(0.75f, 0.15f, 0.1f, 0.9f));
            Ui.Pune(g.m_Toti.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(pas * 3f - (pas - celula), celula * 0.12f), new Vector2(pas * 3f + gap, -pas * 2f + celula * 0.05f));
            return g;
        }

        /// <summary>Only the squares, without the words under them.</summary>
        public void FaraNume()
        {
            foreach (var t in GetComponentsInChildren<TextMeshProUGUI>()) t.gameObject.SetActive(false);
        }

        static UnityEngine.UI.Image Celula(RectTransform root, Vector2 pos, float celula)
        {
            var im = Ui.Imagine("Loc", root, null, Gol);
            Ui.Pune(im.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(celula, celula), pos);
            im.raycastTarget = false;
            if (Chenar != null)
            {
                var c = Ui.Imagine("Chenar", im.rectTransform, Chenar);
                c.type = UnityEngine.UI.Image.Type.Sliced;
                c.pixelsPerUnitMultiplier = 256f / Mathf.Max(6f, celula) * 0.32f;   // a fine line, whatever the square's size
                Ui.Umple(c.rectTransform, -celula * 0.1f, -celula * 0.1f);
                c.raycastTarget = false;
            }
            return im;
        }

        /// <summary>An ability's places; <paramref name="aici"/>: where its user stands now, shown with a white dot (-1: not shown).</summary>
        public void Arata(Abilitate a, int aici = -1)
        {
            for (int i = 0; i < AsezareLupta.Locuri; i++) m_Aici[i].enabled = i == aici;
            var aur = new Color(0.95f, 0.72f, 0.2f, 1f);
            var tinta = a.peAliati || a.peSine ? new Color(0.35f, 0.75f, 0.35f, 1f) : new Color(0.85f, 0.2f, 0.12f, 1f);
            for (int i = 0; i < AsezareLupta.Locuri; i++)
            {
                m_Noi[i].color = a.dinLocuri[i] ? aur : Gol;
                m_Ei[i].color = !a.peSine && a.peLocuri[i] ? tinta : Gol;
            }
            m_EtichetaEi.text = a.peSine ? "pe sine" : a.peAliati ? "pe aliați" : m_PeCine;
            m_Toti.enabled = a.toateDeodata || a.peLinie;
            m_Toti.color = tinta;
        }
    }
}
