using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The book outside the fight (interfata_actul2.md: as in Act 1, the missions and the characters, with their
    /// description and trust, and now each one's abilities, the ones not learned too, and the road's journal, day by
    /// day). The open book of Act 1, as the group's panel in the fight, with four bookmarks over it: the group, the
    /// abilities, the missions, the journal. Opened from the book's button, the key C or a face of the group; closed
    /// with "Închide", Esc, C or a click beside it. While it is open, the walk waits.
    /// </summary>
    public class CarteaJocului : MonoBehaviour
    {
        const float k_L = 1500f, k_H = 939f;
        static Color Maro => new Color(0.24f, 0.15f, 0.08f);
        static Color MaroStins => new Color(0.45f, 0.36f, 0.27f);
        static Color Rosu => new Color(0.55f, 0.15f, 0.08f);
        static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        static readonly string[] k_Semne = { "Grup", "Abilități", "Misiuni", "Jurnal" };
        const float k_SemnX = 236f, k_SemnPas = 250f, k_SemnL = 216f, k_SemnH = 58f;

        /// <summary>The book is open somewhere (the walk waits, Esc closes it).</summary>
        [field: Uitat("which window is open now")] public static bool Deschisa { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschisa = false;

        TemaInterfata m_Tema;
        Forme m_Forme;
        RectTransform m_Carte, m_Pagina;
        readonly List<Image> m_SemneImg = new List<Image>();
        int m_Fila;
        Grupul.Membru m_Ales;
        int m_PaginaJurnal = -1;

        Action<string, string> m_Fisa;
        Action<Grupul.Membru> m_Echipament;

        /// <summary>The book, hidden; <paramref name="fisa"/> shows the card at the mouse (title, text; null hides it),
        /// <paramref name="echipament"/> opens one's gear in its own window (asked by the author: not in the book).</summary>
        public static CarteaJocului Creeaza(RectTransform canvas, TemaInterfata tema, Action<string, string> fisa = null, Action<Grupul.Membru> echipament = null)
        {
            var root = Ui.Nou("Cartea", canvas);
            Ui.Umple(root);
            var c = root.gameObject.AddComponent<CarteaJocului>();
            c.m_Tema = tema;
            c.m_Fisa = fisa;
            c.m_Echipament = echipament;
            c.m_Forme = new Forme();
            MiniGrila.Chenar = tema.celula;   // the fine gold frame round each little square (asked by the author)
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.35f));   // over the blurred screen
            Ui.Umple(umbra.rectTransform, -10f, -10f);
            LaMouse.Pe(umbra.gameObject).clic = () => c.Arata(false);
            c.Construieste();
            root.gameObject.SetActive(false);
            return c;
        }

        public bool Deschis => gameObject.activeSelf;

        void Construieste()
        {
            var carte = Ui.Imagine("Carte", transform, m_Tema.cartea);
            m_Carte = carte.rectTransform;
            // as in Act 1 (asked by the author, 20 December 2026): the book a little smaller and higher (1440 wide, its
            // top at 69), so that "Închide" stands under it, not over the cover
            Ui.Pune(m_Carte, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_L, k_H), new Vector2(0f, 20.5f));
            m_Carte.localScale = Vector3.one * 0.96f;
            // the bookmarks: whole buttons of navy velvet with a gold braid all round (asked by the author: buttons, not
            // halves of buttons), standing on the book's top edge; the open one raised and lit
            bool intreg = m_Tema.semnButon != null;
            for (int i = 0; i < k_Semne.Length; i++)
            {
                int k = i;
                var s = Ui.Imagine("Semn " + k_Semne[i], m_Carte, intreg ? m_Tema.semnButon : m_Tema.semnCarte != null ? m_Tema.semnCarte : m_Tema.eticheta);
                s.type = Image.Type.Sliced;
                s.pixelsPerUnitMultiplier = intreg ? 2.6f : m_Tema.semnCarte != null ? 4.2f : 1f;
                Ui.Pune(s.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0f), new Vector2(k_SemnL, k_SemnH), new Vector2(k_SemnX + k_SemnL / 2f + i * k_SemnPas, -12f));
                if (!intreg) s.transform.SetAsFirstSibling();   // the old half: behind the book
                var t = Ui.Umbra(Ui.Text("Text", s.rectTransform, k_Semne[i], 19f, new Color(1f, 0.84f, 0.5f), TextAlignmentOptions.Center, m_Tema.FontTitlu));
                Ui.Umple(t.rectTransform, 22f, 4f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                var lm = LaMouse.Buton(s.gameObject, 1.05f);
                lm.clic = () => Fila(k);
                lm.poate = () => m_Fila != k;   // (the open page's own mark does nothing)
                lm.intra = () => { if (m_Fila != k) s.color = new Color(1f, 0.94f, 0.82f); };
                lm.iese = () => s.color = m_Fila == k ? Color.white : new Color(0.68f, 0.64f, 0.62f);
                m_SemneImg.Add(s);
            }
            m_Pagina = Ui.Nou("Pagini", m_Carte);
            Ui.Umple(m_Pagina);

            // "Închide" under the book, in the middle: Act 1's parchment button (Georgia 700 28), lit under the mouse
            var inchide = PanouMic.Buton(transform, "Închide", new Vector2(230f, 74f), 28f, m_Tema.font);
            Ui.Pune(inchide, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(230f, 74f), new Vector2(0f, 22f));
            LaMouse.Pe(inchide.gameObject).clic += () => Arata(false);
        }

        /// <summary>Opens the book at a bookmark (and a member of the group), or closes it.</summary>
        public void Arata(bool da, int fila = -1, Grupul.Membru pe = null)
        {
            gameObject.SetActive(da);
            Deschisa = da;
            if (!da) return;
            transform.SetAsLastSibling();
            if (pe != null) m_Ales = pe;
            if (m_Ales == null || !Grupul.Membri.Contains(m_Ales)) m_Ales = Grupul.Membri.FirstOrDefault(x => x.fisa != null);
            m_PaginaJurnal = -1;
            m_Misiunea = null;   // it opens at the mission pinned under the coins
            Fila(fila >= 0 ? fila : m_Fila);
        }

        void OnDisable() => Deschisa = false;

        void Fila(int i)
        {
            m_Fila = i;
            for (int k = 0; k < m_SemneImg.Count; k++)
            {
                m_SemneImg[k].color = k == i ? Color.white : new Color(0.68f, 0.64f, 0.62f);
                m_SemneImg[k].rectTransform.anchoredPosition = new Vector2(k_SemnX + k_SemnL / 2f + k * k_SemnPas, k == i ? -6f : -12f);
            }
            foreach (Transform c in m_Pagina) Destroy(c.gameObject);
            switch (i)
            {
                case 0: Grup(); break;
                case 1: Abilitati(); break;
                case 2: Misiuni(); break;
                default: Jurnal(); break;
            }
        }

        // ---------------------------------------------------------------- helpers

        // the book is written by hand on every page, as on Act 1's missions page (asked in the review, 25 December 2026):
        // Dancing Script for the titles, Caveat for the rest (its letters are small: 26 px reads as 18 of a printed one)
        TextMeshProUGUI Text(string s, float marime, Vector2 pos, Vector2 size, TextAlignmentOptions al, bool titlu = false)
        {
            var t = Scris(m_Pagina, s, marime, Cerneala, al, titlu);
            Ui.Pune(t.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), size, pos);
            return t;
        }

        TextMeshProUGUI Scris(Transform parinte, string s, float marime, Color cul, TextAlignmentOptions al, bool titlu = false)
        {
            var font = titlu ? FonturiActul1.Dancing : FonturiActul1.Caveat;
            var t = Ui.Text("Text", parinte, s, marime, cul, al, font != null ? font : titlu ? m_Tema.FontTitlu : m_Tema.font);
            t.richText = true;
            if (titlu) t.fontStyle = FontStyles.Bold;
            return t;
        }

        // the titles of the two pages, where the missions page has its own
        void Titluri(string stanga, string dreapta)
        {
            foreach (var (s, x, w) in new[] { (stanga, 176f * k_K, 520f * k_K), (dreapta, 850f * k_K, 560f * k_K) })
            {
                if (string.IsNullOrEmpty(s)) continue;
                var t = Text(s, 64f, new Vector2(x, -96f), new Vector2(w, 80f), TextAlignmentOptions.TopLeft, true);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.enableAutoSizing = true;
                t.fontSizeMax = 64f;
                t.fontSizeMin = 44f;
            }
        }

        void Fete(float y, Action<Grupul.Membru> ales)
        {
            var membri = Grupul.Membri.Where(x => x.fisa != null).ToList();
            // the rings apart, not touching (asked by the author)
            float pas = Medalion.Latime(58f, true) + 16f;
            float start = 409f - (membri.Count - 1) * pas / 2f;
            for (int i = 0; i < membri.Count; i++)
            {
                var mb = membri[i];
                var med = Medalion.Creeaza(m_Pagina, m_Tema, m_Forme, 58f, false, true);
                med.ArataMembru(mb);
                med.Marcheaza(mb == m_Ales ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                Ui.Pune((RectTransform)med.transform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(58f, 58f), new Vector2(start + i * pas, y));
                var lm = LaMouse.Pe(med.transform.Find("Fond").gameObject);
                lm.clic = () => ales(mb);
                lm.poate = () => mb != m_Ales;
                var mt = med.transform;
                lm.intra = () => mt.localScale = Vector3.one * 1.07f;
                lm.iese = () => mt.localScale = Vector3.one;
            }
        }

        /// <summary>
        /// A picture framed (asked by the author: the pictures sat badly in their frames): the velvet backdrop, the
        /// picture over it, cut to the frame's opening, and the thin gold frame of the fight's portraits on top.
        /// Returns where the picture goes.
        /// </summary>
        RectTransform Rama(Vector2 pos, Vector2 marime, Transform parinte = null)
        {
            var c = Ui.Nou("Rama", parinte != null ? parinte : m_Pagina);
            Ui.Pune(c, new Vector2(0f, 1f), new Vector2(0f, 1f), marime, pos);
            var interior = Ui.Nou("Interior", c);
            Ui.Umple(interior, 7f, 7f);
            interior.gameObject.AddComponent<RectMask2D>();
            var fond = Ui.Imagine("Fond", interior, m_Tema.fundalPortret, m_Tema.fundalPortret != null ? Color.white : new Color(0.1f, 0.12f, 0.22f));
            fond.raycastTarget = false;
            var fit = fond.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 0.75f;
            var continut = Ui.Nou("Continut", interior);
            Ui.Umple(continut);
            var r = Ui.Imagine("Chenar", c, m_Tema.ramaAbilitate != null ? m_Tema.ramaAbilitate : m_Tema.rama);
            r.type = Image.Type.Sliced;
            r.pixelsPerUnitMultiplier = 4f;
            r.raycastTarget = false;
            Ui.Umple(r.rectTransform);
            return continut;
        }

        void Ornament(float x, float y)
        {
            if (m_Tema.ornament == null) return;
            var o = Ui.Imagine("Ornament", m_Pagina, m_Tema.ornament);
            o.raycastTarget = false;
            Ui.Pune(o.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(180f, 52f), new Vector2(x, y));
        }

        // what each one goes on the road for (from what the author decided, jocul_nou.md)
        static readonly Dictionary<string, string> k_PeDrum = new Dictionary<string, string>
        {
            ["Vale"] = "La 26 de ani am avut trezirea: în vis, Osaryon, dragonul primordial al morții, mi-a spus să merg la Altaris și să le dau de veste despre convoiul orcilor care vine spre ei.",
            ["Fratele Elian"] = "Când i-am spus că am visat un dragon, a zis că nu e timp de pierdut. Merge cu mine până la Altaris.",
            ["Finn"] = "Ni s-a alăturat înainte de plecare. Poartă haine noi, din piele de mistreț, cusute de mama după eliberarea satului.",
        };

        // ---------------------------------------------------------------- the group

        void Grup()
        {
            Titluri("Grupul", m_Ales != null ? m_Ales.fisa.nume : "");
            Fete(-232f, mb => { m_Ales = mb; Fila(0); });
            var f = m_Ales?.fisa;
            if (f == null) return;
            // his portrait in the frame, and his numbers beside it
            var loc = Rama(new Vector2(172f, -290f), new Vector2(236f, 320f));
            var portret = Ui.Imagine("Portret", loc, f.portret != null ? f.portret : f.fata);
            portret.raycastTarget = false;
            var fit = portret.gameObject.AddComponent<AspectRatioFitter>();   // fills the frame, cut at the edges
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = portret.sprite != null ? portret.sprite.rect.width / portret.sprite.rect.height : 0.75f;
            var m = m_Ales;
            string cifre =
                $"<b>Viață</b> {m.viata}/{m.ViataMax}\n<b>Armură</b> {m.armura}{(m.ArmuraMax > 0 ? $"/{m.ArmuraMax}" : "")}{(f.armuraPeNivel > 0 ? $" <size=80%>(nivelul {f.NivelArmura})</size>" : "")}\n" +
                $"<b>Viteză</b> {f.viteza}\n<b>Precizie</b> {f.precizie}\n<b>Eschivă</b> {f.eschiva}\n<b>Daune</b> {f.dauneMin}–{f.dauneMax}\n<b>Critic</b> {f.critic}%";
            Linie(Text(cifre, 32f, new Vector2(434f, -294f), new Vector2(226f, 320f), TextAlignmentOptions.TopLeft), 1.35f);
            Ornament(409f, -626f);
            // his abilities and his gear, the latter in its own window (asked by the author)
            var mb = m_Ales;
            Legatura("Abilități ›", new Vector2(165f, -684f), 488f, () => Fila(1));
            Legatura("Echipament ›", new Vector2(165f, -734f), 488f, () => m_Echipament?.Invoke(mb));   // it closes the book itself, and comes back to it

            // the right page: who he is, why he goes, how much he trusts Vale
            var dr = Coloana("Omul", 850f * k_K, 214f * k_K, 560f * k_K, 672f * k_K);
            Rand(dr, f.descriere, FonturiActul1.Caveat, 38f, CernealaMaro, 1.35f, jos: 24f);
            if (k_PeDrum.TryGetValue(f.nume, out var pd)) Rand(dr, pd, FonturiActul1.Caveat, 38f, Cerneala, 1.35f, jos: 24f);
            if (f.nume != "Vale")
            {
                int inc = Grupul.IncredereaLui(f.nume);   // the camp raises it (Vorba bună, Povestea de la foc)
                float y = dr.y;
                Rand(dr, "Încredere", FonturiActul1.Dancing, 44f, Cerneala, 1.2f, gros: true);
                for (int i = 0; i < Grupul.IncredereMax; i++)
                {
                    var d = Romb(dr.cont, 26f, new Vector2(196f + i * 34f, -y - 27f));
                    if (d != null && i >= inc) d.color = new Color(0.25f, 0.18f, 0.12f, 0.28f);
                }
            }
            dr.Gata();
        }

        // the gold rhomb of the interface, as a small mark on the page
        Image Romb(Transform parinte, float marime, Vector2 pos)
        {
            if (m_Tema.diamant == null) return null;
            var d = Ui.Imagine("Romb", parinte, m_Tema.diamant);
            d.preserveAspect = true;
            d.raycastTarget = false;
            Ui.Pune(d.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(marime, marime), pos);
            return d;
        }

        // words one can click, underlined, darker brown under the mouse
        void Legatura(string text, Vector2 pos, float lat, Action clic, float marime = 34f)
        {
            var t = Text($"<u>{text}</u>", marime, pos, new Vector2(lat, marime * 1.35f), TextAlignmentOptions.Center);
            t.raycastTarget = true;
            var lm = LaMouse.Pe(t.gameObject);
            lm.clic = clic;
            lm.intra = () => t.color = Rosu;
            lm.iese = () => t.color = Cerneala;
        }

        // ---------------------------------------------------------------- the abilities

        TextMeshProUGUI m_DetTitlu, m_DetText;
        Image m_DetImagine, m_DetUmbra, m_DetLumina;
        MiniGrila m_DetGrila;

        void Abilitati()
        {
            Titluri(m_Ales != null ? m_Ales.fisa.nume : "Abilități", "Toate abilitățile");
            Fete(-232f, mb => { m_Ales = mb; Fila(1); });
            var f = m_Ales?.fisa;
            if (f == null) return;
            Text("Cele active se aleg înainte de luptă.", 27f, new Vector2(165f, -274f), new Vector2(488f, 36f), TextAlignmentOptions.Center).color = CernealaMaro;
            var active = f.ActiveLaInceput();   // with what he has learned since
            for (int i = 0; i < 4; i++)
            {
                var a = i < active.Count ? active[i] : null;
                var b = Ui.Imagine("Activa", m_Pagina, m_Tema.buton);
                Ui.Pune(b.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(92f, 92f), new Vector2(204f + i * 106f, -312f));
                b.color = a != null ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                if (a == null) continue;
                var ic = Ui.Imagine("Iconita", b.rectTransform, a.iconita);
                Ui.Umple(ic.rectTransform, 15f, 15f);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                var ab = a;
                LaMouse.Pe(b.gameObject).intra = () => Detalii(ab);
            }
            // the ability under the mouse, explained, with its picture and its grids
            var ilustr = Rama(new Vector2(165f, -420f), new Vector2(200f, 300f));
            // he stands on the ground, as in the fight (asked by the author: not a sticker on the velvet): the picture
            // sits low in the frame, his feet on a pool of warm light, with a short dark shadow under them
            m_DetLumina = Ui.Imagine("Lumina", ilustr, m_Forme.pata, new Color(1f, 0.84f, 0.58f, 0.3f));
            m_DetLumina.raycastTarget = false;
            m_DetUmbra = Ui.Imagine("Umbra", ilustr, m_Forme.pata, new Color(0f, 0f, 0f, 0.85f));
            m_DetUmbra.raycastTarget = false;
            m_DetImagine = Ui.Imagine("Imagine", ilustr, null);
            m_DetImagine.preserveAspect = true;
            m_DetImagine.raycastTarget = false;
            m_DetTitlu = Text("", 34f, new Vector2(382f, -408f), new Vector2(284f, 44f), TextAlignmentOptions.TopLeft, true);
            m_DetTitlu.textWrappingMode = TextWrappingModes.NoWrap;
            m_DetTitlu.enableAutoSizing = true;
            m_DetTitlu.fontSizeMax = 34f;
            m_DetTitlu.fontSizeMin = 24f;
            m_DetText = Text("", 26f, new Vector2(382f, -456f), new Vector2(284f, 266f), TextAlignmentOptions.TopLeft);
            Linie(m_DetText, 1.12f);
            m_DetText.enableAutoSizing = true;
            m_DetText.fontSizeMax = 26f;
            m_DetText.fontSizeMin = 21f;
            m_DetGrila = MiniGrila.Creeaza(m_Pagina, 18f, FonturiActul1.Caveat != null ? FonturiActul1.Caveat : m_Tema.font, Cerneala, scris: 25f);
            Ui.Pune((RectTransform)m_DetGrila.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), ((RectTransform)m_DetGrila.transform).sizeDelta, new Vector2(300f, -742f));

            // the right page: all of them, the ones not learned dimmed, with a lock
            Text("Cele cu lacăt sunt încă de învățat.", 27f, new Vector2(850f * k_K, -180f), new Vector2(530f, 34f), TextAlignmentOptions.TopLeft).color = CernealaMaro;
            for (int i = 0; i < Mathf.Min(8, f.abilitati.Count); i++)
            {
                var a = f.abilitati[i];
                int col = i % 2, rand = i / 2;
                var c = Ui.Imagine("Carta", m_Pagina, null, new Color(0.55f, 0.4f, 0.22f, 0.12f));
                Ui.Pune(c.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(262f, 142f), new Vector2(794f + col * 272f, -222f - rand * 152f));
                bool stie = f.Stie(a), activa = active.Contains(a);
                var b = Ui.Imagine("Buton", c.rectTransform, activa ? m_Tema.butonHover : m_Tema.buton);
                Ui.Pune(b.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(78f, 78f), new Vector2(8f, -10f));
                b.raycastTarget = false;
                b.color = stie ? Color.white : new Color(0.6f, 0.55f, 0.5f, 1f);
                var ic = Ui.Imagine("Iconita", b.rectTransform, a.iconita);
                Ui.Umple(ic.rectTransform, 13f, 13f);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                ic.color = stie ? Color.white : new Color(0.55f, 0.5f, 0.45f, 0.75f);
                if (!stie)
                {
                    var l = Ui.Imagine("Lacat", b.rectTransform, m_Tema.lacat);
                    Ui.Pune(l.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), new Vector2(-6f, 8f));
                    l.preserveAspect = true;
                    l.raycastTarget = false;
                }
                var n = Scris(c.rectTransform, a.nume, 27f, stie ? Cerneala : CernealaStinsa, TextAlignmentOptions.TopLeft, true);
                Linie(n, 0.95f);
                Ui.Pune(n.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(166f, 56f), new Vector2(94f, -6f));
                var st = Scris(c.rectTransform, activa ? "<b>Activă</b>" : stie ? "Știută" : "Neînvățată", 24f, activa ? new Color(0.5f, 0.28f, 0.04f) : CernealaStinsa, TextAlignmentOptions.TopLeft);
                Ui.Pune(st.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(166f, 32f), new Vector2(94f, -61f));
                var g = MiniGrila.Creeaza(c.rectTransform, 14f, m_Tema.font, MaroStins, "", "");
                Ui.Pune((RectTransform)g.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), ((RectTransform)g.transform).sizeDelta, new Vector2(98f, -98f));
                g.Arata(a);
                g.FaraNume();   // the words are under the big ones, on the left
                var ab = a;
                var lm = LaMouse.Pe(c.gameObject);
                lm.intra = () => { Detalii(ab); c.color = new Color(0.55f, 0.4f, 0.22f, 0.28f); };
                lm.iese = () => c.color = new Color(0.55f, 0.4f, 0.22f, 0.12f);
            }
            Detalii(active.Count > 0 ? active[0] : f.abilitati.FirstOrDefault());
        }

        void Detalii(Abilitate a)
        {
            bool are = a != null;
            m_DetImagine.enabled = are;
            m_DetGrila.gameObject.SetActive(are);
            if (!are)
            {
                m_DetTitlu.text = m_DetText.text = "";
                return;
            }
            var f = m_Ales.fisa;
            var img = a.imagine != null && a.imagine.sprite != null ? a.imagine.sprite : f.imagini != null ? f.imagini.lovitura.sprite : null;
            m_DetImagine.sprite = img;
            m_DetImagine.enabled = img != null;
            PuneUmbra(img);
            m_DetTitlu.text = a.nume;
            var s = InterfataLupta.TextAbilitate(a, null, true);
            if (!f.Stie(a)) s += $"\n<color=#{Hex(Rosu)}><i>Neînvățată. {a.seInvata}</i></color>";
            m_DetText.text = s;
            m_DetGrila.Arata(a);
        }

        // the picture in its frame, fitted and kept in proportion, set low so his feet stand a little above the
        // frame's bottom, on the light and the shadow
        void PuneUmbra(Sprite sp)
        {
            m_DetUmbra.enabled = m_DetLumina.enabled = sp != null;
            if (sp == null) return;
            var cont = ((RectTransform)m_DetImagine.transform.parent).rect.size;
            float asp = sp.rect.width / sp.rect.height;
            Vector2 d = asp > cont.x / cont.y ? new Vector2(cont.x, cont.x / asp) : new Vector2(cont.y * asp, cont.y);
            var t = Talpi(sp);
            const float sol = 26f;   // how high the feet stand above the frame's bottom
            float jos = Mathf.Min(sol - t.z * d.y, cont.y - d.y);
            Ui.Pune(m_DetImagine.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), d, new Vector2(0f, jos));
            float x0 = -d.x / 2f + t.x * d.x, x1 = -d.x / 2f + t.y * d.x, y = jos + t.z * d.y;
            float w = Mathf.Max(d.x * 0.3f, (x1 - x0) * 1.1f);
            Ui.Pune(m_DetUmbra.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(w, Mathf.Max(12f, w * 0.13f)), new Vector2((x0 + x1) / 2f, y + 3f));
            Ui.Pune(m_DetLumina.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(Mathf.Max(cont.x * 0.9f, w * 1.6f), 54f), new Vector2((x0 + x1) / 4f, y + 4f));
        }

        static readonly Dictionary<Sprite, Vector3> s_Talpi = new Dictionary<Sprite, Vector3>();

        /// <summary>
        /// Where a figure's feet are on its picture (the pictures are not readable, so a small copy is read back from
        /// the GPU once): x from where to where across, z how high the lowest is; all in parts of the picture.
        /// </summary>
        static Vector3 Talpi(Sprite sp)
        {
            if (s_Talpi.TryGetValue(sp, out var v)) return v;
            v = new Vector3(0.3f, 0.7f, 0.02f);
            var tex = sp.texture;
            if (tex != null)
            {
                const int w = 96;
                int h = Mathf.Clamp(Mathf.RoundToInt(w * sp.rect.height / sp.rect.width), 8, 400);
                var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
                var r = sp.textureRect;
                Graphics.Blit(tex, rt, new Vector2(r.width / tex.width, r.height / tex.height), new Vector2(r.x / tex.width, r.y / tex.height));
                var inainte = RenderTexture.active;
                RenderTexture.active = rt;
                var t2 = new Texture2D(w, h, TextureFormat.RGBA32, false);
                t2.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                t2.Apply();
                RenderTexture.active = inainte;
                RenderTexture.ReleaseTemporary(rt);
                var px = t2.GetPixels32();
                Destroy(t2);
                int jos = -1;
                for (int y = 0; y < h && jos < 0; y++)
                    for (int x = 0; x < w; x++)
                        if (px[y * w + x].a > 110) { jos = y; break; }
                if (jos >= 0)
                {
                    int banda = Mathf.Max(2, h * 12 / 100), xm = w, xM = -1;
                    for (int y = jos; y < Mathf.Min(h, jos + banda); y++)
                        for (int x = 0; x < w; x++)
                            if (px[y * w + x].a > 110) { xm = Mathf.Min(xm, x); xM = Mathf.Max(xM, x); }
                    if (xM >= xm) v = new Vector3(xm / (float)w, (xM + 1) / (float)w, jos / (float)h);
                }
            }
            s_Talpi[sp] = v;
            return v;
        }

        // ---------------------------------------------------------------- the missions

        string m_Misiunea;   // the one open on the right page, by its id (null: the one pinned under the coins)

        // Act 1's missions page (asked by the author, 20 December 2026: "Așa vreau și aici"): on the left "Misiuni" and
        // the list, "În lucru" then "Terminate", in the book's handwriting (Dancing Script for the titles, Caveat for the
        // rest); on the right the mission picked: its title, who gave it, what it is, the steps done (✓, struck through)
        // and the one of now (▸, with its advice under it); the ones after it don't show yet. Sizes are Act 1's book's
        // (1600 wide) at this book's 1500: × 0.9375.
        const float k_K = 1500f / 1600f;
        static Color Cerneala => new Color(20f / 255f, 16f / 255f, 16f / 255f);
        static Color CernealaStinsa => new Color(90f / 255f, 74f / 255f, 58f / 255f);
        static Color CernealaMaro => new Color(90f / 255f, 62f / 255f, 34f / 255f);

        void Misiuni()
        {
            var lista = Misiunile.Incepute();
            if (lista.Count == 0) return;
            var ms = lista.FirstOrDefault(m => m.misiune.id == m_Misiunea) ?? Misiunile.Prinsa ?? lista[0];

            // the left page: x 176–696, y 124–906 of Act 1's book
            var st = Coloana("Lista", 176f * k_K, 124f * k_K, 520f * k_K, 782f * k_K);
            Rand(st, "Misiuni", FonturiActul1.Dancing, 76f, Cerneala, 1.1f, jos: 28f, gros: true);
            void Titlu(string titlu)
            {
                Rand(st, titlu, FonturiActul1.Dancing, 44f, new Color(58f / 255f, 42f / 255f, 26f / 255f), 1.15f, sus: 18f, jos: 0f, gros: true);
                var linie = Ui.Imagine("Linie", st.cont, null, new Color(60f / 255f, 40f / 255f, 20f / 255f, 0.35f));
                linie.raycastTarget = false;
                Ui.Pune(linie.rectTransform, Vector2.up, Vector2.up, new Vector2(st.lat, 2f), new Vector2(0f, -st.y));
                st.y += 2f + 8f * k_K;
            }
            // the main road apart from what lies beside it (asked by the author: told apart at a glance): its chapter has
            // the gold rhomb and bigger letters
            void Grupa(string titlu, List<Misiunile.Stare> l, bool terminate)
            {
                if (l.Count == 0) return;
                if (titlu != null) Rand(st, titlu, FonturiActul1.Dancing, 32f, CernealaMaro, 1.15f, sus: 6f, jos: 2f);
                foreach (var m in l)
                {
                    string id = m.misiune.id, text = terminate ? $"<s>{m.misiune.titlu}</s>" : m.misiune.titlu;
                    bool drumul = m.misiune.principala;
                    var r = RandMisiune(st, text, m == ms, terminate ? CernealaStinsa : drumul ? Cerneala : CernealaMaro, drumul && !terminate);
                    if (m != ms) LaMouse.Pe(r.gameObject).clic = () => { m_Misiunea = id; Fila(2); };
                }
            }
            Titlu("În lucru");
            Grupa("Drumul", lista.Where(m => !m.gata && m.misiune.principala).ToList(), false);
            Grupa("Pe lângă drum", lista.Where(m => !m.gata && !m.misiune.principala).ToList(), false);
            if (lista.Any(m => m.gata))
            {
                Titlu("Terminate");
                Grupa(null, lista.Where(m => m.gata).ToList(), true);
            }
            st.Gata();

            // the right page: x 850–1410, y 124–886 of Act 1's book
            // all of it on the page: long pages in slightly smaller letters, before they have to scroll
            foreach (float m in new[] { 1f, 0.92f, 0.84f })
            {
                var dr = Coloana("Misiunea", 850f * k_K, 124f * k_K, 560f * k_K, 762f * k_K);
                PaginaMisiunii(dr, ms, lista, m);
                if (dr.y <= dr.viz.rect.height || m < 0.85f)
                {
                    dr.Gata();
                    break;
                }
                DestroyImmediate(dr.viz.gameObject);
            }
        }

        // a title on one line, in letters as big as that allows (book px)
        float MarimeTitlu(string s, float lat)
        {
            var t = Scris(m_Pagina, s, 68f * k_K, Cerneala, TextAlignmentOptions.TopLeft, true);
            float w = t.GetPreferredValues(s, 10000f, 1000f).x;
            DestroyImmediate(t.gameObject);
            return Mathf.Clamp(68f * (lat - 4f) / Mathf.Max(1f, w), 46f, 68f);
        }

        void PaginaMisiunii(Col dr, Misiunile.Stare ms, List<Misiunile.Stare> lista, float m)
        {
            var mi = ms.misiune;
            // what kind it is, over the title: the main road with its rhomb and the chapter, or who and where
            if (mi.principala)
            {
                Romb(dr.cont, 26f, new Vector2(14f, -20f));
                Rand(dr, $"Drumul spre Altaris · {mi.dela}", FonturiActul1.Caveat, 34f, CernealaMaro, 1.2f, stanga: 34f, jos: 4f);
            }
            else Rand(dr, $"Pe lângă drum{(string.IsNullOrEmpty(mi.dela) ? "" : $" · {mi.dela}")}", FonturiActul1.Caveat, 34f, CernealaMaro, 1.2f, jos: 4f);
            Rand(dr, mi.titlu, FonturiActul1.Dancing, MarimeTitlu(mi.titlu, dr.lat), Cerneala, 1.1f, jos: 16f, gros: true);
            Rand(dr, ms.text, FonturiActul1.Caveat, 37f * m, Cerneala, 1.25f);
            dr.y += 22f * k_K;
            foreach (var p in ms.pasi)
            {
                if (p.gata) Rand(dr, $"<s>✓ {p.text}</s>", FonturiActul1.Caveat, 36f * m, CernealaStinsa, 1.3f);
                else if (p.acum)
                {
                    Rand(dr, $"▸ {p.text}", FonturiActul1.Caveat, 37f * m, Cerneala, 1.25f, gros: true);
                    if (!string.IsNullOrEmpty(p.sfat)) Rand(dr, p.sfat, FonturiActul1.Caveat, 32f * Mathf.Max(m, 0.9f), CernealaMaro, 1.3f, sus: 2f, stanga: 34f);
                    if (!string.IsNullOrEmpty(p.ajutor)) Rand(dr, p.ajutor, FonturiActul1.Caveat, 32f * Mathf.Max(m, 0.9f), CernealaStinsa, 1.3f, sus: 8f, stanga: 34f);
                }   // (the steps after the one of now don't show yet)
            }
            if (ms.gata)
            {
                var verde = new Color(47f / 255f, 90f / 255f, 34f / 255f);
                Rand(dr, "Gata!", FonturiActul1.Dancing, 48f, verde, 1.1f, sus: 18f, gros: true);
                if (!string.IsNullOrEmpty(ms.incheiere)) Rand(dr, ms.incheiere, FonturiActul1.Caveat, 36f * m, verde, 1.25f);
            }
            if (!string.IsNullOrEmpty(ms.ramas)) Rand(dr, ms.ramas, FonturiActul1.Caveat, 34f * m, CernealaMaro, 1.25f, sus: 14f);
            if (!string.IsNullOrEmpty(ms.ales)) Rand(dr, $"<b>Ce s-a ales:</b> {ms.ales}", FonturiActul1.Caveat, 34f * m, CernealaMaro, 1.25f, sus: 10f);
            // which one is pinned under the coins, and pinning this one
            if (!ms.gata && lista.Count(x => !x.gata) > 1)
            {
                bool prinsa = Misiunile.Prinsa == ms;
                var t = Rand(dr, prinsa ? "Pasul ăsta e prins sub monede." : "<u>Prinde pasul ăsta sub monede ›</u>", FonturiActul1.Caveat, 32f * Mathf.Max(m, 0.9f), CernealaStinsa, 1.3f, sus: 26f);
                if (!prinsa)
                {
                    t.raycastTarget = true;
                    var lm = LaMouse.Pe(t.gameObject);
                    lm.clic = () => { Misiunile.Prinde(mi.id); m_Misiunea = mi.id; Fila(2); };
                    lm.intra = () => t.color = Rosu;
                    lm.iese = () => t.color = CernealaStinsa;
                }
            }
        }

        // a column of a page, written from the top down; it scrolls when it doesn't fit (as in Act 1)
        class Col
        {
            public RectTransform viz, cont;
            public float y, lat;

            public void Gata()
            {
                cont.sizeDelta = new Vector2(0f, y);
                if (y <= viz.rect.height + 1f) return;
                var sr = viz.gameObject.AddComponent<ScrollRect>();
                sr.horizontal = false;
                sr.movementType = ScrollRect.MovementType.Clamped;
                sr.scrollSensitivity = 30f;
                sr.viewport = viz;
                sr.content = cont;
            }
        }

        Col Coloana(string nume, float x, float y, float w, float h)
        {
            var viz = Ui.Nou(nume, m_Pagina);
            Ui.Pune(viz, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -y));
            viz.gameObject.AddComponent<RectMask2D>();
            var gol = viz.gameObject.AddComponent<Image>();   // takes the wheel for the scrolling
            gol.color = new Color(0f, 0f, 0f, 0f);
            var cont = Ui.Nou("Continut", viz);
            cont.anchorMin = new Vector2(0f, 1f);
            cont.anchorMax = new Vector2(1f, 1f);
            cont.pivot = new Vector2(0.5f, 1f);
            cont.anchoredPosition = Vector2.zero;
            cont.sizeDelta = Vector2.zero;
            return new Col { viz = viz, cont = cont, lat = w };
        }

        static readonly System.Text.RegularExpressions.Regex s_CuCratima = new System.Text.RegularExpressions.Regex(@"\p{L}+(-\p{L}+)+[.,!?”:]*");

        // one paragraph in Act 1's sizes (book px, × k_K) and line height (in ems)
        TextMeshProUGUI Rand(Col c, string s, TMP_FontAsset f, float marime, Color cul, float linie, float sus = 0f, float jos = 0f, float stanga = 0f, bool gros = false)
        {
            marime *= k_K;
            s = s_CuCratima.Replace(s, "<nobr>$0</nobr>");   // "mi-a" stays on one line
            c.y += sus * k_K;
            float x = stanga * k_K, w = c.lat - x;
            var t = Ui.Text("Rand", c.cont, s, marime, cul, TextAlignmentOptions.TopLeft, f != null ? f : m_Tema.font);
            t.richText = true;
            if (gros) t.fontStyle = FontStyles.Bold;
            t.raycastTarget = false;
            Linie(t, linie);
            float h = t.GetPreferredValues(s, w, 10000f).y;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, h), new Vector2(x, -c.y));
            c.y += h + jos * k_K;
            return t;
        }

        // a row of the list: Caveat 40/1.3, 2 × 12 px of room, rounded; lighter under the mouse, darker when picked
        RectTransform RandMisiune(Col c, string s, bool ales, Color cul, bool romb = false)
        {
            float pv = 2f * k_K, po = 12f * k_K, st = romb ? po + 34f : po;   // the rhomb before the main road's
            var fond = Ui.Imagine("Misiune", c.cont, m_Forme.rotunjit, new Color(120f / 255f, 80f / 255f, 30f / 255f, ales ? FonturiActul1.Voal(0.22f) : 0f));
            fond.type = Image.Type.Sliced;
            fond.pixelsPerUnitMultiplier = 16f / 6f;   // a 6 px rounding
            var t = Ui.Text("Text", fond.rectTransform, s, (romb ? 44f : 38f) * k_K, cul, TextAlignmentOptions.TopLeft, FonturiActul1.Caveat != null ? FonturiActul1.Caveat : m_Tema.font);
            t.richText = true;
            t.raycastTarget = false;
            if (romb) t.fontStyle = FontStyles.Bold;
            Linie(t, 1.3f);
            float h = t.GetPreferredValues(s, c.lat - st - po, 10000f).y;
            Ui.Pune(fond.rectTransform, Vector2.up, Vector2.up, new Vector2(c.lat, h + 2f * pv), new Vector2(0f, -c.y));
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(c.lat - st - po, h), new Vector2(st, -pv));
            if (romb) Romb(fond.rectTransform, 28f, new Vector2(po + 13f, -pv - 27f));
            var lm = LaMouse.Pe(fond.gameObject);
            lm.intra = () => { if (!ales) fond.color = new Color(120f / 255f, 80f / 255f, 30f / 255f, FonturiActul1.Voal(0.12f)); };
            lm.iese = () => { if (!ales) fond.color = new Color(120f / 255f, 80f / 255f, 30f / 255f, 0f); };
            c.y += h + 2f * pv;
            return fond.rectTransform;
        }

        // CSS's line-height (in ems) on a text: TMP adds its lineSpacing (1/100 em) to the font's own line
        static void Linie(TextMeshProUGUI t, float em)
        {
            var fi = t.font != null ? t.font.faceInfo : default;
            float natural = fi.pointSize > 0 ? fi.lineHeight / fi.pointSize : 1.2f;
            t.lineSpacing = (em - natural) * 100f;
        }

        // ---------------------------------------------------------------- the journal

        void Jurnal()
        {
            Titluri("Jurnalul drumului", "");
            const float sus1 = 214f * k_K, sus2 = 124f * k_K, jos = 846f * k_K;   // the left page begins under the title
            float x1 = 176f * k_K, w1 = 520f * k_K, x2 = 850f * k_K, w2 = 560f * k_K;
            var intrari = JurnalulDrumului.Intrari;
            if (intrari.Count == 0)
            {
                var gol = Coloana("Jurnal", x1, sus1, w1, jos - sus1);
                Rand(gol, "Încă n-am scris nimic. Jurnalul se umple pe drum: plecările și sosirile, nopțile în tabără, ce ni se întâmplă.", FonturiActul1.Caveat, 38f, CernealaMaro, 1.35f);
                return;
            }
            // the lines, day by day: the day in Dancing Script, the hours in the margin; laid on the pages two by two, a
            // day's name never alone at the foot of a page
            var linii = new List<(string ora, string text, float inalt)>();
            var proba = Coloana("Proba", 0f, 0f, w1, 100f);
            float Inalt(string s, bool zi)
            {
                float y0 = proba.y;
                RandJurnal(proba, zi ? null : "00:00", s);
                return proba.y - y0;
            }
            int ziua = -1;
            foreach (var e in intrari)
            {
                if (e.ziua != ziua)
                {
                    ziua = e.ziua;
                    var d = Calendar.Data(ziua);
                    string zi = $"Ziua {ziua} · {d.ziSaptamana}, {d.zi} {d.luna}";
                    linii.Add((null, zi, Inalt(zi, true)));
                }
                int min = Mathf.Min(24 * 60 - 1, Mathf.FloorToInt(e.ora * 60f + 0.5f));   // as the clock shows it (CeasZiNoapte), on its own day
                linii.Add(($"{min / 60:00}:{min % 60:00}", e.text, Inalt(e.text, false)));
            }
            Destroy(proba.viz.gameObject);
            var pagini = new List<List<(string ora, string text, float inalt)>> { new List<(string ora, string text, float inalt)>() };
            float plin = 0f;
            for (int i = 0; i < linii.Count; i++)
            {
                float loc = jos - (pagini.Count % 2 == 1 ? sus1 : sus2);
                float cere = linii[i].inalt + (linii[i].ora == null && i + 1 < linii.Count ? linii[i + 1].inalt : 0f);
                if (plin + cere > loc && pagini[pagini.Count - 1].Count > 0)
                {
                    pagini.Add(new List<(string ora, string text, float inalt)>());
                    plin = 0f;
                }
                pagini[pagini.Count - 1].Add(linii[i]);
                plin += linii[i].inalt;
            }
            int perechi = (pagini.Count + 1) / 2;
            if (m_PaginaJurnal < 0 || m_PaginaJurnal >= perechi) m_PaginaJurnal = perechi - 1;   // the newest
            for (int k = 0; k < 2; k++)
            {
                int i = m_PaginaJurnal * 2 + k;
                if (i >= pagini.Count) break;
                float y = k == 0 ? sus1 : sus2;
                var col = Coloana("Jurnal", k == 0 ? x1 : x2, y, k == 0 ? w1 : w2, jos - y + 8f);
                foreach (var l in pagini[i]) RandJurnal(col, l.ora, l.text);
            }
            if (m_PaginaJurnal > 0) Legatura("‹ Înapoi", new Vector2(165f, -798f), 160f, () => { m_PaginaJurnal--; Fila(3); }, 30f);
            if (m_PaginaJurnal < perechi - 1) Legatura("Înainte ›", new Vector2(1160f, -798f), 160f, () => { m_PaginaJurnal++; Fila(3); }, 30f);
        }

        // a line of the journal: the name of a day (no hour), or what happened, with its hour in the margin
        void RandJurnal(Col c, string ora, string text)
        {
            if (ora == null)
            {
                Rand(c, text, FonturiActul1.Dancing, 42f, Cerneala, 1.2f, sus: c.y > 0f ? 16f : 0f, jos: 4f, gros: true);
                return;
            }
            float y = c.y;
            Rand(c, ora, FonturiActul1.Caveat, 30f, CernealaStinsa, 1.5f);
            c.y = y;
            Rand(c, text, FonturiActul1.Caveat, 36f, Cerneala, 1.25f, stanga: 78f, jos: 4f);
        }
    }
}
