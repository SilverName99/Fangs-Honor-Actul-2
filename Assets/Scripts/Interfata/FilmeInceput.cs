using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The opening films (the author makes them, later): after the book and before the game, StreamingAssets/Filme/1_lupta.mp4,
    /// then 2_osaryon.mp4, over the whole screen; the first one goes out in a light from which the second one comes. They are
    /// looked for on the disk at each start, so they can be put in the built game too, with nothing to build. One that is not
    /// there, or can't be played, is passed over without a trace. "Sari peste" comes up when the mouse moves (Esc does the
    /// same) and goes to the next film, or on to the game.
    /// </summary>
    public class FilmeInceput : MonoBehaviour
    {
        static readonly string[] k_Filme = { "1_lupta.mp4", "2_osaryon.mp4" };

        const float k_Lumina = 1.1f;   // how long the light takes to cover the end of a film, and to lift from the next. PROVISIONAL

        /// <summary>The films that are there, in their order (none: the cards on black tell the beginning).</summary>
        public static List<string> CeleGasite()
        {
            try { return k_Filme.Select(f => Path.Combine(Application.streamingAssetsPath, "Filme", f)).Where(File.Exists).ToList(); }
            catch (Exception) { return new List<string>(); }
        }

        /// <summary>The ones on the screen now (null: none). Tests.</summary>
        public static FilmeInceput Acum { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Acum = null;

        /// <summary>Which film plays (from 0), and where it is, in seconds.</summary>
        public int Care { get; private set; } = -1;
        public double Unde => m_Film != null && m_Film.isPlaying ? m_Film.time : -1.0;

        Image m_LuminaIm;
        RawImage m_Ecran;
        AspectRatioFitter m_Fit;
        VideoPlayer m_Film;
        CanvasGroup m_Sari;
        bool m_Peste;
        float m_Mouse;
        Vector2 m_Unde;

        /// <summary>Plays them over <paramref name="panza"/>, which is black already, then <paramref name="gata"/>, told whether any was seen; the screen is black again.</summary>
        public static void Arata(RectTransform panza, TMP_FontAsset altfel, Action<bool> gata)
        {
            var filme = CeleGasite();
            if (filme.Count == 0)
            {
                gata(false);
                return;
            }
            var fond = Ui.Imagine("Filme", panza, null, Color.black);
            Ui.Umple(fond.rectTransform, -20f, -20f);
            fond.rectTransform.SetAsLastSibling();
            var f = fond.gameObject.AddComponent<FilmeInceput>();
            f.Construieste(altfel);
            Acum = f;
            f.StartCoroutine(f.Toate(filme, gata));
        }

        void Construieste(TMP_FontAsset altfel)
        {
            m_Ecran = Ui.Nou("Ecranul", transform).gameObject.AddComponent<RawImage>();
            m_Ecran.raycastTarget = false;
            m_Ecran.enabled = false;
            m_Fit = m_Ecran.gameObject.AddComponent<AspectRatioFitter>();
            m_Fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;   // (the whole film; black beside it on a wider window)
            m_LuminaIm = Ui.Imagine("Lumina", transform, null, Color.clear);
            m_LuminaIm.raycastTarget = false;
            Ui.Umple(m_LuminaIm.rectTransform);
            var b = PanouMic.Buton(transform, "Sari peste", new Vector2(226f, 86f), 25f, altfel);
            Ui.Pune(b, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(226f, 86f), new Vector2(-64f, 54f));
            m_Sari = b.gameObject.AddComponent<CanvasGroup>();
            m_Sari.alpha = 0f;
            m_Sari.blocksRaycasts = false;
            LaMouse.Pe(b.gameObject).clic += () => m_Peste = true;
        }

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        void OnDestroy()
        {
            if (Acum == this) Acum = null;
        }

        // a player with the film ready at its first frame (null: it can't be played)
        IEnumerator Pregateste(string cale, Action<VideoPlayer> gata)
        {
            var go = new GameObject("Film " + Path.GetFileNameWithoutExtension(cale));
            go.transform.SetParent(transform, false);
            var difuzor = go.AddComponent<AudioSource>();
            difuzor.playOnAwake = false;
            var v = go.AddComponent<VideoPlayer>();
            v.playOnAwake = false;
            v.waitForFirstFrame = true;
            v.skipOnDrop = true;
            v.source = VideoSource.Url;
            v.url = cale;
            v.renderMode = VideoRenderMode.APIOnly;
            v.audioOutputMode = VideoAudioOutputMode.AudioSource;   // (through the game's own loudness)
            v.controlledAudioTrackCount = 1;
            v.EnableAudioTrack(0, true);
            v.SetTargetAudioSource(0, difuzor);
            bool rau = false;
            v.errorReceived += (_, e) =>
            {
                rau = true;
                Debug.LogWarning($"A film can't be played: {e}");
            };
            v.Prepare();
            for (float t = 0f; !v.isPrepared && !rau && t < 8f; t += Time.unscaledDeltaTime) yield return null;
            if (v.isPrepared && !rau) gata(v);
            else
            {
                Destroy(go);
                gata(null);
            }
        }

        IEnumerator Toate(List<string> filme, Action<bool> gata)
        {
            bool vreunul = false;
            VideoPlayer urmator = null;
            yield return Pregateste(filme[0], v => urmator = v);
            for (int i = 0; i < filme.Count; i++)
            {
                var film = urmator;
                urmator = null;
                Coroutine pregatire = i + 1 < filme.Count ? StartCoroutine(Pregateste(filme[i + 1], v => urmator = v)) : null;
                if (film == null)
                {
                    if (pregatire != null) yield return pregatire;
                    continue;
                }
                Care = i;
                m_Film = film;
                m_Peste = false;
                bool sfarsit = false;
                film.loopPointReached += _ => sfarsit = true;
                film.Play();
                for (float t = 0f; film.frame < 0 && t < 3f && !sfarsit; t += Time.unscaledDeltaTime) yield return null;
                m_Ecran.texture = film.texture;
                m_Fit.aspectRatio = film.height > 0 ? film.width / (float)film.height : 16f / 9f;
                m_Ecran.enabled = true;
                bool dinLumina = vreunul;
                vreunul = true;
                // it comes up from the black, or from the light in which the one before went out
                for (float a = 1f; a > 0f; a -= Time.unscaledDeltaTime / (dinLumina ? k_Lumina * 1.3f : 0.7f))
                {
                    Lumina(a, dinLumina);
                    if (m_Peste) break;
                    yield return null;
                }
                if (!m_Peste) Lumina(0f, dinLumina);
                while (!sfarsit && !m_Peste && !(film.length > 0.0 && film.time >= film.length - k_Lumina)) yield return null;
                if (pregatire != null) yield return pregatire;
                bool maiE = urmator != null;
                // and it goes out: in light when another one follows, else in black
                float deUnde = m_LuminaIm.color.a, durata = m_Peste ? 0.5f : k_Lumina;
                var difuzor = film.GetTargetAudioSource(0);
                for (float a = 0f; a < 1f; a += Time.unscaledDeltaTime / durata)
                {
                    Lumina(Mathf.Max(deUnde, a), maiE);
                    if (difuzor != null) difuzor.volume = 1f - a;
                    yield return null;
                }
                Lumina(1f, maiE);
                m_Film = null;
                film.Stop();
                m_Ecran.enabled = false;
                m_Ecran.texture = null;
                Destroy(film.gameObject);
            }
            m_LuminaIm.color = Color.black;
            m_Sari.alpha = 0f;
            m_Sari.blocksRaycasts = false;
            yield return null;
            gata(vreunul);
        }

        // the light over the film: it swells from a warm gold into white; or simply the black
        void Lumina(float a, bool lumina)
        {
            a = Mathf.Clamp01(a);
            float s = a * a * (3f - 2f * a);
            var c = lumina ? Color.Lerp(new Color(1f, 0.8f, 0.6f), new Color(1f, 0.975f, 0.92f), s) : Color.black;
            c.a = s;
            m_LuminaIm.color = c;
        }

        void Update()
        {
            m_Mouse -= Time.unscaledDeltaTime;
            var m = Mouse.current;
            if (m != null)
            {
                var unde = m.position.ReadValue();
                if ((unde - m_Unde).sqrMagnitude > 9f && Time.timeSinceLevelLoad > 0.5f && Care >= 0) m_Mouse = 2.2f;
                m_Unde = unde;
            }
            bool sus = m_Mouse > 0f && m_Film != null;
            m_Sari.alpha = Mathf.MoveTowards(m_Sari.alpha, sus ? 1f : 0f, Time.unscaledDeltaTime * 4f);
            m_Sari.blocksRaycasts = sus;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && Ferestre.Aude(this)) m_Peste = true;
        }
    }
}
