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
        UnityEngine.UI.Image m_Toti;

        static Color Gol => new Color(0.35f, 0.28f, 0.2f, 0.55f);

        public static MiniGrila Creeaza(Transform parinte, float celula, TMP_FontAsset font, Color text)
        {
            float pas = celula * 1.18f, gap = celula * 1.2f;
            var root = Ui.Nou("MiniGrila", parinte);
            root.sizeDelta = new Vector2(pas * 6f + gap, pas * 2f + celula * 0.9f);
            var g = root.gameObject.AddComponent<MiniGrila>();
            for (int rand = 0; rand < 2; rand++)
                for (int col = 0; col < 3; col++)
                {
                    int loc = Abilitate.LocDinGrila(rand, col);
                    float y = -rand * pas;
                    // ours: back on the left, front on the right (next to theirs); theirs: front on the left
                    g.m_Noi[loc] = Celula(root, new Vector2((2 - col) * pas, y), celula);
                    g.m_Ei[loc] = Celula(root, new Vector2(pas * 3f + gap + col * pas, y), celula);
                }
            var dinT = Ui.Text("De unde", root, "de unde", celula * 0.78f, text, TextAlignmentOptions.Center, font);
            Ui.Pune(dinT.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(pas * 3f, celula), new Vector2(0f, -pas * 2f));
            g.m_EtichetaEi = Ui.Text("Pe cine", root, "pe cine", celula * 0.78f, text, TextAlignmentOptions.Center, font);
            Ui.Pune(g.m_EtichetaEi.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(pas * 3f, celula), new Vector2(pas * 3f + gap, -pas * 2f));
            g.m_Toti = Ui.Imagine("Toti", root, null, new Color(0.75f, 0.15f, 0.1f, 0.9f));
            Ui.Pune(g.m_Toti.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(pas * 3f - (pas - celula), celula * 0.12f), new Vector2(pas * 3f + gap, -pas * 2f + celula * 0.05f));
            return g;
        }

        static UnityEngine.UI.Image Celula(RectTransform root, Vector2 pos, float celula)
        {
            var im = Ui.Imagine("Loc", root, null, Gol);
            Ui.Pune(im.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(celula, celula), pos);
            im.raycastTarget = false;
            return im;
        }

        public void Arata(Abilitate a)
        {
            var aur = new Color(0.95f, 0.72f, 0.2f, 1f);
            var tinta = a.peAliati || a.peSine ? new Color(0.35f, 0.75f, 0.35f, 1f) : new Color(0.85f, 0.2f, 0.12f, 1f);
            for (int i = 0; i < AsezareLupta.Locuri; i++)
            {
                m_Noi[i].color = a.dinLocuri[i] ? aur : Gol;
                m_Ei[i].color = !a.peSine && a.peLocuri[i] ? tinta : Gol;
            }
            m_EtichetaEi.text = a.peSine ? "pe sine" : a.peAliati ? "pe ai noștri" : "pe cine";
            m_Toti.enabled = a.toateDeodata;
            m_Toti.color = tinta;
        }
    }
}
