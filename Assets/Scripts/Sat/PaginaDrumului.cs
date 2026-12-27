using System.Collections.Generic;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The page of a stage (accepted by the author, 23 December 2026; the study's A3): where a way ends that had a night in
    /// the camp or a fight, Act 1's book opens over the darkened map, written by hand as its other pages. On the left the
    /// place: its name, its painting, what is written about it, the date. On the right the way there, in a few rows
    /// (<see cref="Etapa"/>): what opened in green, the convoy in red. Under the book, what can be done now: the first
    /// button by Enter, the last by Esc. The hour, the rations and the coins stay in sight round it.
    /// </summary>
    public class PaginaDrumului : MonoBehaviour
    {
        // the book on the 1920 × 1080 stage, beside the group's plates at the top left: as near the middle as the pinned note lets it
        const float k_Lat = 1310f, k_Inalt = 757f, k_Dreapta = 4f, k_Sus = 212f;
        // the two columns on it, from its top left corner
        const float k_Stanga = 134f, k_LatStanga = 478f, k_Drum = 706f, k_LatDrum = 478f, k_SusScris = 58f, k_JosScris = 686f;
        const float k_Buton = 60f, k_SubCarte = 12f;
        const float k_Litera = 30f, k_LiteraMin = 20f;   // the handwriting's size: as large as the page has room

        /// <summary>A page is on the screen: the map waits, as at an event (<see cref="PanouEveniment.Deschis"/>).</summary>
        public static bool Deschisa => Ferestre.Deschisa<PaginaDrumului>();

        /// <summary>The button pressed, by its number (-1 = none yet).</summary>
        public int Ales { get; private set; } = -1;

        TemaInterfata m_Tema;
        CanvasGroup m_Grup;
        Image m_Voal;
        int m_Butoane;

        static Color Cerneala => FonturiActul1.Maro;

        /// <summary>Shows it. <paramref name="nota"/>: a line more under what is written about the place (null = none).
        /// <paramref name="butoane"/>: one, two or three; the first is the way on, the last the one that stays.</summary>
        public static PaginaDrumului Arata(RectTransform panza, TemaInterfata tema, Sprite imagine, string nume, string text, string nota, string data,
                                           Etapa.Fila fila, params string[] butoane)
        {
            // over everything, unseen: neither the map nor the interface takes a click until it is read
            var fond = Ui.Imagine("Pagina drumului", panza, null, new Color(0f, 0f, 0f, 0.004f));
            Ui.Umple(fond.rectTransform);
            foreach (var r in panza.GetComponentsInChildren<ReplicileGrupului>()) r.Taci();
            Etapa.Tine(fila, imagine != null ? imagine.name : null, nume, text, nota, data);   // (the journal shows it again)
            var p = fond.gameObject.AddComponent<PaginaDrumului>();
            p.m_Tema = tema;
            p.m_Butoane = butoane.Length;
            p.m_Voal = CasetaDialog.Voal(p, 0.62f);
            p.m_Grup = fond.gameObject.AddComponent<CanvasGroup>();
            p.m_Grup.alpha = 0f;
            var carte = p.Cartea();
            p.Locul(carte, imagine, nume, text, nota, data);
            p.Drumul(carte, fila);
            p.Butoanele(butoane);
            return p;
        }

        /// <summary>The same two columns on the pages of a book that is open already (the journal's "Pagina etapei ›"), with no
        /// veil and no buttons; <paramref name="pagini"/>: as large as this book, k_Lat × k_Inalt.</summary>
        public static void InCarte(RectTransform pagini, TemaInterfata tema, Etapa.Capitol e)
        {
            var g = new GameObject("Pagina drumului");
            g.SetActive(false);   // (only its hand is lent: it never opens)
            var p = g.AddComponent<PaginaDrumului>();
            p.m_Tema = tema;
            p.Locul(pagini, string.IsNullOrEmpty(e.imagine) ? null : Resources.Load<Sprite>("Locuri/" + e.imagine), e.nume ?? e.la, e.text ?? "", e.nota, e.data ?? "");
            e.fila.randuri.RemoveAll(r => r.fel == Etapa.Fel.Han);   // (said for the evening of the arrival, not a thing of the road)
            p.Drumul(pagini, e.fila);
            Destroy(g);
        }

        public static Vector2 Marimea => new Vector2(k_Lat, k_Inalt);

        void OnEnable()
        {
            Ferestre.Deschide(this, Ferestre.Fel.Pagina);
            if (m_Voal != null) m_Voal.gameObject.SetActive(true);
        }

        void OnDisable()
        {
            Ferestre.Inchide(this);
            if (m_Voal != null) m_Voal.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (m_Voal != null) Destroy(m_Voal.gameObject);
        }

        // ---------------------------------------------------------------- the book

        // The open book, a little wider than it is painted, for the two columns: each half is cut in three and only the
        // plain paper in its middle gets wider; the cover, the leaves' edges and the fold keep their shape
        RectTransform Cartea()
        {
            var rt = Ui.Nou("Cartea", transform);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), new Vector2(k_Lat, k_Inalt), new Vector2(k_Dreapta, 540f - k_Sus));
            var s = m_Tema.cartea;
            for (int i = 0; i < 2; i++)
            {
                var j = Ui.Imagine("Jumatate", rt, s == null ? null : Jumatatea(s, i == 0), s != null ? Color.white : new Color(0.93f, 0.8f, 0.57f));
                j.type = Image.Type.Sliced;
                if (s != null) j.pixelsPerUnitMultiplier = s.rect.height / k_Inalt;
                Ui.Pune(j.rectTransform, Vector2.up, Vector2.up, new Vector2(k_Lat / 2f, k_Inalt), new Vector2(i * k_Lat / 2f, 0f));
            }
            return rt;
        }

        static Sprite Jumatatea(Sprite s, bool stanga)
        {
            const float coperta = 150f, cotor = 140f;
            float w = Mathf.Floor(s.rect.width / 2f);
            return Sprite.Create(s.texture, new Rect(s.rect.x + (stanga ? 0f : w), s.rect.y, stanga ? w : s.rect.width - w, s.rect.height), new Vector2(0.5f, 0.5f), 100f,
                                 0, SpriteMeshType.FullRect, stanga ? new Vector4(coperta, 0f, cotor, 0f) : new Vector4(cotor, 0f, coperta, 0f));
        }

        // a text by hand, at (x, y) from the book's top left corner: Dancing Script for the titles, Caveat for the rest
        TextMeshProUGUI Scris(Transform p, string nume, string s, float marime, Color c, bool titlu, float x, float y, float w, float h, float linie = 1.22f)
        {
            var font = titlu ? FonturiActul1.Dancing : FonturiActul1.Caveat;
            var t = Ui.Text(nume, p, Pergament.Legat(s), marime, c, TextAlignmentOptions.TopLeft, font != null ? font : m_Tema.font);
            t.richText = true;
            if (titlu) t.fontStyle = FontStyles.Bold;
            else Ui.Cerneala(t, 0.1f);
            var fi = t.font != null ? t.font.faceInfo : default;
            t.lineSpacing = (linie - (fi.pointSize > 0 ? fi.lineHeight / fi.pointSize : 1.2f)) * 100f;   // a line's height, in letters
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            return t;
        }

        // a title on one line, as large as it can be; one too long even in small letters gives its place to the short one
        // (null = it goes on two)
        float Titlul(Transform carte, string s, string scurt, float x, float y, float w)
        {
            var t = Scris(carte, "Titlu", s, 54f, Cerneala, true, x, y, w, 66f, 1.05f);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            bool Incape()
            {
                for (t.fontSize = 54f; t.fontSize > 40f && t.GetPreferredValues(t.text, 5000f, 200f).x > w; ) t.fontSize -= 1f;
                return t.GetPreferredValues(t.text, 5000f, 200f).x <= w;
            }
            if (!Incape() && scurt != null) t.text = Pergament.Legat(scurt);
            if (!Incape()) t.textWrappingMode = TextWrappingModes.Normal;
            float h = t.GetPreferredValues(t.text, w, 500f).y;
            t.rectTransform.sizeDelta = new Vector2(w, h);
            return y + h;
        }

        // ---------------------------------------------------------------- the left page: the place

        void Locul(RectTransform carte, Sprite imagine, string nume, string text, string nota, string data)
        {
            float y = Titlul(carte, nume, null, k_Stanga, k_SusScris, k_LatStanga) + 10f;
            if (imagine != null)
            {
                float h = Mathf.Round(k_LatStanga * imagine.rect.height / imagine.rect.width);
                var im = Ui.Imagine("Imagine", carte, imagine);
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(k_LatStanga - 8f, h - 8f), new Vector2(k_Stanga + 4f, -y - 4f));
                // the thin gold frame of the book's pictures
                var rama = Ui.Imagine("Rama", carte, m_Tema.ramaAbilitate != null ? m_Tema.ramaAbilitate : Pergament.Forme.chenar);
                rama.type = Image.Type.Sliced;
                rama.pixelsPerUnitMultiplier = 4f;
                rama.raycastTarget = false;
                Ui.Pune(rama.rectTransform, Vector2.up, Vector2.up, new Vector2(k_LatStanga, h), new Vector2(k_Stanga, -y));
                y += h + 14f;
            }
            const float hData = 34f;
            var d = Scris(carte, "Data", data, 27f, Pergament.MaroStins, false, k_Stanga, k_JosScris - hData, k_LatStanga, hData);
            d.alignment = TextAlignmentOptions.BottomLeft;
            var t = Scris(carte, "Text", text + (nota != null ? $"\n{Pergament.In(Pergament.MaroStins, nota)}" : ""), k_Litera, Cerneala, false, k_Stanga, y, k_LatStanga, 10f);
            float loc = k_JosScris - hData - 8f - y;
            while (t.fontSize > k_LiteraMin && t.GetPreferredValues(t.text, k_LatStanga, 2000f).y > loc) t.fontSize -= 0.5f;
            t.rectTransform.sizeDelta = new Vector2(k_LatStanga, loc);
        }

        // ---------------------------------------------------------------- the right page: the way there

        void Drumul(RectTransform carte, Etapa.Fila fila)
        {
            float y = Titlul(carte, fila.titlu, fila.scurt, k_Drum, k_SusScris, k_LatDrum) + 6f;
            Pergament.Linie(carte, k_Drum, y, k_LatDrum, 2f, 0.4f);
            y += 16f;
            const float semn = 34f, x = 48f, w = k_LatDrum - x;
            float loc = k_JosScris - y, spatiu = 12f;
            var texte = new List<TextMeshProUGUI>();
            foreach (var (fel, text) in fila.randuri)
                texte.Add(Scris(carte, "Rand", text, k_Litera, CuloareaRandului(fel, text), false, k_Drum + x, 0f, w, 10f));
            // the letters as large as they all fit
            float Inaltimea()
            {
                float h = -spatiu;
                foreach (var t in texte) h += Mathf.Max(semn, t.GetPreferredValues(t.text, w, 2000f).y) + spatiu;
                return h;
            }
            for (float m = k_Litera; Inaltimea() > loc && m > k_LiteraMin; )
            {
                m -= 0.5f;
                spatiu = Mathf.Lerp(6f, 12f, (m - k_LiteraMin) / (k_Litera - k_LiteraMin));
                foreach (var t in texte) t.fontSize = m;
            }
            for (int i = 0; i < texte.Count; i++)
            {
                var t = texte[i];
                float h = t.GetPreferredValues(t.text, w, 2000f).y, rand = Mathf.Max(semn, h);
                // (one line stands in the middle of its picture)
                t.rectTransform.sizeDelta = new Vector2(w, h);
                t.rectTransform.anchoredPosition = new Vector2(k_Drum + x, -y - (rand - h) * 0.5f);
                Semnul(carte, fila.randuri[i].fel, y + Mathf.Min(rand, t.fontSize * 1.22f) * 0.5f, semn);
                y += rand + spatiu;
            }
        }

        // the convoy's days in red only from its fourth step on, as on its plate: with time enough it is a row as the others
        static Color CuloareaRandului(Etapa.Fel fel, string text) => fel == Etapa.Fel.Deschis ? Pergament.Verde
            : fel == Etapa.Fel.Convoi && !(int.TryParse(System.Text.RegularExpressions.Regex.Match(text, @"\d+").Value, out int zile) && Convoiul.Treapta(zile) < 3) ? Pergament.Rosu : Cerneala;

        // the picture before a row, its middle at yMijloc
        void Semnul(RectTransform carte, Etapa.Fel fel, float yMijloc, float d)
        {
            var (s, c, k) = fel switch
            {
                Etapa.Fel.Drum => (m_Tema.iconCort, Color.white, 1f),
                Etapa.Fel.Lupte => (Pictograme.Sabii, Cerneala, 0.72f),
                Etapa.Fel.Deschis => (Pictograme.Steag, Pergament.Verde, 0.72f),
                Etapa.Fel.Ratii => (m_Tema.iconRatii, Color.white, 1f),
                Etapa.Fel.Monede => (m_Tema.iconMonede, Color.white, 1f),
                Etapa.Fel.Convoi => (m_Tema.iconConvoi, Color.white, 1f),
                Etapa.Fel.Cuvant => (Calatoria.IconiteTabara.TryGetValue("VorbaBuna", out var maini) && maini != null ? maini : m_Tema.diamant, Color.white, 1f),   // (the camp's pictures come with the map: the journal may be read before it)
                Etapa.Fel.Incredere => (m_Tema.diamant, Color.white, 0.8f),   // (as in the book)
                Etapa.Fel.Han => (Pictograme.Pat, Cerneala, 0.8f),
                _ => (Pictograme.Casa, Cerneala, 0.72f),
            };
            if (s == null) return;
            var im = Ui.Imagine("Semn", carte, s, c);
            im.preserveAspect = true;
            im.raycastTarget = false;
            Ui.Pune(im.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(d * k, d * k), new Vector2(k_Drum + d * 0.5f, -yMijloc));
        }

        // ---------------------------------------------------------------- what can be done now

        void Butoanele(string[] butoane)
        {
            const float lat = 296f, intre = 24f;
            float x = k_Dreapta - (butoane.Length - 1) * (lat + intre) / 2f, y = 540f - k_Sus - k_Inalt - k_SubCarte;
            var mijloc = new Vector2(0.5f, 0.5f);
            for (int i = 0; i < butoane.Length; i++)
            {
                int care = i;
                // the way on, on the leather strap; staying, on the parchment
                var b = Benzi.Buton(i == 0 ? Benzi.Fel.Fapta : Benzi.Fel.Alegere, transform, m_Tema, butoane[i], () => Alege(care), litera: 22f, literaMin: 16f, nume: "Buton");
                float xb = x + i * (lat + intre);
                Ui.Pune(b.rt, mijloc, new Vector2(0.5f, 1f), new Vector2(lat, k_Buton), new Vector2(xb, y));
                // its key, under it
                string tasta = i == 0 ? "Enter" : i == butoane.Length - 1 ? "Esc" : null;
                if (tasta == null) continue;
                var t = Ui.Umbra(Ui.Text("Tasta", transform, tasta, 15f, CasetaDialog.Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaItalic(m_Tema.font)));
                t.raycastTarget = false;
                Ui.Pune(t.rectTransform, mijloc, new Vector2(0.5f, 1f), new Vector2(lat, 20f), new Vector2(xb, y - k_Buton + 1f));
            }
        }

        void Alege(int care)
        {
            if (Ales < 0) Ales = care;
        }

        void Update()
        {
            m_Grup.alpha = Mathf.MoveTowards(m_Grup.alpha, 1f, Time.unscaledDeltaTime / 0.35f);
            // (it comes by itself: not even Esc is heard before it is seen)
            var k = Keyboard.current;
            if (k == null || Ales >= 0 || !Ferestre.Aude(this) || Ferestre.PreaDevreme) return;
            if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) Alege(0);
            else if (Ferestre.Inapoi(this)) Alege(m_Butoane - 1);
        }
    }
}
