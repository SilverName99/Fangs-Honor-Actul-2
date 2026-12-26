using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The book as a thing one leafs through, as in Act 1: an arrow at each side of it, the same by the keyboard's arrows
    /// (the next of the group, the next mission, the next pages of the journal), 1–4 for its tabs, and a row under it that
    /// tells the keys of the open one. Another person's page and another pair of the journal's come with a leaf that turns
    /// round the fold: its face is the page of before, its back the one that comes, both the real ones, narrowed as it stands.
    /// </summary>
    public partial class CarteaJocului
    {
        const float k_Foaie = 0.5f;   // how long the leaf takes, in seconds (Act 1: 0.75)

        readonly Image[] m_Sageti = new Image[2];   // back, on
        TextMeshProUGUI m_RandTaste;
        RectTransform m_BtnEchipament, m_BtnInchide;
        readonly List<string> m_OrdineaMisiunilor = new List<string>();   // as the list on the left page has them
        string m_MisiuneaDeschisa;
        int m_DinCadrul;

        void FaRasfoitul()
        {
            for (int k = 0; k < 2; k++)
            {
                int pas = k == 0 ? -1 : 1;
                var im = m_Sageti[k] = Ui.Imagine(k == 0 ? "Sageata inapoi" : "Sageata inainte", transform, FonturiActul1.Piesa("ui_hud_buton"));
                Ui.Pune(im.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(66f, 66f), new Vector2(pas * 757f, 26f));
                var sub = Ui.Imagine("Sub mouse", im.rectTransform, FonturiActul1.Piesa("ui_hud_buton_hover"));   // Act 1's glowing one, a little larger
                sub.raycastTarget = false;
                Ui.Umple(sub.rectTransform, -4.5f, -4.5f);
                sub.enabled = false;
                var varf = Ui.Imagine("Varf", im.rectTransform, Pictograme.Mers, new Color(1f, 0.84f, 0.5f));
                varf.raycastTarget = false;
                Ui.Pune(varf.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), new Vector2(pas * -1f, 0f));
                varf.rectTransform.localScale = new Vector3(pas, 1f, 1f);
                im.gameObject.AddComponent<CanvasGroup>();
                var lm = LaMouse.Buton(im.gameObject, 1.05f);
                lm.poate = () => SePoate(pas);
                lm.intra = () => sub.enabled = SePoate(pas);
                lm.iese = () => sub.enabled = false;
                lm.clic = () => { Rasfoieste(pas); sub.enabled = SePoate(pas); };
            }
            m_RandTaste = Ui.Umbra(Ui.Text("Taste", transform, "", 17f, FonturiActul1.Crem, TextAlignmentOptions.Left, FonturiActul1.GeorgiaItalic(m_Tema.font)));
            m_RandTaste.textWrappingMode = TextWrappingModes.NoWrap;
            m_RandTaste.raycastTarget = false;
            Ui.Pune(m_RandTaste.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 0.5f), new Vector2(400f, 26f), new Vector2(-790f, 59f));
            // beside "Închide", Act 1's parchment again: the gear of the one on the page, in its own window
            m_BtnEchipament = PanouMic.Buton(transform, "Echipament", new Vector2(230f, 74f), 26f, m_Tema.font);
            Ui.Pune(m_BtnEchipament, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(230f, 74f), new Vector2(-130f, 22f));
            LaMouse.Pe(m_BtnEchipament.gameObject).clic += () => m_Echipament?.Invoke(m_Ales);   // it closes the book itself, and comes back to it
        }

        // ---------------------------------------------------------------- what the arrows go through

        // where the open page is among those the arrows turn, and how many they are
        (int unde, int cate) Locul()
        {
            if (m_Fila == Noutati.Misiuni) return (m_OrdineaMisiunilor.IndexOf(m_MisiuneaDeschisa), m_OrdineaMisiunilor.Count);
            if (m_Fila == Noutati.Jurnal) return m_EtapaCitita != null ? (EtapeCuPagina().IndexOf(m_EtapaCitita), EtapeCuPagina().Count) : (m_PaginaJurnal, (m_Foi.Count + 1) / 2);
            var l = Oamenii();
            return (l.IndexOf(m_Ales), l.Count);
        }

        List<Etapa.Capitol> EtapeCuPagina() => m_Capitole.Where(e => e.fila != null).ToList();

        bool SePoate(int pas)
        {
            var (u, n) = Locul();
            return u + pas >= 0 && u + pas < n;
        }

        void Rasfoieste(int pas)
        {
            if (!SePoate(pas)) return;
            int la = Locul().unde + pas;
            if (m_Fila == Noutati.Misiuni)
            {
                m_Misiunea = m_OrdineaMisiunilor[la];
                Fila(m_Fila);
            }
            else if (m_Fila != Noutati.Jurnal) ArataOmul(Oamenii()[la]);
            else if (m_EtapaCitita != null)
            {
                m_EtapaCitita = EtapeCuPagina()[la];
                Fila(m_Fila);
            }
            else Intoarce(pas, () => m_PaginaJurnal = la);
        }

        // another one of the group on the open tab
        void ArataOmul(Grupul.Membru m)
        {
            if (m == m_Ales) return;
            var l = Oamenii();
            Intoarce(l.IndexOf(m) > l.IndexOf(m_Ales) ? 1 : -1, () => m_Ales = m);
        }

        // after a page was written: the arrows that lead somewhere, the keys it has, the gear's button on the people's pages
        void ArataRasfoitul()
        {
            for (int k = 0; k < 2; k++)
            {
                bool da = SePoate(k == 0 ? -1 : 1);
                m_Sageti[k].GetComponent<CanvasGroup>().alpha = da ? 1f : 0.28f;   // (it still takes the mouse: one click too many must not close the book)
            }
            string ce = Locul().cate < 2 ? "" : m_Fila == Noutati.Misiuni ? "misiunea" : m_Fila != Noutati.Jurnal ? "omul" : m_EtapaCitita != null ? "etapa" : "paginile";
            m_RandTaste.text = $"1–{k_Semne.Length}: filele{(ce == "" ? "" : $" · săgeți: {ce}")} · Esc: închide";
            bool doua = m_Fila == Noutati.Grup && m_Ales?.fisa != null && m_Echipament != null;
            m_BtnEchipament.gameObject.SetActive(doua);
            m_BtnInchide.anchoredPosition = new Vector2(doua ? 130f : 0f, 22f);   // the two of them, in the middle under the book
        }

        void Tastele()
        {
            var k = Keyboard.current;
            if (k == null || Time.frameCount <= m_DinCadrul + 1 || PanouMic.Deschis != null) return;   // (not the key that opened it)
            for (int i = 0; i < k_Semne.Length; i++)
                if ((k[Key.Digit1 + i].wasPressedThisFrame || k[Key.Numpad1 + i].wasPressedThisFrame) && i != m_Fila)
                {
                    Fila(i);
                    return;
                }
            int pas = k.rightArrowKey.wasPressedThisFrame ? 1 : k.leftArrowKey.wasPressedThisFrame ? -1 : 0;
            if (pas == 0 && m_Fila == Noutati.Misiuni) pas = k.downArrowKey.wasPressedThisFrame ? 1 : k.upArrowKey.wasPressedThisFrame ? -1 : 0;   // (they are a list)
            if (pas != 0) Rasfoieste(pas);
        }

        // ---------------------------------------------------------------- the leaf that turns

        Foaie m_Foaie;
        Sprite m_HartieStanga, m_HartieDreapta;

        // the turning leaf: its face (the page of before) and its back (the one that comes), each on its half of the paper
        class Foaie
        {
            public RectTransform fata, spate, vechi, jumatate;   // jumatate: the half of the new pages that is on the back
            public Image hartieFata, hartieSpate, umbra;
            public CanvasGroup nou;
            public float t, sens;
        }

        // the paper's half: how wide and how tall, and how far under the book's top
        const float k_FoaieLat = 638f, k_FoaieSus = 44f, k_FoaieInalt = 824f;

        /// <summary>Changes what the open tab shows and turns a leaf to it: on (1) or back (-1).</summary>
        void Intoarce(int pas, Action schimba)
        {
            GataFoaia();
            schimba();
            if (m_Tema.cartea == null)
            {
                Fila(m_Fila);
                return;
            }
            var vechi = m_Pagina;
            m_Pagina = Ui.Nou("Pagini", m_Carte);
            Ui.Umple(m_Pagina);
            Fila(m_Fila);
            var (vs, vd) = Jumatatile(vechi);
            var (ns, nd) = Jumatatile(m_Pagina);
            var f = new Foaie { vechi = vechi, jumatate = pas > 0 ? ns : nd, sens = pas };
            f.nou = m_Pagina.gameObject.AddComponent<CanvasGroup>();
            f.nou.blocksRaycasts = false;   // (nothing under the mouse until it lies still)
            f.umbra = Ui.Imagine("Umbra foii", m_Carte, m_Forme.pata, Color.clear);   // what the leaf darkens on the page beside its edge
            f.umbra.raycastTarget = false;
            f.fata = Fata("Fata foii", pas < 0, out f.hartieFata);
            f.spate = Fata("Spatele foii", pas > 0, out f.hartieSpate);
            (pas > 0 ? vd : vs).SetParent(f.fata, false);
            f.jumatate.SetParent(f.spate, false);
            m_Foaie = f;
            MiscaFoaia(0f);
        }

        // one side of the leaf: that half of the book's own paper, narrowed round the fold
        RectTransform Fata(string nume, bool stanga, out Image hartie)
        {
            var r = Ui.Nou(nume, m_Carte);
            Ui.Umple(r);
            r.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            const float lat = k_FoaieLat, sus = k_FoaieSus, inalt = k_FoaieInalt;
            var s = stanga ? m_HartieStanga : m_HartieDreapta;
            if (s == null)
            {
                var c = m_Tema.cartea;
                float k = c.rect.width / k_L;
                s = Sprite.Create(c.texture, new Rect(c.rect.x + (stanga ? k_L / 2f - lat : k_L / 2f) * k, c.rect.y + c.rect.height - (sus + inalt) * k, lat * k, inalt * k),
                                  new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
                if (stanga) m_HartieStanga = s; else m_HartieDreapta = s;
            }
            hartie = Ui.Imagine("Hartie", r, s);
            Ui.Pune(hartie.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, inalt), new Vector2(stanga ? k_L / 2f - lat : k_L / 2f, -sus));
            return r;
        }

        // what is written on the left page and what on the right one, each in a layer of its own
        static (RectTransform stanga, RectTransform dreapta) Jumatatile(RectTransform pagini)
        {
            var toate = pagini.Cast<RectTransform>().ToList();
            var s = Ui.Nou("Stanga", pagini);
            var d = Ui.Nou("Dreapta", pagini);
            Ui.Umple(s);
            Ui.Umple(d);
            foreach (var c in toate)
                if (c.name == "Stanga" || c.name == "Dreapta")   // (come with a leaf before)
                {
                    foreach (var x in c.Cast<RectTransform>().ToList()) x.SetParent(c.name == "Stanga" ? s : d, false);
                    Destroy(c.gameObject);
                }
                else c.SetParent(pagini.InverseTransformPoint(c.TransformPoint(c.rect.center)).x < -1f ? s : d, false);   // (what fills them both is the right page's)
            return (s, d);
        }

        void MiscaFoaia(float dt)
        {
            var f = m_Foaie;
            if (f == null) return;
            f.t += dt / k_Foaie;
            if (f.t >= 1f)
            {
                GataFoaia();
                return;
            }
            float u = Mathf.SmoothStep(0f, 1f, f.t) * Mathf.PI, c = Mathf.Cos(u), s = Mathf.Sin(u);
            bool fata = c > 0f;
            f.fata.gameObject.SetActive(fata);
            f.spate.gameObject.SetActive(!fata);
            var foaie = fata ? f.fata : f.spate;
            foaie.localScale = new Vector3(Mathf.Max(0.002f, Mathf.Abs(c)), 1f + 0.03f * s, 1f);   // (a little nearer to the eye while it stands)
            var umbra = Color.Lerp(Color.white, new Color(0.62f, 0.55f, 0.48f), s * s);
            (fata ? f.hartieFata : f.hartieSpate).color = umbra;
            f.umbra.color = new Color(0f, 0f, 0f, FonturiActul1.Voal(0.75f * s));
            Ui.Pune(f.umbra.rectTransform, Vector2.up, new Vector2(0.5f, 1f), new Vector2(220f * s, k_FoaieInalt), new Vector2(k_L / 2f + f.sens * c * k_FoaieLat, -k_FoaieSus));
        }

        // the leaf lies down: what is on its back goes to its place
        void GataFoaia()
        {
            var f = m_Foaie;
            if (f == null) return;
            m_Foaie = null;
            f.jumatate.SetParent(f.nou.transform, false);
            Destroy(f.nou);
            Destroy(f.vechi.gameObject);
            Destroy(f.umbra.gameObject);
            Destroy(f.fata.gameObject);
            Destroy(f.spate.gameObject);
        }
    }
}
