using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What Vale does, painted over the whole screen while its time goes by, as in Act 1 (asked by the author, 27 December 2026,
    /// instead of a card at the mouse): asleep, by day or by night, at the well, at the table with the bread, at the plough. It
    /// comes over the place, the hours run on the dial, which alone stays over it, what it brought is written at its foot (the
    /// thing's picture and „+X”), and it goes. A click, Space, Enter or Esc hurries it. The pictures are Act 1's
    /// (Resources/Fapte; Surse/Interfata/README.md), read when they are shown and let go right after.
    /// </summary>
    public class ImagineaFaptei : MonoBehaviour
    {
        // PROVISIONAL, all of them: seconds
        const float k_Vine = 0.5f, k_Pleaca = 0.65f, k_Sta = 2.3f, k_StaGrabit = 0.35f, k_OraGrabita = 0.25f;
        const float k_Litera = 44f, k_Poza = 60f, k_LaPoza = 12f, k_Intre = 40f;
        static readonly Color k_Castig = new Color(1f, 0.878f, 0.541f);

        InterfataSat m_Ui;
        CanvasGroup m_Tot, m_Scris, m_CeasG;
        RectTransform m_Desen;
        Texture2D m_Tex;
        bool m_Grabit;
        float m_De;

        public static bool Deschisa => Ferestre.Deschisa<ImagineaFaptei>();

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        /// <summary>Shows Resources/Fapte/<paramref name="poza"/>. <paramref name="fapta"/>: what happens, once nothing is seen but the picture (the
        /// hours begin to run, the things come); it gives back what is to be written at the foot. <paramref name="gata"/>: the picture is gone.</summary>
        public static void Arata(InterfataSat ui, string poza, Func<List<(Sprite poza, string text)>> fapta, Action gata = null)
        {
            var root = Ui.Nou("Imaginea faptei", ui.Panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var i = root.gameObject.AddComponent<ImagineaFaptei>();
            i.m_Ui = ui;
            i.StartCoroutine(i.Ruleaza(poza, fapta, gata));
        }

        IEnumerator Ruleaza(string poza, Func<List<(Sprite poza, string text)>> fapta, Action gata)
        {
            var strat = Ui.Imagine("Negru", transform, null, Color.black);
            Ui.Umple(strat.rectTransform, -20f, -20f);
            LaMouse.Pe(strat.gameObject).clic = () => m_Grabit = true;
            m_Tot = strat.gameObject.AddComponent<CanvasGroup>();
            m_Tot.alpha = 0f;
            var cere = Resources.LoadAsync<Texture2D>("Fapte/" + poza);
            yield return cere;
            m_Tex = cere.asset as Texture2D;
            if (m_Tex == null) Debug.LogError($"Resources/Fapte/{poza} is not there");
            var im = Ui.Nou("Pictura", strat.transform).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            im.raycastTarget = false;
            im.texture = m_Tex;
            im.enabled = m_Tex != null;
            m_Desen = im.rectTransform;
            Aseaza();

            // the dial with the hour stays over it, where it is: only it tells how the time goes
            var ceas = Ui.Nou("Ceasul", transform);
            Ui.Umple(ceas);
            m_CeasG = ceas.gameObject.AddComponent<CanvasGroup>();
            m_CeasG.blocksRaycasts = false;
            m_CeasG.alpha = 0f;
            m_Ui.CeasulPeste(ceas);
            bool eraVazut = !m_Ui.HudAscuns;

            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / k_Vine)
            {
                m_Tot.alpha = Mathf.SmoothStep(0f, 1f, t);
                m_CeasG.alpha = eraVazut ? 1f : m_Tot.alpha;
                yield return null;
            }
            m_Tot.alpha = m_CeasG.alpha = 1f;

            Scrie(fapta?.Invoke());
            var mz = TimpSat.Momentul;
            bool iute = false;
            for (float t = 0f; ; t += Time.unscaledDeltaTime)
            {
                if (m_Grabit && !iute)
                {
                    iute = true;
                    if (mz != null && mz.OraSeMisca) mz.AvanseazaOra(0f, k_OraGrabita);   // (to where it was going, at once)
                    t = Mathf.Max(t, k_Sta - k_StaGrabit);
                }
                if (m_Scris != null) m_Scris.alpha = Mathf.Clamp01(t / 0.35f);
                if (t >= k_Sta && (mz == null || !mz.OraSeMisca)) break;
                yield return null;
            }

            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / (iute ? k_Pleaca * 0.6f : k_Pleaca))
            {
                m_Tot.alpha = Mathf.SmoothStep(1f, 0f, t);
                if (m_Ui.HudAscuns) m_CeasG.alpha = m_Tot.alpha;
                yield return null;
            }
            m_Ui.CeasulPeste(null);   // (before it goes with the picture)
            gameObject.SetActive(false);
            Destroy(gameObject);
            gata?.Invoke();
        }

        // over the whole screen; what doesn't fit is cut at the sides, or, on a wider screen, mostly at the foot (his head is near the top).
        // It comes nearer very slowly
        void Aseaza()
        {
            if (m_Desen == null || m_Tex == null) return;
            var r = ((RectTransform)transform).rect;
            float k = Mathf.Max(r.width / m_Tex.width, r.height / m_Tex.height) * (1.005f + 0.0045f * (Time.unscaledTime - m_De));
            var s = new Vector2(m_Tex.width, m_Tex.height) * k;
            Ui.Pune(m_Desen, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), s, new Vector2(0f, -(s.y - r.height) * 0.3f));
        }

        // what it brought: the number and the thing's own picture after it, all on one row at the foot, on the interface's dark plaque
        void Scrie(List<(Sprite poza, string text)> aduce)
        {
            if (aduce == null || aduce.Count == 0) return;
            var rand = Ui.Nou("Ce aduce", m_Tot.transform);
            m_Scris = rand.gameObject.AddComponent<CanvasGroup>();
            m_Scris.alpha = 0f;
            var placa = Ui.Imagine("Placa", rand, FonturiActul1.Piesa("ui_hud_placuta"));
            placa.raycastTarget = false;
            float x = 0f;
            foreach (var (poza, text) in aduce)
            {
                if (x > 0f) x += k_Intre;
                var t = Ui.Umbra(Ui.Text("Cat", rand, text, k_Litera, k_Castig, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(m_Ui.tema.font)), 1f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                float w = t.GetPreferredValues(text, 1000f, 100f).x;
                Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(w, k_Poza), new Vector2(x, 0f));
                x += w + k_LaPoza;
                if (poza == null) continue;
                var im = Ui.Imagine("Poza", rand, poza);
                im.preserveAspect = true;
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(k_Poza, k_Poza), new Vector2(x, 0f));
                x += k_Poza;
            }
            Ui.Pune(placa.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x + 130f, 104f), Vector2.zero);
            Ui.Pune(rand, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(x, k_Poza), new Vector2(0f, 104f));
        }

        void Awake() => m_De = Time.unscaledTime;

        void Update()
        {
            Aseaza();
            if (!Ferestre.Aude(this)) return;
            var kb = Keyboard.current;
            if (Ferestre.Inapoi(this) || kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)) m_Grabit = true;
        }

        void OnDestroy()
        {
            if (m_Tex != null) Resources.UnloadAsset(m_Tex);
        }
    }
}
