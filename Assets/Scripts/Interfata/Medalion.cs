using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// A fighter's face in a round bronze frame, with the health ring around it: red for health, grey after it for
    /// armour, dark for what is lost; small status icons under it. Used in the round's row, in the corner grids (the
    /// sides set out as in the fight) and over a fighter under the mouse.
    /// </summary>
    public class Medalion : MonoBehaviour
    {
        public enum Semn { Niciunul, Curent, TintaPosibila, Tinta }

        public InLupta luptator;

        UnityEngine.UI.Image m_Fata, m_Viata, m_Armura, m_Rama, m_Semn, m_Stins;
        UnityEngine.UI.Image[] m_Stari;
        TemaInterfata m_Tema;
        bool m_CuStari;

        /// <summary>Builds one <paramref name="d"/> across (the face; the ring and frame stand a little out of it).</summary>
        public static Medalion Creeaza(Transform parinte, TemaInterfata tema, Forme forme, float d, bool cuStari, bool cuViata = true)
        {
            var root = Ui.Nou("Medalion", parinte);
            root.sizeDelta = new Vector2(d, d);
            var m = root.gameObject.AddComponent<Medalion>();
            m.m_Tema = tema;
            m.m_CuStari = cuStari;

            m.m_Semn = Ui.Imagine("Semn", root, forme.inel);   // the glow behind: gold for the one at turn, red for a target
            Ui.Umple(m.m_Semn.rectTransform, -d * 0.22f, -d * 0.22f);
            m.m_Semn.raycastTarget = false;

            var fond = Ui.Imagine("Fond", root, forme.disc, new Color(0.08f, 0.06f, 0.05f, 1f));
            Ui.Umple(fond.rectTransform);
            fond.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = true;
            m.m_Fata = Ui.Imagine("Fata", fond.transform, null);
            Ui.Umple(m.m_Fata.rectTransform, d * 0.04f, d * 0.04f);
            m.m_Fata.raycastTarget = false;
            m.m_Stins = Ui.Imagine("Stins", fond.transform, forme.disc, new Color(0f, 0f, 0f, 0.6f));
            Ui.Umple(m.m_Stins.rectTransform);
            m.m_Stins.raycastTarget = false;

            float r = d * 0.13f;   // the ring sits just outside the face
            var gol = Ui.Imagine("Inel", root, forme.inel, new Color(0.12f, 0.03f, 0.02f, 0.95f));
            Ui.Umple(gol.rectTransform, -r, -r);
            gol.raycastTarget = false;
            m.m_Viata = Inel(root, forme, new Color(0.85f, 0.13f, 0.1f, 1f), r);
            m.m_Armura = Inel(root, forme, new Color(0.7f, 0.7f, 0.72f, 1f), r);
            gol.enabled = m.m_Viata.enabled = m.m_Armura.enabled = cuViata;   // the round's row shows faces only

            m.m_Rama = Ui.Imagine("Rama", root, tema.medalion);
            Ui.Umple(m.m_Rama.rectTransform, -d * 0.2f, -d * 0.2f);
            m.m_Rama.raycastTarget = false;

            if (cuStari)
            {
                m.m_Stari = new UnityEngine.UI.Image[3];
                float s = d * 0.34f;
                for (int i = 0; i < 3; i++)
                {
                    var st = Ui.Imagine("Stare", root, null);
                    Ui.Pune(st.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(s, s), new Vector2((i - 1) * s * 1.05f, -d * 0.16f));
                    st.preserveAspect = true;
                    st.raycastTarget = false;
                    m.m_Stari[i] = st;
                }
            }
            fond.raycastTarget = true;   // the face takes the mouse
            m.Marcheaza(Semn.Niciunul);
            return m;
        }

        static UnityEngine.UI.Image Inel(Transform root, Forme forme, Color c, float r)
        {
            var im = Ui.Imagine("Inel", root, forme.inel, c);
            Ui.Umple(im.rectTransform, -r, -r);
            im.type = UnityEngine.UI.Image.Type.Filled;
            im.fillMethod = UnityEngine.UI.Image.FillMethod.Radial360;
            im.fillOrigin = (int)UnityEngine.UI.Image.Origin360.Top;
            im.fillClockwise = true;
            im.raycastTarget = false;
            return im;
        }

        /// <summary>Shows this fighter (null: an empty place).</summary>
        public void Arata(InLupta l)
        {
            luptator = l;
            Actualizeaza();
        }

        /// <summary>Health, armour, statuses and face from the fighter as he is now.</summary>
        public void Actualizeaza()
        {
            var l = luptator;
            bool are = l != null && l.fisa != null;
            m_Fata.enabled = are;
            if (are) m_Fata.sprite = l.fisa.fata;
            m_Rama.color = are && !l.aliat ? new Color(1f, 0.62f, 0.55f) : Color.white;   // enemies' frames redder
            var (viata, armura) = are ? l.Parti() : (0f, 0f);
            m_Viata.fillAmount = viata;
            m_Armura.fillAmount = armura;
            m_Armura.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -viata * 360f);   // starts where health ends
            m_Stins.enabled = !are || !l.Viu;
            if (m_CuStari)
            {
                int i = 0;
                if (are && l.Viu)
                    foreach (var s in l.stari)
                    {
                        if (i >= m_Stari.Length) break;
                        var sp = Iconita(s.efect);
                        if (sp == null) continue;
                        m_Stari[i].sprite = sp;
                        m_Stari[i].enabled = true;
                        i++;
                    }
                for (; i < m_Stari.Length; i++) m_Stari[i].enabled = false;
            }
        }

        Sprite Iconita(Efect e) => e switch
        {
            Efect.Sangerare => m_Tema.stareSangerare,
            Efect.Ametire => m_Tema.stareAmetit,
            Efect.Garda => m_Tema.stareGarda,
            Efect.Marcat => m_Tema.stareMarcat,
            Efect.Incurajare => m_Tema.stareIncurajat,
            _ => null,
        };

        /// <summary>The glow behind it: gold for the one at turn, red (faint or strong) for a target.</summary>
        public void Marcheaza(Semn s)
        {
            m_Semn.enabled = s != Semn.Niciunul;
            m_Semn.color = s switch
            {
                Semn.Curent => new Color(1f, 0.8f, 0.3f, 0.95f),
                Semn.Tinta => new Color(1f, 0.2f, 0.12f, 0.95f),
                _ => new Color(1f, 0.25f, 0.15f, 0.45f),
            };
        }

        /// <summary>Dimmed (already acted this round), apart from being dead.</summary>
        public void Stins(bool da)
        {
            if (luptator != null && !luptator.Viu) return;
            m_Stins.enabled = da;
        }
    }
}
