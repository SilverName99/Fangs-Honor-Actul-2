using System;
using System.Collections.Generic;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The fight's interface, in the style of the author's mockup (13 December 2026). At the top left the round's row:
    /// faces in rings (the one at turn big, in a gold ring with a magic glow; ours in bronze, the enemies in red; those
    /// who have acted dimmed at the end), linked by a bar with gold diamonds at its ends. At the top middle the day/night
    /// clock hanging from the top edge, with the round beside it; at the top right the weather in a small frame. Over
    /// each fighter (above the head on the high line, under the feet on the low one) his health bar, red for health and
    /// grey for armour, with what is on him: small squares with their number for what lasts a time, round medallions for the
    /// signs. At the bottom, across the whole width, the dark panel with
    /// the blue banners at its ends and three parts: the one at turn (portrait on a sky after the weather, name, health
    /// and armour bars, numbers with icons), his 4 abilities in gold frames with Defend, Swap places and Flee, and the
    /// group's items. Under the mouse: an ability's explanation with its 2×3 grids (navy window, gold frame) and a
    /// fighter's card (red for enemies). Behind every face, a sky after the weather (and the night). On the ground, the
    /// gold ring under the one at turn and red rings under the targets. Built in code from <see cref="TemaInterfata"/>;
    /// <see cref="LuptaPeRunde"/> drives it through the methods and callbacks below.
    /// </summary>
    public partial class InterfataLupta : MonoBehaviour
    {
        public TemaInterfata tema;
        public ObiecteGrup obiecte;
        public AsezareLupta asezare;

        [Tooltip("Cât se rotește camera în jurul luptei spre tabăra care e la rând, în grade (cerut de autor: rămâne pe mijloc și se rotește 2–3 grade, ca și cum ar porni spre spatele taberei de la rând; doar de efect).")]
        public float orbita = 2.5f;

        // what the player picks (LuptaPeRunde listens)
        public Action<Abilitate> laAbilitate;
        public Action<InLupta> laTinta;
        /// <summary>An empty place chosen for "Schimbă locul".</summary>
        public Action<int> laLoc;
        public Action laAsteapta, laSchimba, laFugi, laGrup;

        /// <summary>What "Fugi" does now and what it costs, in few words (the line under the mouse).</summary>
        public Func<string> ceFaceFuga;
        public Action<int> laObiect;

        /// <summary>Whether the one at turn can use an ability now (from his place, with a target in reach). Set by the fight.</summary>
        public Func<InLupta, Abilitate, bool> poateFolosi;

        /// <summary>The counts of the group's items left.</summary>
        public readonly List<int> cateObiecte = new List<int>();

        /// <summary>The one at turn has used an item: one a turn, so the shelf dims till the next turn of ours. Set by the fight.</summary>
        public bool ObiectFolosit { get; set; }

        const float k_PanouL = 1920f, k_PanouH = 280f;
        const float k_SteagL = 80f, k_SteagH = 146f, k_SteagPeste = 12f;   // the banner, and how far its fold stands over the panel's rim
        const float k_Relief = 1.5f;   // how far an engraving at the panel's ends stands off its dark edge
        const float k_DFata = 60f;   // the faces are built this wide and scaled

        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color CremStins => new Color(0.75f, 0.7f, 0.62f);
        static Color Auriu => new Color(1f, 0.84f, 0.5f);

        Forme m_Forme;
        RectTransform m_Canvas, m_Panou, m_Rand, m_BaraRand, m_Bare;
        Camera m_CamUi;
        CanvasGroup m_Sus, m_Abilitati, m_Jos, m_PanouGrup;
        RectTransform m_JosRT;   // the bottom panel: hidden, it slides down out of the screen with the camera
        UnityEngine.UI.Image m_ButonAscunde;
        bool m_Ascuns, m_PesteOchi;
        float m_CamY0, m_CamSus, m_CamViteza, m_CamX0, m_Unghi, m_UnghiViteza;
        FangsHonor.Camere.OrbitaCamerei m_Orbita;
        ConturLuptator m_Contur;
        CeasZiNoapte m_Ceas;
        UnityEngine.UI.Image m_Portret, m_PortretCer, m_Vreme, m_PanouUmbra, m_ViataBara, m_ArmuraBara;
        UnityEngine.UI.RawImage m_PortretLoc;   // the spot of the land behind the portrait (Camere.ZonaPortret)

        /// <summary>The spot of the land behind the faces, drawn live; null without one (the painted skies then).</summary>
        Texture m_Loc
        {
            get
            {
                var z = Camere.ZonaPortret.Activa;
                return z != null ? z.Textura : null;
            }
        }
        TextMeshProUGUI m_Nume, m_ViataText, m_ArmuraText, m_Info;
        readonly TextMeshProUGUI[] m_Cifre = new TextMeshProUGUI[5];
        readonly UnityEngine.UI.Image[] m_ButAbil = new UnityEngine.UI.Image[4], m_IcoAbil = new UnityEngine.UI.Image[4], m_GlowAbil = new UnityEngine.UI.Image[4];
        readonly List<UnityEngine.UI.Image> m_IcoObiecte = new List<UnityEngine.UI.Image>();
        readonly List<TextMeshProUGUI> m_CateText = new List<TextMeshProUGUI>();
        readonly List<UnityEngine.UI.Image> m_Buline = new List<UnityEngine.UI.Image>();
        readonly List<Medalion> m_MedRand = new List<Medalion>();
        RectTransform m_Explicatie, m_Carte, m_CarteL;
        TextMeshProUGUI m_ExTitlu, m_ExSub, m_ExText, m_CarteText, m_CarteLNume, m_CarteLViata, m_CarteLText;
        UnityEngine.UI.Image m_CarteLFond;
        /// <summary>The ability's card: its width.</summary>
        const float k_ExL = 300f;
        Medalion m_CarteLFata;
        MiniGrila m_ExGrila;
        PanoulGrupului m_Grupul;
        FangsHonor.Sat.CarteaJocului m_CarteaDrumului;   // the journey's own book: before a fight on the road, the abilities are chosen in it, as everywhere
        bool m_DinCarte;                                  // it is open: what was chosen in it is taken over as it closes

        class Bara
        {
            public RectTransform root;
            public UnityEngine.UI.Image viata, armura, capat, disc, rama, scut;
            public TextMeshProUGUI numar, cifra, cifraArmura, plus;   // his health and armour in numbers, and "+N" for the statuses with no room
            public int viataScrisa = -1, armuraScrisa = -1, gardaScrisa = -1, restul;
            public UnityEngine.UI.Image[] stari, rame, semne, buline;   // a state's picture in its square; the same in a round medallion (a sign); the badge of its number
            public TextMeshProUGUI[] cifre;
            public int[] cifraPusa;
            public Stare[] ce;   // what each square shows, for its explanation under the mouse
            public Vector3 sus, jos;   // over the head and under the feet, from where he stands (taken once)
            public bool masurat;
        }
        readonly Dictionary<InLupta, Bara> m_BareLuptatori = new Dictionary<InLupta, Bara>();
        Bara m_StareBara;   // the status square whose explanation shows (the mouse on it)
        int m_StareIdx;
        readonly Dictionary<InLupta, Vector3> m_Crestet = new Dictionary<InLupta, Vector3>();   // over the head, from where he stands (taken once)

        InLupta m_Curent, m_SubMouse;
        bool m_AlJucatorului, m_Intunecat, m_MouseDinUi;
        Abilitate m_Aleasa;
        readonly List<InLupta> m_Tinte = new List<InLupta>();
        // the empty places one can step into (Schimbă locul), each with a ring on the ground, and the one under the mouse
        readonly List<int> m_Goale = new List<int>();
        readonly Dictionary<int, SpriteRenderer> m_IneleGoale = new Dictionary<int, SpriteRenderer>();
        int m_LocSubMouse = -1;
        bool m_Muta;   // the player is choosing where to move
        string m_Face = "";   // what the one at turn does, when it is not the player's to say
        RectTransform m_Indemn, m_SemnObiecte;   // the line between the abilities and the buttons; the items' rule, over their shelf
        TextMeshProUGUI m_IndemnText, m_SemnObiecteText;
        UnityEngine.UI.Image m_GrupIco;   // the group's book, under the round's row
        bool m_PesteGrup;
        UnityEngine.UI.Image m_GlowSchimba;
        bool m_CereMutare;
        Func<string> m_CeFace;   // what the button under the mouse does (null = none of the three)
        readonly List<InLupta> m_Loviti = new List<InLupta>();   // all the chosen ability would strike, aimed at the one under the mouse
        bool m_Clipire;   // the ones a foe aims at flicker (the outline is theirs meanwhile)
        readonly Dictionary<InLupta, SpriteRenderer> m_Inele = new Dictionary<InLupta, SpriteRenderer>();
        MomentulZilei m_Timp;
        int m_VremeAratata = -1, m_CerArtat = -1;
        bool m_Gata;

        void Start()
        {
            if (asezare == null) asezare = FindAnyObjectByType<AsezareLupta>();
            m_Timp = FindAnyObjectByType<MomentulZilei>();
            // on the road, what the group has left; in a try-out (F2), as many as at the start
            if (obiecte != null) foreach (var o in obiecte.obiecte) cateObiecte.Add(LuptaPeRunde.PeDrum ? Grupul.CateObiecte(o) : o.cate);
            Construieste();
            m_Gata = true;
            if (m_CamUi != null)
            {
                m_CamY0 = m_CamUi.transform.position.y;
                m_CamX0 = m_CamUi.transform.position.x;
                m_Orbita = FangsHonor.Camere.OrbitaCamerei.Pe(m_CamUi);
                m_Contur = ConturLuptator.Pe(m_CamUi);   // the glow round the one under the mouse
            }
            var lov = FindAnyObjectByType<Lovitura>();
            if (lov != null) lov.susPanou = SusPanou;
            if (laAbilitate == null)   // no fight driving it: a still preview (the first ally at turn, the order by speed)
            {
                poateFolosi ??= (l, a) => ReguliLupta.PoateFolosi(l, a, asezare);
                laAbilitate = a => Tinte(a, a == null ? null : ReguliLupta.Tinte(m_Curent, a, asezare));
                StartCoroutine(Previzualizare());
            }
            Actualizeaza();
        }

        System.Collections.IEnumerator Previzualizare()
        {
            yield return null;   // the fighters are put on the field in AsezareLupta.Start
            if (asezare == null || asezare.aliatiPusi.Count == 0) yield break;
            var toti = new List<InLupta>(Toti());
            toti.Sort((a, b) => b.Viteza.CompareTo(a.Viteza));
            var primul = asezare.aliatiPusi[0];
            toti.Remove(primul);
            Runda = 1;
            Rand(primul, toti, new List<InLupta>());
            CelLaRand(primul, true);
        }

        // ---------------------------------------------------------------- building

        void Construieste()
        {
            m_Forme = new Forme();
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
                es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            m_Canvas = Ui.Nou("Interfata lupta", transform);
            var c = m_Canvas.gameObject.AddComponent<Canvas>();
            // in the camera's space, on the strike's layer: the strike's images and the weapon's trail (lower) come out
            // from behind the panel (asked by the author), its blood and numbers (higher) over it; the blurred fight
            // and the drops on the screen go under it
            m_CamUi = Camera.main;
            c.renderMode = RenderMode.ScreenSpaceCamera;
            c.worldCamera = m_CamUi;
            c.planeDistance = 1f;
            c.sortingLayerName = "Ecran";
            c.sortingOrder = -12;
            var scaler = m_Canvas.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            m_Canvas.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // what fades away during a strike: everything but the panel
            var sus = Ui.Nou("Sus", m_Canvas);
            Ui.Umple(sus);
            m_Sus = sus.gameObject.AddComponent<CanvasGroup>();

            // the health bars over the fighters, under everything else
            m_Bare = Ui.Nou("Bare", sus);
            Ui.Umple(m_Bare);

            // the round's row, on its bar with diamonds at the ends
            m_Rand = Ui.Nou("Randul rundei", sus);
            Ui.Pune(m_Rand, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(760f, 110f), new Vector2(18f, -10f));
            var bara = Ui.Imagine("Bara", m_Rand, tema.baraRand);
            bara.type = UnityEngine.UI.Image.Type.Sliced;
            bara.pixelsPerUnitMultiplier = 1.4f;
            bara.raycastTarget = false;
            m_BaraRand = bara.rectTransform;

            // the clock, standing again at the top (the author had it turned upside down, then back), the round beside it
            m_Ceas = CeasZiNoapte.Creeaza(sus, tema, 170f, true);
            var cr = (RectTransform)m_Ceas.transform;
            Ui.Pune(cr, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), cr.sizeDelta, new Vector2(-40f, -10f));

            // the weather, in a small frame
            var vf = Ui.Imagine("Vremea", sus, tema.sectiune);
            vf.type = UnityEngine.UI.Image.Type.Sliced;
            vf.pixelsPerUnitMultiplier = 2.6f;
            Ui.Pune(vf.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(92f, 86f), new Vector2(-18f, -12f));
            m_Vreme = Ui.Imagine("Iconita", vf.rectTransform, tema.vremeSenin);
            Ui.Umple(m_Vreme.rectTransform, 14f, 12f);
            m_Vreme.preserveAspect = true;
            m_Vreme.raycastTarget = false;
            var vm = LaMouse.Pe(vf.gameObject);
            vm.intra = () => { int v = m_Timp != null ? m_Timp.VremeaCurenta : 0; ArataCarte(EfectVreme.Nume(v), EfectVreme.Text(v), vf.rectTransform, 0f); };
            vm.iese = AscundeCarte;

            // beside the weather, an eye that hides the whole interface, to look at the land (asked by the author); it
            // stays, faint, while the rest is hidden, to bring it back (also H)
            var ba = Ui.Imagine("Ascunde", m_Canvas, tema.sectiune);
            ba.type = UnityEngine.UI.Image.Type.Sliced;
            ba.pixelsPerUnitMultiplier = 3f;
            Ui.Pune(ba.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(64f, 60f), new Vector2(-120f, -25f));
            var ochi = Ui.Imagine("Ochi", ba.rectTransform, m_Forme.ochi, Auriu);
            Ui.Umple(ochi.rectTransform, 12f, 12f);
            ochi.preserveAspect = true;
            ochi.raycastTarget = false;
            m_ButonAscunde = ba;
            var am = LaMouse.Pe(ba.gameObject);
            am.intra = () =>
            {
                m_PesteOchi = true;
                Actualizeaza();
                if (!m_Ascuns) ArataCarte("Ascunde interfața (H)", "Doar peisajul; încă un clic o aduce înapoi.", ba.rectTransform, 0f);
            };
            am.iese = () => { m_PesteOchi = false; AscundeCarte(); Actualizeaza(); };
            am.clic = () => Ascunde(!m_Ascuns);
            ConstruiesteMeniul();   // the game's menu, beside it (InterfataLupta.Meniu.cs)
            ConstruiesteRitmul();   // the pace, beside that, and what has just happened, under the clock (InterfataLupta.Ritmul.cs)

            // the group's book, under the row
            var carte = Ui.Imagine("Grupul", sus, tema.grupul);
            carte.preserveAspect = true;
            Ui.Pune(carte.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(72f, 44f), new Vector2(26f, -112f));
            m_GrupIco = carte;
            var gm = LaMouse.Pe(carte.gameObject);
            gm.intra = () =>
            {
                m_PesteGrup = true;
                ColoreazaCartea();
                ArataCarte("Cartea (C)", !LuptaPeRunde.PeDrum || m_Aseaza ? $"Abilitățile fiecăruia: alege cel mult {AbilitatiActive.CelMult} active."
                    : "Abilitățile fiecăruia, explicate." + (PoateCartea ? "" : " Se deschide la tura ta."), carte.rectTransform, 0f);
            };
            gm.iese = () => { m_PesteGrup = false; AscundeCarte(); ColoreazaCartea(); };
            gm.clic = () => DeschideGrupul(!GrupulDeschis);
            gm.poate = () => PoateCartea;

            ConstruiestePanoul();
            ConstruiesteFerestrele();
            ConstruiestePrognoza();
            m_Grupul = PanoulGrupului.Creeaza(m_Canvas, tema, m_Forme, asezare, Actualizeaza, CerPe);
        }

        void ConstruiestePanoul()
        {
            // the dark panel across the whole width of the screen, however wide (asked by the author), the banners at
            // its ends; its three parts and the gold diamonds in the middle
            var jos = Ui.Nou("Jos", m_Canvas);
            jos.anchorMin = Vector2.zero;
            jos.anchorMax = new Vector2(1f, 0f);
            jos.pivot = new Vector2(0.5f, 0f);
            jos.sizeDelta = new Vector2(0f, k_PanouH);
            jos.anchoredPosition = Vector2.zero;
            m_Jos = jos.gameObject.AddComponent<CanvasGroup>();
            m_JosRT = jos;
            var pim = Ui.Imagine("Panou", jos, tema.panou);
            pim.type = UnityEngine.UI.Image.Type.Sliced;
            pim.pixelsPerUnitMultiplier = 1.2f;
            // past the screen's edges by the image's soft, ragged rim, so the frame sits flush with them (asked by the author)
            pim.rectTransform.anchorMin = Vector2.zero;
            pim.rectTransform.anchorMax = Vector2.one;
            pim.rectTransform.offsetMin = new Vector2(-12f, -8f);
            pim.rectTransform.offsetMax = new Vector2(12f, 0f);
            m_Panou = Ui.Nou("Continut", jos);
            m_PanouGrup = m_Panou.gameObject.AddComponent<CanvasGroup>();
            Ui.Pune(m_Panou, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(k_PanouL, k_PanouH), Vector2.zero);
            foreach (var (x, y) in new[] { (960f, k_PanouH - 6f), (960f, 6f) })
            {
                var dm = Ui.Imagine("Diamant", m_Panou, tema.diamant);
                Ui.Pune(dm.rectTransform, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(27f, 26f), new Vector2(x, y));   // only the rhombus, without the bars of edging beside it
                dm.raycastTarget = false;
            }

            // decorations from our world, engraved in gold on the panel's slate like a bas-relief, faint so they do not
            // draw the eye (asked by the author): the mages' tower of Wall II between the one at turn and the actions, an Oath
            // Pillar of Wall III between the actions and the items, both on the same low wall that goes on under the frames
            // (the two ends: Capat, below)
            Decor(tema.decorTurn, new Vector2(767f, 30f), 202f);    // as tall as the pillar, so their walls stand at one height
            Decor(tema.decorStalp, new Vector2(1277f, 30f), 202f);

            // the one at turn (a little narrower than before, to make room for the two ends)
            Sectiune(new Vector2(172f, 24f), new Vector2(570f, 232f));
            var rp = Ui.Imagine("Rama portret", m_Panou, tema.ramaAbilitate);
            rp.raycastTarget = false;
            Ui.Pune(rp.rectTransform, Vector2.zero, Vector2.zero, new Vector2(204f, 204f), new Vector2(188f, 38f));
            var interior = Ui.Nou("Interior", rp.rectTransform);
            // right under the frame's inner edge (34 of its 806 px, ~8.6 here), so no dark band shows between them
            // (asked by the author); the square's corners stay under the frame's cut corners
            Ui.Umple(interior, 8f, 8f);
            interior.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            m_PortretCer = Ui.Imagine("Cer", interior, tema.cerSenin);
            Ui.Umple(m_PortretCer.rectTransform);
            m_PortretCer.raycastTarget = false;
            m_PortretLoc = Ui.Nou("Locul", interior).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            Ui.Umple(m_PortretLoc.rectTransform);
            m_PortretLoc.raycastTarget = false;
            m_PortretLoc.enabled = false;
            m_Portret = Ui.Imagine("Portret", interior, null);
            Ui.Umple(m_Portret.rectTransform);
            m_Portret.preserveAspect = true;
            m_Portret.raycastTarget = false;
            rp.transform.SetAsLastSibling();   // the gold frame over the portrait
            interior.SetParent(m_Panou, true);
            interior.SetSiblingIndex(rp.transform.GetSiblingIndex());

            m_Nume = Ui.Text("Nume", m_Panou, "", 30f, Auriu, TextAlignmentOptions.MidlineLeft, tema.FontTitlu);
            Ui.Pune(m_Nume.rectTransform, Vector2.zero, Vector2.zero, new Vector2(310f, 40f), new Vector2(410f, 196f));
            (m_ViataBara, m_ViataText) = BaraPanou(new Vector2(410f, 164f), tema.inima, new Color(0.82f, 0.14f, 0.1f), 172f);
            (m_ArmuraBara, m_ArmuraText) = BaraPanou(new Vector2(410f, 130f), tema.scutMic, new Color(0.7f, 0.7f, 0.74f), 172f);
            var linie = Ui.Imagine("Linie", m_Panou, null, new Color(0.85f, 0.66f, 0.32f, 0.55f));
            Ui.Pune(linie.rectTransform, Vector2.zero, Vector2.zero, new Vector2(302f, 2f), new Vector2(410f, 120f));
            linie.raycastTarget = false;
            var ico = new[] { tema.viteza, tema.precizie, tema.daune, tema.eschiva, tema.critic };
            // two columns, as in the mockup: speed, damage and crit on the left, precision and dodge on the right
            var pos = new[] { new Vector2(410f, 100f), new Vector2(568f, 100f), new Vector2(410f, 77f), new Vector2(568f, 77f), new Vector2(410f, 54f) };
            for (int i = 0; i < 5; i++)
            {
                var ic = Ui.Imagine("Iconita", m_Panou, ico[i]);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, Vector2.zero, new Vector2(0f, 0.5f), new Vector2(24f, 24f), pos[i]);
                m_Cifre[i] = Ui.Text("Cifra", m_Panou, "", 19f, Crem, TextAlignmentOptions.MidlineLeft, tema.font);
                Ui.Pune(m_Cifre[i].rectTransform, Vector2.zero, new Vector2(0f, 0.5f), new Vector2(150f, 28f), pos[i] + new Vector2(34f, 0f));
            }

            // the abilities and the three buttons
            Sectiune(new Vector2(792f, 24f), new Vector2(460f, 232f));
            var ab = Ui.Nou("Abilitati", m_Panou);
            Ui.Pune(ab, Vector2.zero, Vector2.zero, new Vector2(460f, 232f), new Vector2(792f, 24f));
            m_Abilitati = ab.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                var x = 18f + i * 108f;
                m_GlowAbil[i] = Ui.Imagine("Stralucire", ab, tema.ramaAbilitate, new Color(1f, 0.8f, 0.35f, 0f));
                Ui.Pune(m_GlowAbil[i].rectTransform, Vector2.zero, Vector2.zero, new Vector2(112f, 112f), new Vector2(x - 7f, 106f));
                m_GlowAbil[i].raycastTarget = false;
                m_IcoAbil[i] = Ui.Imagine("Iconita", ab, null);
                Ui.Pune(m_IcoAbil[i].rectTransform, Vector2.zero, Vector2.zero, new Vector2(86f, 86f), new Vector2(x + 6f, 119f));
                m_IcoAbil[i].raycastTarget = false;
                m_ButAbil[i] = Ui.Imagine("Abilitate", ab, tema.ramaAbilitate);
                Ui.Pune(m_ButAbil[i].rectTransform, Vector2.zero, Vector2.zero, new Vector2(98f, 98f), new Vector2(x, 113f));
                var m = LaMouse.Pe(m_ButAbil[i].gameObject);
                m.intra = () => ArataExplicatia(k);
                m.iese = AscundeExplicatia;
                m.clic = () => ApasaAbilitatea(k);
                m.poate = () => m_Aseaza || m_Curent != null && k < m_Curent.active.Count && (poateFolosi == null || poateFolosi(m_Curent, m_Curent.active[k]));
            }
            // behind the button, the glow that asks for a move when nothing can be used from his place
            m_GlowSchimba = Ui.Imagine("Stralucire schimba", ab, m_Forme.halo, new Color(1f, 0.8f, 0.35f, 0f));
            Ui.Pune(m_GlowSchimba.rectTransform, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(240f, 104f), new Vector2(243f, 54f));
            m_GlowSchimba.raycastTarget = false;
            ButonActiune(ab, 18f, 130f, "Așteaptă", tema.actiuneAsteapta, () => "Așteaptă: sari peste tura asta.", () => laAsteapta?.Invoke());   // in place of Defend (decided by the author)
            ButonActiune(ab, 154f, 178f, "Schimbă locul", tema.actiuneSchimba, () => "Schimbă locul: treci alături. Îți ia tura.", () => laSchimba?.Invoke());
            ButonActiune(ab, 338f, 102f, "Fugi", tema.actiuneFugi, () => ceFaceFuga?.Invoke() ?? "Fugi din luptă.", () => laFugi?.Invoke());
            ConstruiesteIndemnul(ab);
            m_Info = Ui.Text("Info", m_Panou, "", 24f, Crem, TextAlignmentOptions.Center, tema.font);
            Ui.Pune(m_Info.rectTransform, Vector2.zero, Vector2.zero, new Vector2(440f, 220f), new Vector2(802f, 30f));
            m_Info.fontStyle = FontStyles.Italic;

            // the group's items: one shelf with a common frame (the section), two rows of four boxes as big and as far apart
            // as the abilities' (asked by the author); the item fills about 3/4 of its box, its count in a small round badge
            // in the corner; the empty boxes sunk in and darker
            Sectiune(new Vector2(1302f, 24f), new Vector2(446f, 232f));
            for (int i = 0; i < 8; i++)
            {
                int k = i;
                var o = obiecte != null && i < obiecte.obiecte.Count ? obiecte.obiecte[i] : null;
                var poz = new Vector2(1314f + (i % 4) * 108f, i < 4 ? 141f : 33f);
                var fund = Ui.Imagine("Fund", m_Panou, Adancit, o == null ? new Color(0f, 0f, 0f, 0.82f) : new Color(0f, 0f, 0f, 0.4f));
                fund.raycastTarget = false;
                Ui.Pune(fund.rectTransform, Vector2.zero, Vector2.zero, new Vector2(88f, 88f), poz + new Vector2(5f, 5f));
                var slot = Ui.Imagine("Obiect", m_Panou, tema.ramaAbilitate, o == null ? new Color(0.5f, 0.45f, 0.4f) : Color.white);
                Ui.Pune(slot.rectTransform, Vector2.zero, Vector2.zero, new Vector2(98f, 98f), poz);
                if (o == null) { slot.raycastTarget = false; continue; }
                var ic = Ui.Imagine("Iconita", slot.rectTransform, o.iconita);
                Ui.Umple(ic.rectTransform, 12f, 12f);   // about 3/4 of the box
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                m_IcoObiecte.Add(ic);
                var bul = Ui.Imagine("Bulina", slot.rectTransform, Bulina);
                bul.raycastTarget = false;
                Ui.Pune(bul.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(28f, 28f), new Vector2(-4f, 4f));
                var t = Ui.Text("Cate", bul.rectTransform, "", 16f, Crem, TextAlignmentOptions.Center, tema.font);
                Ui.Umple(t.rectTransform);
                t.fontStyle = FontStyles.Bold;
                m_CateText.Add(t);
                m_Buline.Add(bul);
                var m = LaMouse.Pe(slot.gameObject);
                m.intra = () => ArataCarte(o.nume, o.descriere + (Selectat != null && Selectat.aliat ? $"\n<i>Pentru {Selectat.Nume}. Un clic pe alt aliat îl alege pe el.</i>" : "") + "\n<i>Unul pe tură, înaintea abilității.</i>", slot.rectTransform, 10f);
                m.iese = AscundeCarte;
                m.clic = () => { if (m_AlJucatorului && !m_Intunecat && cateObiecte[k] > 0) laObiect?.Invoke(k); };
                m.poate = () => m_AlJucatorului && !m_Intunecat && cateObiecte[k] > 0 && !ObiectFolosit && !LuptaPeRunde.FaraObiecte;   // (lit on the shelf)
            }
            // what there is to say of them, on a strip of parchment on the panel's rim over the shelf: whom they are for, when it is not
            // the one at turn, or that this turn's one is used (accepted by the author: one item a turn, before the ability; after one
            // is used the shelf dims till the next turn of ours)
            m_SemnObiecte = Hartie("Un obiect pe tura", m_Panou, new Rect(0.12f, 0.45f, 0.76f, 0.07f));
            Ui.Pune(m_SemnObiecte, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(338f, 26f), new Vector2(1525f, 267f));
            m_SemnObiecteText = Ui.Cerneala(Ui.Text("Text", m_SemnObiecte, "", 15f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            Ui.Umple(m_SemnObiecteText.rectTransform, 8f, 1f);
            m_SemnObiecteText.textWrappingMode = TextWrappingModes.NoWrap;
            m_SemnObiecteText.enableAutoSizing = true;
            m_SemnObiecteText.fontSizeMin = 12f;
            m_SemnObiecteText.fontSizeMax = 15f;

            ConstruiesteDrumul();

            // at the two ends, big, without frames, in the middle of their squares and touching their edges (asked by the
            // author): the Sol Library on the left, the dragon's eye on the right, its pupil glowing a little
            var biblioteca = Capat(jos, tema.decorBiblioteca, false, 172f, null);
            if (biblioteca != null)
            {
                // the same air on both sides, between the rim's gold line (16) and the frame beside it (172), and whole under
                // the banner's point, which used to cover its dome (asked by the author, 25 December 2026); off the ornament
                // in the panel's corner, its spire as high as the point (it stands beside it, so 4 higher is still clear)
                biblioteca.rama = 20f;
                biblioteca.spatiu = 4f;
                biblioteca.jos = 30f;
                biblioteca.steag = new Vector2(k_SteagL + 6f, k_PanouH + k_SteagPeste - k_SteagH + 4f);
                biblioteca.relief = new Vector2(-k_Relief, k_Relief);
            }
            if (tema.decorOchiPiatra != null) Capat(jos, tema.decorOchiPiatra, true, 1748f, new Vector2(0.606f, 0.47f), true);   // carved in the slate
            else Capat(jos, tema.decorOchi, true, 1748f, new Vector2(0.496f, 0.475f));

            // one banner, at the left end, draped over the panel's top rim and flowing down in folds (asked by the author:
            // only one, the same rhombus, but lying differently on the panel)
            {
                var st = Ui.Imagine("Steag", jos, tema.steag);
                st.preserveAspect = true;
                st.raycastTarget = false;
                Ui.Pune(st.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(k_SteagL, k_SteagH), new Vector2(k_SteagL / 2f, k_SteagPeste));   // its fold over the panel's rim
            }

            // darker during a strike
            m_PanouUmbra = Ui.Imagine("Umbra", jos, null, new Color(0f, 0f, 0f, 0.78f));   // linear blending: about half as bright
            Ui.Umple(m_PanouUmbra.rectTransform, 10f, 10f);
            m_PanouUmbra.enabled = false;
        }

        /// <summary>The line between the abilities and the buttons, on a strip of Act 1's parchment: what the one at turn has
        /// to do when none of his abilities can be used, how to choose the place to move to, or what the button under the mouse does.</summary>
        void ConstruiesteIndemnul(RectTransform parinte)
        {
            m_Indemn = Hartie("Indemn", parinte, new Rect(0.12f, 0.45f, 0.76f, 0.07f));
            Ui.Pune(m_Indemn, Vector2.zero, new Vector2(0.5f, 0f), new Vector2(424f, 29f), new Vector2(229f, 81f));
            m_IndemnText = Ui.Cerneala(Ui.Text("Text", m_Indemn, "", 16.5f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            Ui.Umple(m_IndemnText.rectTransform, 8f, 1f);
            m_IndemnText.textWrappingMode = TextWrappingModes.NoWrap;
            m_IndemnText.enableAutoSizing = true;
            m_IndemnText.fontSizeMin = 12f;
            m_IndemnText.fontSizeMax = 16.5f;
            m_Indemn.gameObject.SetActive(false);
        }

        /// <summary>That line, and whether it asks for a move ("Schimbă locul" glows then).</summary>
        (string text, bool muta) Indemnul(InLupta c)
        {
            if (m_Muta) return ("Alege un aliat de alături sau un loc gol. Îți ia tura.", false);
            if (c.active.Exists(a => a != null && (poateFolosi == null || poateFolosi(c, a)))) return (null, false);
            int col = ReguliLupta.ColoanaMaiBuna(c);
            if (col < 0) return ("Nicio țintă la îndemână.", false);
            string de = AsezareLupta.Loc(c.loc).coloana switch { 0 => "Din față", 1 => "De la mijloc", _ => "Din spate" };
            string spre = col switch { 0 => "în față", 1 => "la mijloc", _ => "în spate" };
            return ($"{de} nu merge niciuna: treci {spre}.", true);
        }

        /// <summary>
        /// A decoration engraved in gold on the slate, standing on <paramref name="jos"/> (its bottom middle): as tall as
        /// <paramref name="inaltime"/>, or as wide as <paramref name="latime"/>. Faint, with a dark edge under it, as if cut in.
        /// </summary>
        UnityEngine.UI.Image Decor(Sprite sp, Vector2 jos, float inaltime, float latime = 0f)
        {
            if (sp == null) return null;
            var marime = inaltime > 0f ? new Vector2(inaltime * sp.rect.width / sp.rect.height, inaltime) : new Vector2(latime, latime * sp.rect.height / sp.rect.width);
            var umbra = Ui.Imagine("Decor umbra", m_Panou, sp, new Color(0f, 0f, 0f, 0.55f));
            umbra.raycastTarget = false;
            Ui.Pune(umbra.rectTransform, Vector2.zero, new Vector2(0.5f, 0f), marime, jos + new Vector2(1.5f, -1.5f));
            var d = Ui.Imagine("Decor", m_Panou, sp, new Color(1f, 0.92f, 0.78f, 0.4f));
            d.raycastTarget = false;
            Ui.Pune(d.rectTransform, Vector2.zero, new Vector2(0.5f, 0f), marime, jos);
            return d;
        }

        /// <summary>
        /// An engraving at one end of the panel, in the middle of the empty square there, as big as it lets it (asked by the
        /// author), strong gold with a dark edge under it, as if cut in, or carved in the slate itself (<paramref name="inPiatra"/>)
        /// (<see cref="CapatPanou"/> sizes it to the screen). <paramref name="pupila"/>: where a dragon's pupil is in the image.
        /// </summary>
        CapatPanou Capat(RectTransform panou, Sprite sp, bool dreapta, float marginePartii, Vector2? pupila, bool inPiatra = false)
        {
            if (sp == null) return null;
            // carved in the slate: the stone itself, as it is (no dark edge under it, no gold tint), its pupil glowing less
            var umbra = Ui.Imagine("Capat " + sp.name, panou, sp, inPiatra ? new Color(0f, 0f, 0f, 0f) : new Color(0f, 0f, 0f, 0.6f));
            umbra.raycastTarget = false;
            var c = umbra.gameObject.AddComponent<CapatPanou>();
            c.panou = panou;
            c.dreapta = dreapta;
            c.marginePartii = marginePartii;
            c.imagine = new Vector2(sp.rect.width, sp.rect.height);
            var d = Ui.Imagine("Gravura", umbra.rectTransform, sp, inPiatra ? Color.white : new Color(1f, 0.94f, 0.82f, 0.9f));
            d.raycastTarget = false;
            Ui.Umple(d.rectTransform);
            if (!inPiatra) d.rectTransform.anchoredPosition = new Vector2(-k_Relief, k_Relief);   // the dark under it shows a little below and right
            // the gold one: a still, faint warm light on its pupil; the one in stone has its own, carved in, and nothing
            // over it (the author does not want the eye to flicker)
            if (pupila == null || inPiatra) return c;
            var p = Ui.Imagine("Pupila", d.rectTransform, Lupta.EfecteLumina.Halou, new Color(1f, 0.74f, 0.3f, 0.3f));
            p.raycastTarget = false;
            p.rectTransform.anchorMin = pupila.Value - new Vector2(0.055f, 0.23f);   // an oval round the slit, growing with the eye
            p.rectTransform.anchorMax = pupila.Value + new Vector2(0.055f, 0.23f);
            p.rectTransform.offsetMin = p.rectTransform.offsetMax = Vector2.zero;
            return c;
        }

        static Sprite s_Adancit, s_Bulina;

        /// <summary>A box sunk in: darker towards its edges, as if its walls threw a shadow inside.</summary>
        static Sprite Adancit => s_Adancit != null ? s_Adancit : s_Adancit = Desen("Adancit", 64, (x, y) =>
        {
            float e = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
            float sus = Mathf.Clamp01((y - 0.35f) / 0.65f);   // the light comes from above: the top wall shades more
            return new Color(1f, 1f, 1f, Mathf.Clamp01(0.55f + 0.45f * Mathf.SmoothStep(0.55f, 1f, e) + 0.25f * sus));
        });

        /// <summary>The small round badge of an item's count: dark, with a thin gold rim.</summary>
        internal static Sprite Bulina => s_Bulina != null ? s_Bulina : s_Bulina = Desen("Bulina", 64, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y);
            float a = Mathf.Clamp01((1f - r) * 32f);
            var aur = new Color(0.86f, 0.66f, 0.3f);
            var fond = Color.Lerp(new Color(0.16f, 0.12f, 0.09f), new Color(0.07f, 0.05f, 0.04f), (1f - y) * 0.5f);
            float rama = Mathf.Clamp01((r - 0.78f) * 30f);
            var c = Color.Lerp(fond, aur, rama);
            return new Color(c.r, c.g, c.b, a);
        });

        static Sprite s_Punct;

        /// <summary>A white dot with a dark rim: where one stands, on the ability's small grid.</summary>
        internal static Sprite Punct => s_Punct != null ? s_Punct : s_Punct = Desen("Punct", 32, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y), alb = Mathf.Clamp01((0.68f - r) * 14f);
            return new Color(alb, alb, alb, Mathf.Clamp01((1f - r) * 14f));
        });

        static Sprite s_InelGol;

        /// <summary>The icon of <see cref="Efect.Dezmeticire"/>: the ring of the stunned one, empty of its stars, in steel.</summary>
        internal static Sprite InelGol => s_InelGol != null ? s_InelGol : s_InelGol = Desen("Inel gol", 64, (x, y) =>
        {
            float u = (x * 0.98f + y * 0.2f) / 0.84f, v = (y * 0.98f - x * 0.2f) / 0.46f, r = Mathf.Sqrt(u * u + v * v);
            if (r < 0.01f) return Color.clear;
            float gx = u / 0.84f, gy = v / 0.46f, d = Mathf.Abs(r * (r - 1f)) / Mathf.Sqrt(gx * gx + gy * gy);   // how far from the ring's middle
            float metal = Mathf.Clamp01((0.135f - d) * 18f), l = Mathf.Lerp(0.42f, 0.86f, 0.75f - d * 3.3f + 0.25f * y);
            return new Color(Mathf.Lerp(0.1f, l * 0.97f, metal), Mathf.Lerp(0.09f, l, metal), Mathf.Lerp(0.08f, l * 1.04f, metal), Mathf.Clamp01((0.2f - d) * 18f));
        });

        /// <summary>A small sprite drawn in code from a colour for each point (x and y from -1 to 1).</summary>
        static Sprite Desen(string nume, int w, Func<float, float, Color> f)
        {
            var tex = new Texture2D(w, w, TextureFormat.RGBA32, false) { name = nume, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[w * w];
            for (int y = 0; y < w; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = f((x + 0.5f) / w * 2f - 1f, (y + 0.5f) / w * 2f - 1f);
            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, w), new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>One of the panel's three parts: a dark field with a thin gold edge.</summary>
        void Sectiune(Vector2 pos, Vector2 marime)
        {
            var s = Ui.Imagine("Sectiune", m_Panou, tema.sectiune);
            s.type = UnityEngine.UI.Image.Type.Sliced;
            s.pixelsPerUnitMultiplier = 1.6f;
            s.raycastTarget = false;
            Ui.Pune(s.rectTransform, Vector2.zero, Vector2.zero, marime, pos);
        }

        /// <summary>A bar of the panel with its icon and numbers before it: health or armour.</summary>
        /// <summary>A panel bar's colour reaching that part of the way (none at 0, asked by the author). An image without
        /// a sprite ignores fillAmount and draws whole, so the bar is cut to length instead.</summary>
        static void UmpleBara(UnityEngine.UI.Image plin, float f)
        {
            f = Mathf.Clamp01(f);
            var rt = plin.rectTransform;
            float w = ((RectTransform)rt.parent).rect.width - 4f;
            plin.gameObject.SetActive(f * w >= 1f);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = new Vector2(0f, 1f);
            rt.offsetMin = new Vector2(2f, 2f);
            rt.offsetMax = new Vector2(2f + f * w, -2f);
        }

        (UnityEngine.UI.Image, TextMeshProUGUI) BaraPanou(Vector2 pos, Sprite icon, Color culoare, float lungime = 290f)
        {
            var ic = Ui.Imagine("Iconita", m_Panou, icon);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            Ui.Pune(ic.rectTransform, Vector2.zero, Vector2.zero, new Vector2(26f, 26f), pos);
            var t = Ui.Text("Text", m_Panou, "", 21f, Crem, TextAlignmentOptions.MidlineLeft, tema.font);
            Ui.Pune(t.rectTransform, Vector2.zero, Vector2.zero, new Vector2(90f, 28f), pos + new Vector2(36f, -1f));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            var fond = Ui.Imagine("Bara", m_Panou, null, new Color(0.05f, 0.04f, 0.04f, 1f));
            Ui.Pune(fond.rectTransform, Vector2.zero, Vector2.zero, new Vector2(lungime, 18f), pos + new Vector2(130f, 4f));
            fond.raycastTarget = false;
            var plin = Ui.Imagine("Plin", fond.rectTransform, null, culoare);
            Ui.Umple(plin.rectTransform, 2f, 2f);   // how far it reaches: UmpleBara
            plin.raycastTarget = false;
            var luciu = Ui.Imagine("Luciu", plin.rectTransform, null, new Color(1f, 1f, 1f, 0.18f));   // a little shine on top
            luciu.rectTransform.anchorMin = new Vector2(0f, 0.55f);
            luciu.rectTransform.anchorMax = Vector2.one;
            luciu.rectTransform.offsetMin = luciu.rectTransform.offsetMax = Vector2.zero;
            luciu.raycastTarget = false;
            var rama = Ui.Imagine("Rama", fond.rectTransform, tema.sectiune);
            rama.type = UnityEngine.UI.Image.Type.Sliced;
            rama.pixelsPerUnitMultiplier = 8f;
            rama.fillCenter = false;
            Ui.Umple(rama.rectTransform, -2f, -2f);
            rama.raycastTarget = false;
            return (plin, t);
        }

        /// <summary>One of the three buttons under the abilities: the leather strap of what does something (Benzi.Fel.Fapta),
        /// its icon and its name on one row; together they span the abilities' boxes above (18 to 440). Under the mouse, the
        /// line above them says what it does and what it costs (<paramref name="ce"/>).</summary>
        void ButonActiune(RectTransform parinte, float x, float latime, string text, Sprite ico, Func<string> ce, Action apasat)
        {
            var b = Benzi.Buton(Benzi.Fel.Fapta, parinte, tema, text, () => { if (m_AlJucatorului && !m_Intunecat) apasat(); },
                                ico, litera: 14.5f, literaMin: 12f, multiplicator: Benzi.MultiplicatorMic * 1.2f, margine: 20f, nume: text);
            Ui.Pune(b.rt, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(latime, 44f), new Vector2(x + latime * 0.5f, 54f));
            if (b.iconita != null) Ui.Pune(b.iconita.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(21f, 21f), new Vector2(20f, 0f));
            b.text.rectTransform.offsetMin = new Vector2(ico != null ? 42f : 20f, b.text.rectTransform.offsetMin.y);
            b.mouse.intra += () => { m_CeFace = ce; Actualizeaza(); };
            b.mouse.iese += () => { if (m_CeFace == ce) { m_CeFace = null; Actualizeaza(); } };
            m_ButoaneTura.Add(b.gameObject);
        }

        void ConstruiesteFerestrele()
        {
            // a small card (weather, items, the book), the ability's explanation, a fighter's card
            m_Carte = Fereastra("Carte", tema.fereastra, 380f, 150f, out m_CarteText);

            // the ability under the mouse, short, as in DD (asked by the author, 17 December 2026: no more description in
            // words): the places as small squares on top (gold: from where; red: whom it reaches; green: ours), its name,
            // what kind it is, and a few short lines of numbers and effects, each in its colour
            m_Explicatie = Fereastra("Explicatie", tema.fereastra, k_ExL, 200f, out m_ExText);
            m_ExGrila = MiniGrila.Creeaza(m_Explicatie, 13f, tema.font, Crem, "", "");
            var gr0 = (RectTransform)m_ExGrila.transform;
            Ui.Pune(gr0, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), gr0.sizeDelta, new Vector2(0f, -22f));
            m_ExTitlu = Ui.Text("Titlu", m_Explicatie, "", 21f, Auriu, TextAlignmentOptions.Top, tema.FontTitlu);
            m_ExSub = Ui.Text("Fel", m_Explicatie, "", 15f, new Color(0.7f, 0.67f, 0.6f), TextAlignmentOptions.Top, tema.font);
            m_ExText.alignment = TextAlignmentOptions.Top;
            m_ExText.fontSize = 17f;
            m_ExText.lineSpacing = -6f;

            // a fighter under the mouse: his face on the sky, his name, health and what he does
            var cl = Ui.Imagine("Luptator", m_Canvas, tema.fereastraRosie);
            cl.type = UnityEngine.UI.Image.Type.Sliced;
            cl.pixelsPerUnitMultiplier = 1.6f;
            cl.raycastTarget = false;
            m_CarteLFond = cl;
            m_CarteL = cl.rectTransform;
            Ui.Pune(m_CarteL, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(400f, 132f), Vector2.zero);
            m_CarteLFata = Medalion.Creeaza(m_CarteL, tema, m_Forme, k_DFata, false, false);
            Ui.Pune((RectTransform)m_CarteLFata.transform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_DFata, k_DFata), new Vector2(66f, 0f));
            m_CarteLFata.transform.localScale = Vector3.one * 1.15f;
            SetRaycast(m_CarteLFata.gameObject, false);
            m_CarteLNume = Ui.Text("Nume", m_CarteL, "", 21f, Auriu, TextAlignmentOptions.TopLeft, tema.FontTitlu);
            Ui.Pune(m_CarteLNume.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(270f, 28f), new Vector2(120f, -16f));
            var inima = Ui.Imagine("Inima", m_CarteL, tema.inima);
            inima.preserveAspect = true;
            inima.raycastTarget = false;
            Ui.Pune(inima.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, 20f), new Vector2(120f, -48f));
            m_CarteLViata = Ui.Text("Viata", m_CarteL, "", 18f, Crem, TextAlignmentOptions.TopLeft, tema.font);
            Ui.Pune(m_CarteLViata.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(240f, 24f), new Vector2(148f, -46f));
            m_CarteLText = Ui.Text("Text", m_CarteL, "", 16f, Crem, TextAlignmentOptions.TopLeft, tema.font);
            Ui.Pune(m_CarteLText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(262f, 70f), new Vector2(120f, -72f));
            m_CarteL.gameObject.SetActive(false);
        }

        /// <summary>A navy window with a gold frame (or another frame), with a text, hidden at first.</summary>
        RectTransform Fereastra(string nume, Sprite rama, float w, float h, out TextMeshProUGUI text)
        {
            var im = Ui.Imagine(nume, m_Canvas, rama);
            im.type = UnityEngine.UI.Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 1.6f;
            im.raycastTarget = false;
            var rt = im.rectTransform;
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(w, h), Vector2.zero);
            text = Ui.Text("Text", rt, "", 18f, Crem, TextAlignmentOptions.TopLeft, tema.font);
            Ui.Umple(text.rectTransform, 34f, 26f);
            text.richText = true;
            rt.gameObject.SetActive(false);
            return rt;
        }

        static void SetRaycast(GameObject go, bool da)
        {
            foreach (var g in go.GetComponentsInChildren<UnityEngine.UI.Graphic>(true)) g.raycastTarget = da;
        }

        /// <summary>Where the panel ends at the top, in pixels from the bottom of the screen; below 0 while it is hidden.</summary>
        public float SusPanou()
        {
            if (m_Ascuns) return -1f;
            var colt = new Vector3[4];
            m_Panou.GetWorldCorners(colt);
            return RectTransformUtility.WorldToScreenPoint(m_CamUi, colt[1]).y;
        }

        /// <summary>Hides the whole interface but its eye, to look at the land; or brings it back.</summary>
        public void Ascunde(bool da)
        {
            m_Ascuns = da;
            if (da) { AscundeCarte(); AscundeExplicatia(); MouseLa(null); if (GrupulDeschis) DeschideGrupul(false); }
            Actualizeaza();
        }

        /// <summary>How much of the screen's height 1080 canvas units are (the scaler matches width and height halfway).</summary>
        float InaltimeScalata() => m_Canvas.rect.height > 0f ? 1080f / m_Canvas.rect.height : 1f;

        /// <summary>True while the interface is hidden.</summary>
        public bool Ascuns => m_Ascuns;

        // ---------------------------------------------------------------- the sky behind the faces

        bool Noapte => m_Timp != null && (m_Timp.Ora >= 20f || m_Timp.Ora < 5.5f);

        /// <summary>The painted sky behind the faces now, for a scene with no spot of its own: the night's at night, otherwise the weather's.</summary>
        public Sprite CerCurent() => tema.Cer(m_Timp != null ? m_Timp.VremeaCurenta : 0, Noapte);

        /// <summary>
        /// The background behind the faces (asked by the author): a fine spot of the scene's own land, drawn live, so it
        /// follows the hour and the weather there (<see cref="Camere.ZonaPortret"/>); without one, the painted sky.
        /// </summary>
        void CerPe(Medalion m) => m.Cer(CerCurent(), m_Loc);

        void PuneCerul()
        {
            if (m_PortretCer != null)
            {
                m_PortretCer.sprite = CerCurent();
                m_PortretCer.enabled = m_Loc == null;
                m_PortretLoc.texture = m_Loc;
                m_PortretLoc.enabled = m_Loc != null;
            }
            foreach (var m in m_MedRand) CerPe(m);
            if (m_CarteLFata != null) CerPe(m_CarteLFata);
        }

        // ---------------------------------------------------------------- what the fight tells it

        /// <summary>The round shown by the clock.</summary>
        public int Runda { set { if (m_Ceas != null) m_Ceas.Runda = value; } }

        /// <summary>The foes' wave, beside the round ("Valul 1 din 2", "Răgaz"); null = they come all at once.</summary>
        public string Val { set { if (m_Ceas != null) m_Ceas.Val = value; } }

        /// <summary>The round's row: who acts now, who comes after him, and who has acted already.</summary>
        public void Rand(InLupta curent, IList<InLupta> urmeaza, IList<InLupta> auJucat)
        {
            if (!m_Gata) return;
            int n = 0;
            float x = 6f, primul = 0f, ultimul = 0f;
            void Pune(InLupta l, float d, bool stins, bool mare)
            {
                if (n >= m_MedRand.Count)
                {
                    var nou = Medalion.Creeaza(m_Rand, tema, m_Forme, k_DFata, false, false);
                    var mm = LaMouse.Pe(nou.transform.Find("Fond").gameObject);
                    mm.intra = () => { if (nou.luptator != null) MouseLa(nou.luptator); };
                    mm.iese = () => MouseLa(null);
                    mm.clic = () => { if (nou.luptator != null) Clic(nou.luptator); };   // as a click on him
                    mm.poate = () => PoateClic(nou.luptator);
                    m_MedRand.Add(nou);
                }
                var m = m_MedRand[n++];
                m.gameObject.SetActive(true);
                m.Arata(l);
                CerPe(m);
                m.Stins(stins);
                // the frame: gold with a moving glow for the one at turn, bronze for ours, red for the enemies
                if (mare) m.PuneRama(tema.inelAur, 0.667f);
                else if (l.aliat) m.PuneRama(tema.medalion, 0.84f);
                else m.PuneRama(tema.inelRosu, 0.84f);
                m.Magic(mare, m_Forme);
                m.Marcheaza(Medalion.Semn.Niciunul);
                var rt = (RectTransform)m.transform;
                float k = d / k_DFata;
                float w = d * (mare ? 1.5f : 1.2f);                  // the face with its frame
                x += w * 0.5f;
                Ui.Pune(rt, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(k_DFata, k_DFata), new Vector2(x, -50f));
                rt.localScale = Vector3.one * k;
                if (n == 1) primul = x;
                ultimul = x;
                x += w * 0.5f + 8f;                                   // the same gap between frames
            }
            if (curent != null) Pune(curent, 66f, false, true);
            foreach (var l in urmeaza) Pune(l, 40f, false, false);
            if (auJucat.Count > 0) x += 8f;
            foreach (var l in auJucat) Pune(l, 30f, true, false);
            for (int i = n; i < m_MedRand.Count; i++) m_MedRand[i].gameObject.SetActive(false);
            // the bar behind them, from the first to past the last, its diamonds just outside
            Ui.Pune(m_BaraRand, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(ultimul - primul + 90f, 22f), new Vector2(primul - 45f, -50f));
            m_BaraRand.SetAsFirstSibling();
        }

        /// <summary>Whose turn it is; the abilities can be used only on the player's own fighters.</summary>
        public void CelLaRand(InLupta l, bool alJucatorului)
        {
            m_Curent = l;
            m_Selectat = null;   // the panel shows the one at turn again
            m_AlJucatorului = alJucatorului;
            m_Aleasa = null;
            m_Face = "";
            m_Atacul = null;
            m_Tinte.Clear();
            m_Goale.Clear();
            m_Muta = false;
            if (!m_Gata) return;
            AscundeExplicatia();
            Actualizeaza();
            SubMouseDinNou();
        }

        /// <summary>What the one at turn does, in a short sentence, when it is not the player's to choose ("Mistrețul
        /// atacă", "Lupul cenușiu 2 e amețit: pierde tura").</summary>
        public void CeFace(string text)
        {
            m_Face = text ?? "";
            if (m_Gata) Actualizeaza();
        }

        /// <summary>The ability chosen and the fighters it can reach (null: none chosen); for "Schimbă locul", also the empty
        /// places he can step into.</summary>
        public void Tinte(Abilitate a, IList<InLupta> tinte, IList<int> goale = null)
        {
            m_Aleasa = a;
            m_Tinte.Clear();
            if (tinte != null) m_Tinte.AddRange(tinte);
            m_Muta = goale != null;
            m_Goale.Clear();
            if (goale != null) m_Goale.AddRange(goale);
            m_LocSubMouse = -1;
            PuneConturul();
            Actualizeaza();
        }

        /// <summary>During a strike: everything fades but the panel, which darkens.</summary>
        public void Intunecat(bool da)
        {
            m_Intunecat = da;
            if (!m_Gata) return;
            if (da) { m_Atacul = null; AscundeExplicatia(); AscundeCarte(); MouseLa(null); }
            Actualizeaza();
        }

        bool m_Sfarsit;

        /// <summary>The fight is over: its page, on Act 1's board, over the darkened fight. The bottom panel stays only as a
        /// slate (it used to show an empty portrait and icons without numbers).</summary>
        public void Sfarsitul(RaportLupta r)
        {
            if (!m_Gata) return;
            if (GrupulDeschis) DeschideGrupul(false);
            if (PanouMic.Deschis != null) PanouMic.Deschis.Inchide();
            if (m_Ascuns) Ascunde(false);
            AscundeCarte();
            AscundeExplicatia();
            MouseLa(null);
            m_Sfarsit = true;
            m_Panou.gameObject.SetActive(false);
            PaginaLuptei.Arata(m_Canvas, tema, m_Forme, r);
        }

        /// <summary>A question on Act 1's small panel, over the fight (it waits meanwhile); a click beside it or Esc closes
        /// it, choosing nothing.</summary>
        public void Intreaba(string titlu, string text, params (string text, Action clic)[] butoane)
        {
            if (!m_Gata) return;
            AscundeCarte();
            AscundeExplicatia();
            MouseLa(null);
            m_PanouPe = 0;
            PanouMic.Arata(m_Canvas, tema.font, titlu, text, false, butoane);
        }

        /// <summary>A word to the player while the fight waits (a teacher's), on Act 1's small panel; its one button (or
        /// Enter, or Space) closes it and does <paramref name="apoi"/>. <paramref name="laStanga"/>: the board stands on our
        /// side, over a lighter veil, so the foes it speaks of stay in sight; <paramref name="laDreapta"/>: on theirs, when it
        /// speaks of ours.</summary>
        public void Mesaj(string titlu, string text, string buton, Action apoi, bool laStanga = false, bool laDreapta = false)
        {
            if (!m_Gata) { apoi?.Invoke(); return; }
            if (GrupulDeschis) DeschideGrupul(false);
            AscundeCarte();
            AscundeExplicatia();
            MouseLa(null);
            var p = PanouMic.Veste(m_Canvas, tema.font, titlu, text, buton, apoi);
            m_PanouPe = laDreapta ? 1 : laStanga ? -1 : 0;
            if (m_PanouPe != 0) p.InLupta(laDreapta);
        }

        const float k_NumarT = 1.3f, k_NumarPas = 0.3f, k_NumarJos = 42f;   // how long one shows; how long after it the next comes, and how far under it
        readonly Dictionary<InLupta, (float de, int rand)> m_Numere = new Dictionary<InLupta, (float, int)>();   // the last one over each: when it starts, how many stand over it

        /// <summary>A number or a word rising over a fighter and fading (damage from bleeding, health given back, "Amețit").
        /// Several at once (a wound, a poison and a lost turn, as his turn begins) come one after another, each under the one
        /// before, so all are read.</summary>
        public void Numar(InLupta l, string text, Color culoare, float marime = 36f)
        {
            if (!m_Gata || l == null) return;
            float de = Time.time;
            int rand = 0;
            if (m_Numere.TryGetValue(l, out var u) && de < u.de + k_NumarT)
            {
                de = Mathf.Max(de, u.de + k_NumarPas);
                rand = (u.rand + 1) % 4;
            }
            m_Numere[l] = (de, rand);
            StartCoroutine(NumarCo(l, text, culoare, marime, de - Time.time, rand));
        }

        Material m_MatNumar;

        System.Collections.IEnumerator NumarCo(InLupta l, string text, Color culoare, float marime, float dupa, int rand)
        {
            var cam = Camera.main;
            if (cam == null) yield break;
            var b = l.Margini();   // where he is now: he may be gone when its turn comes
            float mai = l.Semne != null ? l.Semne.MaiInaltCerut : 0f;   // (reared up: as far up on that drawing as on his own)
            if (dupa > 0f) yield return new WaitForSeconds(dupa);
            var t = Ui.Text("Numar", m_Canvas, text, marime, culoare, TextAlignmentOptions.Center, tema.FontTitlu);
            t.fontStyle = FontStyles.Bold;
            if (m_MatNumar != null) t.fontSharedMaterial = m_MatNumar;   // one outlined material for all of them
            else
            {
                t.outlineWidth = 0.22f;
                t.outlineColor = new Color32(20, 8, 4, 255);
                m_MatNumar = t.fontSharedMaterial;
            }
            t.textWrappingMode = TextWrappingModes.NoWrap;
            var rt = t.rectTransform;
            var local = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(new Vector3(b.center.x, b.center.y + b.extents.y * 0.6f + mai * 0.8f, 0f)))) - new Vector2(0f, rand * k_NumarJos);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(400f, 60f), local);
            for (float s = 0f; s < k_NumarT; s += Time.deltaTime)
            {
                rt.anchoredPosition = local + new Vector2(0f, 70f * Mathf.Sqrt(s / k_NumarT));
                t.alpha = Mathf.Clamp01((k_NumarT - s) / 0.45f);
                rt.localScale = Vector3.one * (1f + 0.25f * Mathf.Exp(-s * 10f));
                yield return null;
            }
            Destroy(t.gameObject);
        }

        /// <summary>Everything shown again from the fighters as they are now.</summary>
        public void Actualizeaza()
        {
            if (!m_Gata || !gameObject.scene.isLoaded) return;   // (the scene going away takes the mouse off a button: the fighters may be gone already)
            // the scene has just opened and nobody is at turn, nor chosen: only the fighters and the panel's slate (a black
            // portrait, bars without numbers and an empty row of the round stood there for a moment, on every road to a fight)
            bool nimeni = m_Curent == null;
            m_PanouGrup.alpha = nimeni ? 0f : 1f;
            m_Sus.alpha = m_Intunecat || m_Ascuns || m_DinCarte || nimeni ? 0f : 1f;
            m_Sus.blocksRaycasts = !m_Intunecat && !m_Ascuns;
            m_Jos.alpha = 1f;   // hidden, it slides down out of the screen as the camera rises (see Update), never leaving a gap
            m_Jos.blocksRaycasts = !m_Ascuns;
            m_PanouUmbra.enabled = m_Intunecat;
            m_ButonAscunde.gameObject.SetActive(!m_Intunecat && !nimeni && !m_DinCarte);
            m_ButonAscunde.color = m_PesteOchi ? new Color(1f, 0.92f, 0.75f, 1f)
                                 : new Color(1f, 1f, 1f, m_Ascuns ? 0.45f : 1f);   // faint while the rest is hidden
            ColoreazaCartea();
            foreach (var m in m_MedRand) if (m.gameObject.activeSelf) m.Actualizeaza();

            // the one at turn, or the comrade clicked on (asked by the author: his health and numbers on the left, and the
            // items go to him); the abilities stay those of the one at turn
            var c = Selectat;
            bool are = c != null && c.fisa != null;
            var cr = m_Curent;
            bool areCr = cr != null && cr.fisa != null;
            m_Portret.enabled = are;
            if (are) m_Portret.sprite = c.fisa.portret;
            m_Nume.text = are ? c.Nume : "";
            float viata = are && c.viataMax > 0 ? (float)c.viata / c.viataMax : 0f;
            int armMax = are ? Mathf.Max(c.armuraMax, c.Armura) : 0;
            UmpleBara(m_ViataBara, viata);
            UmpleBara(m_ArmuraBara, armMax > 0 ? (float)c.Armura / armMax : 0f);
            m_ViataText.text = are ? $"{c.viata}/{c.viataMax}" : "";
            m_ArmuraText.text = !are ? "" : armMax > 0 ? $"{c.Armura}/{armMax}" : "fără armură";
            m_ArmuraText.color = armMax > 0 ? Crem : CremStins;
            m_ArmuraBara.transform.parent.gameObject.SetActive(armMax > 0);
            m_Cifre[0].text = are ? $"Viteză <b>{Cifra(c.VitezaAcum, c.fisa.viteza)}</b>" : "";
            m_Cifre[1].text = are ? $"Precizie <b>{Cifra(c.PrecizieAcum, c.fisa.precizie)}</b>" : "";
            m_Cifre[2].text = are ? $"Daune <b>{Cifra(c.AtacInPlus, 0, DauneAcum(c))}</b>" : "";
            m_Cifre[3].text = are ? $"Eschivă <b>{Cifra(c.Eschiva, c.fisa.eschiva)}</b>" : "";
            m_Cifre[4].text = are ? $"Critic <b>{Cifra(c.Critic, c.fisa.critic, c.Critic + "%")}</b>" : "";
            ActualizeazaDrumul(are && !m_Intunecat ? c : null);   // it stands half over the panel's rim, out of the shade: gone with the items' one

            bool abil = areCr && m_AlJucatorului && !m_Intunecat;
            m_Abilitati.alpha = abil || m_Aseaza ? 1f : 0f;
            m_Abilitati.blocksRaycasts = abil || m_Aseaza;
            m_Info.text = areCr && !m_AlJucatorului && !m_Intunecat && m_Atacul == null ? m_Face : "";
            var (indemn, muta) = abil ? Indemnul(cr) : (m_Aseaza ? CateMerg() : null, false);
            if (abil && indemn == null && c != cr) indemn = $"La rând: {cr.Nume}";   // (the portrait is another's: the abilities are still his)
            if (abil && m_CeFace != null) indemn = m_CeFace();   // the button under the mouse has the line; what stood there comes back after
            m_Indemn.gameObject.SetActive(indemn != null);
            if (indemn != null) m_IndemnText.text = indemn;
            m_CereMutare = muta;
            for (int i = 0; i < 4; i++)
            {
                var a = areCr && i < cr.active.Count ? cr.active[i] : null;
                m_IcoAbil[i].enabled = a != null;
                if (a != null) m_IcoAbil[i].sprite = a.iconita;
                bool poate = a != null && Merge(cr, a);
                m_IcoAbil[i].color = poate ? Color.white : new Color(0.35f, 0.33f, 0.32f, 1f);
                m_ButAbil[i].color = a != null && a == m_Aleasa ? new Color(1f, 0.95f, 0.75f) : poate ? Color.white : new Color(0.6f, 0.55f, 0.5f);
            }
            // (only when there is something to say of them now: the rule itself is on each one's card)
            bool deSpus = abil && (LuptaPeRunde.FaraObiecte || ObiectFolosit || c != cr);
            m_SemnObiecte.gameObject.SetActive(deSpus);
            if (deSpus) m_SemnObiecteText.text = LuptaPeRunde.FaraObiecte ? "La lecție, fără obiecte"
                                               : ObiectFolosit ? "Un obiect pe tură: folosit" : $"Obiectele: pentru {c.Nume}";
            bool raft = abil && !ObiectFolosit && !LuptaPeRunde.FaraObiecte;   // an item can be used now
            for (int i = 0; i < m_CateText.Count; i++)
            {
                bool mai = cateObiecte[i] > 0;
                m_CateText[i].text = cateObiecte[i].ToString();
                m_IcoObiecte[i].color = new Color(1f, 1f, 1f, !mai ? 0.25f : raft ? 1f : 0.45f);
                m_Buline[i].color = new Color(1f, 1f, 1f, mai && raft ? 1f : 0.45f);   // none left, or not now: dimmed
            }
            ActualizeazaAsezarea();
            ActualizeazaInele();
            ActualizeazaBare();
            ActualizeazaPrognoza();
            ActualizeazaPregatite();
        }

        // ---------------------------------------------------------------- the health bars over the fighters

        Bara BaraNoua(InLupta l)
        {
            var b = new Bara();
            b.root = Ui.Nou("Bara " + l.name, m_Bare);
            // the author's bar (14 December 2026): the empty bronze bar behind; in its opening the red of the health and,
            // after it, the grey of the armour, each shown as far as it goes; the bronze frame over them cuts their
            // corners at its bevelled ends (Tools/img/bara_viata.py)
            b.root.sizeDelta = new Vector2(k_BaraL, k_BaraL / k_BaraAspect);   // 10% wider than at first (asked by the author)
            var fond = Ui.Imagine("Fond", b.root, tema.barutaGoala);
            Ui.Umple(fond.rectTransform);
            fond.raycastTarget = false;
            var interior = Ui.Nou("Interior", b.root);
            interior.anchorMin = k_BaraDeschisMin;
            interior.anchorMax = k_BaraDeschisMax;
            interior.offsetMin = interior.offsetMax = Vector2.zero;
            b.armura = Ui.Imagine("Armura", interior, tema.barutaArmura);
            b.viata = Ui.Imagine("Viata", interior, tema.barutaViata);
            foreach (var p in new[] { b.viata, b.armura })
            {
                Ui.Umple(p.rectTransform);
                p.type = UnityEngine.UI.Image.Type.Filled;   // shown as far as it goes, not squeezed
                p.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
                p.fillOrigin = (int)UnityEngine.UI.Image.OriginHorizontal.Left;
                p.raycastTarget = false;
            }
            b.capat = Ui.Imagine("Capat", interior, null, new Color(0.05f, 0.02f, 0.02f, 0.85f));   // the dark line where the red ends
            b.capat.raycastTarget = false;
            b.rama = Ui.Imagine("Rama", b.root, tema.barutaRama);
            Ui.Umple(b.rama.rectTransform);
            b.rama.raycastTarget = false;
            CifreleBarei(b);
            if (l.numar > 0)   // which one of its kind, at the bar's end
            {
                b.disc = Ui.Imagine("Disc", b.root, Bulina);
                b.disc.raycastTarget = false;
                Ui.Pune(b.disc.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(26f, 26f), new Vector2(4f, 0f));
                b.numar = Ui.Text("Nr", b.disc.rectTransform, l.numar.ToString(), 15f, Crem, TextAlignmentOptions.Center, tema.font);
                Ui.Umple(b.numar.rectTransform);
                b.numar.fontStyle = FontStyles.Bold;
            }
            // as many as have room, and one square more for "+N", when there are others
            b.stari = new UnityEngine.UI.Image[k_Stari + 1];
            b.rame = new UnityEngine.UI.Image[k_Stari + 1];
            b.semne = new UnityEngine.UI.Image[k_Stari];
            b.buline = new UnityEngine.UI.Image[k_Stari];
            b.cifre = new TextMeshProUGUI[k_Stari];
            b.cifraPusa = new int[k_Stari];
            b.ce = new Stare[k_Stari + 1];
            for (int i = 0; i <= k_Stari; i++)
            {
                var r = Ui.Imagine("Stare", b.root, tema.sectiune);
                r.type = UnityEngine.UI.Image.Type.Sliced;
                r.pixelsPerUnitMultiplier = 5.2f;   // its frame as thick, for its size, as at 22 px
                // the mouse on it: a card with what it is and what it does (asked by the author)
                int k = i;
                var m = LaMouse.Pe(r.gameObject);
                m.intra = () => ArataStare(b, k);
                m.iese = AscundeStare;
                m.clic = () => Clic(l);   // the bar is his too
                m.poate = () => PoateClic(l);
                // over the bar (asked by the author: under it, those of the low line went under the bottom panel)
                // 35% bigger than at first (asked by the author, 17 December 2026)
                Ui.Pune(r.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(k_StareL, k_StareL), new Vector2(i * (k_StareL + 4f), 5f));
                var ic = Ui.Imagine("Iconita", r.rectTransform, null);
                Ui.Umple(ic.rectTransform, 4f, 4f);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                b.rame[i] = r;
                b.stari[i] = ic;
                if (i < k_Stari)
                {
                    // its number, on a small badge at the corner, as the items' counts
                    var bul = b.buline[i] = Ui.Imagine("Bulina", r.rectTransform, Bulina);
                    bul.raycastTarget = false;
                    bul.enabled = false;
                    Ui.Pune(bul.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(18f, 18f), new Vector2(-4f, 2f));
                    var n = b.cifre[i] = Ui.Text("Cifra", bul.rectTransform, "", 15f, Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font));
                    Ui.Umple(n.rectTransform);
                    n.textWrappingMode = TextWrappingModes.NoWrap;
                    continue;
                }
                ic.enabled = false;
                b.plus = Ui.Text("Plus", r.rectTransform, "", 16f, Crem, TextAlignmentOptions.Center, tema.font);
                Ui.Umple(b.plus.rectTransform);
                b.plus.fontStyle = FontStyles.Bold;
                b.plus.textWrappingMode = TextWrappingModes.NoWrap;
            }
            return b;
        }

        /// <summary>A state in its place over the bar, in one of the two shapes chosen by the author: what lasts a time in a
        /// square, with its number; a sign, spent when it works, in a round medallion.</summary>
        void PuneStarea(Bara b, int i, Stare s, Sprite sp)
        {
            bool semn = Socoteala.Semn(s.efect);
            if (semn && b.semne[i] == null) b.semne[i] = InMedalion(b.rame[i].rectTransform, 3.5f);
            b.rame[i].sprite = semn ? RamaRotunda : tema.sectiune;
            b.rame[i].type = semn ? UnityEngine.UI.Image.Type.Simple : UnityEngine.UI.Image.Type.Sliced;
            b.stari[i].enabled = !semn;
            if (b.semne[i] != null) b.semne[i].transform.parent.gameObject.SetActive(semn);
            (semn ? b.semne[i] : b.stari[i]).sprite = sp;
            if (semn) b.semne[i].rectTransform.localScale = Vector3.one * (s.efect == Efect.ScutLumina ? 1.3f : 1f);   // (an ability's parchment: its worn edges out of the disc)
            int cifra = Socoteala.Cifra(s);
            if (b.cifraPusa[i] != cifra)
            {
                b.cifraPusa[i] = cifra;
                b.cifre[i].text = cifra > 0 ? cifra.ToString() : "";
                b.buline[i].enabled = cifra > 0;
            }
            b.ce[i] = s;
            b.rame[i].gameObject.SetActive(true);
        }

        /// <summary>A picture cut round, inside a round frame (<see cref="RamaRotunda"/>), <paramref name="margine"/> in from its edge.</summary>
        UnityEngine.UI.Image InMedalion(RectTransform rama, float margine)
        {
            var disc = Ui.Imagine("Disc", rama, m_Forme.disc);
            Ui.Umple(disc.rectTransform, margine, margine);
            disc.raycastTarget = false;
            disc.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = false;
            disc.transform.SetSiblingIndex(0);   // under the number
            var ic = Ui.Imagine("Iconita", disc.rectTransform, null);
            Ui.Umple(ic.rectTransform);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            return ic;
        }

        static Sprite s_RamaRotunda;

        /// <summary>The round frame of a sign: a thin gold ring round a dark disc, the light from the top left.</summary>
        static Sprite RamaRotunda => s_RamaRotunda != null ? s_RamaRotunda : s_RamaRotunda = Desen("Rama rotunda", 96, (x, y) =>
        {
            float r = Mathf.Sqrt(x * x + y * y), inel = Mathf.Clamp01((0.095f - Mathf.Abs(r - 0.88f)) * 40f);
            float lumina = Mathf.Clamp01(0.55f + 0.32f * (y - x) / Mathf.Max(0.2f, r) + 0.25f * (0.88f - r) * 8f);
            var aur = Color.Lerp(new Color(0.42f, 0.25f, 0.08f), new Color(1f, 0.86f, 0.52f), lumina);
            var c = Color.Lerp(new Color(0.07f, 0.055f, 0.05f), aur, inel);
            return new Color(c.r, c.g, c.b, Mathf.Clamp01((1f - r) * 30f));
        });

        int m_PanouPe;   // on whose side of the field the small panel stands: -1 ours, 1 the foes', 0 in the middle

        // under it, ends of bars, numbers and the turn's sign would stick out round its edges
        bool SubPanou(InLupta l) => m_PanouPe != 0 && l.aliat == (m_PanouPe < 0) && PanouMic.Deschis != null;

        void ActualizeazaBare()
        {
            if (asezare == null) return;
            var cam = Camera.main;
            foreach (var l in Toti())
            {
                if (!m_BareLuptatori.TryGetValue(l, out var b)) m_BareLuptatori[l] = b = BaraNoua(l);
                bool vede = l.Viu && l.gameObject.activeInHierarchy && !SubPanou(l);
                b.root.gameObject.SetActive(vede);
                if (!vede || cam == null) continue;
                var (pv, pa) = l.Parti();
                b.viata.fillAmount = pv;
                b.armura.fillAmount = pv + pa;
                bool capat = pv > 0.001f && pv < 0.999f;
                b.capat.enabled = capat;
                if (capat)
                {
                    var cr = b.capat.rectTransform;
                    cr.anchorMin = new Vector2(pv, 0f);
                    cr.anchorMax = new Vector2(pv, 1f);
                    cr.sizeDelta = new Vector2(1.5f, 0f);
                    cr.anchoredPosition = Vector2.zero;
                }
                ScrieCifrele(b, l);
                int i = 0;
                b.restul = 0;
                b.ce[k_Stari] = null;
                Socoteala.InOrdine(l.stari, m_StariInOrdine);   // what harms him first
                foreach (var s in m_StariInOrdine)
                {
                    var sp = IconitaStare(s.efect);
                    if (sp == null) continue;
                    if (i >= k_Stari) { b.restul++; b.ce[k_Stari] ??= s; continue; }
                    PuneStarea(b, i++, s, sp);
                }
                for (; i < k_Stari; i++) { b.rame[i].gameObject.SetActive(false); b.ce[i] = null; }
                b.rame[k_Stari].gameObject.SetActive(b.restul > 0);
                if (b.restul > 0) b.plus.text = "+" + b.restul;
                else b.ce[k_Stari] = null;
                if (m_StareBara == b && (b.ce[m_StareIdx] == null || !b.root.gameObject.activeInHierarchy)) AscundeStare();   // it went (ran out, or he fell)
                // above the head on the high line, under the feet on the low one; measured once from where he stands,
                // so the bar does not shake as his sword and breath move his box
                if (!b.masurat)
                {
                    var bb = l.Margini();
                    var p0 = l.transform.position;
                    b.sus = new Vector3(bb.center.x - p0.x, bb.max.y - p0.y + 0.12f, 0f);
                    b.jos = new Vector3(bb.center.x - p0.x, bb.min.y - p0.y - 0.12f, 0f);
                    b.masurat = true;
                }
                bool sus = AsezareLupta.Loc(l.loc).linie == 1;
                var p = l.transform.position;
                var lume = new Vector3(p.x, p.y, 0f) + (sus ? b.sus : b.jos);
                var pos = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(lume)));
                b.root.anchorMin = b.root.anchorMax = new Vector2(0.5f, 0.5f);
                b.root.pivot = new Vector2(0.5f, sus ? 0f : 1f);
                b.root.anchoredPosition = pos;   // the statuses stand over the bar
            }
            DesparteBarele();
        }

        /// <summary>The author's bar: its width against its height, and its opening (where the red and grey show), as parts of
        /// it from its bottom left corner; measured by Tools/img/bara_viata.py.</summary>
        const float k_BaraAspect = 9.156f;
        /// <summary>The bar's width (165, 10% more than the first 150, asked by the author) and the status squares' side
        /// (30, ~35% more than the first 22).</summary>
        const float k_BaraL = 165f, k_StareL = 30f;
        const int k_Stari = 3;   // how many statuses show over a bar
        readonly List<Stare> m_StariInOrdine = new List<Stare>();
        static readonly Vector2 k_BaraDeschisMin = new Vector2(0.0268f, 0.2406f), k_BaraDeschisMax = new Vector2(0.9717f, 0.7594f);

        Sprite IconitaStare(Efect e) => e switch
        {
            Efect.Sangerare => tema.stareSangerare,
            Efect.Ametire => tema.stareAmetit,
            // Garda has no square: it is armour, so it shows on the armour's bar and in its number (ScrieCifrele)
            Efect.Aparat => tema.starePavaza != null ? tema.starePavaza : tema.stareGarda,
            Efect.Marcat => tema.stareMarcat,
            Efect.Incurajare => tema.stareIncurajat,
            Efect.Riposta => tema.stareRiposta,
            Efect.Atac => tema.stareAtac,
            Efect.Orbit => tema.stareOrbit,
            Efect.ScutLumina => tema.stareScutLumina,
            Efect.Zid => tema.stareZid,
            Efect.Ingrozit => tema.stareIngrozit,
            Efect.Vanat => tema.stareVanat,
            Efect.Otrava => tema.stareOtrava,
            Efect.Umbra => tema.stareUmbra,
            Efect.CriticSigur => tema.stareCriticSigur,
            Efect.Dezmeticire => InelGol,
            Efect.Ceata => tema.vremeCeata,
            // neither has Pregatit: a great medallion over his head (InterfataLupta.Pregatite.cs)
            _ => null,
        };

        void LateUpdate()
        {
            if (!m_Gata || m_Intunecat) return;
            ActualizeazaBare();   // the fighters breathe and move: the bars follow them
            FasiaSubCarte();
            PunePregatite();
            PuneSemnulRandului();
            PunePrognoza();
            if (m_Aseaza) PuneAsezarea();
        }

        // ---------------------------------------------------------------- the rings on the ground

        // The rings say whom one can press: they are not of the field, the night's dark does not lie on them.
        static SpriteRenderer Neluminat(SpriteRenderer sr)
        {
            var ef = EfecteLumina.Toate;
            if (ef != null && ef.neluminat != null) sr.sharedMaterial = ef.neluminat;
            return sr;
        }

        void ActualizeazaInele()
        {
            if (asezare == null) return;
            foreach (var l in Toti())
            {
                if (!m_Inele.TryGetValue(l, out var sr) || sr == null)
                {
                    var go = new GameObject("Inel");
                    go.transform.SetParent(l.transform, false);
                    sr = Neluminat(go.AddComponent<SpriteRenderer>());
                    sr.sortingOrder = -100;   // inside the fighter's sorting group, under him
                    m_Inele[l] = sr;
                }
                bool tinta = m_Tinte.Contains(l) || Strapuns(l);
                bool curent = l == m_Curent;
                // to be healed, shielded or cheered on by one of his own side: a greenish gold ring, as our places in the
                // ability's grid; red only for a blow
                bool ajutor = tinta && !m_Muta && m_Curent != null && m_Curent.aliat == l.aliat;
                sr.enabled = (l.Viu || tinta && l.Cazut) && !m_Intunecat && !m_Ascuns && (curent || tinta);
                if (!sr.enabled) continue;
                sr.sprite = curent || ajutor || m_Muta ? tema.inel : tema.inelTinta;   // a swap is not a blow: gold
                bool tare = curent || m_Clipire || l == m_SubMouse || m_Aleasa != null && m_Aleasa.toateDeodata || Strapuns(l) || m_Loviti.Contains(l);
                var nuanta = ajutor ? k_InelAjutor : Color.white;
                sr.color = new Color(nuanta.r, nuanta.g, nuanta.b, tare ? 1f : 0.75f);
                var b = l.Margini();
                float w = Mathf.Min(b.size.x * 0.95f, 3.4f);
                float k = w / sr.sprite.bounds.size.x;
                sr.transform.position = new Vector3(b.center.x + (l.Semne != null ? l.Semne.MutatCerut : 0f), b.min.y + 0.05f, l.transform.position.z);
                sr.transform.localScale = new Vector3(k / l.transform.lossyScale.x, k / l.transform.lossyScale.y, 1f);
            }
            ActualizeazaIneleGoale();
        }

        const float k_InelGol = 3.4f;   // how wide the ring of an empty place is, in units (as one of ours)

        /// <summary>The rings of the empty places he can step into, on the ground, under all the fighters; before the fight
        /// those of all the places (InterfataLupta.Asezarea.cs), and with the mouse on an ability that does not work from where
        /// he stands, those it works from.</summary>
        void ActualizeazaIneleGoale()
        {
            for (int loc = 0; loc < AsezareLupta.Locuri; loc++)
            {
                bool vede = (m_Aseaza || m_Goale.Contains(loc) || MergeDinLocul(loc)) && !m_Intunecat && !m_Ascuns && m_Curent != null;
                if (!m_IneleGoale.TryGetValue(loc, out var sr) || sr == null)
                {
                    if (!vede) continue;
                    sr = Neluminat(new GameObject("Inel loc gol " + loc).AddComponent<SpriteRenderer>());
                    m_IneleGoale[loc] = sr;
                }
                sr.enabled = vede;
                if (!vede) continue;
                var sg = m_Curent.GetComponent<UnityEngine.Rendering.SortingGroup>();
                if (sg != null) sr.sortingLayerID = sg.sortingLayerID;
                sr.sortingOrder = -1;
                sr.sprite = tema.inel;
                sr.color = new Color(1f, 1f, 1f, m_Aseaza ? TariaLocului(loc) : loc == m_LocSubMouse ? 1f : 0.7f);
                sr.transform.localScale = Vector3.one * (k_InelGol / sr.sprite.bounds.size.x);
                PuneInelulGol(loc, sr);
            }
        }

        void PuneInelulGol(int loc, SpriteRenderer sr)
        {
            var p = asezare.Locul(true, loc);
            sr.transform.position = Vazut(new Vector3(p.x, p.y + 0.05f, m_Curent != null ? m_Curent.transform.position.z : 0f));   // follows the camera's turn
        }

        /// <summary>The empty place under a point of the screen (-1: none): where one would stand there, from his ring up to
        /// his head; of two behind one another, the one whose ring is nearer (he who points at the ring behind wants to leave
        /// the line in front, which may be the lit one).</summary>
        int LocGolLa(Vector2 ecran)
        {
            var cam = Camera.main;
            if (cam == null || m_Goale.Count == 0) return -1;
            Vector2 p = FangsHonor.Camere.OrbitaCamerei.Inapoi(cam.ScreenToWorldPoint(ecran));
            int best = -1;
            float aproape = float.MaxValue;
            foreach (int loc in m_Goale)
            {
                var c = asezare.Locul(true, loc);
                if (Mathf.Abs(p.x - c.x) > k_InelGol * 0.5f || p.y < c.y - 0.35f || p.y > c.y + 7.2f) continue;
                if (Mathf.Abs(p.y - c.y) >= aproape) continue;
                best = loc;
                aproape = Mathf.Abs(p.y - c.y);
            }
            return best;
        }

        /// <summary>The empty place whose ring lies under a point of the fight (-1: none), a little over its edge too.</summary>
        int InelGolLa(Vector2 p)
        {
            if (m_Goale.Count == 0) return -1;
            Vector2 raza = tema.inel.bounds.extents * (k_InelGol * 1.12f / tema.inel.bounds.size.x);
            foreach (int loc in m_Goale)
            {
                var d = p - asezare.Locul(true, loc) - new Vector2(0f, 0.05f);
                if (d.x * d.x / (raza.x * raza.x) + d.y * d.y / (raza.y * raza.y) <= 1f) return loc;
            }
            return -1;
        }

        /// <summary>
        /// The glow round the one under the mouse, gold round ours, red round theirs (asked by the author); with an ability
        /// chosen and him a target, round all it would strike: the whole line for Razele arzătoare, both for Despicătura,
        /// the one behind for Străpungerea (asked by the author).
        /// </summary>
        void PuneConturul()
        {
            if (m_Clipire) return;
            m_Loviti.Clear();
            var l = m_SubMouse;
            if (l != null)
            {
                if (m_Aleasa != null && m_Curent != null && m_Tinte.Contains(l) && asezare != null)
                    m_Loviti.AddRange(Socoteala.Primitori(m_Aleasa, ReguliLupta.Loviti(m_Curent, m_Aleasa, l, asezare), asezare));   // round who takes it: a guard, in place of the one he guards
                else m_Loviti.Add(l);
            }
            if (m_Contur != null) m_Contur.Arata(m_Loviti);
            if (m_Gata) ActualizeazaInele();
        }

        /// <summary>
        /// Before a foe's blow: the ones he aims at show as if the mouse were on them, so it is seen whom he goes for (asked
        /// by the author, 17 December 2026, in place of the flicker): their outline, steady, and beside each the blow with
        /// its chance (in place of the card of the first, proposed by Claude: it covered the round's row); then it goes as
        /// the blow comes.
        /// </summary>
        public System.Collections.IEnumerator Clipeste(IList<InLupta> tinte)
        {
            if (m_Contur == null || tinte == null || tinte.Count == 0) yield break;
            var lista = new List<InLupta>(tinte);
            MouseLa(null);
            m_Clipire = true;
            m_Contur.Arata(lista);
            Actualizeaza();
            yield return new WaitForSeconds(0.85f);
            m_Clipire = false;
            MouseLa(null);
        }

        /// <summary>Whether he is the one behind the target under the mouse, struck too by a piercing blow (Străpungerea).</summary>
        bool Strapuns(InLupta l) => m_Aleasa != null && m_Aleasa.strapunge && m_SubMouse != null && m_SubMouse != l
                                     && m_Tinte.Contains(m_SubMouse) && ReguliLupta.CelDinSpate(m_SubMouse, asezare) == l;

        IEnumerable<InLupta> Toti()
        {
            if (asezare == null) yield break;
            foreach (var l in asezare.aliatiPusi) yield return l;
            foreach (var l in asezare.inamiciPusi) yield return l;
        }

        // ---------------------------------------------------------------- the group's book

        /// <summary>Whether the book can be opened now: not during a strike, nor in the moment before it (a foe's targets
        /// show); on the road only on our turn and before the fight, in a try-out (F2) on theirs too (the foe waits for it).</summary>
        bool PoateCartea => !m_Intunecat && !m_Ascuns && !m_Clipire && (m_AlJucatorului || m_Aseaza || !LuptaPeRunde.PeDrum);

        /// <summary>The book's picture: warm under the mouse, dark while it cannot be opened.</summary>
        void ColoreazaCartea() =>
            m_GrupIco.color = !PoateCartea ? new Color(0.55f, 0.52f, 0.48f) : m_PesteGrup ? new Color(1f, 0.92f, 0.75f) : Color.white;

        /// <summary>Opens or closes the group's panel (on the one at turn, if he is ours).</summary>
        public void DeschideGrupul(bool da)
        {
            if (m_Grupul == null || da && !PoateCartea) return;
            AscundeCarte();
            AscundeExplicatia();
            if (m_DinCarte) { if (!da) InchideCartea(); }
            else if (da && LuptaPeRunde.PeDrum) DeschideCartea();
            else
            {
                m_Grupul.SeAleg = m_Aseaza;
                m_Grupul.Arata(da, m_Curent);
            }
            laGrup?.Invoke();
        }

        // the same book as in the village and on the map, at the abilities of the one chosen on the field, or at turn; once the
        // fight has begun it is only read (the small book of the tests, where everything can be changed, is PanoulGrupului)
        void DeschideCartea()
        {
            if (m_CarteaDrumului == null)
            {
                m_CarteaDrumului = FangsHonor.Sat.CarteaJocului.Creeaza(m_Canvas, tema);
                m_CarteaDrumului.Cer = CerPe;
                m_CarteaDrumului.transform.Find("Umbra").GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0.7f);   // (the fight under it is not blurred, as the village is)
            }
            // it is made for a screen 1080 high, which the village's canvas always is; the fight's is lower in a window wider than
            // 16:9, where its tabs would stand over the edge: there it is drawn a little smaller, whole
            var r = (RectTransform)m_CarteaDrumului.transform;
            float k = Mathf.Min(1f, Mathf.Min(m_Canvas.rect.height / 1080f, m_Canvas.rect.width / 1660f));
            r.localScale = new Vector3(k, k, 1f);
            Ui.Pune(r, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), m_Canvas.rect.size / k, Vector2.zero);
            var el = MembrulLui(m_Curent);   // (at a foe's turn: whoever the book was at)
            m_DinCarte = true;
            m_CarteaDrumului.DoarDeCitit = !m_Aseaza;
            CuVietileDeAcum(true);
            m_CarteaDrumului.Arata(true, FangsHonor.Sat.Noutati.Abilitati, el);
            m_Panou.gameObject.SetActive(false);   // (only its slate stays, as at the end of a fight: "Închide" and the keys' row stood over the numbers)
            Actualizeaza();
        }

        // who he is in the group (null: a foe, or nobody of the group)
        static Grupul.Membru MembrulLui(InLupta l)
        {
            if (l != null && l.fisa != null)
                foreach (var x in Grupul.Membri) if (x.fisa != null && x.fisa.Persoana == l.fisa.Persoana) return x;
            return null;
        }

        void InchideCartea()
        {
            m_DinCarte = false;
            m_CarteaDrumului.Arata(false);
            CuVietileDeAcum(false);
            m_Panou.gameObject.SetActive(true);
            if (!m_CarteaDrumului.DoarDeCitit) foreach (var l in asezare.aliatiPusi) if (l.fisa != null) l.active = l.fisa.ActiveLaInceput();
            Actualizeaza();
        }

        // the book reads the group, whose life and armour change only when the fight is over: while it is open (nothing happens in
        // the fight then) they are those of now, and afterwards what they were
        readonly List<(Grupul.Membru m, int viata, int armura)> m_Dinainte = new List<(Grupul.Membru, int, int)>();

        void CuVietileDeAcum(bool da)
        {
            foreach (var (m, viata, armura) in m_Dinainte) (m.viata, m.armura) = (viata, armura);
            m_Dinainte.Clear();
            if (!da) return;
            foreach (var l in asezare.aliatiPusi)
            {
                var m = MembrulLui(l);
                if (m == null) continue;
                m_Dinainte.Add((m, m.viata, m.armura));
                (m.viata, m.armura) = (Mathf.Max(0, l.viata), Mathf.Max(0, l.armura));
            }
        }

        /// <summary>True while the group's panel is open (the fight waits for it).</summary>
        public bool GrupulDeschis => m_DinCarte || m_Grupul != null && m_Grupul.Deschis;

        // ---------------------------------------------------------------- the mouse

        void Update()
        {
            if (!m_Gata) return;
            int vreme = m_Timp != null ? m_Timp.VremeaCurenta : 0;
            int cer = vreme * 2 + (Noapte ? 1 : 0);
            if (vreme != m_VremeAratata)
            {
                m_VremeAratata = vreme;
                Actualizeaza();
            }
            if (cer != m_CerArtat)
            {
                m_CerArtat = cer;
                m_Vreme.sprite = tema.Vreme(vreme, Noapte);
                PuneCerul();
            }
            // the interface hidden: the camera rises by the panel's height, so the land fills the screen down to its
            // bottom edge (under the panel the road's picture ends); back down when it shows again
            // and it turns a little around the fight towards the side whose turn it is (asked by the author): it stays
            // on the middle and swings 2-3 degrees, as if setting off towards behind us on our turn, behind them on
            // theirs; it never comes back straight
            if (m_CamUi != null)
            {
                float tinta = m_Ascuns ? m_CamUi.orthographicSize * 2f * (k_PanouH / 1080f) * InaltimeScalata() : 0f;
                float tintaUnghi = (m_Curent == null || m_Curent.aliat ? -1f : 1f) * orbita;
                bool misca = Mathf.Abs(tinta - m_CamSus) > 0.0005f || Mathf.Abs(m_CamViteza) > 0.0005f
                          || Mathf.Abs(tintaUnghi - m_Unghi) > 0.0005f || Mathf.Abs(m_UnghiViteza) > 0.0005f;
                if (misca)
                {
                    m_CamSus = Mathf.SmoothDamp(m_CamSus, tinta, ref m_CamViteza, 0.35f, Mathf.Infinity, Time.unscaledDeltaTime);
                    m_Unghi = Mathf.SmoothDamp(m_Unghi, tintaUnghi, ref m_UnghiViteza, 0.8f, Mathf.Infinity, Time.unscaledDeltaTime);
                    var p = m_CamUi.transform.position;
                    m_CamUi.transform.position = new Vector3(m_CamX0, m_CamY0 + m_CamSus, p.z);
                    if (m_Orbita != null) m_Orbita.unghi = m_Unghi;
                    // the panel goes down just as far as the land comes up: under the road's picture there is nothing,
                    // and with the panel gone at once that was seen until the camera got there (told by the author)
                    if (m_JosRT != null && m_Canvas.rect.height > 0f)
                        m_JosRT.anchoredPosition = new Vector2(0f, -m_CamSus * m_Canvas.rect.height / (2f * m_CamUi.orthographicSize));
                }
            }
            if (LaMeniu()) return;
            // the page of the end, or a question: the keys and the mouse are theirs. The group's book hears its own from here, whichever
            // is open over the fight: the fight's, or the journey's
            var carte = Ferestre.Sus is PanoulGrupului || Ferestre.Sus is FangsHonor.Sat.CarteaJocului ? Ferestre.Sus : null;
            if (m_Sfarsit || !Ferestre.LumeaAude && !Ferestre.Aude(carte)) return;
            var tast = Keyboard.current;
            if (tast != null && tast.vKey.wasPressedThisFrame && carte == null) SchimbaViteza();   // (in a blow and in the foes' turn too)
            else if (m_VitezaScrisa != Joc.VitezaLuptei) ScrieViteza();   // (another chosen in the options)
            if (tast != null && tast.hKey.wasPressedThisFrame && !m_Intunecat) Ascunde(!m_Ascuns);
            if (m_Ascuns) return;
            if (m_DinCarte && !m_CarteaDrumului.Deschis) InchideCartea();   // by its own button, or a click beside it
            if (tast != null && tast.gKey.wasPressedThisFrame) DeschideGrupul(!GrupulDeschis);
            if (Ferestre.Inapoi(carte)) { DeschideGrupul(false); return; }
            foreach (var kv in m_IneleGoale) if (kv.Value != null && kv.Value.enabled) PuneInelulGol(kv.Key, kv.Value);
            if (tast != null && tast.cKey.wasPressedThisFrame) { DeschideGrupul(!GrupulDeschis); return; }   // the book has one key everywhere, C (G is the one from before)
            m_GlowSchimba.color = new Color(1f, 0.8f, 0.35f, m_CereMutare ? 0.6f + 0.3f * Mathf.Sin(Time.unscaledTime * 4f) : 0f);
            for (int i = 0; i < 4; i++)   // the chosen ability's frame glows, breathing
                m_GlowAbil[i].color = new Color(1f, 0.8f, 0.35f, m_Curent != null && i < m_Curent.active.Count && m_Curent.active[i] == m_Aleasa
                                                                   ? 0.55f + 0.35f * Mathf.Sin(Time.unscaledTime * 4f) : 0f);
            var mouse = Mouse.current;
            if (mouse == null || m_Intunecat || GrupulDeschis || FangsHonor.Sunete.PanouSunete.Deschis) return;   // not through the sounds panel (F3)
            bool pesteUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (m_Aseaza)
            {
                MouseulAsezarii(mouse, pesteUi);
                return;
            }
            if (!pesteUi)
            {
                var l = LuptatorLa(mouse.position.ReadValue());
                // an empty place to step into, when no one he could swap with is under the mouse
                int loc = l != null && m_Tinte.Contains(l) ? -1 : LocGolLa(mouse.position.ReadValue());
                if (loc >= 0) l = null;
                if (loc != m_LocSubMouse) { m_LocSubMouse = loc; ActualizeazaIneleGoale(); }
                bool clic = mouse.leftButton.wasPressedThisFrame && !Ferestre.PreaDevreme;
                if (loc >= 0 && clic) { laLoc?.Invoke(loc); return; }
                if (l != m_SubMouse && !m_Clipire) MouseLa(l);   // not while a foe's targets show
                if (clic && l != null) Clic(l);
                if (loc >= 0 || PoateClic(l)) CursorJoc.Aprinde();
            }
            else if (m_SubMouse != null && !m_MouseDinUi && !m_Clipire)
                MouseLa(null);
            if (m_SubMouse != null) PuneCarteaLuptatorului(m_SubMouse);
            if (m_Aleasa != null && Ferestre.LumeaInapoi) laAbilitate?.Invoke(null);   // let go of the chosen ability
        }

        /// <summary>
        /// The fighter under a point of the screen. His health bar and its numbers are his too, and the sign of his heavy blow:
        /// the sure way to a small one behind a big one. Of several bodies there: first those the chosen ability can reach, then those with a piece of
        /// them under the point (a box also holds the empty corners round him), then the one in front.
        /// </summary>
        readonly List<InLupta> m_Cautati = new List<InLupta>();

        InLupta LuptatorLa(Vector2 ecran)
        {
            var cam = Camera.main;
            if (cam == null) return null;
            foreach (var kv in m_BareLuptatori) if (PeBara(kv.Value, ecran) || PeSemnulLui(kv.Key, ecran)) return kv.Key;
            Vector2 p = FangsHonor.Camere.OrbitaCamerei.Inapoi(cam.ScreenToWorldPoint(ecran));   // the point of the fight seen there
            InLupta best = null;
            int bestOrdine = int.MinValue;
            m_Cautati.Clear();   // (the same list each time: this runs in every frame)
            if (asezare != null)
            {
                m_Cautati.AddRange(asezare.aliatiPusi);
                m_Cautati.AddRange(asezare.inamiciPusi);
            }
            foreach (var l in m_Cautati)
            {
                if (!(l.Viu || l.Cazut && m_Tinte.Contains(l)) || !l.gameObject.activeInHierarchy) continue;   // a fallen one, only to be raised
                var b = l.Margini();
                // a little narrower than the box (the box takes in the sword and tail)
                if (p.x < b.min.x + b.size.x * 0.12f || p.x > b.max.x - b.size.x * 0.12f || p.y < b.min.y || p.y > b.max.y - b.size.y * 0.05f) continue;
                if (InelGolLa(p) >= 0 && !PeTrup(l, p)) continue;   // beside his legs, the ring of an empty place behind him
                var sg = l.GetComponent<UnityEngine.Rendering.SortingGroup>();
                int o = (sg != null ? sg.sortingOrder : 0) + (PeTrup(l, p) ? 100 : 0) + (m_Tinte.Contains(l) ? 1000 : 0);
                if (o > bestOrdine) { best = l; bestOrdine = o; }
            }
            return best != null ? best : InPozaLa(p);
        }

        /// <summary>Whether a point of the screen is on his health bar: from the disc with his number to the numbers after it.</summary>
        bool PeBara(Bara b, Vector2 ecran)
        {
            if (!b.root.gameObject.activeInHierarchy || !RectTransformUtility.ScreenPointToLocalPointInRectangle(b.root, ecran, m_CamUi, out var p)) return false;
            var r = b.root.rect;
            return p.x > r.xMin - (b.disc != null ? 27f : 3f) && p.x < r.xMax + LatimeaCifrelor(b) && p.y > r.yMin - 6f && p.y < r.yMax + 6f;
        }

        /// <summary>Whether one of his pieces (head, arm, sword) is under a point of the fight.</summary>
        static bool PeTrup(InLupta l, Vector2 p)
        {
            foreach (var r in l.Desene())
            {
                if (!r.enabled || r.sprite == null || !InLupta.AlLui(r)) continue;
                var b = r.bounds;
                if (p.x >= b.min.x && p.x <= b.max.x && p.y >= b.min.y && p.y <= b.max.y) return true;
            }
            return false;
        }

        void MouseLa(InLupta l)
        {
            if (!gameObject.scene.isLoaded) return;   // the scene going away takes the mouse off a face: the fighters may be gone already
            bool pesteUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            m_MouseDinUi = l != null && pesteUi;
            m_SubMouse = l;
            PuneConturul();
            if (l == null)
            {
                m_CarteL.gameObject.SetActive(false);
                // not the card of what the mouse came onto straight from him (a status square, an item, the strip of the road):
                // that one goes when the mouse leaves it
                if (m_StareBara == null && !pesteUi) AscundeCarte();
            }
            else
            {
                // his card: red for an enemy, navy for ours; face on the sky, name, health and what he does
                m_CarteLFond.sprite = l.aliat ? tema.fereastra : tema.fereastraRosie;
                m_CarteLFata.Arata(l);
                CerPe(m_CarteLFata);
                if (l.aliat) m_CarteLFata.PuneRama(tema.medalion, 0.84f); else m_CarteLFata.PuneRama(tema.inelRosu, 0.84f);
                m_CarteLNume.text = l.Nume;
                m_CarteLViata.text = $"{l.viata} / {l.viataMax}" + (l.Armura > 0 ? $"   <color=#c8c8cc>Armură {l.Armura}</color>" : "");
                string stari = "";
                foreach (var s in l.stari.FindAll(x => x.efect != Efect.Pregatit))   // (that one, FisaInamicului says)
                    stari += s.efect == Efect.Aparat && s.dinPartea != null
                        ? $"\n<i>{NumeStare(s.efect)}: îl păzește {s.dinPartea.Nume}, până la tura lui{(s.runde > 1 ? " din runda următoare" : "")}</i>"
                        : Socoteala.Rana(s.efect) ? $"\n<i>{NumeStare(s.efect)}: {SirulRanii(s.tarie, " viață")}</i>"
                        : s.efect == Efect.ScutLumina && s.runde >= Socoteala.FaraTermen ? $"\n<i>{NumeStare(s.efect)}: până oprește o lovitură</i>"
                        : s.efect == Efect.CriticSigur ? $"\n<i>{NumeStare(s.efect)}: la următorul cuțit</i>"
                        : s.efect == Efect.Ceata ? $"\n<i>{NumeStare(s.efect)}: până la următoarea lovitură</i>"
                        : s.efect == Efect.Dezmeticire ? $"\n<i>{NumeStare(s.efect)}: {CatDezmeticit(s)}</i>"
                        : s.efect == Efect.Garda ? $"\n<i>{NumeStare(s.efect)} +{s.tarie}: încă {s.runde} {(s.runde == 1 ? "rundă" : "runde")}</i>"
                        : s.efect == Efect.Atac ? $"\n<i>{NumeStare(s.efect)} +{s.tarie}%: {(s.runde >= Socoteala.FaraTermen ? k_CatBateToba : $"încă {s.runde} {(s.runde == 1 ? "rundă" : "runde")}")}</i>"
                        : $"\n<i>{NumeStare(s.efect)}: încă {s.runde} {(s.runde == 1 ? "rundă" : "runde")}</i>";
                foreach (var d in l.dePeDrum) stari += $"\n<i>{NumeDrum(d.fel)}: {CatDrum(d)}</i>";
                if (l.Cazut) stari += "\n<i>Căzut: îl poate ridica Vindecarea</i>";
                m_CarteLText.text = (l.aliat ? $"Viteză {l.VitezaAcum} · Precizie {l.PrecizieAcum} · Critic {l.Critic}%"
                                             : FisaInamicului(l)) + stari;
                MasoaraCartea(l.aliat ? 400f : 480f);   // a foe's rule takes more room
                m_CarteL.gameObject.SetActive(true);
                m_CarteL.SetAsLastSibling();
                PuneCarteaLuptatorului(l);
                AscundeCarte();
            }
            Actualizeaza();
        }

        /// <summary>The card of a status square under the mouse: what it is, what it does and how long it stays.</summary>
        void ArataStare(Bara b, int k)
        {
            var s = b.ce[k];
            if (s == null || m_Intunecat || m_Ascuns) return;
            var (titlu, text) = k < k_Stari ? ExplicaStare(s) : RestulStarilor(b);
            ArataCarte(titlu, text, b.rame[k].rectTransform, 8f, 300f);
            m_StareBara = b;
            m_StareIdx = k;
        }

        void AscundeStare()
        {
            if (m_StareBara == null) return;
            m_StareBara = null;
            AscundeCarte();
        }

        /// <summary>
        /// A status, short, as in DD (asked by the author, 17 December 2026): its name in its colour, then one line with what
        /// it does (its numbers) and how long it stays, in grey.
        /// </summary>
        static (string, string) ExplicaStare(Stare s)
        {
            string runde = $"<color={k_Gri}>· încă {s.runde} {(s.runde == 1 ? "rundă" : "runde")}</color>";
            string Titlu(string c) => $"<color={c}>{NumeStare(s.efect)}</color>";
            return s.efect switch
            {
                Efect.Sangerare => ($"<color={k_Rosu}>{NumeStare(s.efect)} {s.tarie}</color>", SirulRanii(s.tarie, " viață la tura lui")),
                Efect.Otrava => ($"<color={k_Verde}>{NumeStare(s.efect)} {s.tarie}</color>", SirulRanii(s.tarie, " viață la tura lui")),
                Efect.Dezmeticire => (Titlu(k_Otel), $"Amețeala și Orbirea nu prind <color={k_Gri}>· {CatDezmeticit(s)}</color>"),
                Efect.Ametire => (Titlu(k_Galben), $"Pierde tura {runde}"),
                Efect.Orbit => (Titlu(k_Galben), $"Pierde tura {runde}"),
                Efect.Garda => (Titlu(k_Otel), $"+{s.tarie} armură {runde}"),
                Efect.Aparat => (Titlu(k_Otel), s.dinPartea != null ? $"Loviturile le primește {s.dinPartea.Nume} <color={k_Gri}>· până la tura lui{(s.runde > 1 ? " din runda următoare" : "")}</color>" : "Loviturile le primește un aliat"),
                Efect.Marcat => (Titlu(k_Rosu), $"+{s.tarie}% daune primite {runde}"),
                Efect.Incurajare => (Titlu(k_Galben), $"+{s.tarie} precizie, +{s.tarie}% critic {runde}"),
                Efect.Riposta => (Titlu(k_Galben), $"Răspunde loviturilor de aproape {runde}"),
                Efect.Atac => (Titlu(k_Galben), $"+{s.tarie}% daune {(s.runde >= Socoteala.FaraTermen ? $"<color={k_Gri}>· {k_CatBateToba}</color>" : runde)}"),
                Efect.ScutLumina => (Titlu(k_Galben), "Oprește următoarea lovitură " + (s.runde < Socoteala.FaraTermen ? runde : $"<color={k_Gri}>· până atunci</color>")),
                Efect.Zid => (Titlu(k_Otel), $"Primește loviturile în locul celor din spate {runde}"),
                Efect.Ingrozit => (Titlu(k_Rosu), $"−{s.tarie} precizie, −{s.tarie}% daune {runde}"),
                Efect.Vanat => (Titlu(k_Rosu), $"Primește lovituri cu +{s.tarie} precizie și +{s.tarie}% daune {runde}"),
                Efect.Umbra => (Titlu(k_Albastru), $"+{s.tarie} eschivă <color={k_Gri}>· până la tura următoare</color>"),
                Efect.CriticSigur => (Titlu(k_Galben), $"Următorul cuțit: critic sigur <color={k_Gri}>· până la el</color>"),
                Efect.Ceata => (Titlu(k_Otel), $"Următoarea lovitură trece prin gol <color={k_Gri}>· lumina îl scoate</color>"),
                _ => (NumeStare(s.efect), runde),
            };
        }

        const string k_CatBateToba = "cât bate toba";   // how long what the drum gives lasts

        /// <summary>How long nothing more takes his turn: after a heavy blow spoiled, till he gives another.</summary>
        static string CatDezmeticit(Stare s) => s.runde >= Socoteala.FaraTermen ? "până lovește" : "până după tura lui";

        /// <summary>What a wound still takes, turn after turn: "−3 viață, apoi −2, −1".</summary>
        static string SirulRanii(int cat, string ce)
        {
            string s = $"−{cat}{ce}";
            for (int i = cat - 1; i > 0; i--) s += (i == cat - 1 ? ", apoi −" : ", −") + i;
            return s;
        }

        internal static string NumeStare(Efect e) => e switch
        {
            Efect.Sangerare => "Sângerare",
            Efect.Ametire => "Amețeală",
            Efect.Garda => "Gardă",
            Efect.Aparat => "Pavăză",
            Efect.Marcat => "Însemnare",   // no ability uses it now
            Efect.Incurajare => "Curaj",
            Efect.Riposta => "Ripostă",
            Efect.Atac => "Avânt",
            Efect.Orbit => "Orbire",
            Efect.ScutLumina => "Scut de lumină",
            Efect.Zid => "Zid",
            Efect.Ingrozit => "Groază",
            Efect.Vanat => "Semnul vânătoarei",
            Efect.Otrava => "Otravă",
            Efect.Umbra => "Umbră",
            Efect.CriticSigur => "Pândă",
            Efect.Dezmeticire => "Dezmeticire",
            Efect.Pregatit => "Lovitură pregătită",
            Efect.Ceata => "Ceață",
            _ => "",
        };

        // whether a click on a fighter would do something: one the chosen ability reaches, or a comrade not shown at the left yet
        // (before the fight, any other of ours: he is chosen)
        bool PoateClic(InLupta l) => l != null && (m_Aseaza ? l.aliat && l != m_Curent : m_Aleasa != null && m_Tinte.Contains(l) || l.aliat && l.Viu && l != Selectat);

        void Clic(InLupta l)
        {
            if (m_Aseaza) AlegeOmul(l);
            else if (m_Aleasa != null && m_Tinte.Contains(l)) laTinta?.Invoke(l);
            else if (l != null && l.aliat && l.Viu)
            {
                // a comrade clicked on, whoever's turn it is (asked by the author): he shows on the left and stays chosen,
                // so the items can go to him too
                m_Selectat = l == m_Curent ? null : l;
                Actualizeaza();
            }
        }

        InLupta m_Selectat;

        /// <summary>The one shown on the left of the panel: the comrade clicked on, or else the one at turn. The items go
        /// to him.</summary>
        public InLupta Selectat => m_Selectat != null && m_Selectat.Viu && m_Selectat.gameObject.activeInHierarchy ? m_Selectat : m_Curent;

        /// <summary>The fighter's card, over his head (and inside the screen).</summary>
        void PuneCarteaLuptatorului(InLupta l)
        {
            var cam = Camera.main;
            if (cam == null || !m_CarteL.gameObject.activeSelf) return;
            // measured once, like his health bar, so the card does not bob with his breath and sword (asked by the author); while he
            // lies fallen, each time: kept from there, it stood over his chest, on the words that rise, once he was up again
            bool zace = l.Semne != null && l.Semne.EsteCazut;
            if (zace || !m_Crestet.TryGetValue(l, out var crestet))
            {
                var b = l.Margini();
                var p0 = l.transform.position;
                crestet = new Vector3(b.center.x - p0.x, b.max.y - p0.y, 0f);
                if (!zace) m_Crestet[l] = crestet;
            }
            var p = l.transform.position;
            var local = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(new Vector3(p.x + crestet.x, p.y + crestet.y + (l.Semne != null ? l.Semne.MaiInalt : 0f), 0f))));
            // over his health bar and what else is over his head
            float cap = m_BareLuptatori.TryGetValue(l, out var bara) ? PesteCap(l, bara) + InaltimeaTablitelor(l) : 0f, minim = cap + 2f;
            var r = m_Canvas.rect;
            float liber = r.yMax - k_CeasJos;   // under it nothing stands at the top of the screen
            for (int k = 0; k < 2; k++)
            {
                // over a tall one it would reach up there: it comes down, as far as there is air over his head
                float h = m_CarteL.sizeDelta.y, jumatate = m_CarteL.sizeDelta.x * 0.5f;
                PuneInEcran(m_CarteL, new Vector2(local.x, Mathf.Max(local.y + minim, Mathf.Min(local.y + Mathf.Max(72f, cap + 6f), liber - h))));
                var c = m_CarteL.anchoredPosition;
                bool dreapta = c.x > (k_CeasDeLa + k_CeasPana) * 0.5f;   // on the foes' side
                if (c.y + h < (c.x - jumatate > k_CeasPana ? r.yMax - k_ButoaneJos : liber) + 0.5f)   // (right of the plate only the buttons: the weather's lower rim may go under its edge)
                {
                    if (dreapta) LangaFasie(c, h);   // (the mouse is still on the one just struck: what came of it stays in sight)
                    return;
                }
                // over one as tall as the fog wolf, on the high line, it still does: there it stands beside the day's dial and the round's
                // plate, not over them, on the side he is on, nor over the buttons at the right; a little narrower where it does not fit
                float st = dreapta ? k_CeasPana : r.xMin + 8f, dr = dreapta ? Mathf.Max(k_CeasPana + 360f, r.xMax - k_ButoaneDeLa) : k_CeasDeLa;
                if (m_CarteL.sizeDelta.x > dr - st + 0.5f)
                {
                    MasoaraCartea(dr - st);   // (and higher: placed again)
                    continue;
                }
                m_CarteL.anchoredPosition = new Vector2(Mathf.Clamp(c.x, st + jumatate, dr - jumatate), c.y);
                return;
            }
        }

        const float k_CeasDeLa = -132f, k_CeasPana = 172f, k_CeasJos = 104f;   // the dial and the round's plate, from the middle of the screen; how far down they come
        const float k_ButoaneDeLa = 332f, k_ButoaneJos = 88f;   // the pace, the menu, the eye and the weather, from the right edge; how far down the buttons come

        /// <summary>The fighter's card this wide, and as high as its words then need.</summary>
        void MasoaraCartea(float latime)
        {
            float lat = latime - 138f, ht = m_CarteLText.GetPreferredValues(m_CarteLText.text, lat, 0f).y;
            m_CarteLText.rectTransform.sizeDelta = new Vector2(lat, ht);
            m_CarteL.sizeDelta = new Vector2(latime, Mathf.Max(132f, 72f + ht + 28f));
        }

        void ArataCarte(string titlu, string text, RectTransform langa, float peste, float latime = 380f)
        {
            m_StareBara = null;   // another card in its place (a status square's sets itself again after)
            m_CarteText.text = $"<size=120%><b>{titlu}</b></size>\n{text}";
            m_Carte.gameObject.SetActive(true);
            m_Carte.sizeDelta = new Vector2(latime, 70f + m_CarteText.GetPreferredValues(m_CarteText.text, latime - 68f, 0f).y);
            Vector3[] colt = new Vector3[4];
            langa.GetWorldCorners(colt);
            var sus = UiLaCanvas((colt[1] + colt[2]) * 0.5f);
            var jos = UiLaCanvas((colt[0] + colt[3]) * 0.5f);
            // above it if it is low on the screen, under it if high
            var pos = sus.y < 0f ? sus + new Vector2(0f, peste) : jos - new Vector2(0f, m_Carte.sizeDelta.y + 8f);
            PuneInEcran(m_Carte, pos);
        }

        /// <summary>A point of the screen (pixels), in the canvas's own coordinates.</summary>
        Vector2 EcranLaCanvas(Vector2 ecran)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, ecran, m_CamUi, out var local);
            return local;
        }

        /// <summary>A point of the interface (a corner of one of its pieces), in the canvas's own coordinates.</summary>
        /// <summary>Where a point of the fight is seen, with the camera turned (<see cref="FangsHonor.Camere.OrbitaCamerei"/>).</summary>
        static Vector3 Vazut(Vector3 lume) => FangsHonor.Camere.OrbitaCamerei.Proiecteaza(lume);

        Vector2 UiLaCanvas(Vector3 lume) => EcranLaCanvas(RectTransformUtility.WorldToScreenPoint(m_CamUi, lume));

        void PuneInEcran(RectTransform rt, Vector2 pos)
        {
            var r = m_Canvas.rect;
            pos.x = Mathf.Clamp(pos.x, r.xMin + rt.sizeDelta.x * 0.5f + 8f, r.xMax - rt.sizeDelta.x * 0.5f - 8f);
            pos.y = Mathf.Clamp(pos.y, r.yMin + 8f, r.yMax - rt.sizeDelta.y - 8f);
            rt.anchoredPosition = pos;
            rt.SetAsLastSibling();
        }

        void AscundeCarte() { if (m_Carte != null) m_Carte.gameObject.SetActive(false); }

        // ---------------------------------------------------------------- abilities

        void ApasaAbilitatea(int i)
        {
            if (m_Aseaza)   // before the fight: the book, where they are chosen
            {
                DeschideGrupul(true);
                return;
            }
            var c = m_Curent;
            if (c == null || !m_AlJucatorului || m_Intunecat || i >= c.active.Count) return;
            var a = c.active[i];
            if (poateFolosi != null && !poateFolosi(c, a)) return;
            if (a == m_Aleasa && Time.unscaledTime < m_AleasaDe + 0.35f) return;   // the second click of a double one does not let go of it
            m_AleasaDe = Time.unscaledTime;
            laAbilitate?.Invoke(a == m_Aleasa ? null : a);
        }

        float m_AleasaDe;   // when an ability was last pressed

        void ArataExplicatia(int i)
        {
            var c = m_Curent;
            if (c == null || i >= c.active.Count) return;
            if (m_Aseaza) PesteLoc(-1);   // from where he stands, not from the place the mouse has just left
            var a = c.active[i];
            bool poate = Merge(c, a);
            m_AbilSubMouse = a;
            ActualizeazaIneleGoale();
            m_ExGrila.Arata(a, c.loc);
            var gr = (RectTransform)m_ExGrila.transform;
            float y = -22f - gr.sizeDelta.y + 4f;
            m_ExTitlu.text = a.nume;
            Ui.Pune(m_ExTitlu.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_ExL - 40f, 28f), new Vector2(0f, y));
            y -= 27f;
            m_ExSub.text = FelAbilitate(a);
            Ui.Pune(m_ExSub.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(k_ExL - 40f, 20f), new Vector2(0f, y));
            y -= 26f;
            m_ExText.text = RanduriAbilitate(a, c, poate, asezare);
            float hText = m_ExText.GetPreferredValues(m_ExText.text, k_ExL - 40f, 0f).y;
            m_ExText.rectTransform.anchorMin = m_ExText.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            m_ExText.rectTransform.pivot = new Vector2(0.5f, 1f);
            m_ExText.rectTransform.sizeDelta = new Vector2(k_ExL - 40f, hText);
            m_ExText.rectTransform.anchoredPosition = new Vector2(0f, y);
            m_Explicatie.sizeDelta = new Vector2(k_ExL, -y + hText + 24f);
            m_Explicatie.gameObject.SetActive(true);
            Vector3[] colt = new Vector3[4];
            m_ButAbil[i].rectTransform.GetWorldCorners(colt);
            var sus = UiLaCanvas((colt[1] + colt[2]) * 0.5f);
            if (m_Aseaza) sus.x = Mathf.Max(sus.x, m_Placi[0].rt.anchoredPosition.x + (k_PlacaL + k_ExL) * 0.5f + 12f);   // beside the front places, not over them: they may be what it lights
            PuneInEcran(m_Explicatie, sus + new Vector2(0f, 14f));
        }

        /// <summary>What kind of ability it is, in a word or two: close by, from afar, on ours, on himself.</summary>
        public static string FelAbilitate(Abilitate a) =>
            a.peSine ? "Pe sine" : a.peAliati ? "Pe aliați" : a.deDeparte ? "De la distanță" : "Corp la corp";

        const string k_Gri = "#a39a8c", k_Rosu = "#e2604a", k_Verde = "#a8e05a", k_Galben = "#f0cf6a", k_Otel = "#bcd6f2", k_Albastru = "#8fc4f0";

        /// <summary>
        /// The ability's card in short lines, as in DD (asked by the author): precision, damage and critical for the one who
        /// would use it (with what the ability changes, in grey), then whom it reaches and what it leaves, each in its colour.
        /// With the field (<paramref name="s"/>), the step after it says who comes in his place.
        /// </summary>
        public static string RanduriAbilitate(Abilitate a, InLupta c, bool poate, AsezareLupta s = null)
        {
            var r = new List<string>();
            if (a.PeInamici && c != null) r.Add(a.sigur ? "Nu ratează" : $"Precizie {c.PrecizieCu(a)}" + DeUndePrecizia(a));
            if (a.Loveste && c != null)
            {
                float k = a.daune * (1f + c.AtacInPlus / 100f);
                int min = Mathf.Max(1, Mathf.RoundToInt(c.DauneMin * k)), max = Mathf.Max(1, Mathf.RoundToInt(c.DauneMax * k));
                int mod = Mathf.RoundToInt((a.daune - 1f) * 100f);
                r.Add($"Daune {min}–{max}" + (mod != 0 ? $" <color={k_Gri}>({mod:+0;−0}%)</color>" : ""));
                r.Add($"Critic {c.Critic + a.critic}%" + (a.critic != 0 ? $" <color={k_Gri}>({a.critic:+0;−0})</color>" : ""));
            }
            if (a.Vindeca) r.Add($"<color={k_Verde}>Vindecă {a.vindecareMin}–{a.vindecareMax}</color>" + (a.ridica ? $" <color={k_Gri}>· ridică un căzut</color>" : ""));
            if (a.RefaceArmura) r.Add($"<color={k_Otel}>Armură +{a.armuraMin}–{a.armuraMax}</color>");
            if (a.peLinie) r.Add("Toată linia țintei");
            if (a.peColoana) r.Add("Toată coloana țintei, sus și jos");
            if (a.toateDeodata && a.PeInamici) r.Add("Toți deodată");
            if (a.strapunge) r.Add("Și pe cel din spatele țintei");
            if (a.ricoseuri > 0) r.Add($"Ricoșează în încă {a.ricoseuri} <color={k_Gri}>(−{Mathf.RoundToInt(a.scadeRicoseu * 100f)}% la fiecare)</color>");
            var e = EfectScurt(a);
            if (e != null) r.Add(e);
            if (a.contraMortiVii > 1f) r.Add($"<color={k_Galben}>×{a.contraMortiVii:0.#} daune pe morții vii</color>");
            if (a.inainte > 0) r.Add($"<color={k_Gri}>{PasulInFata(a, c, s)}</color>");
            if (a.laFata) r.Add($"<color={k_Gri}>Apoi sare pe primul loc</color>");
            if (a.inapoi > 0) r.Add($"<color={k_Gri}>Apoi se retrage o coloană</color>");
            if (!poate) r.Add($"<color={k_Rosu}>{DeCeNu(a, c)}</color>");
            return string.Join("\n", r);
        }

        /// <summary>Where the step after it takes him (Străpungerea) and where the one there goes: "Apoi trece în față, iar Vale
        /// la mijloc"; without the field, or with him in front already, in general.</summary>
        static string PasulInFata(Abilitate a, InLupta c, AsezareLupta s)
        {
            if (c == null || s == null || c.loc < 2) return "Apoi face un pas în față";
            var (linie, col) = AsezareLupta.Loc(c.loc);
            string Unde(int k) => k <= 0 ? "în față" : k == 1 ? "la mijloc" : "în spate";
            var cel = a.inainte == 1 ? (c.aliat ? s.aliatiPusi : s.inamiciPusi).Find(l => l != c && l.Viu && l.loc == (col - 1) * 2 + linie) : null;
            return $"Apoi trece {Unde(col - a.inainte)}" + (cel != null ? $", iar {cel.Nume} {Unde(col)}" : "");
        }

        /// <summary>Why an ability can't be used now: he stands in the wrong place (and which are the right ones), or nobody
        /// is within its reach.</summary>
        static string DeCeNu(Abilitate a, InLupta c)
        {
            if (c != null && c.loc >= 0 && c.loc < a.dinLocuri.Length && a.dinLocuri[c.loc]) return "Nicio țintă la îndemână";
            bool Col(int col) => a.dinLocuri[col * 2] || a.dinLocuri[col * 2 + 1];
            return (Col(0), Col(1), Col(2)) switch
            {
                (true, false, false) => "Doar din față",
                (true, true, false) => "Doar din față sau de la mijloc",
                (false, true, true) => "Doar de la mijloc sau din spate",
                (false, true, false) => "Doar de la mijloc",
                (false, false, true) => "Doar din spate",
                (true, false, true) => "Doar din față sau din spate",
                _ => "Doar de pe cealaltă linie",
            };
        }

        /// <summary>What an ability leaves, in one short coloured line (none: null).</summary>
        static string EfectScurt(Abilitate a)
        {
            string runde = $"{a.efectRunde} {(a.efectRunde == 1 ? "rundă" : "runde")}";
            return a.efect switch
            {
                Efect.Sangerare => $"<color={k_Rosu}>Sângerare {a.efectTarie}</color> <color={k_Gri}>· dacă ia viață</color>",
                Efect.Otrava => $"<color={k_Verde}>Otravă {a.efectTarie}, prin armură</color>",
                Efect.Ametire => $"<color={k_Galben}>Amețeală: pierde tura</color>",
                Efect.Orbit => $"<color={k_Galben}>Orbire: pierde tura</color>",
                Efect.Aparat => $"<color={k_Otel}>Pavăză, +{a.efectTarie} armură pentru sine</color> <color={k_Gri}>· până la tura următoare</color>",
                Efect.Garda => $"<color={k_Otel}>+{a.efectTarie} armură</color> <color={k_Gri}>· {runde}</color>",
                Efect.Riposta => $"<color={k_Galben}>Ripostă</color> <color={k_Gri}>· {runde}</color>",
                Efect.Atac => $"<color={k_Galben}>Avânt: +{a.efectTarie}% daune{(a.toateDeodata ? ", la toți" : a.peSine ? ", pentru sine" : "")}</color> <color={k_Gri}>· {(a.efectRunde >= Socoteala.FaraTermen ? k_CatBateToba : runde)}</color>",
                Efect.ScutLumina => $"<color={k_Galben}>Oprește următoarea lovitură</color>" + (a.efectRunde < Socoteala.FaraTermen ? $" <color={k_Gri}>· cel mult {runde}</color>" : ""),
                Efect.Zid => $"<color={k_Otel}>Zid, +{a.efectTarie} armură</color> <color={k_Gri}>· {runde}</color>",
                Efect.Ingrozit => $"<color={k_Rosu}>Groază: −{a.efectTarie} precizie, −{a.efectTarie}% daune</color> <color={k_Gri}>· {runde}</color>",
                Efect.Vanat => $"<color={k_Rosu}>Ținta primește lovituri cu +{a.efectTarie} precizie și +{a.efectTarie}% daune</color> <color={k_Gri}>· {runde}</color>",
                Efect.Marcat => $"<color={k_Rosu}>+{a.efectTarie}% daune primite</color> <color={k_Gri}>· {runde}</color>",
                Efect.Incurajare => $"<color={k_Galben}>Curaj: +{a.efectTarie} precizie și +{a.efectTarie}% critic</color> <color={k_Gri}>· {runde}</color>",
                Efect.Umbra => $"<color={k_Albastru}>Umbră: +{a.efectTarie} eschivă</color> <color={k_Gri}>· până la tura următoare</color>\n<color={k_Galben}>Următorul cuțit: critic sigur</color>",
                Efect.Ceata => $"<color={k_Otel}>Ceață: următoarea lovitură trece prin gol</color>",
                _ => null,
            };
        }

        /// <summary>What an ability does, in words and numbers, for the one who would use it.</summary>
        public static string TextAbilitate(Abilitate a, InLupta c, bool poate)
        {
            var s = a.descriere;
            if (a.Loveste && c != null)
            {
                float k = a.daune * (1f + c.AtacInPlus / 100f);   // with the attack he has in plus (Strigătul Străjii)
                int min = Mathf.Max(1, Mathf.RoundToInt(c.DauneMin * k)), max = Mathf.Max(1, Mathf.RoundToInt(c.DauneMax * k));
                s += $"\n<b>Daune {min}–{max}</b> · Precizie {c.PrecizieCu(a)} · Critic {c.Critic + a.critic}%";
            }
            else if (a.PeInamici && c != null)   // a power on the foes without damage (Lumina orbitoare): it can miss
                s += $"\n<b>Precizie {c.PrecizieCu(a)}</b>";
            if (a.Vindeca) s += $"\n<b>Vindecă {a.vindecareMin}–{a.vindecareMax}</b>" + (a.ridica ? " · ridică un căzut" : "");
            if (a.ricoseuri > 0)
                s += $"\nRicoșează în încă {a.ricoseuri} {(a.ricoseuri == 1 ? "inamic" : "inamici")}, cel mai apropiat de fiecare dată; daunele scad cu {Mathf.RoundToInt(a.scadeRicoseu * 100f)}% la fiecare ricoșeu.";
            if (a.contraMortiVii > 1f) s += $"\nDe {(a.contraMortiVii == 2f ? "două ori" : a.contraMortiVii.ToString("0.#") + " ori")} mai tare pe morții vii.";
            if (!poate) s += $"\n<color=#e07050><i>{DeCeNu(a, c)}.</i></color>";
            return s;
        }

        void AscundeExplicatia()
        {
            if (m_Explicatie != null) m_Explicatie.gameObject.SetActive(false);
            if (m_AbilSubMouse == null) return;
            m_AbilSubMouse = null;
            if (gameObject.scene.isLoaded) ActualizeazaIneleGoale();   // (the scene going away takes the mouse off a button: no new rings in it)
        }
    }
}
