using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The start menu (the scene Meniu, made by Tools/unity/MeniuBuilder.cs), laid out as Act 1's (its stil.css,
    /// ".meniu-principal"): the prologue's table (with the sector's map and a sheathed sword on it), the closed book at
    /// the right, the parchment sheet over the left 46% with the title on three rows, and the parchment buttons:
    /// "Continuă" first, only when there is a journey to go on with, as in Act 1, and under it where and when it was left;
    /// then "Joc nou", which asks before it takes that journey's place, "Opțiuni", "Ieșire".
    /// </summary>
    public class MeniuPornire : MonoBehaviour
    {
        public TemaInterfata tema;

        [Tooltip("Rândul al treilea al titlului (propus de Claude, de verificat de autor).")]
        public string subtitlu = "Drumul spre Altaris";

        [Tooltip("Muzica meniului din Actul 1.")]
        public AudioClip muzica;
        [Range(0f, 1f)] public float volumMuzica = 0.6f;

        const float k_Foaie = 883f;   // the sheet: 46% of 1920

        RectTransform m_Panza, m_Foaie;
        AudioSource m_Muzica;
        bool m_Pleaca;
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
            var scena = Ui.Nou("Scena", m_Panza);
            Ui.Pune(scena, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1920f, 1080f), Vector2.zero);
            var masa = Ui.Imagine("Masa", scena, FonturiActul1.Piesa("ui_meniu_masa"));
            masa.raycastTarget = false;
            Ui.Umple(masa.rectTransform);
            Cartea(scena);

            var foaie = Ui.Imagine("Foaia", scena, FonturiActul1.Piesa("ui_meniu_principal_panou"));
            foaie.raycastTarget = false;
            m_Foaie = foaie.rectTransform;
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
            m_Calatoria = Salvare.CeaMaiNoua(out m_Sarite);
            float sus = -519f;
            if (m_Calatoria != null)
            {
                Butonul("Continuă", 0f, sus, Continua);
                Scris(m_Calatoria.UndeSiCand() + (Salvare.AltaCalatorie is string alta ? $" ({alta})" : ""), sus - 146f);
                sus -= 178f;
            }
            Butonul("Joc nou", -168f, sus, JocNou);
            Butonul("Opțiuni", 168f, sus, () => MeniulJocului.ArataOptiunile(m_Panza, Altfel));
            Butonul("Ieșire", 0f, sus - 146f, () => Pleaca(Joc.Iesire));
            if (m_Calatoria == null && m_Sarite != null) Scris($"Ultima salvare {m_Sarite}.", sus - 294f);
        }

        // "Continuă". When the last save had to be passed over, the older one is taken up only after this is said
        void Continua()
        {
            if (m_Sarite == null) Pleaca(Reia);
            else PanouMic.Arata(m_Panza, Altfel, "Continuă", $"Ultima salvare {m_Sarite}.\nContinui de la cea dinainte:\n{m_Calatoria.UndeSiCand(true)}.", false,
                    ("Continuă", () => Pleaca(Reia)),
                    ("Renunță", null));
        }

        static void Reia()
        {
            if (!Joc.Continua()) Joc.LaMeniu();   // (the files are gone since the menu opened: the menu again, as it is now)
        }

        // "Joc nou": asked first when there is a journey, as in Act 1
        void JocNou()
        {
            if (m_Calatoria == null && m_Sarite == null) Pleaca(Joc.JocNou);
            else PanouMic.Arata(m_Panza, Altfel, "Joc nou", "Începi un joc nou?\nCălătoria de acum se pierde" + (m_Calatoria != null ? $":\n{m_Calatoria.UndeSiCand(true)}." : "."), false,
                    ("Joc nou", () => Pleaca(Joc.JocNou)),
                    ("Renunță", null));
        }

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

        // the closed book, at 0.72 of its size, its middle at (1402, 534), with a soft shadow made of a few faint copies
        static void Cartea(RectTransform scena)
        {
            var coperta = FonturiActul1.Piesa("ui_prolog_coperta");
            var marime = new Vector2(870f, 1086f) * 0.72f;
            var mijloc = new Vector2(1402f, -534f);
            for (int i = 5; i >= 0; i--)
            {
                var u = Ui.Imagine("Umbra", scena, coperta, new Color(0f, 0f, 0f, i < 5 ? 0.16f : 0.1f));
                u.raycastTarget = false;
                Ui.Pune(u.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), marime + Vector2.one * (i * 9f - 12f), mijloc + new Vector2(10f, -16f));
            }
            var c = Ui.Imagine("Cartea", scena, coperta);
            c.raycastTarget = false;
            Ui.Pune(c.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), marime, mijloc);
        }

        void Titlul(RectTransform foaie)
        {
            var sus = new Vector2(0.5f, 1f);
            var mij = new Vector2(0.5f, 0.5f);
            // the two rows that stay are pictures, drawn from Act 1's font and weight (Surse/Revizie25dec/meniu.py)
            var joc = Ui.Imagine("Fangs&Honor", foaie, FonturiActul1.Piesa("ui_meniu_titlu_joc"));
            joc.raycastTarget = false;
            Ui.Pune(joc.rectTransform, sus, mij, new Vector2(468f, 99.5f), new Vector2(0f, -142f));
            var act = Ui.Imagine("Actul II", foaie, FonturiActul1.Piesa("ui_meniu_titlu_act"));
            act.raycastTarget = false;
            Ui.Pune(act.rectTransform, sus, mij, new Vector2(463.5f, 27f), new Vector2(0f, -406f));

            // the subtitle is written, so the author can change it: Dancing Script 56, Act 1's gold with its dark brown edge
            // (#4f3409) and, behind it, the soft brown shadow. A nearly black edge round the gold looked greenish
            Subtitlul(foaie, "Umbra subtitlului", new Color(60f / 255f, 35f / 255f, 8f / 255f, 0.75f), 0f, 1f, 1f);
            Subtitlul(foaie, "Subtitlu", new Color(0x4f / 255f, 0x2f / 255f, 0x09 / 255f), -0.3f, 0.55f, 0.15f);
        }

        void Subtitlul(RectTransform foaie, string nume, Color contur, float jos, float gros, float moale)
        {
            var t = Ui.Text(nume, foaie, subtitlu, 57f, new Color(0xec / 255f, 0xc9 / 255f, 0x6a / 255f), TextAlignmentOptions.Center, FonturiActul1.Dancing);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(700f, 90f), new Vector2(0f, -454f));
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

        void Butonul(string text, float x, float y, System.Action clic)
        {
            var marime = new Vector2(310f, 124.4f);
            var b = PanouMic.Buton(m_Foaie, text, marime, 27f, Altfel);
            Ui.Pune(b, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), marime, new Vector2(x, y));
            LaMouse.Pe(b.gameObject).clic += () => { if (!m_Pleaca && MeniulJocului.Deschis == null && PanouMic.Deschis == null) clic(); };
        }

        // a line in brown ink on the sheet, its middle at y
        void Scris(string text, float y)
        {
            var t = Ui.Text("Salvarea", m_Foaie, text, 23f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.Georgia(Altfel));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(700f, 40f), new Vector2(0f, y));
        }
    }
}
