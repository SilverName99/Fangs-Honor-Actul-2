using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The book of the start menu, "Cronica Aldariei" (asked by the author, 27 December 2026). Closed, it lies at the right of the
    /// table, as in Act 1. At "Joc nou" it slides to the middle and opens (by itself, or at a click): the title and the contents,
    /// the chapters (Resources/Cartea), and on the last leaf the map of Aldenor. The pages turn one at a time (a click on a page
    /// or on its corner, the arrows, Page Up and Down, Space, the wheel); the contents and the bookmarks at the right, always in
    /// sight, go straight to a chapter or a part, and then a sheaf of leaves runs past, one after another.
    /// <see cref="Porneste"/> begins, and tells when the reader is done ("Sari peste", "Începe povestea", "Închide").
    /// </summary>
    public class Cronica : MonoBehaviour
    {
        // the open book: Act 1's Cartea.png (1734 × 1085) on a frame of 1600 × 1000; a leaf in it (Tools/img/cartea_cronicii.py), from the spine outwards
        static readonly Vector2 k_Cadru = new Vector2(1600f, 1000f);
        const float k_Fx = 1600f / 1734f, k_Fy = 1000f / 1085f, k_Cotor = 866f * k_Fx - 800f;
        static readonly Rect k_Dreapta = new Rect(k_Cotor, 500f - 1032f * k_Fy, 740f * k_Fx, 1000f * k_Fy);
        static readonly Rect k_Stanga = new Rect(k_Cotor - 740f * k_Fx, 500f - 1032f * k_Fy, 740f * k_Fx, 1000f * k_Fy);
        static readonly Rect k_Coperta = new Rect(0f, -500f, 800f, 1000f), k_Dosul = new Rect(-800f, -500f, 800f, 1000f);

        // where the frame stands on the stage and how large (Act 1's): on the menu's table, closed in the middle, open
        static readonly Vector3 k_InMeniu = new Vector3(154f, 6f, 0.72f), k_Inchisa = new Vector3(-320f, 66f, 0.8f), k_Deschisa = new Vector3(0f, 58f, 0.9f);

        // PROVISIONAL, all of them: seconds
        const float k_Alunecare = 1.15f, k_Asteptare = 0.9f, k_Coperti = 1.35f, k_Foaie = 1f, k_FoaieFuga = 0.62f, k_UltimaFuga = 0.85f;

        const int k_PozaCoperta = -1, k_PozaDos = -2;

        /// <summary>The book under way (null: there is none on the screen). Tests.</summary>
        public static Cronica Acum { get; private set; }

        RectTransform m_Scena, m_Cadru, m_Statice, m_Zone, m_FoiSus, m_CopertaVie, m_Semne;
        Image m_Carte;
        CanvasGroup m_UmbraDeschisa;
        TMP_FontAsset m_Altfel;
        AudioClip m_Sunet;
        AudioSource m_Difuzor;
        PaginileCartii m_Pagini;
        PozeleFoilor m_Poze;
        UmbraFoilor m_Umbra;
        Texture m_MascaDreapta, m_MascaStanga;
        RectTransform m_Buton;
        TextMeshProUGUI m_ButonText;
        RectTransform m_VieStanga, m_VieDreapta;
        int m_CareStanga = -1, m_CareDreapta = -1;

        class Zbor
        {
            public FoaieCarte foaie;
            public float asteapta, durata, s, dela;
            public bool asezata, fuga, colt;   // (colt: it goes on from a corner already lifted)
        }

        readonly List<Zbor> m_Zbor = new List<Zbor>();
        readonly List<FoaieCarte> m_Aer = new List<FoaieCarte>();
        int m_Foaia, m_Sens = 1, m_Ceruta = -1;
        bool m_Deschisa, m_Pleaca, m_Recitire, m_Grabeste, m_LaColt;
        float m_Rotita, m_Ultima;
        Action m_Gata;
        FoaieCarte m_Colt;          // the corner lifted under the mouse
        float m_ColtCat;
        int m_ColtSpre;

        /// <summary>The leaf the book is open at, and how many there are (0 = the title and the contents).</summary>
        public int Foaia => m_Foaia;
        public int Foi => m_Pagini != null ? m_Pagini.Foi : 0;
        public PaginileCartii Pagini => m_Pagini;

        /// <summary>It is open and nothing moves.</summary>
        public bool Asezata => m_Deschisa && m_Zbor.Count == 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Acum = null;

        /// <summary>The closed book on the menu's table.</summary>
        public static Cronica Creeaza(RectTransform scena, TMP_FontAsset altfel, AudioClip sunet)
        {
            var rt = Ui.Nou("Cartea", scena);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1920f, 1080f), Vector2.zero);
            var c = rt.gameObject.AddComponent<Cronica>();
            c.m_Scena = rt;
            c.m_Altfel = altfel;
            c.m_Sunet = sunet;
            c.m_Cadru = Ui.Nou("Cadru", rt);
            Ui.Pune(c.m_Cadru, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), k_Cadru, Vector2.zero);
            c.Asaza(k_InMeniu);
            c.m_CopertaVie = Ui.Nou("Coperta", c.m_Cadru);
            Ui.Umple(c.m_CopertaVie);
            var piesa = FonturiActul1.Piesa("ui_prolog_coperta");
            for (int i = 5; i >= 0; i--)
            {
                var u = Ui.Imagine("Umbra", c.m_CopertaVie, piesa, new Color(0f, 0f, 0f, i < 5 ? 0.16f : 0.1f));
                u.raycastTarget = false;
                Ui.Pune(u.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(800f, 998.6f) + Vector2.one * (i * 12f - 16f), new Vector2(414f, -22f));
            }
            Coperta(c.m_CopertaVie);
            return Acum = c;
        }

        // the cover with its title, in the frame's right half (Act 1's: Dancing Script 600 88, gold with a dark brown edge and a soft glow)
        static void Coperta(RectTransform loc)
        {
            var im = Ui.Imagine("Piele", loc, FonturiActul1.Piesa("ui_prolog_coperta"));
            im.raycastTarget = false;
            Ui.Pune(im.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(800f, 998.6f), new Vector2(400f, 0f));
            for (int i = 0; i < 2; i++)
            {
                var t = Ui.Text("Titlul", loc, TextulCartii.Citeste("ro").titlu, 88f, new Color(0xec / 255f, 0xc9 / 255f, 0x6a / 255f), TextAlignmentOptions.Center, FonturiActul1.Dancing);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Pune(t.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(700f, 120f), new Vector2(404f, 342f));
                var m = t.fontMaterial;
                m.EnableKeyword("UNDERLAY_ON");
                m.SetColor("_UnderlayColor", i == 0 ? new Color(1f, 210f / 255f, 120f / 255f, 0.22f) : new Color(0x4f / 255f, 0x34 / 255f, 0x09 / 255f));
                m.SetFloat("_UnderlayOffsetX", 0f);
                m.SetFloat("_UnderlayOffsetY", i == 0 ? 0f : -0.35f);
                m.SetFloat("_FaceDilate", 0.06f);
                m.SetFloat("_UnderlayDilate", i == 0 ? 1f : 0.2f);
                m.SetFloat("_UnderlaySoftness", i == 0 ? 1f : 0.05f);
                t.UpdateMeshPadding();
            }
        }

        void OnDestroy()
        {
            if (Acum == this) Acum = null;
            Ferestre.Inchide(this);
            if (m_Poze != null) Destroy(m_Poze.gameObject);
        }

        void Asaza(Vector3 loc)
        {
            m_Cadru.anchoredPosition = loc;
            m_Cadru.localScale = new Vector3(loc.z, loc.z, 1f);
        }

        // ---------------------------------------------------------------- opening and closing

        /// <summary>To the middle, and open. <paramref name="recitire"/>: only read again (from the gallery): it closes, and goes back to its place. <paramref name="gata"/>:
        /// the reader is done.</summary>
        public void Porneste(bool recitire, Action gata)
        {
            if (m_Gata != null) return;
            m_Recitire = recitire;
            m_Gata = gata;
            m_Pleaca = m_Grabeste = false;
            Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
            StartCoroutine(Vine());
        }

        static float Pas => Mathf.Min(Time.unscaledDeltaTime, 0.034f);

        static float Lin(float t) => t * t * (3f - 2f * t);

        static float Moale(float t) => t * t * t * (t * (6f * t - 15f) + 10f);

        void Pregateste()
        {
            if (m_Pagini != null) return;
            m_Pagini = new PaginileCartii(TextulCartii.Citeste("ro"), m_Altfel, m_Cadru, k_Dreapta);
            m_MascaDreapta = Resources.Load<Sprite>("Cartea/pagina_dreapta").texture;
            m_MascaStanga = Resources.Load<Sprite>("Cartea/pagina_stanga").texture;
            m_Poze = PozeleFoilor.Creeaza(null, k_Cadru);

            // from below: the open book and its shadow, the bookmarks, the top pages (over the bookmarks' roots), the words, the leaves' shadow, the leaves, the cover
            var umbra = Ui.Nou("Umbra cartii", m_Cadru);
            Ui.Umple(umbra);
            m_UmbraDeschisa = umbra.gameObject.AddComponent<CanvasGroup>();
            m_UmbraDeschisa.alpha = 0f;
            var piesa = FonturiActul1.Piesa("Cartea");
            for (int i = 4; i >= 0; i--)
            {
                var u = Ui.Imagine("Umbra", umbra, piesa, new Color(0f, 0f, 0f, 0.17f));
                u.raycastTarget = false;
                Ui.Pune(u.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), k_Cadru + Vector2.one * (i * 13f - 14f), new Vector2(6f, -20f));
            }
            m_Carte = Ui.Imagine("Cartea deschisa", m_Cadru, piesa);
            m_Carte.type = Image.Type.Filled;
            m_Carte.fillMethod = Image.FillMethod.Horizontal;
            m_Carte.fillOrigin = (int)Image.OriginHorizontal.Right;
            m_Carte.fillAmount = 0.5f;
            Ui.Umple(m_Carte.rectTransform);
            LaMouse.Pe(m_Carte.gameObject);   // (a click on its edge is not one on the table)
            m_Semne = Ui.Nou("Semne de carte", m_Cadru);
            Ui.Umple(m_Semne);
            Semnele();
            m_Zone = Ui.Nou("Zone", m_Cadru);
            Ui.Umple(m_Zone);
            Zona(1);
            Zona(-1);
            m_Statice = Ui.Nou("Pagini", m_Cadru);
            Ui.Umple(m_Statice);
            m_Umbra = UmbraFoilor.Creeaza(m_Cadru, k_Dreapta.width, k_Dreapta.height, k_Cotor, k_Dreapta.center.y, m_MascaDreapta, m_MascaStanga);
            m_FoiSus = Ui.Nou("Foi", m_Cadru);
            Ui.Umple(m_FoiSus);
            m_CopertaVie.SetAsLastSibling();

            m_Buton = PanouMic.Buton(m_Scena, "Sari peste", new Vector2(226f, 86f), 25f, m_Altfel);
            m_Buton.name = "Buton Gata";
            m_ButonText = m_Buton.GetComponentInChildren<TextMeshProUGUI>();
            m_ButonText.textWrappingMode = TextWrappingModes.NoWrap;
            LaMouse.Pe(m_Buton.gameObject).clic += Gata;
            m_Buton.gameObject.AddComponent<CanvasGroup>().alpha = 0f;
            m_Carte.enabled = false;
            m_Semne.gameObject.SetActive(false);
            m_Zone.gameObject.SetActive(false);
        }

        // where the open book will stand on the screen, so that the pages are pictured on the very pixels they will be seen on
        void AseazaPozele()
        {
            var canvas = m_Scena.GetComponentInParent<Canvas>().rootCanvas;
            float px = canvas.scaleFactor;
            var mijloc = (Vector2)m_Scena.TransformPoint(new Vector3(k_Deschisa.x, k_Deschisa.y));
            m_Poze.Aseaza(px * k_Deschisa.z, mijloc);
        }

        IEnumerator Vine()
        {
            yield return null;
            Pregateste();
            m_Foaia = 0;
            Butonul();
            var g = m_Buton.GetComponent<CanvasGroup>();
            var peCarte = LaMouse.Pe(m_CopertaVie.Find("Piele").gameObject);
            m_CopertaVie.Find("Piele").GetComponent<Image>().raycastTarget = true;
            peCarte.clic = () => m_Grabeste = true;
            var de = new Vector3(m_Cadru.anchoredPosition.x, m_Cadru.anchoredPosition.y, m_Cadru.localScale.x);
            for (float t = 0f; t < 1f; t += Pas / k_Alunecare)
            {
                Asaza(Vector3.Lerp(de, k_Inchisa, Moale(t)));
                g.alpha = Mathf.Clamp01(t * 2f - 1f);
                yield return null;
            }
            Asaza(k_Inchisa);
            g.alpha = 1f;
            // the pictures of the first leaf, while it lies still
            AseazaPozele();
            Dosul(0);
            yield return null;
            CopertaPoza();
            yield return null;
            for (float t = 0f; t < k_Asteptare && !m_Grabeste && !m_Pleaca; t += Pas) yield return null;
            if (m_Pleaca) yield break;
            peCarte.clic = null;
            yield return Coperta(true);
            Ferestre.Schimbat(true);
            m_Deschisa = true;
            StartCoroutine(PozeMici());
        }

        PozeleFoilor.Poza CopertaPoza() => m_Poze.Ia(k_PozaCoperta, false, k_Coperta, Coperta);

        // the back of the cover: the left half of the open book, with the page it is open at
        PozeleFoilor.Poza Dosul(int foaie) => m_Poze.Ia(k_PozaDos - foaie, false, k_Dosul, loc =>
        {
            CarteaIntreaga(loc);
            m_Pagini.Deseneaza(loc, foaie * 2);
        });

        static void CarteaIntreaga(RectTransform loc)
        {
            var im = Ui.Imagine("Cartea", loc, FonturiActul1.Piesa("Cartea"));
            Ui.Umple(im.rectTransform);
        }

        // the cover turns about the spine, stiff, while the book slides to its place and grows (or all of it backwards)
        IEnumerator Coperta(bool deschide)
        {
            Suna(0.8f, 0.9f);
            var f = FoaieCarte.Creeaza(m_Cadru);
            f.tare = true;
            f.latime = 800f;
            f.inaltime = 1000f;
            f.ochi = 5200f;
            var (fata, dos) = (CopertaPoza(), Dosul(m_Foaia));
            f.Pune(fata.rt, fata.st, dos.rt, dos.Oglindit, FonturiActul1.Piesa("ui_prolog_coperta").texture, new Vector4(1f, 1000f / 998.6f, 0f, -0.0007f),
                   FonturiActul1.Piesa("Cartea").texture, new Vector4(-0.5f, 1f, 0.5f, 0f));
            m_Carte.enabled = true;
            m_Carte.fillAmount = 0.5f;
            Viu(false, null);
            if (deschide) Viu(true, m_Foaia * 2 + 1);
            var umbreleCopertei = m_CopertaVie.gameObject.AddComponent<CanvasGroup>();
            m_CopertaVie.Find("Piele").gameObject.SetActive(false);
            foreach (var t in m_CopertaVie.GetComponentsInChildren<TextMeshProUGUI>()) t.enabled = false;
            m_CopertaVie.SetSiblingIndex(0);
            m_Semne.gameObject.SetActive(true);
            var semne = m_Semne.GetComponent<CanvasGroup>();
            for (float t = 0f; ; t = Mathf.Min(1f, t + Pas / k_Coperti))
            {
                float s = Moale(t), cat = deschide ? s : 1f - s;
                f.Indoaie(cat);
                m_Umbra.Pune(new List<FoaieCarte> { f });
                Asaza(Vector3.Lerp(k_Inchisa, k_Deschisa, cat));
                m_UmbraDeschisa.alpha = Mathf.Clamp01(cat * 1.6f - 0.6f);
                umbreleCopertei.alpha = 1f - Mathf.Clamp01(cat * 2f);
                semne.alpha = Mathf.Clamp01(cat * 3f - 2f);
                if (t >= 1f) break;
                yield return null;
            }
            if (deschide)
            {
                m_Carte.fillAmount = 1f;
                Viu(false, m_Foaia * 2);
                m_CopertaVie.gameObject.SetActive(false);
                m_Zone.gameObject.SetActive(true);
                AratSemnele();
            }
            else
            {
                m_CopertaVie.gameObject.SetActive(true);
                m_CopertaVie.SetAsLastSibling();
                m_CopertaVie.Find("Piele").gameObject.SetActive(true);
                foreach (var t in m_CopertaVie.GetComponentsInChildren<TextMeshProUGUI>()) t.enabled = true;
                m_Carte.enabled = false;
                m_Semne.gameObject.SetActive(false);
                Viu(true, null);
            }
            Destroy(umbreleCopertei);
            m_Umbra.Pune(new List<FoaieCarte>());
            f.gameObject.SetActive(false);
            Destroy(f.gameObject);
        }

        /// <summary>The reader is done: the button under the book, Esc.</summary>
        public void Gata()
        {
            if (m_Pleaca || m_Gata == null) return;
            m_Pleaca = true;
            if (!m_Recitire)
            {
                m_Gata();
                return;
            }
            StartCoroutine(Inapoi());
        }

        // read again from the gallery: the cover falls back over it and the book goes to its place at the right
        IEnumerator Inapoi()
        {
            var g = m_Buton.GetComponent<CanvasGroup>();
            while (m_Zbor.Count > 0) yield return null;
            LasaColtul();
            m_Zone.gameObject.SetActive(false);
            if (m_Deschisa)
            {
                m_Deschisa = false;
                yield return Coperta(false);
            }
            var de = new Vector3(m_Cadru.anchoredPosition.x, m_Cadru.anchoredPosition.y, m_Cadru.localScale.x);
            for (float t = 0f; t < 1f; t += Pas / 0.9f)
            {
                Asaza(Vector3.Lerp(de, k_InMeniu, Moale(t)));
                g.alpha = 1f - Mathf.Clamp01(t * 3f);
                yield return null;
            }
            Asaza(k_InMeniu);
            g.alpha = 0f;
            Ferestre.Inchide(this);
            var gata = m_Gata;
            m_Gata = null;
            gata();
        }

        // ---------------------------------------------------------------- the pages lying still

        // the words of a page, as they are read (null: none). The pages are the book's own picture; only the words are put over it
        void Viu(bool dreapta, int? pagina)
        {
            ref var vie = ref m_VieStanga;
            ref int care = ref m_CareStanga;
            if (dreapta)
            {
                vie = ref m_VieDreapta;
                care = ref m_CareDreapta;
            }
            if (care == (pagina ?? -1)) return;
            if (vie != null)
            {
                vie.gameObject.SetActive(false);
                Destroy(vie.gameObject);
                vie = null;
            }
            care = pagina ?? -1;
            if (pagina == null) return;
            vie = Ui.Nou(dreapta ? "Dreapta" : "Stanga", m_Statice);
            Ui.Umple(vie);
            m_Pagini.Deseneaza(vie, pagina.Value, p => LaPagina(p));
        }

        PozeleFoilor.Poza Poza(int pagina, bool mica) => m_Poze.Ia(pagina, mica, pagina % 2 == 0 ? k_Stanga : k_Dreapta, loc =>
        {
            CarteaIntreaga(loc);
            m_Pagini.Deseneaza(loc, pagina);
        });

        // all the pages, small, one in a frame: for the leaves that run past
        IEnumerator PozeMici()
        {
            for (int i = 0; i < m_Pagini.pagini.Count; i++)
            {
                if (m_Poze.Are(i, true)) continue;
                while (m_Zbor.Count > 0) yield return null;
                Poza(i, true);
                yield return null;
            }
        }

        // the pages a turn would need next, one in a frame, so that no turn waits for them
        void PregatesteVecinele()
        {
            foreach (int p in new[] { m_Foaia * 2 + 1, m_Foaia * 2 + 2, m_Foaia * 2, m_Foaia * 2 - 1 })
                if (p > 0 && p < m_Pagini.pagini.Count && !m_Poze.Are(p, false))
                {
                    Poza(p, false);
                    m_Poze.Strange(9);
                    return;
                }
        }

        // ---------------------------------------------------------------- turning

        /// <summary>One leaf on (+1) or back (-1).</summary>
        public void Intoarce(int spre)
        {
            if (!m_Deschisa || m_Pleaca) return;
            Mergi((m_Ceruta >= 0 ? m_Ceruta : m_Foaia) + spre, false);
        }

        /// <summary>To the leaf with this page, straight: a sheaf runs past when it is further than the next one.</summary>
        public void LaPagina(int pagina)
        {
            if (m_Deschisa && !m_Pleaca) Mergi(pagina / 2, true);
        }

        void Mergi(int foaie, bool fuga)
        {
            foaie = Mathf.Clamp(foaie, 0, m_Pagini.Foi - 1);
            if (m_Zbor.Count > 0)
            {
                // a hand that goes on turning the same way: the next leaf rises before the last one has come down
                var ultima = m_Zbor[m_Zbor.Count - 1];
                bool dupa = !ultima.fuga && !fuga && (foaie - m_Foaia) * m_Sens == 1 && ultima.s > 0.22f && m_Zbor.Count < 6;
                if (!dupa)
                {
                    m_Ceruta = foaie;
                    return;
                }
            }
            m_Ceruta = -1;
            int cat = Mathf.Abs(foaie - m_Foaia);
            if (cat == 0) return;
            m_Sens = foaie > m_Foaia ? 1 : -1;
            int foi = cat == 1 ? 1 : Mathf.Clamp(cat, 5, 11);
            if (m_Zbor.Count == 0) AseazaPozele();
            float dela = foi == 1 ? 0.05f : 0f;   // (already in the hand: a leaf that stays flat after the click seems not to have heard it)
            bool colt = m_Colt != null && m_ColtSpre == m_Sens && foi == 1;
            if (colt) dela = Mathf.Max(dela, m_ColtCat * k_ColtSus);
            LasaColtul();
            // where the leaf leaves from, the page of the new place is under it already
            Viu(m_Sens > 0, m_Sens > 0 ? foaie * 2 + 1 : foaie * 2);
            float intins = foi == 1 ? 0f : 0.42f + 0.045f * foi;
            var zar = new System.Random(foaie * 31 + m_Foaia);
            for (int i = 0; i < foi; i++)
            {
                int a = m_Foaia + Mathf.RoundToInt((foaie - m_Foaia) * (i / (float)foi)), b = m_Foaia + Mathf.RoundToInt((foaie - m_Foaia) * ((i + 1) / (float)foi));
                if (a == b) b = a + m_Sens;
                int fata = m_Sens > 0 ? a * 2 + 1 : b * 2 + 1, spate = m_Sens > 0 ? b * 2 : a * 2;
                bool prima = i == 0, ultima = i == foi - 1;
                var f = FoaieCarte.Creeaza(m_FoiSus);
                f.latime = k_Dreapta.width;
                f.inaltime = k_Dreapta.height;
                f.cotor = k_Cotor;
                f.mijloc = k_Dreapta.center.y;
                f.spre = m_Sens;
                if (foi > 1)
                {
                    f.intarziere = 0.5f + 0.16f * (float)zar.NextDouble();
                    f.colt = 0.04f + 0.14f * (float)zar.NextDouble();
                }
                // the first and the last side to be read are pictured whole, those that run past at half their size
                var pf = Poza(fata, foi > 1 && !(m_Sens > 0 ? prima : ultima));
                var ps = Poza(spate, foi > 1 && !(m_Sens > 0 ? ultima : prima));
                f.Pune(pf.rt, pf.st, ps.rt, ps.Oglindit, m_MascaDreapta, new Vector4(1f, 1f, 0f, 0f), m_MascaStanga, new Vector4(-1f, 1f, 1f, 0f));
                float t = foi == 1 ? 0f : i / (foi - 1f);
                m_Zbor.Add(new Zbor
                {
                    foaie = f, fuga = foi > 1, dela = dela, colt = colt,
                    // the sheaf starts slowly, runs, and slows down again at its end
                    asteapta = intins * (0.35f * t + 0.65f * Lin(t)),
                    durata = foi == 1 ? k_Foaie : ultima ? k_UltimaFuga : k_FoaieFuga * (0.94f + 0.12f * (float)zar.NextDouble()),
                });
                if (colt) Coltul(f, 1f);
                f.Indoaie(dela);
            }
            m_Foaia = foaie;
            m_Poze.Strange(14);   // (two for each leaf that can be in the air)
            Zboara(0f);
            if (foi == 1) Suna(1f, 0.96f + 0.08f * (float)zar.NextDouble());
            else StartCoroutine(SunaFuga(foi, intins));
            Butonul();
            AratSemnele();
        }

        // all the leaves in the air, one frame on
        void Zboara(float dt)
        {
            if (m_Zbor.Count == 0) return;
            bool gata = true;
            foreach (var z in m_Zbor)
            {
                if (z.asezata) continue;
                z.asteapta -= dt;
                if (z.asteapta < 0f) z.s = Mathf.Min(1f, z.s + Mathf.Min(dt, -z.asteapta) / z.durata);
                if (z.s >= 1f) z.asezata = true;
                else gata = false;
            }
            if (gata)
            {
                Viu(false, m_Foaia * 2);
                Viu(true, m_Foaia * 2 + 1);
                foreach (var z in m_Zbor)
                {
                    z.foaie.gameObject.SetActive(false);
                    Destroy(z.foaie.gameObject);
                }
                m_Zbor.Clear();
                m_Aer.Clear();
                m_Umbra.Pune(m_Aer);
                if (m_Ceruta >= 0) Mergi(m_Ceruta, Mathf.Abs(m_Ceruta - m_Foaia) > 1);
                return;
            }
            // from the last to the first: each is darkened by the one over it
            m_Aer.Clear();
            for (int i = 0; i < m_Zbor.Count; i++)
            {
                var z = m_Zbor[i];
                float s = z.fuga ? 0.8f * z.s + 0.2f * Lin(z.s) : 0.55f * z.s + 0.45f * Lin(z.s);
                if (z.dela > 0f) s = z.dela + (1f - z.dela) * s;
                bool dreapta = z.foaie.Unghi < Mathf.PI / 2f;
                int peste = m_Sens > 0 == dreapta ? i - 1 : i + 1;
                z.foaie.deasupra = peste >= 0 && peste < m_Zbor.Count ? Mathf.Abs(m_Zbor[peste].foaie.Unghi - z.foaie.Unghi) : 9f;
                if (z.colt) Coltul(z.foaie, 1f - Mathf.Clamp01((s - z.dela) / 0.3f));
                z.foaie.Indoaie(z.asezata ? 1f : s);
                if (!z.asezata && z.foaie.Inaltimea > 1f) m_Aer.Add(z.foaie);
            }
            m_Umbra.Pune(m_Aer);
            // the leaf nearest to standing is over all the others; of two lying on one side, the one that came there last (or leaves first)
            int cate = m_Zbor.Count;
            m_Ordine.Clear();
            for (int i = 0; i < cate; i++) m_Ordine.Add(i);
            m_Ordine.Sort((a, b) =>
            {
                float ua = Mathf.Abs(m_Zbor[a].foaie.Unghi - Mathf.PI / 2f), ub = Mathf.Abs(m_Zbor[b].foaie.Unghi - Mathf.PI / 2f);
                if (Mathf.Abs(ua - ub) > 1e-4f) return ub.CompareTo(ua);
                return m_Zbor[a].asezata ? a.CompareTo(b) : b.CompareTo(a);
            });
            for (int i = 0; i < cate; i++)
            {
                var t = m_Zbor[m_Ordine[i]].foaie.transform;
                if (t.GetSiblingIndex() != i) t.SetSiblingIndex(i);
            }
        }

        readonly List<int> m_Ordine = new List<int>();

        // ---------------------------------------------------------------- the corner under the mouse

        const float k_ColtSus = 0.19f;

        // the bend of a corner lifted by a finger (1), or that of a leaf that turns (0)
        static void Coltul(FoaieCarte f, float cat)
        {
            f.intarziere = Mathf.Lerp(0.6f, 0.8f, cat);
            f.colt = Mathf.Lerp(0.16f, 1.5f, cat);
        }

        void LasaColtul()
        {
            if (m_Colt == null) return;
            m_Colt.gameObject.SetActive(false);
            Destroy(m_Colt.gameObject);
            m_Colt = null;
            m_ColtCat = 0f;
            if (m_Zbor.Count == 0) m_Umbra.Pune(new List<FoaieCarte>());
            // the page under the corner is the one it was
            if (m_CareStanga >= 0 || m_CareDreapta >= 0)
            {
                Viu(true, m_Foaia * 2 + 1);
                Viu(false, m_Foaia * 2);
            }
        }

        void RidicaColtul()
        {
            bool sus = m_LaColt && Asezata && !m_Pleaca && m_Foaia + m_ColtSpre >= 0 && m_Foaia + m_ColtSpre < m_Pagini.Foi && Ferestre.Sus == this;
            if (sus && m_Colt == null)
            {
                AseazaPozele();
                int fata = m_ColtSpre > 0 ? m_Foaia * 2 + 1 : m_Foaia * 2 - 1, spate = fata + 1;
                m_Colt = FoaieCarte.Creeaza(m_FoiSus);
                m_Colt.latime = k_Dreapta.width;
                m_Colt.inaltime = k_Dreapta.height;
                m_Colt.cotor = k_Cotor;
                m_Colt.mijloc = k_Dreapta.center.y;
                m_Colt.spre = m_ColtSpre;
                var (pf, ps) = (Poza(fata, false), Poza(spate, false));
                m_Colt.Pune(pf.rt, pf.st, ps.rt, ps.Oglindit, m_MascaDreapta, new Vector4(1f, 1f, 0f, 0f), m_MascaStanga, new Vector4(-1f, 1f, 1f, 0f));
                Coltul(m_Colt, 1f);
                Viu(m_ColtSpre > 0, m_ColtSpre > 0 ? m_Foaia * 2 + 3 : m_Foaia * 2 - 2);
            }
            if (m_Colt == null) return;
            m_ColtCat = Mathf.MoveTowards(m_ColtCat, sus ? 1f : 0f, Pas / 0.28f);
            if (m_ColtCat <= 0f)
            {
                LasaColtul();
                return;
            }
            m_Colt.Indoaie(k_ColtSus * Lin(m_ColtCat));
            m_Umbra.Pune(new List<FoaieCarte> { m_Colt });
        }

        // the page as a whole turns at a click (Act 1's); its outer lower corner lifts under the mouse
        void Zona(int spre)
        {
            var r = spre > 0 ? k_Dreapta : k_Stanga;
            var z = Ui.Imagine(spre > 0 ? "Pagina din dreapta" : "Pagina din stanga", m_Zone, null, Color.clear);
            Ui.Pune(z.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), r.size, r.center);
            var c = Ui.Imagine(spre > 0 ? "Coltul din dreapta" : "Coltul din stanga", m_Zone, null, Color.clear);
            Ui.Pune(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(210f, 210f), new Vector2(r.center.x + spre * (r.width / 2f - 105f), r.yMin + 105f));
            foreach (var g in new[] { z, c })
            {
                var lm = LaMouse.Pe(g.gameObject);
                lm.poate = () => m_Foaia + spre >= 0 && m_Foaia + spre < m_Pagini.Foi;
                lm.clic = () => Intoarce(spre);
            }
            var laColt = LaMouse.Pe(c.gameObject);
            laColt.intra = () =>
            {
                if (m_Colt != null && m_ColtSpre != spre) LasaColtul();
                (m_LaColt, m_ColtSpre) = (true, spre);
            };
            laColt.iese = () => m_LaColt = false;
        }

        // ---------------------------------------------------------------- the bookmarks

        class Semn
        {
            public int pagina, capitol, parte;   // (-1: none)
            public RectTransform rt;
            public Image im;
            public TextMeshProUGUI nume;
            public float scurt, lung, acum;
            public bool peste, aici, catifea;
        }

        readonly List<Semn> m_ToateSemnele = new List<Semn>();

        const float k_SemnDe = 640f;   // their root, under the top page (the paper ends at 677, the cover at 785)

        void Semnele()
        {
            m_Semne.gameObject.AddComponent<CanvasGroup>();
            var t = m_Pagini.text;
            int parti = m_Pagini.parti.Sum(p => p.Count), capitole = m_Pagini.capitole.Count;
            float mare = 58f, gol = 9f, mic = Mathf.Min(47f, (840f - (capitole + 2) * mare - (capitole + 1) * gol) / Mathf.Max(1, parti));
            float y = (mare * (capitole + 2) + gol * (capitole + 1) + mic * parti) / 2f + 14f;
            Semnul(t.cuprins, null, 1, -1, -1, ref y, mare);
            for (int c = 0; c < capitole; c++)
            {
                y -= gol;
                Semnul(t.capitole[c].titlu, null, m_Pagini.capitole[c], c, -1, ref y, mare);
                for (int i = 0; i < m_Pagini.parti[c].Count; i++) Semnul(t.capitole[c].parti[i].titlu, PaginileCartii.Roman(i), m_Pagini.parti[c][i], c, i, ref y, mic);
            }
            y -= gol;
            Semnul(t.hartaScurt, null, m_Pagini.pagini.Count - 1, -1, -1, ref y, mare);
            // the top pages, over the bookmarks' roots
            foreach (var (nume, r) in new[] { ("dreapta", k_Dreapta), ("stanga", k_Stanga) })
            {
                var p = Ui.Imagine("Foaia de sus " + nume, m_Semne, Resources.Load<Sprite>("Cartea/pagina_" + nume));
                p.raycastTarget = false;
                Ui.Pune(p.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), r.size, r.center);
            }
        }

        void Semnul(string nume, string numar, int pagina, int capitol, int parte, ref float y, float inalt)
        {
            bool catifea = parte < 0 && capitol >= 0;
            var im = Ui.Imagine("Semn " + nume, m_Semne, Resources.Load<Sprite>(catifea ? "Cartea/semn_capitol" : "Cartea/semn_parte"));
            im.type = Image.Type.Sliced;
            var s = new Semn { pagina = pagina, capitol = capitol, parte = parte, rt = im.rectTransform, im = im, catifea = catifea };
            const float textDe = 794f - k_SemnDe;   // the words begin past the cover's edge
            if (numar != null)
            {
                var n = Ui.Cerneala(Ui.Text("Numar", im.rectTransform, numar, 21f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Altfel)), 0.05f);
                n.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Pune(n.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(60f, 40f), new Vector2(textDe + 14f, 1f));
            }
            float x = numar != null ? textDe + 44f : textDe - 4f;
            s.nume = Ui.Text("Nume", im.rectTransform, nume, numar != null ? 21f : 23f, catifea ? new Color(0xf0 / 255f, 0xd2 / 255f, 0x84 / 255f) : FonturiActul1.Maro, TextAlignmentOptions.Left, FonturiActul1.GeorgiaBold(m_Altfel));
            if (!catifea) Ui.Cerneala(s.nume, 0.05f);
            s.nume.textWrappingMode = TextWrappingModes.NoWrap;
            float w = s.nume.GetPreferredValues(nume, 1000f, 60f).x;
            Ui.Pune(s.nume.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w + 4f, 40f), new Vector2(x, 1f));
            s.lung = x + w + (catifea ? 40f : 28f);
            s.scurt = numar != null ? textDe + 48f : s.lung;
            s.acum = s.scurt;
            Ui.Pune(im.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(s.acum, inalt + (catifea ? 6f : 4f)), new Vector2(k_SemnDe, y));
            y -= inalt;
            var lm = LaMouse.Pe(im.gameObject);
            lm.intra = () => s.peste = true;
            lm.iese = () => s.peste = false;
            lm.poate = () => m_Deschisa && !m_Pleaca && pagina / 2 != m_Foaia;
            lm.clic = () => LaPagina(pagina);
            m_ToateSemnele.Add(s);
            Semnul(s, 1f);
        }

        // which of them the open leaf is in
        void AratSemnele()
        {
            var a = m_Pagini.pagini[m_Foaia * 2];
            var b = m_Pagini.pagini[m_Foaia * 2 + 1];
            foreach (var s in m_ToateSemnele)
                s.aici = s.capitol < 0 ? s.pagina / 2 == m_Foaia
                       : s.parte < 0 ? a.capitol == s.capitol || b.capitol == s.capitol
                       : a.capitol == s.capitol && a.parti.Contains(s.parte) || b.capitol == s.capitol && b.parti.Contains(s.parte);
        }

        // a part's bookmark shows its number; its title comes out under the mouse. The one the book is open at stands out a little and is lit
        void Semnul(Semn s, float dt)
        {
            float tinta = s.peste ? s.lung : s.scurt + (s.aici ? 12f : 0f);
            s.acum = Mathf.Lerp(s.acum, tinta, 1f - Mathf.Exp(-dt * 14f));
            s.rt.sizeDelta = new Vector2(s.acum, s.rt.sizeDelta.y);
            // (in shade the paper turns brown, not grey)
            var tenta = s.peste || s.aici ? Color.white : s.catifea ? new Color(0.78f, 0.76f, 0.8f) : new Color(0.84f, 0.71f, 0.56f);
            s.im.color = Color.Lerp(s.im.color, tenta, 1f - Mathf.Exp(-dt * 12f));
            if (s.parte >= 0)
            {
                var c = s.nume.color;
                c.a = Mathf.Clamp01((s.acum - s.scurt - 30f) / Mathf.Max(1f, s.lung - s.scurt - 30f) * 1.4f - 0.4f);
                s.nume.color = c;
            }
        }

        // ---------------------------------------------------------------- the button under the book, the sounds, each frame

        void Butonul()
        {
            bool ultima = m_Foaia == m_Pagini.Foi - 1;
            string text = m_Recitire ? "Închide" : ultima ? "Începe povestea" : "Sari peste";
            m_ButonText.text = text;
            float w = m_Recitire || !ultima ? 226f : 316f;
            Ui.Pune(m_Buton, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(w, 86f), new Vector2(0f, 64f));
        }

        void Suna(float tare, float ton)
        {
            if (m_Sunet == null) return;
            if (m_Difuzor == null)
            {
                m_Difuzor = gameObject.AddComponent<AudioSource>();
                m_Difuzor.playOnAwake = false;
            }
            m_Difuzor.pitch = ton;
            m_Difuzor.PlayOneShot(m_Sunet, 0.7f * tare);
        }

        IEnumerator SunaFuga(int foi, float intins)
        {
            int cate = Mathf.Clamp(foi / 2, 2, 5);
            for (int i = 0; i < cate; i++)
            {
                Suna(i == cate - 1 ? 0.9f : 0.5f, 1.3f - 0.3f * i / (cate - 1f));
                yield return new WaitForSecondsRealtime(intins / cate);
            }
        }

        void Update()
        {
            if (m_Pagini == null) return;
            float dt = Pas;
            foreach (var s in m_ToateSemnele) Semnul(s, dt);
            Zboara(dt);
            RidicaColtul();
            if (!m_Deschisa)
            {
                if (!m_Pleaca && Ferestre.Aude(this) && Keyboard.current != null)
                {
                    if (Keyboard.current.escapeKey.wasPressedThisFrame && m_Buton != null) Gata();
                    else if (!Ferestre.PreaDevreme && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame)) m_Grabeste = true;
                }
                return;
            }
            if (m_Zbor.Count == 0 && m_Colt == null)
            {
                AseazaPozele();   // (the window may have changed its size)
                PregatesteVecinele();
            }
            if (m_Pleaca || !Ferestre.Aude(this)) return;
            Taste();
        }

        void Taste()
        {
            m_Rotita -= Time.unscaledDeltaTime;
            m_Ultima = m_Foaia == m_Pagini.Foi - 1 && Asezata ? m_Ultima + Time.unscaledDeltaTime : 0f;
            var m = Mouse.current;
            if (m != null && Mathf.Abs(m.scroll.ReadValue().y) > 0.01f && m_Rotita <= 0f)
            {
                m_Rotita = 0.22f;
                Intoarce(m.scroll.ReadValue().y < 0f ? 1 : -1);
            }
            if (m_Recitire && m != null && m.rightButton.wasPressedThisFrame)
            {
                Gata();
                return;
            }
            var k = Keyboard.current;
            if (k == null) return;
            bool enter = k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
            if (k.escapeKey.wasPressedThisFrame) Gata();
            else if (enter && m_Ultima > 0.8f && !m_Recitire) Gata();
            else if (k.rightArrowKey.wasPressedThisFrame || k.pageDownKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame || enter) Intoarce(1);
            else if (k.leftArrowKey.wasPressedThisFrame || k.pageUpKey.wasPressedThisFrame || k.backspaceKey.wasPressedThisFrame) Intoarce(-1);
            else if (k.homeKey.wasPressedThisFrame) LaPagina(0);
            else if (k.endKey.wasPressedThisFrame) LaPagina(m_Pagini.pagini.Count - 1);
        }
    }
}
