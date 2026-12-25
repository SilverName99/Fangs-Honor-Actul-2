using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The game's menu in a fight (until 25 December 2026 neither the sound nor the way out could be reached from one): a small
    /// button beside the eye, in the same frame, and Esc, once it has nothing nearer to do (an ability chosen is let go, the
    /// book closed). The fight stands still meanwhile, wherever it was, in the middle of a blow too, and hears nothing; then it
    /// goes on from there, at the pace it had (F2 may hold it at ×2). What leaving now would lose, the menu says by itself: in a
    /// fight nothing is saved (<see cref="Salvare.SePierde"/>). Here too: the keys 1–4, the abilities of the one at turn.
    /// </summary>
    public partial class InterfataLupta
    {
        RectTransform m_PanzaMeniu;
        RawImage m_FundalMeniu;
        bool m_VineMeniul;   // asked for, it shows at the end of this frame
        int m_AlteTaste = -9;   // the last frame in which the keys were another's

        // beside the eye; it goes with the rest of the interface, during a blow and while one looks at the land
        void ConstruiesteMeniul()
        {
            var b = Ui.Imagine("Meniu", m_Sus.transform, tema.sectiune);
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 3f;
            Ui.Pune(b.rectTransform, Vector2.one, Vector2.one, new Vector2(64f, 60f), new Vector2(-190f, -25f));
            var ic = Ui.Imagine("Iconita", b.rectTransform, FonturiActul1.Piesa("ui_icon_meniu") ?? tema.iconMeniu, new Color(1f, 0.9f, 0.66f));   // (warm, beside the gold eye)
            Ui.Umple(ic.rectTransform, 12f, 12f);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            var lm = LaMouse.Pe(b.gameObject);
            lm.intra = () =>
            {
                b.color = new Color(1f, 0.92f, 0.75f);
                ArataCarte("Meniu (Esc)", "Opțiunile, meniul principal, ieșirea din joc. Cât e deschis, lupta stă pe loc.", b.rectTransform, 0f);
            };
            lm.iese = () => { b.color = Color.white; AscundeCarte(); };
            lm.clic = DeschideMeniul;
        }

        /// <summary>The menu has the keys and the mouse (it is open, or this very Esc opens it): the fight's interface hears
        /// nothing.</summary>
        bool LaMeniu()
        {
            // (a word of the fight that comes in the very moment of the Esc goes first: under the menu nobody could answer it)
            if (MeniulJocului.Deschis != null && PanouMic.Deschis != null && !PanouMic.Deschis.transform.IsChildOf(m_PanzaMeniu)) MeniulJocului.Deschis.Inchide();
            if (m_VineMeniul || MeniulJocului.Deschis != null) return true;
            var k = Keyboard.current;
            // the page of the end, a question or the book hear their own keys (the 2 that says "Rămâi" is not the second ability too)
            if (m_Sfarsit || PanouMic.Deschis != null || GrupulDeschis) m_AlteTaste = Time.frameCount;
            if (k == null || Time.frameCount <= m_AlteTaste + 1) return false;
            Cifrele(k);
            if (!k.escapeKey.wasPressedThisFrame || m_Aleasa != null && m_AlJucatorului) return false;   // an ability picked and not used yet: it is let go
            DeschideMeniul();
            return true;
        }

        readonly CanvasGroup[] m_CifreTaste = new CanvasGroup[4];

        // the keys 1-4, as a click on each ability's box; the number stands on its corner, on a badge like the fighters'
        void Cifrele(Keyboard k)
        {
            for (int i = 0; i < 4; i++)
            {
                if (m_CifreTaste[i] == null)
                {
                    var d = Ui.Imagine("Tasta", m_ButAbil[i].rectTransform, Bulina);
                    d.raycastTarget = false;
                    Ui.Pune(d.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(24f, 24f), new Vector2(9f, -9f));
                    Ui.Umple(Ui.Text("Cifra", d.rectTransform, (i + 1).ToString(), 14f, Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)).rectTransform);
                    m_CifreTaste[i] = d.gameObject.AddComponent<CanvasGroup>();
                }
                m_CifreTaste[i].alpha = !m_IcoAbil[i].enabled ? 0f : m_IcoAbil[i].color == Color.white ? 1f : 0.55f;   // (dim with an ability that can't be used)
                if (!m_Ascuns && (k[Key.Digit1 + i].wasPressedThisFrame || k[Key.Numpad1 + i].wasPressedThisFrame)) ApasaAbilitatea(i);
            }
        }

        /// <summary>Opens the game's menu over the fight, which waits for it.</summary>
        public void DeschideMeniul()
        {
            if (!m_Gata || m_Sfarsit || m_VineMeniul || MeniulJocului.Deschis != null || PanouMic.Deschis != null) return;
            AscundeCarte();
            AscundeExplicatia();
            MouseLa(null);
            StartCoroutine(ArataMeniul());
        }

        // over the fight blurred, as over the village: the screen is copied at the end of this frame
        IEnumerator ArataMeniul()
        {
            m_VineMeniul = true;
            yield return new WaitForEndOfFrame();
            m_VineMeniul = false;
            var panza = PanzaMeniului();
            m_FundalMeniu.texture = FundalEstompat.Prinde();
            m_FundalMeniu.uvRect = FundalEstompat.Intors ? new Rect(0f, 1f, 1f, -1f) : new Rect(0f, 0f, 1f, 1f);
            var m = MeniulJocului.Creeaza(panza, tema.FontTitlu);
            m.gameObject.AddComponent<LuptaSta>().fundal = m_FundalMeniu;
            m.gameObject.SetActive(true);
        }

        // A canvas of its own: over all that a blow draws (its numbers stand over the fight's canvas), and scaled as the
        // village's, so that the whole board is in sight in a window of any shape
        RectTransform PanzaMeniului()
        {
            if (m_PanzaMeniu != null) return m_PanzaMeniu;
            m_PanzaMeniu = Ui.Nou("Meniul luptei", transform);
            var c = m_PanzaMeniu.gameObject.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 50;
            var s = m_PanzaMeniu.gameObject.AddComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920f, 1080f);
            s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            m_PanzaMeniu.gameObject.AddComponent<GraphicRaycaster>();
            m_FundalMeniu = Ui.Nou("Fundal estompat", m_PanzaMeniu).gameObject.AddComponent<RawImage>();
            Ui.Umple(m_FundalMeniu.rectTransform, -10f, -10f);
            m_FundalMeniu.color = new Color(0.62f, 0.6f, 0.62f);
            m_FundalMeniu.raycastTarget = false;
            m_FundalMeniu.enabled = false;
            return m_PanzaMeniu;
        }

        /// <summary>On the menu itself: while it is on the screen the fight stands where it is, for its blows, its pauses and its
        /// clock all go by the game's time.</summary>
        class LuptaSta : MonoBehaviour
        {
            public RawImage fundal;
            float m_Viteza = 1f;

            void OnEnable()
            {
                m_Viteza = Time.timeScale;
                Time.timeScale = 0f;
                if (fundal != null) fundal.enabled = fundal.texture != null;
            }

            // (another pace chosen meanwhile, from F2, is the one it goes on at)
            void Update()
            {
                if (Time.timeScale == 0f) return;
                m_Viteza = Time.timeScale;
                Time.timeScale = 0f;
            }

            // (left for the start menu, the game's own pace is back already: Joc.LaMeniu)
            void OnDisable()
            {
                if (Time.timeScale == 0f) Time.timeScale = m_Viteza;
                if (fundal != null) fundal.enabled = false;
            }
        }
    }
}
