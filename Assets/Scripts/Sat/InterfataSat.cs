using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The village's interface, in the fight's style (the same theme), as in Act 1 and in layout A chosen by the author
    /// (interfata_actul2.md): the group's faces and the provisions at the top left, the place's name at the top middle on
    /// its band, the day/night dial with the hour and the date and the weather between it and the square buttons at the
    /// top right (items, book, menu, full screen), the convoy's days under them, "Înapoi" at the bottom right, the card
    /// under the mouse (the place's name and who is there now). Built in code at start, like the fight's.
    /// </summary>
    public partial class InterfataSat : MonoBehaviour
    {
        public TemaInterfata tema;

        /// <summary>The sign that Kaia has given the sector's map (until then the map's icon is shut).</summary>
        public const string SemnHartaSectorului = "harta_sector7";

        [Tooltip("Obiectele de luptă ale grupului (inventarul le arată).")]
        public FangsHonor.Lupta.ObiecteGrup obiecte;

        // the last ones known (the road's scenes have none of their own)
        [Uitat("a file of the game")] static FangsHonor.Lupta.ObiecteGrup s_Obiecte;

        RectTransform m_Canvas, m_Fisa, m_Placa, m_Inapoi;
        BaraGrupului m_Bara;
        NotaPasului m_Nota;
        // on the big map (Aldenor's) a place's card stays at the left, under the coins (asked by the author)
        bool m_HartaMare, m_FisaLoc;
        TextMeshProUGUI m_FisaTitlu, m_FisaText, m_Nume;
        CanvasGroup m_FisaGrup;
        float m_Mesaj;   // how long the message card stays
        float m_MesajTine;   // of that, how long it keeps the card from what comes under the mouse (its first moments)
        float m_Ascunde;   // the card hides after this, unless the mouse comes over something else first

        /// <summary>Clicked "Înapoi".</summary>
        public System.Action inapoi;

        /// <summary>Clicked the map's icon: go to that view (the sector's map, Aldenor's).</summary>
        public System.Action<string> mergi;

        // the map's icon at the bottom right, in "Înapoi"'s place on the maps (asked by the author)
        RectTransform m_Harta;
        CanvasGroup m_HartaGrup;
        Image m_HartaImg;
        TextMeshProUGUI m_HartaText;
        string m_HartaSpre, m_HartaTitlu, m_HartaFisa;

        /// <summary>Tests: the mouse is here (screen pixels), not where the real one is.</summary>
        [Uitat("for tests")] public static Vector2? MouseTest;

        // Play starts without reloading the scripts: a test's mouse must not stay for the next Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaMouseTest() => MouseTest = null;

        /// <summary>Where the mouse is on the screen (or the tests' one).</summary>
        public static Vector2 Mouse => MouseTest ?? (UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.position.ReadValue() : Vector2.zero);

        void Awake()
        {
            Rucsacul.Obiecte = obiecte;   // the fight items count in the backpack's places
            var go = new GameObject("Interfata satului", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 50;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920f, 1080f);
            // the whole 1920×1080 always in sight, on any screen (the book's bookmarks were cut at the top in the
            // Editor's wide Game view): on a wider screen more room at the sides, on a taller one above and below
            sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            go.AddComponent<GraphicRaycaster>();
            m_Canvas = (RectTransform)go.transform;
            if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
                new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem),
                               typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

            if (tema == null) return;

            // Layout A (chosen by the author, 18 December 2026, interfata_actul2.md), with the dial, the weather and the
            // hour moved between the place's name and the four buttons (asked by him):
            // the group at the top left, its faces with health and armour, the rations and the coins under them
            m_Bara = BaraGrupului.Creeaza(m_Canvas, tema, new Vector2(18f, -12f), 70f, FisaSub,
                                 mb => DeschideCartea(0, mb), () => DeschideInventarul(), zimbrac => Animale.Arata(this, zimbrac));
            // the step of now, pinned under the coins (part of the group's bar: it hides with it while one talks), and
            // Act 1's signs over whoever has something for the player
            m_Nota = NotaPasului.Creeaza((RectTransform)m_Bara.transform, m_Bara.SubPlacute, () => DeschideCartea(2), FisaSub);
            var semne = SemneMisiuni.Creeaza(this, m_Canvas);
            EticheteLocuri.Creeaza(this, m_Canvas);   // under the signs: the names of the ways without a building
            m_Privire = PrivireAnsamblu.Creeaza(this, m_Canvas, semne);   // Tab: every place with its name and who is there
            // the dial with the hour and the date and the weather, left of the buttons; the convoy's days under the buttons
            if (tema.ceasRama != null)
                m_Semne = SemneleZilei.Creeaza(m_Canvas, tema, 488f, FisaSub);   // left of Act 1's buttons
            FaTimpul();   // its card, and the day's page (InterfataSat.Ziua.cs)

            // the place's name, at the top middle, on Act 1's parchment (its own scene's title) with the gold diamond over it
            var pl = Pergament.Placuta("Locul", m_Canvas, 66f);
            pl.raycastTarget = false;
            m_Placa = pl.rectTransform;
            Ui.Pune(m_Placa, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(300f, 66f), new Vector2(0f, -26f));
            if (tema.ornament != null)
            {
                var romb = Ui.Imagine("Romb", m_Placa, tema.ornament);
                romb.preserveAspect = true;
                romb.raycastTarget = false;
                Ui.Pune(romb.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(120f, 36f), new Vector2(0f, 2f));
            }
            m_Nume = Ui.Cerneala(Ui.Text("Nume", m_Placa, "", k_LitereNume[0], Pergament.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            Ui.Umple(m_Nume.rectTransform, k_CapatNume - 4f, 6f);
            m_Nume.textWrappingMode = TextWrappingModes.NoWrap;

            // "Înapoi", at the bottom right, on every level (as in Act 1)
            m_Inapoi = ButonPlaca("Inapoi", "Înapoi", tema.iconInapoi, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(300f, 76f),
                                  new Vector2(-24f, 22f), () => inapoi?.Invoke());

            // on the maps, in its place, the map one level up (asked by the author): from the village the zone's map, from
            // the sector the big map; on the big map, the zone's again. The map drawn on Act 1's leather button, its name on
            // parchment under it.
            var hs = FonturiActul1.Piesa("ui_hud_buton_hover");
            var hf = Ui.Imagine("Harta", m_Canvas, FonturiActul1.Piesa("ui_hud_buton"));
            m_Harta = hf.rectTransform;
            m_HartaGrup = hf.gameObject.AddComponent<CanvasGroup>();
            Ui.Pune(m_Harta, new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(124f, 121f), new Vector2(-104f, 48f));
            var hl = Ui.Imagine("Sub mouse", m_Harta, hs);
            hl.raycastTarget = false;
            Ui.Pune(hl.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(141f, 138f), Vector2.zero);
            hl.enabled = false;
            m_HartaImg = Ui.Imagine("Iconita", m_Harta, null);
            m_HartaImg.preserveAspect = true;
            m_HartaImg.raycastTarget = false;
            Ui.Umple(m_HartaImg.rectTransform, 13f, 13f);
            var hb = Pergament.Placuta("Nume", m_Harta, 38f);
            hb.raycastTarget = false;
            Ui.Pune(hb.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(172f, 38f), new Vector2(0f, 6f));
            m_HartaText = Ui.Cerneala(Ui.Text("Text", hb.rectTransform, "", 18f, Pergament.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            Ui.Umple(m_HartaText.rectTransform, 24f, 1f);
            m_HartaText.textWrappingMode = TextWrappingModes.NoWrap;
            var hm = LaMouse.Buton(hf.gameObject, 1.06f);
            hm.intra = () => { hl.enabled = hs != null; FisaSub(m_HartaTitlu, m_HartaFisa); };
            hm.iese = () => { hl.enabled = false; FisaSub(null, null); };
            hm.clic = () =>
            {
                Fisa(null, null);
                if (m_HartaSpre == null) return;
                // (the sector's map is Kaia's: until she gives it, SatNavigare says so, as on every other way there)
                mergi?.Invoke(m_HartaSpre);
            };
            m_Harta.gameObject.SetActive(false);

            // the square buttons, icons only, at the top right (as in Act 1): the items, the book, the menu, the full
            // screen; the name shows under the mouse.
            var butoane = new (string nume, Sprite icon, string titlu, string text, System.Action clic)[]
            {
                // Act 1's icons on Act 1's buttons (asked by the author)
                ("Inventar", FonturiActul1.Piesa("ui_icon_inventar") ?? tema.iconRucsac, "Inventar (I)", "Rucsacul grupului și echipamentul fiecăruia.", () => DeschideInventarul()),
                ("Cartea", FonturiActul1.Piesa("ui_icon_personaje") ?? tema.grupul, "Cartea (C)", "Grupul, abilitățile, misiunile și jurnalul drumului.", () => DeschideCartea()),
                ("Meniu", FonturiActul1.Piesa("ui_icon_meniu") ?? tema.iconMeniu, "Meniu", "Opțiunile, meniul principal, ieșirea din joc.", () => DeschideMeniul()),
                ("Ecran", FonturiActul1.Piesa("ui_icon_ecran") ?? tema.iconEcranComplet, "Ecran complet (F)", "", () => Joc.ComutaEcranComplet()),
            };
            for (int i = 0; i < butoane.Length; i++)
            {
                var b = butoane[i];
                ButonPatrat(b.nume, b.icon, b.titlu, b.text, new Vector2(-24f - (butoane.Length - 1 - i) * 114f, -22f), b.clic);
            }

            m_Gol = NimeniAici.Creeaza(this, m_Canvas, m_Placa);   // an empty room says so, under its name
            FaFisa();   // the card under the mouse (InterfataSat.Fisa.cs)
            FaNoutatile();   // what is new in the book (InterfataSat.Carte.cs)

            // the screen behind an open window, blurred (asked by the author)
            m_Fundal = Ui.Nou("Fundal estompat", m_Canvas).gameObject.AddComponent<RawImage>();
            Ui.Umple(m_Fundal.rectTransform, -10f, -10f);
            m_Fundal.color = k_TonFundal;
            m_Fundal.raycastTarget = false;
            m_Fundal.gameObject.SetActive(false);
        }

        static readonly Color k_TonFundal = new Color(0.62f, 0.6f, 0.62f);
        RawImage m_Fundal;
        bool m_Prinde;

        // shows a window over the screen blurred; the screen is copied at the end of this frame, before it shows (when
        // another window was open, its blurred screen stays)
        void Arata(Transform fereastra, System.Action arata, bool aveaFereastra)
        {
            if (SeArataLocul) m_LoculMisiunii.LaLoc();   // (a mission's place was only looked at: under the window is where one is)
            if (m_Fundal == null || (aveaFereastra && m_Fundal.gameObject.activeSelf))
            {
                arata();
                SubFereastra(fereastra);
                return;
            }
            if (m_Prinde) return;
            StartCoroutine(Prinde(fereastra, arata));
        }

        /// <summary>Shows a window that makes itself anew each time (the chest) over the blurred screen, as the others: what
        /// it draws is drawn by <paramref name="arata"/>, once the screen under it is copied.</summary>
        public void PesteEstompat(Transform fereastra, System.Action arata)
        {
            if (m_Prinde) arata();
            else Arata(fereastra, arata, m_Fundal != null && m_Fundal.gameObject.activeSelf);
        }

        IEnumerator Prinde(Transform fereastra, System.Action arata)
        {
            m_Prinde = true;
            AscundeInterfata(true);
            yield return new WaitForEndOfFrame();
            var tex = FundalEstompat.Prinde();
            var loc = LoculDinCopie();
            AscundeInterfata(false);
            m_Prinde = false;
            m_Fundal.texture = tex;
            m_Fundal.uvRect = FundalEstompat.Intors ? new Rect(loc.x, 1f - loc.y, loc.width, -loc.height) : loc;
            m_Fundal.gameObject.SetActive(tex != null);
            arata();
            if (fereastra != null) SubFereastra(fereastra);   // (closed meanwhile: the blurred screen goes too)
        }

        // what of the copy stands behind the window: all of it. The village's pictures and the sector's map are 16:9 on any
        // screen, with dark bands beside them (SatNavigare): of those only the picture, a little inside its edges, which the
        // blur has darkened, as large as the screen
        static Rect LoculDinCopie()
        {
            float forma = Screen.width * 9f / (Screen.height * 16f), k = Mathf.Min(forma, 1f / forma);
            if (k > 0.99f || SatNavigare.Instanta == null || TaberaNoptii.Deschisa) return new Rect(0f, 0f, 1f, 1f);
            k *= 0.97f;
            return new Rect((1f - k) / 2f, (1f - k) / 2f, k, k);
        }

        CanvasGroup m_Tot;   // the whole interface
        float m_AlfaPanou = 1f;
        Image m_VoalLoc;
        const float k_VoalLoc = 0.53f;

        // behind a window the place itself is wanted, not the interface over it: it hides for the one frame that is copied; of
        // the night's camp, whose pictures stand on this canvas too, only the panel does. That frame is seen as well: a veil
        // makes it as dark as the place is behind the window, so that nothing flashes between the two
        void AscundeInterfata(bool da)
        {
            if (m_Tot == null)
            {
                m_Tot = m_Canvas.gameObject.AddComponent<CanvasGroup>();
                m_VoalLoc = Ui.Imagine("Voalul locului", m_Canvas, null, new Color(0f, 0f, 0f, k_VoalLoc));
                m_VoalLoc.raycastTarget = false;
                Ui.Umple(m_VoalLoc.rectTransform);
                m_VoalLoc.gameObject.AddComponent<CanvasGroup>().ignoreParentGroups = true;
            }
            m_VoalLoc.enabled = da;
            if (da) m_VoalLoc.transform.SetAsLastSibling();
            m_Tot.alpha = da ? 0.0001f : 1f;   // (at 0 Unity doesn't draw the canvas at all: neither the veil nor the camp)
            foreach (Transform c in m_Canvas)
            {
                if (c.GetComponent<TaberaNoptii>() == null) continue;
                c.GetComponent<CanvasGroup>().ignoreParentGroups = da;
                var panou = c.Find("Panoul taberei");
                if (panou == null) continue;
                var g = panou.GetComponent<CanvasGroup>();
                if (g == null) g = panou.gameObject.AddComponent<CanvasGroup>();
                if (da) m_AlfaPanou = g.alpha;
                g.alpha = da ? 0f : m_AlfaPanou;
            }
        }

        // what is left of a tint over the copy, once the veil that is in it is counted (in linear space, as all is blended)
        static Color PesteVoal(Color ton)
        {
            float C(float x) => Mathf.LinearToGammaSpace(Mathf.Min(1f, Mathf.GammaToLinearSpace(x) / (1f - k_VoalLoc)));
            return new Color(C(ton.r), C(ton.g), C(ton.b));
        }

        // (the copy stops with the object, wherever it was)
        void OnDisable()
        {
            if (m_Prinde && m_Canvas != null) AscundeInterfata(false);
            m_Prinde = false;
        }

        void SubFereastra(Transform fereastra)
        {
            // (the card of what was under the mouse goes at once: its last moment was spent over the window just opened)
            if (m_Ascunde > 0f)
            {
                m_Ascunde = 0f;
                m_FisaGrup.alpha = 0f;
            }
            if (m_Fundal == null || !m_Fundal.gameObject.activeSelf) return;
            // (the inventory's frame keeps the place clearer, and warm)
            bool tava = Tava.E(fereastra);
            m_Fundal.texture = FundalEstompat.Estompat(tava ? Tava.EstompareLoc : FundalEstompat.Treceri);
            m_Fundal.color = PesteVoal(tava ? Tava.TonulLocului : k_TonFundal);
            m_Fundal.transform.SetAsLastSibling();
            fereastra.SetAsLastSibling();
            m_Fisa.SetAsLastSibling();
        }

        // a square button at the top right, like the fight's (the dark slate frame, the icon in it), its card under the mouse
        void ButonPatrat(string nume, Sprite icon, string titlu, string text, Vector2 poz, System.Action clic)
        {
            var normal = FonturiActul1.Piesa("ui_hud_buton");
            var sub = FonturiActul1.Piesa("ui_hud_buton_hover");
            var im = Ui.Imagine(nume, m_Canvas, normal != null ? normal : tema.sectiune);
            if (normal == null)
            {
                im.type = Image.Type.Sliced;
                im.pixelsPerUnitMultiplier = 3f;
            }
            Ui.Pune(im.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(102f, 102f), poz);
            m_Patrate.Add(im.rectTransform);
            // Act 1's glowing button, 7 px out on every side, shown instead of the plain one under the mouse
            Image peste = null;
            if (sub != null)
            {
                peste = Ui.Imagine("Sub mouse", im.rectTransform, sub);
                peste.raycastTarget = false;
                Ui.Pune(peste.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(116f, 116f), Vector2.zero);
                peste.gameObject.SetActive(false);
            }
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", im.rectTransform, icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(67f, 67f), new Vector2(-1.5f, 1f));
            }
            var lm = LaMouse.Pe(im.gameObject);
            lm.intra += () => { if (peste != null) { peste.gameObject.SetActive(true); im.color = new Color(1f, 1f, 1f, 0f); } else im.color = new Color(1.25f, 1.2f, 1.05f); FisaSub(titlu, text); };
            lm.iese += () => { if (peste != null) peste.gameObject.SetActive(false); im.color = Color.white; FisaSub(null, null); };
            lm.clic += () => clic?.Invoke();
        }

        readonly List<RectTransform> m_Patrate = new List<RectTransform>();
        SemneleZilei m_Semne;

        /// <summary>A point of the screen is on one of the square buttons at the top right.</summary>
        public bool PeButoane(Vector2 ecran) => m_Patrate.Exists(p => RectTransformUtility.RectangleContainsScreenPoint(p, ecran, null));

        /// <summary>While one talks (Act 1): the screen's buttons, the way back, the clock and the group are hidden.</summary>
        public void AscundeHud(bool da)
        {
            void Pune(Component c)
            {
                if (c == null) return;
                var g = c.GetComponent<CanvasGroup>();
                if (g == null) g = c.gameObject.AddComponent<CanvasGroup>();   // (not ??: Unity's missing component isn't a real null)
                g.alpha = da ? 0f : 1f;
                g.blocksRaycasts = !da;
            }
            foreach (var p in m_Patrate) Pune(p);
            Pune(m_Placa);   // the view's name too: Act 1 hides its whole interface while one talks
            Pune(m_Inapoi);
            Pune(m_Semne);
            Pune(m_Bara);
            // the map's icon keeps its own dimness (no map from Kaia yet)
            m_HudAscuns = da;
            if (m_HartaGrup != null)
            {
                m_HartaGrup.alpha = da ? 0f : AlfaHarta;
                m_HartaGrup.blocksRaycasts = !da;
            }
        }

        bool m_HudAscuns;

        /// <summary>The interface is hidden: someone talks.</summary>
        public bool HudAscuns => m_HudAscuns;

        /// <summary>How bright the map's icon is: dim while it leads to the sector's map and Kaia hasn't given hers.</summary>
        float AlfaHarta => m_HartaSpre == "sector" && !Povestea.Are(SemnHartaSectorului) ? 0.45f : 1f;

        // "Înapoi", as Act 1's (asked by the author): its plaque stretched whole, the arrow (44 × 44) and the word in
        // Georgia 600 30 cream, together in the middle; under the mouse a little brighter
        RectTransform ButonPlaca(string nume, string text, Sprite icon, Vector2 ancora, Vector2 pivot, Vector2 marime, Vector2 poz, System.Action clic)
        {
            var placa = FonturiActul1.Piesa("ui_hud_placuta");
            var im = Ui.Imagine(nume, m_Canvas, placa != null ? placa : (tema.banda != null ? tema.banda : tema.placa));
            if (placa == null)
            {
                im.type = Image.Type.Sliced;
                im.pixelsPerUnitMultiplier = tema.banda != null ? 1.5f : 1.4f;
            }
            var rt = im.rectTransform;
            Ui.Pune(rt, ancora, pivot, marime, poz);
            var font = FonturiActul1.GeorgiaBold(tema.FontTitlu);
            var t = Ui.Text("Text", rt, text, 30f, FonturiActul1.Crem, TextAlignmentOptions.MidlineLeft, font);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            float lt = t.GetPreferredValues(text, 400f, 60f).x;
            var ico = FonturiActul1.Piesa("ui_icon_inapoi") ?? icon;
            float lat = (ico != null ? 44f + 14f : 0f) + lt;
            float x0 = (marime.x - 34f + 22f) / 2f - lat / 2f;   // the padding 0 34 0 22, the whole in the middle
            if (ico != null)
            {
                var ic = Ui.Imagine("Iconita", rt, ico);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(44f, 44f), new Vector2(x0, 0f));
                x0 += 44f + 14f;
            }
            Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(lt + 4f, 50f), new Vector2(x0, 0f));
            var lm = LaMouse.Pe(rt.gameObject);
            lm.intra += () => im.color = new Color(1.12f, 1.08f, 1f);
            lm.iese += () => im.color = Color.white;
            lm.clic += () => clic?.Invoke();
            return rt;
        }

        static readonly float[] k_LitereNume = { 32f, 30f, 28f, 26f, 24f, 22f, 20f };
        const float k_LatNume = 410f, k_CapatNume = 48f;   // the longest plate (clear of six faces and of the hour); what each pointed end takes of it

        // the name on its plate, as wide as it asks; a long one ("Hanul de la drumul mare") is set smaller, between the
        // plate's ends
        void NumelePlacii(string nume)
        {
            m_Nume.text = nume;
            float w = 0f;
            foreach (float litera in k_LitereNume)
            {
                m_Nume.fontSize = litera;
                w = m_Nume.GetPreferredValues(nume, 1000f, 60f).x;
                if (w <= k_LatNume - 2f * k_CapatNume) break;
            }
            m_Placa.sizeDelta = new Vector2(Mathf.Clamp(w + 2f * k_CapatNume + 24f, 230f, k_LatNume), m_Placa.sizeDelta.y);
        }

        /// <summary>Shows a view's name, and "Înapoi" if it has somewhere to go back to.</summary>
        public void Vedere(VedereSat v)
        {
            if (m_Nume == null) return;
            NumelePlacii(v.nume);
            m_Placa.gameObject.SetActive(v.id != "aldenor");   // the big map has its name painted on it
            m_HartaMare = v.id == "aldenor";
            InSat(v);
            // the maps: the map one level up (or, on Aldenor's, the sector's) instead of "Înapoi"
            string spre = null, nume = null, titlu = null, fisa = null;
            Sprite ic = null;
            if (v.id == "aldenor" || v.parinte == "sector")
            {
                spre = "sector";
                ic = tema.iconHartaZonei;
                nume = "Sectorul 7";
                titlu = "Harta sectorului";
                fisa = "Sectorul 7, al Baumului: drumurile și locurile din jur, până la Rast, sătucul cu cai.";
            }
            else if (v.parinte == "aldenor")
            {
                spre = "aldenor";
                ic = tema.iconHartaMare;
                nume = "Aldenor";
                titlu = "Harta Aldenorului";
                fisa = "Harta mare a regatului. Sectorul 7, al Baumului, e la capătul de răsărit al drumului mare.";
            }
            bool cuHarta = spre != null && ic != null && m_Harta != null;
            if (cuHarta)
            {
                m_HartaSpre = spre;
                m_HartaImg.sprite = ic;
                m_HartaText.text = nume;
                m_HartaTitlu = titlu;
                m_HartaFisa = fisa;
            }
            if (m_Harta != null) m_Harta.gameObject.SetActive(cuHarta);
            m_Inapoi.gameObject.SetActive(!cuHarta && !string.IsNullOrEmpty(v.parinte));
            // without Kaia's map, its icon is dim
            if (cuHarta && m_HartaGrup != null) m_HartaGrup.alpha = m_HudAscuns ? 0f : AlfaHarta;
            if (cuHarta && spre == "sector" && !Povestea.Are(SemnHartaSectorului)) m_HartaFisa = "N-ai încă harta împrejurimilor: o are Kaia.";
            LasaNumeleHartii();
        }

        /// <summary>The band with the name at the top (the road hangs its day under it: <see cref="TitluDrum"/>).</summary>
        public RectTransform PlacaLocului => m_Placa;

        /// <summary>A name at the top without a view (the road seen up close), and whether "Înapoi" shows.</summary>
        public void Titlu(string nume, bool cuInapoi)
        {
            if (m_Nume == null) return;
            NumelePlacii(nume);
            m_Inapoi.gameObject.SetActive(cuInapoi);
            m_Placa.gameObject.SetActive(true);
            m_HartaMare = false;
            InSat(null);
            if (m_Harta != null) m_Harta.gameObject.SetActive(false);
        }

        /// <summary>The card for what's under the mouse (null = none): its name and what is there now.</summary>
        public void Fisa(TintaSat t)
        {
            if (t == null || SePriveste && SubPlacuta != t)   // (with all the plates up, only for the one under the mouse)
            {
                Fisa(null, null);
                return;
            }
            if (m_Fisa == null) return;
            Fisa(t.nume, "");
            // (on Aldenor's map a place is a land: only its words; the title as above, or the card would not know whose it is)
            if (m_HartaMare) ScrieFisa(Ui.Legat(t.nume), string.Join("\n", CineEUnde.Randuri(t, CineEUnde.Acum, new List<CineEUnde.Om>()).Append(string.IsNullOrEmpty(t.vedere) ? "<i>Până acolo e cale lungă.</i>" : "")).Trim());
            else FisaTintei(t);
            m_FisaLoc = true;
        }

        // the panel over which the card stays, instead of beside the mouse, and the group's words, which come up just over the road's band
        RectTransform m_FisaDeasupra;
        ReplicileGrupului m_Vorbele;

        public void Fisa(string titlu, string text) => Fisa(titlu, text, null);

        /// <summary>The same, above <paramref name="deasupra"/> and not over it: a panel that itself says what follows from
        /// the choices on it (the camp's).</summary>
        public void Fisa(string titlu, string text, RectTransform deasupra)
        {
            if (m_Fisa == null) return;
            if (titlu != null) titlu = Ui.Legat(titlu);   // (no word of the name alone on its last row)
            m_FisaLoc = false;
            if (titlu != null)
            {
                m_FisaDeasupra = deasupra;
                m_Vorbele = deasupra != null && deasupra.parent != null ? deasupra.parent.GetComponentInChildren<ReplicileGrupului>() : null;
            }
            if (titlu == null)
            {
                // a moment later: from one button to the next (the camp's four) the card stays, it doesn't blink
                if (m_FisaGrup.alpha > 0f && m_Ascunde <= 0f) m_Ascunde = 0.12f;
                return;
            }
            m_Ascunde = 0f;
            m_Mesaj = m_MesajTine = 0f;   // a message it takes the place of no longer hides the card when its time is up
            ScrieFisa(titlu, text);
            m_FisaGrup.alpha = 1f;
            m_Fisa.SetAsLastSibling();   // over the book and the inventory too (asked by the author)
        }

        /// <summary>A short message in the card at the mouse (it can't be entered, it comes later), for as long as it takes
        /// to read it: longer for a longer one. For its first moments (1.8 s, as long as every message stayed until
        /// now) nothing takes the card from it; after that it stays, but what comes under the mouse may have the card.
        /// What changes the group's state is not said here but in <see cref="Veste"/>, which stays until it is read.
        /// <paramref name="deasupra"/>: a panel it stays above, instead of beside the mouse.</summary>
        public void Mesaj(string titlu, string text, RectTransform deasupra = null)
        {
            Fisa(titlu, text, deasupra);
            m_FisaLoc = true;   // about a place (on the big map: at the left, as its card)
            m_Mesaj = CatSta(titlu, text);
            m_MesajTine = Mathf.Min(m_Mesaj, k_MesajTine);
        }

        const float k_MesajTine = 1.8f;

        bool m_FisaSus;   // the card is that of a button or a face, and the mouse is on it

        /// <summary>Whether the card may be given to what is under the mouse now (<paramref name="gol"/>: nothing is):
        /// not in a message's first moments, and the mouse leaving something doesn't take a message away, nor the card of
        /// the button it went onto (in the same frame the button is heard first, then the place left behind; by the name of that
        /// place, <paramref name="lasat"/>: the card is no longer its own when a button of the road's band has it).</summary>
        public bool LiberaPentru(bool gol, string lasat = null) =>
            gol ? m_Mesaj <= 0f && !m_FisaSus && (lasat == null || m_FisaTitlu.text == Ui.Legat(lasat)) : m_MesajTine <= 0f;

        // the card of what is under the mouse (null = the mouse left it), unless a message has it
        void FisaSub(string titlu, string text)
        {
            m_FisaSus = false;
            if (!LiberaPentru(titlu == null)) return;
            Fisa(titlu, text);
            m_FisaSus = titlu != null;
        }

        /// <summary>How many seconds a message stays: a moment to notice it and about 17 letters a second to read it,
        /// between 1.8 s (as until now) and 9 s. PROVISIONAL (proposed by Claude).</summary>
        static float CatSta(string titlu, string text)
        {
            int litere = (titlu ?? "").Length + System.Text.RegularExpressions.Regex.Replace(text ?? "", "<[^>]+>", "").Length;
            return Mathf.Clamp(1.2f + 0.06f * litere, k_MesajTine, 9f);
        }

        public bool AreMesaj => m_Mesaj > 0f;

        /// <summary>News that stays until it is read (how a fight ended, who leaves the group, what was lost): Act 1's
        /// small panel with its title on the band, the text and one button, "Mai departe" (Enter and Space press it
        /// too). The walk and the village wait for it, as for any open window. <paramref name="apoi"/>: what follows
        /// once it is read.</summary>
        public PanouMic Veste(string titlu, string text, System.Action apoi = null)
        {
            if (m_Canvas == null) return null;
            m_Mesaj = m_MesajTine = 0f;
            if (m_FisaGrup != null) m_FisaGrup.alpha = 0f;   // the card at the mouse goes: the news is in the middle
            return PanouMic.Veste(m_Canvas, tema != null ? tema.font : null, titlu, text, "Mai departe", apoi);
        }

        CarteaJocului m_Cartea;

        InventarulGrupului m_Inventar;

        /// <summary>The book, the inventory or the gear's window is open (the walk waits), or the cards at the beginning.</summary>
        public static bool FereastraDeschisa => CarteaJocului.Deschisa || InventarulGrupului.Deschis || EchipamentulGrupului.Deschis || PovesteaSat.Deschisa
                                                || PanouMic.Deschis != null || CufarulSat.Deschis != null || MeniulJocului.Deschis != null || CartoaneInceput.Deschise;

        // ---------------------------------------------------------------- the bed, the chest, the backpack too full (Act 1)

        /// <summary>A place's action instead of a talk ("@dormi": the bed; "@cufar": the chest).</summary>
        public bool Actiune(string id)
        {
            switch (id)
            {
                case "@dormi": Dormi(); return true;
                case "@cufar": CufarulSat.Arata(this, true); return true;
            }
            return false;
        }

        /// <summary>Act 1's "Dormi" panel: two hours, six, until the night (by day) or until the morning (from 18:00), close.</summary>
        public void Dormi()
        {
            var mz = TimpSat.Momentul;
            if (mz == null || mz.OraSeMisca) return;   // the hours still passing: the bed waits for them
            float ora = Mathf.Repeat(mz.OraTotala, 24f);
            bool ziua = ora >= 5f && ora < 18f;
            float pana = ziua ? 23f : 7f;
            float ore = Mathf.Repeat(pana - ora, 24f);
            if (ore < 0.01f) ore = 24f;
            PanoulDormi(ora, ore, ziua);
        }

        // the hours pass (each day spent in Baum is one off the convoy's clock); sleep heals: a little an hour, and a whole
        // night, "Dormi până dimineața", everything (the armour and the wounds carried too)
        void Somn(float ore, bool panaDimineata = false)
        {
            var mz = TimpSat.Momentul;
            if (mz == null || mz.OraSeMisca) return;
            int trezire = 1 + Mathf.FloorToInt((mz.OraTotala + ore + 0.01f) / 24f);
            foreach (var m in FangsHonor.Lupta.Grupul.Membri)
            {
                if (panaDimineata)
                {
                    m.DormitInSat(trezire);
                    continue;
                }
                m.viata = Mathf.Min(m.ViataMax, m.viata + Mathf.RoundToInt(ore * k_ViataPeOra));
                if (ore >= k_OreOdihna) m.Odihnit(trezire);
            }
            Mesaj("Dormi", $"Ai dormit {(ore >= 1.5f ? $"{Mathf.RoundToInt(ore)} ore" : "o oră")}. {Convoiul.MaiAre(trezire)}.");
            mz.AvanseazaOra(ore, Mathf.Clamp(ore * 0.25f, 1f, 3f));
            if (panaDimineata) ZiuaDupaSomn();
            Salvare.Acum("slept");
        }

        float m_DeLuatPeste = -1f;

        // what didn't fit in the backpack: once nothing else is open (nor an event of the road, whose panel still tells what
        // followed; nor a camp, whose whole night is reckoned at "Dormi": the spring's water is of the morning), it waits over
        // the tray's plank, beside the backpack; after the fight's own news, which would lie unseen under it, hearing Space
        // and Enter
        void VeziDeLuat()
        {
            if (Rucsacul.DeLuat.Count == 0 || FereastraDeschisa || PanouEveniment.Deschis || TaberaNoptii.Deschisa || Calatoria.Rezultat != null || FangsHonor.Lupta.LuptaPeRunde.LaSfarsit != null && Object.FindAnyObjectByType<FangsHonor.Lupta.LuptaPeRunde>() != null)
            {
                m_DeLuatPeste = -1f;
                return;
            }
            if (m_DeLuatPeste < 0f) m_DeLuatPeste = Time.unscaledTime + 0.3f;
            if (Time.unscaledTime < m_DeLuatPeste) return;
            m_DeLuatPeste = -1f;
            Rucsacul.IaCeIncape();   // (there may be room by now: the horse came after them)
            if (Rucsacul.DeLuat.Count > 0) CufarulSat.Arata(this, false);
        }

        /// <summary>Opens one's gear: the inventory, on him (one screen since 24 December 2026, asked by the author). Opened
        /// from the book, its "Înapoi" goes back there (asked by the author); otherwise it is "Închide".</summary>
        public void DeschideEchipamentul(FangsHonor.Lupta.Grupul.Membru pe = null)
        {
            System.Action inapoi = null;
            if (m_Cartea != null && m_Cartea.Deschis)
            {
                int fila = m_Cartea.FilaDeschisa;
                inapoi = () => DeschideCartea(fila);
            }
            else if (m_Inventar != null && m_Inventar.Activ) inapoi = m_Inventar.Inapoi;   // opened again over itself: it keeps where it goes back to
            DeschideInventarul(pe, inapoi);
        }

        /// <summary>Opens the inventory (interfata_actul2.md), on one of the group (null: the last one), with where its
        /// "Înapoi" goes (null: it has "Închide").</summary>
        public void DeschideInventarul(FangsHonor.Lupta.Grupul.Membru pe = null, System.Action inapoi = null)
        {
            if (tema == null) return;
            if (obiecte != null) s_Obiecte = obiecte;
            Rucsacul.Obiecte = obiecte != null ? obiecte : s_Obiecte;
            if (m_Inventar == null) m_Inventar = InventarulGrupului.Creeaza(this, m_Canvas, tema);
            bool avea = FereastraDeschisa;
            InchideCelelalte(m_Inventar);
            Fisa(null, null);
            Arata(m_Inventar.transform, () => m_Inventar.Arata(true, pe, inapoi), avea);
        }

        // closes the windows other than the one about to open (its blurred screen stays)
        void InchideCelelalte(Component pastreaza)
        {
            if (m_Cartea != null && m_Cartea != pastreaza && m_Cartea.Deschis) m_Cartea.Arata(false);
            if (m_Inventar != null && m_Inventar != pastreaza && m_Inventar.Activ) m_Inventar.Arata(false);
        }

        /// <summary>Esc or the right button with something open: closes the book or the inventory (which goes back to the
        /// book when it was opened from there). A talk is not cut short (as in Act 1: closed halfway it kept what
        /// its lines had done and lost what was to come; in someone's menu Esc is "La revedere.", heard by the
        /// dialogue itself), and the chest, the small panels and the cards at the beginning hear their own keys. True =
        /// something is open (closed now or not): the caller stays in its view.</summary>
        public bool InchideFereastra()
        {
            if (PovesteaSat.Deschisa || PanouMic.Deschis != null || CufarulSat.Deschis != null || MeniulJocului.Deschis != null || CartoaneInceput.Deschise) return true;
            if (InchideCartea()) return true;
            if (m_Inventar == null || !m_Inventar.Activ) return false;
            Fisa(null, null);
            m_Inventar.Iesi();
            return true;
        }

        /// <summary>Opens the book (interfata_actul2.md) at a bookmark: 0 the group, 1 the abilities, 2 the missions, 3 the
        /// journal (-1: at what is new, else where it was left), on one of the group or on a mission.</summary>
        public void DeschideCartea(int fila = -1, FangsHonor.Lupta.Grupul.Membru pe = null, string misiune = null)
        {
            if (tema == null || tema.cartea == null) return;
            if (fila < 0 && m_LoculMisiunii != null && m_LoculMisiunii.Inchide()) return;   // (from the place it lit on the map: back to its page)
            if (m_Cartea == null) m_Cartea = CarteaJocului.Creeaza(m_Canvas, tema, mb => DeschideEchipamentul(mb), ArataPeHarta);
            bool avea = FereastraDeschisa;
            InchideCelelalte(m_Cartea);
            Fisa(null, null);
            Arata(m_Cartea.transform, () => m_Cartea.Arata(true, fila, pe, misiune), avea);
        }

        /// <summary>Leaves the inventory or the book for a view ("Deschide harta", on Kaia's map in the inventory).</summary>
        public void MergiLa(string vedere)
        {
            InchideCelelalte(null);
            Fisa(null, null);
            mergi?.Invoke(vedere);
        }

        /// <summary>Opens the game's menu (the button "Meniu"), over the blurred screen; the village and the walk wait for it.</summary>
        public void DeschideMeniul()
        {
            if (tema == null || m_Prinde || FereastraDeschisa) return;
            Fisa(null, null);
            var m = MeniulJocului.Creeaza(m_Canvas, tema.FontTitlu);
            Arata(m.transform, () => m.gameObject.SetActive(true), false);
        }

        /// <summary>Closes the book, if it is open.</summary>
        public bool InchideCartea()
        {
            if (m_Cartea == null || !m_Cartea.Deschis) return false;
            m_Cartea.Arata(false);
            return true;
        }

        /// <summary>The interface's canvas (the sector's map puts its marker, its ways and its cards on it).</summary>
        public RectTransform Panza => m_Canvas;

        void Update()
        {
            VremeaDrumului.Tine(TimpSat.Momentul);   // the weather changes by itself, in the village and on the road
            VeziDeLuat();
            VeziZiua();
            if (m_Semne != null && m_FisaSus && !AreMesaj) m_Semne.TineFisa();
            Convoiul.Vezi(this);
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k == null) return;
            // I and C: not over a talk, the chest or a small panel (as in Act 1). Opened over a talk, the window took
            // the screen while the talk under it went on hearing the keys; over the chest or a panel, the blurred
            // screen stayed after it. At an event on the road and in the camp they stay: rations are made there.
            if (PovesteaSat.Deschisa || PanouMic.Deschis != null || CufarulSat.Deschis != null || MeniulJocului.Deschis != null || CartoaneInceput.Deschise) return;
            if (k.iKey.wasPressedThisFrame)
            {
                if (InventarulGrupului.Deschis) InchideFereastra();
                else DeschideInventarul();
            }
            if (k.cKey.wasPressedThisFrame)
            {
                if (CarteaJocului.Deschisa) InchideCartea();
                else DeschideCartea();
            }
        }

        // the windows that stand over the screen blurred; a talk and the small panels don't (back from the merchant's goods,
        // the talk under them must show again)
        static bool PesteEcran => CarteaJocului.Deschisa || InventarulGrupului.Deschis || EchipamentulGrupului.Deschis
                                  || CufarulSat.Deschis != null || MeniulJocului.Deschis != null;

        void LateUpdate()
        {
            if (m_Fundal != null && m_Fundal.gameObject.activeSelf && !m_Prinde && !PesteEcran) m_Fundal.gameObject.SetActive(false);
            // the map's icon hides under the night's camp and while one talks; shown, it keeps its dimness (written
            // here every frame, so this is where it must be right: it used to come back whole, as if Kaia's map were there)
            if (m_Harta != null && m_HartaSpre != null)
            {
                bool ascunsa = TaberaNoptii.Deschisa || PanouEveniment.Deschis || m_HudAscuns;   // (behind the box of an event half of it stuck out)
                m_HartaGrup.alpha = ascunsa ? 0f : AlfaHarta;
                m_HartaGrup.blocksRaycasts = !ascunsa;
            }
            if (m_Fisa == null) return;
            if (m_Mesaj > 0f)
            {
                m_Mesaj -= Time.unscaledDeltaTime;   // the time to read it, however fast the game's hours pass
                m_MesajTine -= Time.unscaledDeltaTime;
                if (m_Mesaj <= 0f) m_FisaGrup.alpha = 0f;
            }
            if (m_Ascunde > 0f)
            {
                m_Ascunde -= Time.unscaledDeltaTime;
                if (m_Ascunde <= 0f) m_FisaGrup.alpha = 0f;
            }
            if (m_FisaGrup.alpha <= 0f) return;
            var r = m_Canvas.rect;
            // on the big map, a sector's card at the left, under the coins (asked by the author) and the pinned note
            var monede = m_Nota != null ? m_Nota.Rt : m_Bara != null ? m_Bara.PlacaMonede : null;
            if (m_HartaMare && m_FisaLoc && monede != null)
            {
                var c = new Vector3[4];
                monede.GetWorldCorners(c);
                var jos = (Vector2)m_Canvas.InverseTransformPoint(c[0]) - r.min;
                m_Fisa.anchoredPosition = new Vector2(jos.x, jos.y - 14f);
                return;
            }
            // over the pinned note: at its right, so that the note stays whole to read
            if (m_Nota != null && m_Mesaj <= 0f && !FereastraDeschisa && RectTransformUtility.RectangleContainsScreenPoint(m_Nota.Rt, Mouse, null))
            {
                var c = new Vector3[4];
                m_Nota.Rt.GetWorldCorners(c);
                m_Fisa.anchoredPosition = (Vector2)m_Canvas.InverseTransformPoint(c[2]) - r.min + new Vector2(10f, 0f);
                return;
            }
            // of something in the picture: beside it, never over it
            if (LangaTinta(r)) return;
            // next to the mouse, kept on the screen
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, Mouse, null, out var p);
            p -= r.min;
            var s = m_Fisa.sizeDelta;
            if (m_FisaDeasupra != null)
            {
                var c = new Vector3[4];
                m_FisaDeasupra.GetWorldCorners(c);
                float sus = m_Canvas.InverseTransformPoint(c[1]).y - r.min.y, st = Mathf.Clamp(p.x - s.x / 2f, 8f, r.width - 8f - s.x);
                if (m_Vorbele != null && m_Vorbele.Foaia is { } foaie)
                {
                    foaie.GetWorldCorners(c);
                    if (st < m_Canvas.InverseTransformPoint(c[2]).x - r.min.x) sus = Mathf.Max(sus, m_Canvas.InverseTransformPoint(c[1]).y - r.min.y);
                }
                m_Fisa.anchoredPosition = new Vector2(st, sus + 6f + s.y);
                return;
            }
            float x = p.x + 26f, y = p.y - 26f;
            if (x + s.x > r.width - 8f) x = p.x - 18f - s.x;
            if (y - s.y < 8f) y = p.y + 18f + s.y;
            m_Fisa.anchoredPosition = new Vector2(x, y);
        }
    }
}
