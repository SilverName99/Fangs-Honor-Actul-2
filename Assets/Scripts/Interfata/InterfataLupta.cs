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
    /// The fight's interface, as chosen by the author (12 December 2026): at the top left the round's row (faces, the one
    /// at turn big, those who have acted dimmed at the end); at the top middle the day/night clock with the round and the
    /// crystal; at the top right the weather (its effect under the mouse). Health is not on the scene but on the faces in
    /// the bottom corners, set out as in the fight (ours on the left, theirs on the right): a red ring for health, grey
    /// for armour. At the bottom, the panel: the one at turn (face, name, health, numbers, weapon and set), his 4
    /// abilities with Defend, Swap places and Flee, and on the right the group's items. Under the mouse: an ability's
    /// explanation with its 2×3 grids; over a fighter, his face with the health ring (and for an enemy, what he is and
    /// does). On the ground, the gold ring under the one at turn and red rings under the targets. Built in code from
    /// <see cref="TemaInterfata"/>; <see cref="LuptaPeRunde"/> drives it through the methods and callbacks below.
    /// </summary>
    public class InterfataLupta : MonoBehaviour
    {
        public TemaInterfata tema;
        public ObiecteGrup obiecte;
        public AsezareLupta asezare;

        // what the player picks (LuptaPeRunde listens)
        public Action<Abilitate> laAbilitate;
        public Action<InLupta> laTinta;
        public Action laAparare, laSchimba, laFugi, laGrup;
        public Action<int> laObiect;

        /// <summary>Whether the one at turn can use an ability now (from his place, with a target in reach). Set by the fight.</summary>
        public Func<InLupta, Abilitate, bool> poateFolosi;

        /// <summary>The counts of the group's items left.</summary>
        public readonly List<int> cateObiecte = new List<int>();

        const float k_PanouL = 1440f, k_PanouH = 280f;

        static Color Crem => new Color(0.97f, 0.9f, 0.76f);
        static Color Maro => new Color(0.24f, 0.15f, 0.08f);
        static Color Auriu => new Color(1f, 0.82f, 0.45f);

        Forme m_Forme;
        RectTransform m_Canvas, m_Panou, m_Rand, m_GrilaNoi, m_GrilaEi;
        CanvasGroup m_Sus, m_Abilitati, m_Colturi;
        CeasZiNoapte m_Ceas;
        UnityEngine.UI.Image m_Portret, m_RamaPortret, m_Vreme, m_PanouUmbra, m_ViataBara, m_ArmuraBara, m_Arma, m_Set;
        TextMeshProUGUI m_Nume, m_ViataText, m_Cifre, m_Info;
        readonly UnityEngine.UI.Image[] m_ButAbil = new UnityEngine.UI.Image[4], m_IcoAbil = new UnityEngine.UI.Image[4];
        readonly List<UnityEngine.UI.Image> m_IcoObiecte = new List<UnityEngine.UI.Image>();
        readonly List<TextMeshProUGUI> m_CateText = new List<TextMeshProUGUI>();
        readonly List<Medalion> m_MedRand = new List<Medalion>();
        readonly Medalion[] m_MedNoi = new Medalion[AsezareLupta.Locuri], m_MedEi = new Medalion[AsezareLupta.Locuri];
        Medalion m_MedMouse;
        RectTransform m_Explicatie, m_Carte;
        TextMeshProUGUI m_ExTitlu, m_ExText, m_CarteText;
        MiniGrila m_ExGrila;
        RectTransform m_Banner;
        PanoulGrupului m_Grupul;
        TextMeshProUGUI m_BannerTitlu, m_BannerText, m_BannerBuon;
        Action m_BannerApasat;

        InLupta m_Curent, m_SubMouse;
        bool m_AlJucatorului, m_Intunecat;
        Abilitate m_Aleasa;
        readonly List<InLupta> m_Tinte = new List<InLupta>();
        readonly Dictionary<InLupta, SpriteRenderer> m_Inele = new Dictionary<InLupta, SpriteRenderer>();
        MomentulZilei m_Timp;
        int m_VremeAratata = -1;
        bool m_Gata;

        void Start()
        {
            if (asezare == null) asezare = FindAnyObjectByType<AsezareLupta>();
            m_Timp = FindAnyObjectByType<MomentulZilei>();
            if (obiecte != null) foreach (var o in obiecte.obiecte) cateObiecte.Add(o.cate);
            Construieste();
            m_Gata = true;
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
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 50;
            var scaler = m_Canvas.gameObject.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            m_Canvas.gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // what fades away during a strike: everything but the panel
            var sus = Ui.Nou("Sus", m_Canvas);
            Ui.Umple(sus);
            m_Sus = sus.gameObject.AddComponent<CanvasGroup>();
            m_Sus.blocksRaycasts = true;

            m_Rand = Ui.Nou("Randul rundei", sus);
            Ui.Pune(m_Rand, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(760f, 110f), new Vector2(18f, -14f));

            m_Ceas = CeasZiNoapte.Creeaza(sus, tema, 300f, true);
            var cr = (RectTransform)m_Ceas.transform;
            Ui.Pune(cr, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), cr.sizeDelta, new Vector2(0f, -6f));
            var cristal = Ui.Imagine("Cristal", sus, tema.cristal);
            cristal.preserveAspect = true;
            Ui.Pune(cristal.rectTransform, new Vector2(0.5f, 1f), new Vector2(1f, 1f), new Vector2(62f, 70f), new Vector2(-cr.sizeDelta.x * 0.5f - 6f, -cr.sizeDelta.y + 70f));
            var cm = LaMouse.Pe(cristal.gameObject);
            cm.intra = () => ArataCarte("Cristalul de lumină", "Ce arată în luptă e încă de hotărât.", cristal.rectTransform, 0f);
            cm.iese = AscundeCarte;

            m_Vreme = Ui.Imagine("Vremea", sus, tema.vremeSenin);
            m_Vreme.preserveAspect = true;
            Ui.Pune(m_Vreme.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(92f, 92f), new Vector2(-22f, -16f));
            var vm = LaMouse.Pe(m_Vreme.gameObject);
            vm.intra = () => { int v = m_Timp != null ? m_Timp.VremeaCurenta : 0; ArataCarte(EfectVreme.Nume(v), EfectVreme.Text(v), m_Vreme.rectTransform, 0f); };
            vm.iese = AscundeCarte;

            // the corner grids: faces with health, set out as in the fight
            var colturi = Ui.Nou("Colturi", sus);
            Ui.Umple(colturi);
            m_Colturi = colturi.gameObject.AddComponent<CanvasGroup>();
            m_GrilaNoi = Ui.Nou("Grila noastra", colturi);
            Ui.Pune(m_GrilaNoi, Vector2.zero, Vector2.zero, new Vector2(232f, 250f), new Vector2(4f, 6f));
            m_GrilaEi = Ui.Nou("Grila lor", colturi);
            Ui.Pune(m_GrilaEi, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(232f, 250f), new Vector2(-4f, 6f));
            for (int i = 0; i < AsezareLupta.Locuri; i++)
            {
                m_MedNoi[i] = MedalionInGrila(m_GrilaNoi, i, true);
                m_MedEi[i] = MedalionInGrila(m_GrilaEi, i, false);
            }

            ConstruiestePanoul();

            // under the mouse: the face over a fighter, the small card, the ability's explanation
            m_MedMouse = Medalion.Creeaza(m_Canvas, tema, m_Forme, 70f, true);
            Ui.Pune((RectTransform)m_MedMouse.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(70f, 70f), Vector2.zero);
            m_MedMouse.gameObject.SetActive(false);
            SetRaycast(m_MedMouse.gameObject, false);

            m_Carte = Fereastra("Carte", 340f, 150f, out m_CarteText);
            m_Explicatie = Fereastra("Explicatie", 484f, 330f, out m_ExText);
            m_ExTitlu = Ui.Text("Titlu", m_Explicatie, "", 25f, Maro, TextAlignmentOptions.TopLeft, tema.FontTitlu);
            m_ExTitlu.fontStyle = FontStyles.Bold;
            Ui.Pune(m_ExTitlu.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(380f, 34f), new Vector2(52f, -46f));
            Ui.Pune(m_ExText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(380f, 130f), new Vector2(52f, -82f));
            m_ExGrila = MiniGrila.Creeaza(m_Explicatie, 20f, tema.font, Maro);
            Ui.Pune((RectTransform)m_ExGrila.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), ((RectTransform)m_ExGrila.transform).sizeDelta, new Vector2(0f, 52f));

            ConstruiesteBanner();

            // the group's panel (the book), from a book button under the round's row, or G
            var carte = Ui.Imagine("Grupul", sus, tema.grupul);
            carte.preserveAspect = true;
            Ui.Pune(carte.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(84f, 50f), new Vector2(22f, -116f));
            var gm = LaMouse.Pe(carte.gameObject);
            gm.intra = () => { carte.color = new Color(1f, 0.92f, 0.75f); ArataCarte("Grupul (G)", "Abilitățile fiecăruia: alege cele 4 active.", carte.rectTransform, 0f); };
            gm.iese = () => { carte.color = Color.white; AscundeCarte(); };
            gm.clic = () => DeschideGrupul(!m_Grupul.Deschis);
            m_Grupul = PanoulGrupului.Creeaza(m_Canvas, tema, m_Forme, asezare, Actualizeaza);
        }

        /// <summary>Opens or closes the group's panel (on the one at turn, if he is ours).</summary>
        public void DeschideGrupul(bool da)
        {
            if (m_Grupul == null || m_Intunecat) return;
            AscundeCarte();
            AscundeExplicatia();
            m_Grupul.Arata(da, m_Curent);
            laGrup?.Invoke();
        }

        /// <summary>True while the group's panel is open (the fight waits for it).</summary>
        public bool GrupulDeschis => m_Grupul != null && m_Grupul.Deschis;

        Medalion MedalionInGrila(RectTransform grila, int loc, bool noi)
        {
            var (linie, coloana) = AsezareLupta.Loc(loc);
            var m = Medalion.Creeaza(grila, tema, m_Forme, 58f, true);
            float x = noi ? 196f - coloana * 74f : 36f + coloana * 74f;   // the front column towards the middle of the screen
            float y = linie == 1 ? 182f : 82f;                            // the high line on top
            Ui.Pune((RectTransform)m.transform, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(58f, 58f), new Vector2(x, y));
            var mm = LaMouse.Pe(m.transform.Find("Fond").gameObject);
            mm.intra = () => { if (m.luptator != null) MouseLa(m.luptator); };
            mm.iese = () => MouseLa(null);
            mm.clic = () => { if (m.luptator != null) Clic(m.luptator); };
            return m;
        }

        void ConstruiestePanoul()
        {
            m_Panou = Ui.Imagine("Panou", m_Canvas, tema.panou).rectTransform;
            var pim = m_Panou.GetComponent<UnityEngine.UI.Image>();
            pim.type = UnityEngine.UI.Image.Type.Sliced;
            Ui.Pune(m_Panou, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(k_PanouL, k_PanouH), Vector2.zero);

            // the one at turn
            m_Portret = Ui.Imagine("Portret", m_Panou, null);
            Ui.Pune(m_Portret.rectTransform, Vector2.zero, Vector2.zero, new Vector2(164f, 164f), new Vector2(50f, 58f));
            m_Portret.raycastTarget = false;
            m_RamaPortret = Ui.Imagine("Rama", m_Panou, tema.rama);
            Ui.Pune(m_RamaPortret.rectTransform, Vector2.zero, Vector2.zero, new Vector2(196f, 196f), new Vector2(34f, 42f));
            m_RamaPortret.raycastTarget = false;
            var nume = Ui.Imagine("Nume", m_Panou, tema.nume);
            nume.type = UnityEngine.UI.Image.Type.Sliced;
            Ui.Pune(nume.rectTransform, Vector2.zero, Vector2.zero, new Vector2(300f, 48f), new Vector2(240f, 196f));
            m_Nume = Ui.Text("Text", nume.rectTransform, "", 23f, Auriu, TextAlignmentOptions.Center, tema.FontTitlu);
            Ui.Umple(m_Nume.rectTransform, 20f, 4f);
            var rama = Ui.Imagine("Viata", m_Panou, tema.baraRama);
            rama.type = UnityEngine.UI.Image.Type.Sliced;
            Ui.Pune(rama.rectTransform, Vector2.zero, Vector2.zero, new Vector2(300f, 36f), new Vector2(240f, 156f));
            var fond = Ui.Imagine("Gol", rama.rectTransform, null, new Color(0.1f, 0.03f, 0.02f, 1f));
            Ui.Umple(fond.rectTransform, 13f, 9f);
            m_ViataBara = Ui.Imagine("Viata", fond.rectTransform, tema.baraViata);
            Ui.Umple(m_ViataBara.rectTransform);
            m_ViataBara.type = UnityEngine.UI.Image.Type.Filled;
            m_ViataBara.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            m_ArmuraBara = Ui.Imagine("Armura", fond.rectTransform, null, new Color(0.68f, 0.68f, 0.7f, 1f));
            m_ViataText = Ui.Text("Text", rama.rectTransform, "", 17f, Color.white, TextAlignmentOptions.Center, tema.font);
            Ui.Umple(m_ViataText.rectTransform);
            m_ViataText.fontStyle = FontStyles.Bold;
            m_ViataText.outlineWidth = 0.2f;
            m_ViataText.outlineColor = new Color32(0, 0, 0, 255);
            m_Cifre = Ui.Text("Cifre", m_Panou, "", 17f, Crem, TextAlignmentOptions.TopLeft, tema.font);
            Ui.Pune(m_Cifre.rectTransform, Vector2.zero, Vector2.zero, new Vector2(228f, 104f), new Vector2(244f, 44f));
            m_Arma = Slot("Arma", new Vector2(478f, 118f), 66f, out _);
            m_Set = Slot("Set", new Vector2(478f, 44f), 66f, out _);

            // the abilities and the three buttons
            var ab = Ui.Nou("Abilitati", m_Panou);
            Ui.Pune(ab, Vector2.zero, Vector2.zero, new Vector2(460f, 250f), new Vector2(574f, 16f));
            m_Abilitati = ab.gameObject.AddComponent<CanvasGroup>();
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                m_ButAbil[i] = Ui.Imagine("Abilitate", ab, tema.buton);
                Ui.Pune(m_ButAbil[i].rectTransform, Vector2.zero, Vector2.zero, new Vector2(102f, 102f), new Vector2(6f + i * 114f, 124f));
                m_IcoAbil[i] = Ui.Imagine("Iconita", m_ButAbil[i].rectTransform, null);
                Ui.Umple(m_IcoAbil[i].rectTransform, 17f, 17f);
                m_IcoAbil[i].preserveAspect = true;
                m_IcoAbil[i].raycastTarget = false;
                var m = LaMouse.Pe(m_ButAbil[i].gameObject);
                m.intra = () => ArataExplicatia(k);
                m.iese = AscundeExplicatia;
                m.clic = () => ApasaAbilitatea(k);
            }
            ButonActiune(ab, 0, "Apărare", tema.aparare, () => laAparare?.Invoke());
            ButonActiune(ab, 1, "Schimbă locul", tema.schimba, () => laSchimba?.Invoke());
            ButonActiune(ab, 2, "Fugi", tema.fugi, () => laFugi?.Invoke());
            m_Info = Ui.Text("Info", m_Panou, "", 24f, Crem, TextAlignmentOptions.Center, tema.font);
            Ui.Pune(m_Info.rectTransform, Vector2.zero, Vector2.zero, new Vector2(460f, 250f), new Vector2(574f, 16f));
            m_Info.fontStyle = FontStyles.Italic;

            // the group's items
            if (obiecte != null)
                for (int i = 0; i < obiecte.obiecte.Count && i < 8; i++)
                {
                    int k = i;
                    var o = obiecte.obiecte[i];
                    var ico = Slot("Obiect", new Vector2(1048f + (i % 4) * 88f, i < 4 ? 146f : 54f), 80f, out var slot);
                    ico.sprite = o.iconita;
                    m_IcoObiecte.Add(ico);
                    var t = Ui.Text("Cate", slot.rectTransform, "", 20f, Color.white, TextAlignmentOptions.BottomRight, tema.font);
                    Ui.Umple(t.rectTransform, 9f, 5f);
                    t.fontStyle = FontStyles.Bold;
                    t.outlineWidth = 0.25f;
                    t.outlineColor = new Color32(0, 0, 0, 255);
                    m_CateText.Add(t);
                    var m = LaMouse.Pe(slot.gameObject);
                    m.intra = () => ArataCarte(o.nume, o.descriere + $"\n<i>Mai sunt {cateObiecte[k]}.</i>", slot.rectTransform, 10f);
                    m.iese = AscundeCarte;
                    m.clic = () => { if (m_AlJucatorului && !m_Intunecat && cateObiecte[k] > 0) laObiect?.Invoke(k); };
                }

            // darker during a strike
            m_PanouUmbra = Ui.Imagine("Umbra", m_Panou, null, new Color(0f, 0f, 0f, 0.6f));
            Ui.Umple(m_PanouUmbra.rectTransform, 6f, 6f);
            m_PanouUmbra.enabled = false;
        }

        UnityEngine.UI.Image Slot(string nume, Vector2 pos, float d, out UnityEngine.UI.Image slot)
        {
            slot = Ui.Imagine(nume, m_Panou, tema.slot);
            Ui.Pune(slot.rectTransform, Vector2.zero, Vector2.zero, new Vector2(d, d), pos);
            var ico = Ui.Imagine("Iconita", slot.rectTransform, null);
            Ui.Umple(ico.rectTransform, d * 0.16f, d * 0.16f);
            ico.preserveAspect = true;
            ico.raycastTarget = false;
            return ico;
        }

        void ButonActiune(RectTransform parinte, int i, string text, Sprite ico, Action apasat)
        {
            var b = Ui.Imagine(text, parinte, tema.eticheta);
            b.type = UnityEngine.UI.Image.Type.Sliced;
            Ui.Pune(b.rectTransform, Vector2.zero, Vector2.zero, new Vector2(150f, 62f), new Vector2(i * 155f, 34f));
            var im = Ui.Imagine("Iconita", b.rectTransform, ico);
            Ui.Pune(im.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(34f, 34f), new Vector2(14f, 0f));
            im.preserveAspect = true;
            im.raycastTarget = false;
            var t = Ui.Text("Text", b.rectTransform, text, 15f, Crem, TextAlignmentOptions.MidlineLeft, tema.FontTitlu);
            Ui.Pune(t.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(98f, 50f), new Vector2(50f, 0f));
            var m = LaMouse.Pe(b.gameObject);
            m.intra = () => b.color = new Color(1f, 0.92f, 0.75f);
            m.iese = () => b.color = Color.white;
            m.clic = () => { if (m_AlJucatorului && !m_Intunecat) apasat(); };
        }

        /// <summary>A parchment window in its frame, with a text, hidden at first.</summary>
        RectTransform Fereastra(string nume, float w, float h, out TextMeshProUGUI text)
        {
            var im = Ui.Imagine(nume, m_Canvas, tema.explicatie);
            im.type = UnityEngine.UI.Image.Type.Sliced;
            im.raycastTarget = false;
            var rt = im.rectTransform;
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(w, h), Vector2.zero);
            text = Ui.Text("Text", rt, "", 19f, Maro, TextAlignmentOptions.TopLeft, tema.font);
            Ui.Umple(text.rectTransform, 48f, 40f);
            text.richText = true;
            rt.gameObject.SetActive(false);
            return rt;
        }

        void ConstruiesteBanner()
        {
            var b = Ui.Imagine("Banner", m_Canvas, tema.explicatie);
            b.type = UnityEngine.UI.Image.Type.Sliced;
            m_Banner = b.rectTransform;
            Ui.Pune(m_Banner, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(620f, 260f), new Vector2(0f, 120f));
            m_BannerTitlu = Ui.Text("Titlu", m_Banner, "", 46f, Maro, TextAlignmentOptions.Center, tema.FontTitlu);
            m_BannerTitlu.fontStyle = FontStyles.Bold;
            Ui.Pune(m_BannerTitlu.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(560f, 64f), new Vector2(0f, -28f));
            m_BannerText = Ui.Text("Text", m_Banner, "", 21f, Maro, TextAlignmentOptions.Center, tema.font);
            Ui.Pune(m_BannerText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(540f, 70f), new Vector2(0f, -94f));
            var but = Ui.Imagine("Buton", m_Banner, tema.eticheta);
            but.type = UnityEngine.UI.Image.Type.Sliced;
            Ui.Pune(but.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(260f, 60f), new Vector2(0f, 26f));
            m_BannerBuon = Ui.Text("Text", but.rectTransform, "", 19f, Crem, TextAlignmentOptions.Center, tema.FontTitlu);
            Ui.Umple(m_BannerBuon.rectTransform, 10f, 4f);
            var m = LaMouse.Pe(but.gameObject);
            m.intra = () => but.color = new Color(1f, 0.92f, 0.75f);
            m.iese = () => but.color = Color.white;
            m.clic = () => m_BannerApasat?.Invoke();
            m_Banner.gameObject.SetActive(false);
        }

        static void SetRaycast(GameObject go, bool da)
        {
            foreach (var g in go.GetComponentsInChildren<UnityEngine.UI.Graphic>(true)) g.raycastTarget = da;
        }

        // ---------------------------------------------------------------- what the fight tells it

        /// <summary>The round shown by the clock.</summary>
        public int Runda { set { if (m_Ceas != null) m_Ceas.Runda = value; } }

        /// <summary>The round's row: who acts now, who comes after him, and who has acted already.</summary>
        public void Rand(InLupta curent, IList<InLupta> urmeaza, IList<InLupta> auJucat)
        {
            if (!m_Gata) return;
            int n = 0;
            float x = 0f;
            void Pune(InLupta l, float d, bool stins, bool mare)
            {
                if (n >= m_MedRand.Count)
                {
                    var nou = Medalion.Creeaza(m_Rand, tema, m_Forme, 60f, false, false);
                    var mm = LaMouse.Pe(nou.transform.Find("Fond").gameObject);
                    mm.intra = () => { if (nou.luptator != null) MouseLa(nou.luptator); };
                    mm.iese = () => MouseLa(null);
                    m_MedRand.Add(nou);
                }
                var m = m_MedRand[n++];
                m.gameObject.SetActive(true);
                m.Arata(l);
                m.Stins(stins);
                m.Marcheaza(mare ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                var rt = (RectTransform)m.transform;
                x += d * 0.5f + (n == 1 ? 12f : 8f);
                Ui.Pune(rt, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(x, -52f));
                x += d * 0.5f + (mare ? 14f : 0f);
            }
            if (curent != null) Pune(curent, 74f, false, true);
            foreach (var l in urmeaza) Pune(l, 42f, false, false);
            if (auJucat.Count > 0) x += 14f;
            foreach (var l in auJucat) Pune(l, 32f, true, false);
            for (int i = n; i < m_MedRand.Count; i++) m_MedRand[i].gameObject.SetActive(false);
        }

        /// <summary>Whose turn it is; the abilities can be used only on the player's own fighters.</summary>
        public void CelLaRand(InLupta l, bool alJucatorului)
        {
            m_Curent = l;
            m_AlJucatorului = alJucatorului;
            m_Aleasa = null;
            m_Tinte.Clear();
            if (!m_Gata) return;
            AscundeExplicatia();
            Actualizeaza();
        }

        /// <summary>The ability chosen and the fighters it can reach (null: none chosen).</summary>
        public void Tinte(Abilitate a, IList<InLupta> tinte)
        {
            m_Aleasa = a;
            m_Tinte.Clear();
            if (tinte != null) m_Tinte.AddRange(tinte);
            Actualizeaza();
        }

        /// <summary>During a strike: everything fades but the panel, which darkens.</summary>
        public void Intunecat(bool da)
        {
            m_Intunecat = da;
            if (!m_Gata) return;
            if (da) { AscundeExplicatia(); AscundeCarte(); MouseLa(null); }
            Actualizeaza();
        }

        /// <summary>A message in the middle (the fight's end), with a button; null hides it.</summary>
        public void Mesaj(string titlu, string text = "", string buton = "", Action apasat = null)
        {
            if (!m_Gata) return;
            m_Banner.gameObject.SetActive(titlu != null);
            if (titlu == null) return;
            m_BannerTitlu.text = titlu;
            m_BannerText.text = text;
            m_BannerBuon.text = buton;
            m_BannerApasat = apasat;
        }

        /// <summary>A number or a word rising over a fighter and fading (damage from bleeding, health given back, "Amețit").</summary>
        public void Numar(InLupta l, string text, Color culoare, float marime = 36f)
        {
            if (m_Gata && l != null) StartCoroutine(NumarCo(l, text, culoare, marime));
        }

        System.Collections.IEnumerator NumarCo(InLupta l, string text, Color culoare, float marime)
        {
            var cam = Camera.main;
            if (cam == null) yield break;
            var t = Ui.Text("Numar", m_Canvas, text, marime, culoare, TextAlignmentOptions.Center, tema.FontTitlu);
            t.fontStyle = FontStyles.Bold;
            t.outlineWidth = 0.22f;
            t.outlineColor = new Color32(20, 8, 4, 255);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            var rt = t.rectTransform;
            var b = l.Margini();
            var ecran = cam.WorldToScreenPoint(new Vector3(b.center.x, b.center.y + b.extents.y * 0.6f, 0f));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, ecran, null, out var local);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(400f, 60f), local);
            for (float s = 0f; s < 1.3f; s += Time.deltaTime)
            {
                rt.anchoredPosition = local + new Vector2(0f, 70f * Mathf.Sqrt(s / 1.3f));
                t.alpha = Mathf.Clamp01((1.3f - s) / 0.45f);
                rt.localScale = Vector3.one * (1f + 0.25f * Mathf.Exp(-s * 10f));
                yield return null;
            }
            Destroy(t.gameObject);
        }

        /// <summary>Everything shown again from the fighters as they are now.</summary>
        public void Actualizeaza()
        {
            if (!m_Gata) return;
            m_Sus.alpha = m_Intunecat ? 0f : 1f;
            m_Sus.blocksRaycasts = !m_Intunecat;
            m_PanouUmbra.enabled = m_Intunecat;

            // the corner grids
            for (int i = 0; i < AsezareLupta.Locuri; i++) { m_MedNoi[i].Arata(null); m_MedEi[i].Arata(null); }
            if (asezare != null)
            {
                foreach (var l in asezare.aliatiPusi) if (l.loc >= 0 && l.loc < AsezareLupta.Locuri) m_MedNoi[l.loc].Arata(l);
                foreach (var l in asezare.inamiciPusi) if (l.loc >= 0 && l.loc < AsezareLupta.Locuri) m_MedEi[l.loc].Arata(l);
            }
            foreach (var g in new[] { m_MedNoi, m_MedEi })
                foreach (var m in g)
                {
                    var l = m.luptator;
                    m.Marcheaza(l == null ? Medalion.Semn.Niciunul
                              : l == m_Curent ? Medalion.Semn.Curent
                              : m_Tinte.Contains(l) ? (l == m_SubMouse || m_Aleasa != null && m_Aleasa.toateDeodata ? Medalion.Semn.Tinta : Medalion.Semn.TintaPosibila)
                              : Medalion.Semn.Niciunul);
                }
            foreach (var m in m_MedRand) if (m.gameObject.activeSelf) m.Actualizeaza();

            // the panel
            var c = m_Curent;
            bool are = c != null && c.fisa != null;
            m_Portret.enabled = are;
            if (are) m_Portret.sprite = c.fisa.portret;
            m_RamaPortret.sprite = are && !c.aliat ? tema.ramaInamic : tema.rama;
            m_Nume.text = are ? c.Nume : "";
            var (viata, armura) = are ? c.Parti() : (0f, 0f);
            m_ViataBara.fillAmount = viata;
            var ar = m_ArmuraBara.rectTransform;
            ar.anchorMin = new Vector2(viata, 0f);
            ar.anchorMax = new Vector2(viata + armura, 1f);
            ar.offsetMin = ar.offsetMax = Vector2.zero;
            m_ViataText.text = are ? $"{c.viata} / {c.viataMax}" + (c.Armura > 0 ? $"  <size=80%><color=#d8d8dc>+{c.Armura}</color></size>" : "") : "";
            int vreme = m_Timp != null ? m_Timp.VremeaCurenta : 0;
            m_Cifre.text = are
                ? $"Viteză <b>{c.Viteza - EfectVreme.Viteza(vreme)}</b><pos=52%>Precizie <b>{c.Precizie - EfectVreme.Precizie(vreme)}</b>\n" +
                  $"Eschivă <b>{c.Eschiva}</b><pos=52%>Critic <b>{c.Critic}%</b>\n" +
                  $"Daune <b>{c.DauneMin}–{c.DauneMax}</b>"
                : "";
            m_Arma.enabled = are && c.fisa.arma != null;
            if (m_Arma.enabled) m_Arma.sprite = c.fisa.arma;
            m_Set.sprite = are && c.fisa.set != null ? c.fisa.set : tema.set;
            m_Set.color = are && c.fisa.set != null ? Color.white : new Color(1f, 1f, 1f, 0.3f);

            bool abil = are && m_AlJucatorului && !m_Intunecat;
            m_Abilitati.alpha = abil ? 1f : 0f;
            m_Abilitati.blocksRaycasts = abil;
            m_Info.text = are && !m_AlJucatorului && !m_Intunecat ? $"{c.Nume} se pregătește să atace…" : "";
            for (int i = 0; i < 4; i++)
            {
                var a = are && i < c.active.Count ? c.active[i] : null;
                m_IcoAbil[i].enabled = a != null;
                if (a != null) m_IcoAbil[i].sprite = a.iconita;
                bool poate = a != null && (poateFolosi == null || poateFolosi(c, a));
                m_ButAbil[i].sprite = a != null && a == m_Aleasa ? tema.butonHover : tema.buton;
                m_ButAbil[i].color = poate ? Color.white : new Color(0.45f, 0.42f, 0.4f, 1f);
                m_IcoAbil[i].color = poate ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.7f);
            }
            for (int i = 0; i < m_CateText.Count; i++)
            {
                m_CateText[i].text = cateObiecte[i].ToString();
                m_IcoObiecte[i].color = cateObiecte[i] > 0 ? Color.white : new Color(1f, 1f, 1f, 0.25f);
            }
            ActualizeazaInele();
        }

        // ---------------------------------------------------------------- the rings on the ground

        void ActualizeazaInele()
        {
            if (asezare == null) return;
            foreach (var l in Toti())
            {
                if (!m_Inele.TryGetValue(l, out var sr) || sr == null)
                {
                    var go = new GameObject("Inel");
                    go.transform.SetParent(l.transform, false);
                    sr = go.AddComponent<SpriteRenderer>();
                    sr.sortingOrder = -100;   // inside the fighter's sorting group, under him
                    m_Inele[l] = sr;
                }
                bool tinta = m_Tinte.Contains(l);
                bool curent = l == m_Curent;
                sr.enabled = l.Viu && !m_Intunecat && (curent || tinta);
                if (!sr.enabled) continue;
                sr.sprite = curent ? tema.inel : tema.inelTinta;
                bool tare = curent || l == m_SubMouse || m_Aleasa != null && m_Aleasa.toateDeodata;
                sr.color = new Color(1f, 1f, 1f, tare ? 1f : 0.45f);
                var b = l.Margini();
                float w = Mathf.Min(b.size.x * 0.95f, 3.4f);
                float k = w / sr.sprite.bounds.size.x;
                sr.transform.position = new Vector3(b.center.x, b.min.y + 0.05f, l.transform.position.z);
                sr.transform.localScale = new Vector3(k / l.transform.lossyScale.x, k / l.transform.lossyScale.y, 1f);
            }
        }

        IEnumerable<InLupta> Toti()
        {
            if (asezare == null) yield break;
            foreach (var l in asezare.aliatiPusi) yield return l;
            foreach (var l in asezare.inamiciPusi) yield return l;
        }

        // ---------------------------------------------------------------- the mouse

        void Update()
        {
            if (!m_Gata) return;
            if (m_Timp != null && m_Timp.VremeaCurenta != m_VremeAratata)
            {
                m_VremeAratata = m_Timp.VremeaCurenta;
                m_Vreme.sprite = tema.Vreme(m_VremeAratata);
                Actualizeaza();
            }
            var tast = Keyboard.current;
            if (tast != null && tast.gKey.wasPressedThisFrame) DeschideGrupul(!GrupulDeschis);
            if (GrupulDeschis && tast != null && tast.escapeKey.wasPressedThisFrame) { DeschideGrupul(false); return; }
            var mouse = Mouse.current;
            if (mouse == null || m_Intunecat || GrupulDeschis) return;
            bool pesteUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!pesteUi)
            {
                var l = LuptatorLa(mouse.position.ReadValue());
                if (l != m_SubMouse) MouseLa(l);
                if (mouse.leftButton.wasPressedThisFrame && l != null) Clic(l);
            }
            else if (m_SubMouse != null && !m_MouseDinUi)
                MouseLa(null);
            if (m_SubMouse != null) PuneLaLuptator(m_SubMouse);
            if (m_Aleasa != null && (mouse.rightButton.wasPressedThisFrame || Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame))
                laAbilitate?.Invoke(null);   // let go of the chosen ability
        }

        bool m_MouseDinUi;

        /// <summary>The fighter under a point of the screen (the front ones first).</summary>
        InLupta LuptatorLa(Vector2 ecran)
        {
            var cam = Camera.main;
            if (cam == null) return null;
            Vector2 p = cam.ScreenToWorldPoint(ecran);
            InLupta best = null;
            int bestOrdine = int.MinValue;
            foreach (var l in Toti())
            {
                if (!l.Viu || !l.gameObject.activeInHierarchy) continue;
                var b = l.Margini();
                // a little narrower than the box (the box takes in the sword and tail)
                if (p.x < b.min.x + b.size.x * 0.12f || p.x > b.max.x - b.size.x * 0.12f || p.y < b.min.y || p.y > b.max.y - b.size.y * 0.05f) continue;
                var sg = l.GetComponent<UnityEngine.Rendering.SortingGroup>();
                int o = sg != null ? sg.sortingOrder : 0;
                if (o > bestOrdine) { best = l; bestOrdine = o; }
            }
            return best;
        }

        void MouseLa(InLupta l)
        {
            m_MouseDinUi = l != null && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            m_SubMouse = l;
            if (l == null)
            {
                m_MedMouse.gameObject.SetActive(false);
                AscundeCarte();
            }
            else
            {
                m_MedMouse.gameObject.SetActive(true);
                m_MedMouse.Arata(l);
                PuneLaLuptator(l);
                if (!l.aliat)
                {
                    string stari = "";
                    foreach (var s in l.stari) stari += $"\n<i>{NumeStare(s.efect)}: încă {s.runde} {(s.runde == 1 ? "rundă" : "runde")}</i>";
                    ArataCarteLa(l, l.Nume, $"Viață <b>{l.viata} / {l.viataMax}</b>\n{l.fisa?.descriere}{stari}");
                }
                else AscundeCarte();
            }
            Actualizeaza();
        }

        static string NumeStare(Efect e) => e switch
        {
            Efect.Sangerare => "Sângerează",
            Efect.Ametire => "Amețit",
            Efect.Garda => "În gardă",
            Efect.Marcat => "Însemnat de dragon",
            Efect.Incurajare => "Îmbărbătat",
            _ => "",
        };

        void Clic(InLupta l)
        {
            if (m_Aleasa != null && m_Tinte.Contains(l)) laTinta?.Invoke(l);
        }

        /// <summary>The face over a fighter's head.</summary>
        void PuneLaLuptator(InLupta l)
        {
            var cam = Camera.main;
            if (cam == null) return;
            var b = l.Margini();
            var ecran = cam.WorldToScreenPoint(new Vector3(b.center.x, b.max.y, 0f));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, ecran, null, out var local);
            local.y = Mathf.Min(local.y + 8f, m_Canvas.rect.height * 0.5f - 200f);   // not under the row and the clock
            ((RectTransform)m_MedMouse.transform).anchoredPosition = local;
        }

        void ArataCarteLa(InLupta l, string titlu, string text)
        {
            var cam = Camera.main;
            if (cam == null) return;
            var b = l.Margini();
            var ecran = cam.WorldToScreenPoint(new Vector3(b.center.x, b.max.y, 0f));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, ecran, null, out var local);
            m_CarteText.text = $"<size=120%><b>{titlu}</b></size>\n{text}";
            m_Carte.gameObject.SetActive(true);
            m_Carte.sizeDelta = new Vector2(380f, 84f + m_CarteText.GetPreferredValues(m_CarteText.text, 284f, 0f).y);
            var pos = local + new Vector2(0f, 96f);
            PuneInEcran(m_Carte, pos);
        }

        void ArataCarte(string titlu, string text, RectTransform langa, float peste)
        {
            m_CarteText.text = $"<size=120%><b>{titlu}</b></size>\n{text}";
            m_Carte.gameObject.SetActive(true);
            m_Carte.sizeDelta = new Vector2(380f, 84f + m_CarteText.GetPreferredValues(m_CarteText.text, 284f, 0f).y);
            Vector3[] colt = new Vector3[4];
            langa.GetWorldCorners(colt);
            Vector2 mijlocSus = (colt[1] + colt[2]) * 0.5f, mijlocJos = (colt[0] + colt[3]) * 0.5f;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, mijlocSus, null, out var sus);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, mijlocJos, null, out var jos);
            // above it if it is low on the screen, under it if high
            var pos = sus.y < 0f ? sus + new Vector2(0f, peste) : jos - new Vector2(0f, m_Carte.sizeDelta.y + 8f);
            PuneInEcran(m_Carte, pos);
        }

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
            var c = m_Curent;
            if (c == null || !m_AlJucatorului || m_Intunecat || i >= c.active.Count) return;
            var a = c.active[i];
            if (poateFolosi != null && !poateFolosi(c, a)) return;
            laAbilitate?.Invoke(a == m_Aleasa ? null : a);
        }

        void ArataExplicatia(int i)
        {
            var c = m_Curent;
            if (c == null || i >= c.active.Count) return;
            var a = c.active[i];
            m_ExTitlu.text = a.nume + (a.deHotarat ? "  <size=60%><color=#7a5a3a>(provizorie)</color></size>" : "");
            m_ExText.text = TextAbilitate(a, c, poateFolosi == null || poateFolosi(c, a));
            m_ExGrila.Arata(a);
            m_Explicatie.gameObject.SetActive(true);
            Vector3[] colt = new Vector3[4];
            m_ButAbil[i].rectTransform.GetWorldCorners(colt);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, (colt[1] + colt[2]) * 0.5f, null, out var sus);
            PuneInEcran(m_Explicatie, sus + new Vector2(0f, 12f));
        }

        /// <summary>What an ability does, in words and numbers, for the one who would use it.</summary>
        public static string TextAbilitate(Abilitate a, InLupta c, bool poate)
        {
            var s = a.descriere;
            if (a.Loveste && c != null)
            {
                int min = Mathf.Max(1, Mathf.RoundToInt(c.DauneMin * a.daune)), max = Mathf.Max(1, Mathf.RoundToInt(c.DauneMax * a.daune));
                s += $"\n<b>Daune {min}–{max}</b>  ·  Precizie {c.Precizie + a.precizie}  ·  Critic {c.Critic + a.critic}%";
            }
            if (!poate) s += "\n<color=#8a2a1a><i>Nu se poate folosi de unde stă acum.</i></color>";
            return s;
        }

        void AscundeExplicatia() { if (m_Explicatie != null) m_Explicatie.gameObject.SetActive(false); }
    }
}
