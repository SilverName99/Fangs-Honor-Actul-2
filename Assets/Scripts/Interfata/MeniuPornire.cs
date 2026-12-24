using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The start menu (the scene Meniu, made by Tools/unity/MeniuBuilder.cs), laid out as Act 1's (its stil.css,
    /// ".meniu-principal"): the prologue's table (with the sector's map and a sheathed sword on it), the closed book at
    /// the right, the parchment sheet over the left 46% with the title on three rows, and the parchment buttons: "Joc
    /// nou", "Opțiuni", "Ieșire". "Continuă" is not here: there are no saves yet, so there is nothing to go on with.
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

        RectTransform m_Panza;
        AudioSource m_Muzica;
        bool m_Pleaca;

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
            Ui.Pune(foaie.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(k_Foaie, 1080f), Vector2.zero);
            Titlul(foaie.rectTransform);

            Butonul(foaie.rectTransform, "Joc nou", -168f, -519f, () => Pleaca(Joc.JocNou));
            Butonul(foaie.rectTransform, "Opțiuni", 168f, -519f, () => MeniulJocului.ArataOptiunile(m_Panza, Altfel));
            Butonul(foaie.rectTransform, "Ieșire", 0f, -665f, () => Pleaca(Joc.Iesire));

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
            Joc.PrinNegru(m_Panza, apoi);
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

        void Butonul(RectTransform foaie, string text, float x, float y, System.Action clic)
        {
            var marime = new Vector2(310f, 124.4f);
            var b = PanouMic.Buton(foaie, text, marime, 27f, Altfel);
            Ui.Pune(b, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), marime, new Vector2(x, y));
            LaMouse.Pe(b.gameObject).clic += () => { if (!m_Pleaca && MeniulJocului.Deschis == null) clic(); };
        }
    }
}
