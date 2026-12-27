using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The start menu (the scene Meniu, made by Tools/unity/MeniuBuilder.cs), as in Act 1 (its stil.css, ".meniu-principal";
    /// asked by the author with a picture of it, 27 December 2026): the parchment sheet over the left 46% with the title on
    /// three rows and six buttons, two to a row: "Continuă", "Joc nou" / "Încarcă joc", "Galerie" / "Opțiuni", "English"; at the
    /// right the closed book, on Act 2's table. "Continuă" takes up the journey last saved, "Încarcă joc" any of them; without
    /// one, both are dimmed. "Joc nou" begins another beside them: the sheet goes away, the book comes to the middle and opens
    /// (<see cref="Cronica"/>), then the opening films, if they are there (<see cref="FilmeInceput"/>), then the game. The way out of the
    /// game is in the options.
    /// </summary>
    public class MeniuPornire : MonoBehaviour
    {
        public TemaInterfata tema;

        [Tooltip("Rândul al treilea al titlului (propus de Claude, de verificat de autor).")]
        public string subtitlu = "Drumul spre Altaris";

        [Tooltip("Muzica meniului din Actul 1.")]
        public AudioClip muzica;
        [Range(0f, 1f)] public float volumMuzica = 0.6f;

        [Tooltip("Foaia care se întoarce, în carte.")]
        public AudioClip pagina;

        [Tooltip("Fețele grupului, pentru „Încarcă joc” (Assets/Art/Interfata/Fete).")]
        public Sprite[] fete;

        const float k_Foaie = 883f;   // the sheet: 46% of 1920

        RectTransform m_Panza, m_Scena, m_Foaie;
        CanvasGroup m_FoaieVizibila;
        Cronica m_Cartea;
        AudioSource m_Muzica;
        TextMeshProUGUI m_Vorba;
        Coroutine m_VorbaTrece;
        bool m_Pleaca;
        RectTransform m_Continua, m_Incarca;
        Salvare.Antet m_Calatoria;   // the journey that "Continuă" takes up (null = none can be read)
        string m_Sarite;             // why the last save was passed over (null = it was not)

        TMP_FontAsset Altfel => tema != null ? tema.FontTitlu : null;

        void Awake()
        {
            var go = new GameObject("Meniul de pornire", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 50;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920f, 1080f);
            sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;   // the whole picture on any screen, as in the village
            go.AddComponent<GraphicRaycaster>();
            m_Panza = (RectTransform)go.transform;

            // the 1920 × 1080 stage: the table's map and sword are painted round the sheet and the book, so all move together
            m_Scena = Ui.Nou("Scena", m_Panza);
            Ui.Pune(m_Scena, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1920f, 1080f), Vector2.zero);
            var masa = Ui.Imagine("Masa", m_Scena, FonturiActul1.Piesa("ui_meniu_masa"));
            masa.raycastTarget = false;
            Ui.Umple(masa.rectTransform);
            m_Cartea = Cronica.Creeaza(m_Scena, Altfel, pagina);

            var foaie = Ui.Imagine("Foaia", m_Scena, FonturiActul1.Piesa("ui_meniu_principal_panou"));
            foaie.raycastTarget = false;
            m_Foaie = foaie.rectTransform;
            m_FoaieVizibila = foaie.gameObject.AddComponent<CanvasGroup>();
            Ui.Pune(m_Foaie, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(k_Foaie, 1080f), Vector2.zero);
            Titlul(m_Foaie);

            if (muzica != null)
            {
                m_Muzica = gameObject.AddComponent<AudioSource>();
                m_Muzica.clip = muzica;
                m_Muzica.loop = true;
                m_Muzica.playOnAwake = false;
                m_Muzica.volume = 0f;
                m_Muzica.Play();
            }
            StartCoroutine(Apare());
        }

        // the buttons are made only now: at Awake it is not yet settled where this Play keeps its saves (Salvare.AlegeDosarul)
        void Start()
        {
            m_Continua = Butonul("Continuă", 0, 0, Continua);
            Butonul("Joc nou", 1, 0, JocNou);
            m_Incarca = Butonul("Încarcă joc", 0, 1, () => IncarcaJoc.Arata(m_Panza, tema, Altfel, Fata, a => Pleaca(() => Reia(a)), Calatoriile));
            Butonul("Galerie", 1, 1, () => Galeria.Arata(m_Panza, Altfel, Reciteste));
            Butonul("Opțiuni", 0, 2, () => MeniulJocului.ArataOptiunile(m_Panza, Altfel));
            Butonul("English", 1, 2, () => Vorba("Traducerea vine la sfârșit."));
            m_Vorba = Ui.Cerneala(Ui.Text("Vorba", m_Foaie, "", 24f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaItalic(Altfel)), 0.1f);
            m_Vorba.alpha = 0f;
            Ui.Pune(m_Vorba.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(620f, 60f), new Vector2(0f, -906f));
            Calatoriile();
        }

        // what the saves say now: without a journey "Continuă" and "Încarcă joc" have nothing to open
        void Calatoriile()
        {
            m_Calatoria = Salvare.CeaMaiNoua(out m_Sarite);
            foreach (var b in new[] { m_Continua, m_Incarca })
            {
                var g = b.GetComponent<CanvasGroup>();
                if (g == null) g = b.gameObject.AddComponent<CanvasGroup>();
                g.alpha = m_Calatoria != null ? 1f : 0.45f;
                g.blocksRaycasts = m_Calatoria != null;
            }
        }

        Sprite Fata(string cine)
        {
            string nume = cine.Split(' ')[^1];   // ("Fratele Elian")
            return fete != null ? System.Array.Find(fete, s => s != null && s.name == nume) : null;
        }

        // "Continuă". When the last save had to be passed over, the older one is taken up only after this is said
        void Continua()
        {
            if (m_Sarite == null) Pleaca(() => Reia(null));
            else PanouMic.Arata(m_Panza, Altfel, "Continuă", $"Ultima salvare {m_Sarite}.\nContinui de la cea dinainte:\n{m_Calatoria.UndeSiCand(true)}.", false,
                    ("Continuă", () => Pleaca(() => Reia(null))),
                    ("Renunță", null));
        }

        static void Reia(Salvare.Antet care)
        {
            if (!Joc.Continua(care)) Joc.LaMeniu();   // (the files are gone since the menu opened: the menu again, as it is now)
        }

        // ---------------------------------------------------------------- the book

        void JocNou()
        {
            StartCoroutine(FoaiaPleaca(true));
            m_Cartea.Porneste(false, () => StartCoroutine(SpreJoc()));
        }

        // the black over the book, the films if there are any, the game
        IEnumerator SpreJoc()
        {
            m_Pleaca = true;
            var negru = Ui.Imagine("Negru", m_Panza, null, Color.clear);
            Ui.Umple(negru.rectTransform, -20f, -20f);
            for (float a = 0f; a < 1f; a += Mathf.Min(Time.unscaledDeltaTime, 0.05f) / 0.8f)
            {
                negru.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }
            negru.color = Color.black;
            yield return null;
            m_Cartea.gameObject.SetActive(false);
            FilmeInceput.Arata(m_Panza, Altfel, Joc.JocNou);
        }

        // read again, from the gallery: then everything comes back to its place
        void Reciteste()
        {
            StartCoroutine(FoaiaPleaca(true));
            m_Cartea.Porneste(true, () => StartCoroutine(FoaiaPleaca(false)));
        }

        // the sheet goes out to the left (Act 1's 0.6 seconds), or comes back
        IEnumerator FoaiaPleaca(bool pleaca)
        {
            m_FoaieVizibila.blocksRaycasts = !pleaca;
            for (float t = 0f; ; t = Mathf.Min(1f, t + Mathf.Min(Time.unscaledDeltaTime, 0.05f) / 0.6f))
            {
                float s = t * t * (3f - 2f * t);
                if (!pleaca) s = 1f - s;
                m_FoaieVizibila.alpha = 1f - s;
                m_Foaie.anchoredPosition = new Vector2(-70f * s, 0f);
                if (t >= 1f) yield break;
                yield return null;
            }
        }

        // ----------------------------------------------------------------

        void Update()
        {
            if (m_Muzica != null) m_Muzica.volume = Mathf.MoveTowards(m_Muzica.volume, m_Pleaca ? 0f : volumMuzica, Time.unscaledDeltaTime * (m_Pleaca ? 1.2f : 0.4f));
        }

        IEnumerator Apare()
        {
            var negru = Ui.Imagine("Negru la inceput", m_Panza, null, Color.black);
            negru.raycastTarget = false;
            Ui.Umple(negru.rectTransform, -20f, -20f);
            for (float a = 1f; a > 0f; a -= Mathf.Min(Time.unscaledDeltaTime, 0.05f) / 0.7f)
            {
                negru.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }
            Destroy(negru.gameObject);
        }

        void Pleaca(System.Action apoi)
        {
            if (m_Pleaca) return;
            m_Pleaca = true;
            Joc.PrinNegru(m_Panza, apoi, nimic: () => m_Pleaca = false);
        }

        // a line under the buttons that goes out by itself
        void Vorba(string text)
        {
            if (m_VorbaTrece != null) StopCoroutine(m_VorbaTrece);
            m_VorbaTrece = StartCoroutine(Trece());
            IEnumerator Trece()
            {
                m_Vorba.text = text;
                for (float t = 0f; t < 3.2f; t += Time.unscaledDeltaTime)
                {
                    m_Vorba.alpha = Mathf.Clamp01(Mathf.Min(t / 0.25f, (3.2f - t) / 0.7f));
                    yield return null;
                }
                m_Vorba.alpha = 0f;
            }
        }

        void Titlul(RectTransform foaie)
        {
            var sus = new Vector2(0.5f, 1f);
            var mij = new Vector2(0.5f, 0.5f);
            // the two rows that stay are pictures, drawn from Act 1's font and weight (Surse/Revizie25dec/meniu.py)
            var joc = Ui.Imagine("Fangs&Honor", foaie, FonturiActul1.Piesa("ui_meniu_titlu_joc"));
            joc.raycastTarget = false;
            Ui.Pune(joc.rectTransform, sus, mij, new Vector2(460f, 97.8f), new Vector2(5f, k_JocY));
            var act = Ui.Imagine("Actul II", foaie, FonturiActul1.Piesa("ui_meniu_titlu_act"));
            act.raycastTarget = false;
            Ui.Pune(act.rectTransform, sus, mij, new Vector2(463.5f, 27f), new Vector2(0f, k_ActY));

            // the subtitle is written, so the author can change it: Dancing Script 56, Act 1's gold with its dark brown edge
            // under it (#4f3409) and, behind it, a soft brown shadow, as in the author's picture
            Subtitlul(foaie, "Umbra subtitlului", new Color(60f / 255f, 35f / 255f, 8f / 255f, 0.6f), 0f, 0.7f, 1f);
            Subtitlul(foaie, "Subtitlu", new Color(0x4f / 255f, 0x30 / 255f, 0x09 / 255f), -0.42f, 0.12f, 0.08f);
        }

        // where Act 1 has them with six buttons on the sheet (measured on the author's picture)
        const float k_JocY = -154f, k_ActY = -330f, k_SubtitluY = -381f, k_ButoaneY = -443f;

        void Subtitlul(RectTransform foaie, string nume, Color contur, float jos, float gros, float moale)
        {
            var t = Ui.Text(nume, foaie, subtitlu, 57f, new Color(0xec / 255f, 0xc9 / 255f, 0x6a / 255f), TextAlignmentOptions.Center, FonturiActul1.Dancing);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(700f, 90f), new Vector2(0f, k_SubtitluY));
            var m = t.fontMaterial;   // its own copy: the book's titles keep theirs
            m.EnableKeyword("UNDERLAY_ON");
            m.SetColor("_UnderlayColor", contur);
            m.SetFloat("_UnderlayOffsetX", 0f);
            m.SetFloat("_UnderlayOffsetY", jos);
            m.SetFloat("_FaceDilate", 0.04f);   // Act 1's weight is 600, between the font's own and the bold
            m.SetFloat("_UnderlayDilate", gros);
            m.SetFloat("_UnderlaySoftness", moale);
            t.UpdateMeshPadding();
        }

        RectTransform Butonul(string text, int coloana, int rand, System.Action clic)
        {
            var marime = new Vector2(310f, 124.4f);
            var b = PanouMic.Buton(m_Foaie, text, marime, 27f, Altfel);
            Ui.Pune(b, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), marime, new Vector2(coloana == 0 ? -168f : 168f, k_ButoaneY - rand * 146.4f));
            LaMouse.Pe(b.gameObject).clic += () => { if (!m_Pleaca && Ferestre.LumeaAude) clic(); };
            return b;
        }
    }
}
