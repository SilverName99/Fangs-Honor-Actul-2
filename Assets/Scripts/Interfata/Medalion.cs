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

        UnityEngine.UI.Image m_Fata, m_Viata, m_Armura, m_Rama, m_Semn, m_Stins, m_Cer, m_Stralucire;
        UnityEngine.UI.RawImage m_Loc;   // the spot of the land behind the face, when the scene has one (Camere.ZonaPortret)
        float m_D;
        bool m_Magic;
        UnityEngine.UI.Image[] m_Stari;
        TemaInterfata m_Tema;
        bool m_CuStari;

        /// <summary>How far the bronze frame stands out of the face, of the face's width (the frame's hole is 84% of it).</summary>
        public const float Rama = 0.08f;

        /// <summary>How far the health ring stands out of the face, of the face's width (it rings the frame, touching it).</summary>
        public const float InelViata = 0.26f;   // with the designed frame (its hole is 65% of it): ~0.26 of the face on each side

        /// <summary>
        /// Builds one with a face <paramref name="d"/> across, on royal blue fabric, in a bronze frame that hugs it
        /// (<see cref="Rama"/> out of it); with the health ring just around the frame (<see cref="InelViata"/> out).
        /// </summary>
        public static Medalion Creeaza(Transform parinte, TemaInterfata tema, Forme forme, float d, bool cuStari, bool cuViata = true)
        {
            var root = Ui.Nou("Medalion", parinte);
            root.sizeDelta = new Vector2(d, d);
            var m = root.gameObject.AddComponent<Medalion>();
            m.m_Tema = tema;
            m.m_CuStari = cuStari;
            float afara = (cuViata ? InelViata : Rama) * d;

            m.m_Semn = Ui.Imagine("Semn", root, forme.inel);   // the glow round it: gold for the one at turn, red for a target
            Ui.Umple(m.m_Semn.rectTransform, -afara - d * 0.1f, -afara - d * 0.1f);
            m.m_Semn.raycastTarget = false;

            // the face, cut round, on royal blue fabric
            var fond = Ui.Imagine("Fond", root, forme.disc, Color.white);
            Ui.Umple(fond.rectTransform);
            fond.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = false;
            m.m_D = d;
            m.m_Cer = Ui.Imagine("Cer", fond.transform, tema.Cer(0, false), Color.white);   // the sky, after the weather
            Ui.Umple(m.m_Cer.rectTransform);
            m.m_Cer.raycastTarget = false;
            m.m_Loc = Ui.Nou("Locul", fond.transform).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            Ui.Umple(m.m_Loc.rectTransform);
            m.m_Loc.raycastTarget = false;
            m.m_Loc.enabled = false;
            m.m_Fata = Ui.Imagine("Fata", fond.transform, null);
            Ui.Umple(m.m_Fata.rectTransform);
            m.m_Fata.raycastTarget = false;
            m.m_Stins = Ui.Imagine("Stins", fond.transform, null, new Color(0f, 0f, 0f, 0.6f));
            Ui.Umple(m.m_Stins.rectTransform);
            m.m_Stins.raycastTarget = false;

            float r = InelViata * d;
            if (cuViata && tema.inelViata != null)
            {
                // the designed frame (asked by the author): its hole hugs the face, and the health and the armour run
                // in its dark channel, over it
                float s = d / Mathf.Max(0.3f, tema.inelGaura) * 0.985f;
                m.m_Rama = Ui.Imagine("Rama", root, tema.inelViata);
                Ui.Umple(m.m_Rama.rectTransform, -(s - d) / 2f, -(s - d) / 2f);
                m.m_Rama.raycastTarget = false;
                float exterior = s / 2f * (tema.inelCanalPana - 0.006f);   // the band of Forme.canal: 86%..100% of this
                m.m_Viata = Inel(root, forme, new Color(0.86f, 0.12f, 0.09f, 1f), exterior - d / 2f, forme.canal);
                m.m_Armura = Inel(root, forme, new Color(0.74f, 0.75f, 0.78f, 1f), exterior - d / 2f, forme.canal);
            }
            else
            {
                // the health ring round the frame
                var gol = Ui.Imagine("Inel", root, forme.inel, new Color(0.12f, 0.03f, 0.02f, 0.95f));
                Ui.Umple(gol.rectTransform, -r, -r);
                gol.raycastTarget = false;
                m.m_Viata = Inel(root, forme, new Color(0.85f, 0.13f, 0.1f, 1f), r);
                m.m_Armura = Inel(root, forme, new Color(0.7f, 0.7f, 0.72f, 1f), r);
                gol.enabled = m.m_Viata.enabled = m.m_Armura.enabled = cuViata;   // the round's row shows faces only

                // the bronze frame, hugging the face
                m.m_Rama = Ui.Imagine("Rama", root, tema.medalion);
                Ui.Umple(m.m_Rama.rectTransform, -Rama * d, -Rama * d);
                m.m_Rama.raycastTarget = false;
            }

            if (cuStari)
            {
                m.m_Stari = new UnityEngine.UI.Image[3];
                float s = d * 0.36f;
                for (int i = 0; i < 3; i++)
                {
                    var st = Ui.Imagine("Stare", root, null);
                    Ui.Pune(st.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(s, s), new Vector2((i - 1) * s * 1.05f, -r - d * 0.02f));
                    st.preserveAspect = true;
                    st.raycastTarget = false;
                    m.m_Stari[i] = st;
                }
            }
            fond.raycastTarget = true;   // the face takes the mouse
            m.Marcheaza(Semn.Niciunul);
            return m;
        }

        UnityEngine.UI.Image[] m_Discuri;   // the dark disc each sign of how he is stands on

        /// <summary>Over a painting: the signs of how he is stand each on a dark disc with a gold ring, in the middle under the face.
        /// Drawn straight over the map, the drop and the moon seemed to be on the tower there.</summary>
        public void StariPeDisc(Forme forme)
        {
            m_Discuri = new UnityEngine.UI.Image[m_Stari.Length];
            for (int i = 0; i < m_Stari.Length; i++)
            {
                var rt = m_Stari[i].rectTransform;
                var disc = m_Discuri[i] = Ui.Imagine("Disc stare", transform, forme.disc, new Color(0.17f, 0.09f, 0.04f, 0.92f));
                disc.raycastTarget = false;
                Ui.Pune(disc.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), Vector2.one * (m_D * 0.46f), new Vector2(0f, rt.anchoredPosition.y));
                if (m_Tema.inelAur != null)
                {
                    var inel = Ui.Imagine("Inel", disc.transform, m_Tema.inelAur);
                    Ui.Umple(inel.rectTransform, -1.5f, -1.5f);
                    inel.raycastTarget = false;
                }
                rt.SetParent(disc.transform, false);
                Ui.Umple(rt, m_D * 0.06f, m_D * 0.06f);
                disc.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// The background behind the face: the spot of the land drawn live (<paramref name="loc"/>, from the scene's
        /// <see cref="Camere.ZonaPortret"/>), or without one the painted sky (after the weather and the hour).
        /// </summary>
        public void Cer(Sprite cer, Texture loc = null)
        {
            if (m_Cer == null) return;
            if (cer != null) m_Cer.sprite = cer;
            m_Loc.texture = loc;
            m_Loc.enabled = loc != null;
            m_Cer.enabled = loc == null;
        }

        /// <summary>The sky outside now, for behind a face: the night's at night, otherwise the weather's, as in the fight.</summary>
        public static Sprite CerulDeAfara(TemaInterfata tema)
        {
            var mz = Sat.TimpSat.Momentul;
            return mz == null ? tema.Cer(0, false) : tema.Cer(mz.VremeaCurenta, mz.Ora >= 20f || mz.Ora < 5.5f);
        }

        bool m_DeAfara;

        /// <summary>Behind this face, the sky outside, kept so while it shows (the weather changes by itself on the road).</summary>
        public void CuCerulDeAfara()
        {
            m_DeAfara = true;
            Cer(CerulDeAfara(m_Tema));
        }

        /// <summary>
        /// Another frame round the face: <paramref name="gol"/> is how much of the frame's width its hole takes, so the
        /// frame hugs the face whatever its shape (the gold ring with its glow has a smaller hole).
        /// </summary>
        public void PuneRama(Sprite rama, float gol)
        {
            if (rama == null) return;
            m_Rama.sprite = rama;
            float afara = (m_D / Mathf.Max(0.3f, gol + 0.02f) - m_D) * 0.5f;
            Ui.Umple(m_Rama.rectTransform, -afara, -afara);
        }

        /// <summary>A gold glow that breathes round the frame: the one at turn ("magic").</summary>
        public void Magic(bool da, Forme forme)
        {
            m_Magic = da;
            if (da && m_Stralucire == null)
            {
                m_Stralucire = Ui.Imagine("Stralucire", transform, forme.halo, new Color(1f, 0.82f, 0.4f, 0.5f));
                m_Stralucire.transform.SetSiblingIndex(0);
                Ui.Umple(m_Stralucire.rectTransform, -m_D * 0.36f, -m_D * 0.36f);   // brightest just outside the gold ring
                m_Stralucire.raycastTarget = false;
            }
            if (m_Stralucire != null) m_Stralucire.enabled = da;
        }

        void Update()
        {
            if (m_DeAfara) Cer(CerulDeAfara(m_Tema));
            if (!m_Magic || m_Stralucire == null) return;
            float t = Time.unscaledTime;
            float puls = 0.5f + 0.5f * Mathf.Sin(t * 2.6f);
            m_Stralucire.color = new Color(1f, 0.8f, 0.38f, 0.25f + 0.4f * puls);
            m_Stralucire.rectTransform.localScale = Vector3.one * (1f + 0.05f * puls);
        }

        /// <summary>How wide one is in all, frame and ring included, for a face <paramref name="d"/> across.</summary>
        public static float Latime(float d, bool cuViata) => d * (1f + 2f * (cuViata ? InelViata : Rama));


        static UnityEngine.UI.Image Inel(Transform root, Forme forme, Color c, float r, Sprite forma = null)
        {
            var im = Ui.Imagine("Inel", root, forma != null ? forma : forme.inel, c);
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
            PuneNumarul(are ? l.numar : 0);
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
                {
                    Socoteala.InOrdine(l.stari, m_InOrdine);   // what harms him first
                    foreach (var s in m_InOrdine)
                    {
                        if (i >= m_Stari.Length) break;
                        var sp = Iconita(s.efect);
                        if (sp == null) continue;
                        m_Stari[i].sprite = sp;
                        m_Stari[i].enabled = true;
                        i++;
                    }
                }
                for (; i < m_Stari.Length; i++) m_Stari[i].enabled = false;
            }
        }

        readonly System.Collections.Generic.List<Stare> m_InOrdine = new System.Collections.Generic.List<Stare>();
        UnityEngine.UI.Image m_Disc;
        TMPro.TextMeshProUGUI m_Numar;

        /// <summary>Which one of its kind, on a small disc at the face's corner (0: none).</summary>
        void PuneNumarul(int n)
        {
            if (m_Disc == null)
            {
                if (n <= 0) return;
                m_Disc = Ui.Imagine("Disc", transform, InterfataLupta.Bulina);
                m_Disc.raycastTarget = false;
                Ui.Pune(m_Disc.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(30f, 30f), new Vector2(-4f, 4f));
                m_Numar = Ui.Text("Nr", m_Disc.rectTransform, "", 20f, new Color(0.95f, 0.9f, 0.8f), TMPro.TextAlignmentOptions.Center, m_Tema.font);
                Ui.Umple(m_Numar.rectTransform);
                m_Numar.fontStyle = TMPro.FontStyles.Bold;
            }
            m_Disc.gameObject.SetActive(n > 0);
            if (n > 0) m_Numar.text = n.ToString();
        }

        /// <summary>One of the group outside the fight (the group's panel, Grupul): face, health, armour, states.</summary>
        public void ArataMembru(Grupul.Membru mb)
        {
            luptator = null;
            bool are = mb != null && mb.fisa != null;
            m_Fata.enabled = are;
            if (are) m_Fata.sprite = mb.fisa.fata;
            m_Rama.color = Color.white;
            var (viata, armura) = are ? mb.Parti() : (0f, 0f);
            m_Viata.fillAmount = viata;
            m_Armura.fillAmount = armura;
            m_Armura.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -viata * 360f);
            m_Stins.enabled = !are || !mb.Viu;
            if (m_CuStari)
            {
                int i = 0;
                void Pune(Sprite sp)
                {
                    if (sp == null || i >= m_Stari.Length) return;
                    m_Stari[i].sprite = sp;
                    m_Stari[i].enabled = true;
                    i++;
                }
                if (are && mb.Viu)
                {
                    // hungry first, then the wounds carried (the heavy one before the others), then tired (the least, when there is
                    // no room)
                    if (mb.noptiFlamand > 0) Pune(m_Tema.stareFlamand != null ? m_Tema.stareFlamand : m_Tema.iconRatii);
                    if (mb.noptiRanaGrea > 0) Pune(m_Tema.RanaGrea);
                    foreach (var e in mb.stari) Pune(Iconita(e));
                    if (mb.obosit) Pune(m_Tema.iconObosit);
                }
                int cate = i;
                for (; i < m_Stari.Length; i++) m_Stari[i].enabled = false;
                for (int j = 0; m_Discuri != null && j < m_Discuri.Length; j++)
                {
                    m_Discuri[j].gameObject.SetActive(j < cate);
                    var rt = m_Discuri[j].rectTransform;
                    rt.anchoredPosition = new Vector2((j - (cate - 1) / 2f) * m_D * 0.48f, rt.anchoredPosition.y);
                }
            }
        }

        Sprite Iconita(Efect e) => e switch
        {
            Efect.Sangerare => m_Tema.stareSangerare,
            Efect.Ametire => m_Tema.stareAmetit,
            Efect.Garda => m_Tema.stareGarda,
            Efect.Aparat => m_Tema.starePavaza != null ? m_Tema.starePavaza : m_Tema.stareGarda,
            Efect.Marcat => m_Tema.stareMarcat,
            Efect.Ingrozit => m_Tema.stareIngrozit,
            Efect.Vanat => m_Tema.stareVanat,
            Efect.Otrava => m_Tema.stareOtrava,
            Efect.Umbra => m_Tema.stareUmbra,
            Efect.CriticSigur => m_Tema.stareCriticSigur,
            Efect.Incurajare => m_Tema.stareIncurajat,
            Efect.Riposta => m_Tema.stareRiposta,
            Efect.Atac => m_Tema.stareAtac,
            Efect.Orbit => m_Tema.stareOrbit,
            Efect.ScutLumina => m_Tema.stareScutLumina,
            Efect.Zid => m_Tema.stareZid,
            Efect.Dezmeticire => InterfataLupta.InelGol,
            Efect.Pregatit => m_Tema.starePregatit,
            Efect.Ceata => m_Tema.vremeCeata,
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
