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

        static readonly string[] k_Semne = { "Grupul", "Abilitățile", "Misiunile", "Jurnalul" };
        const float k_SemnX = 236f, k_SemnPas = 250f, k_SemnL = 216f, k_SemnH = 58f;

        /// <summary>The book is open somewhere (the walk waits, Esc closes it).</summary>
        public static bool Deschisa { get; private set; }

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
            Ui.Pune(m_Carte, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_L, k_H), new Vector2(0f, -22f));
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
                lm.intra = () => { if (m_Fila != k) s.color = new Color(1f, 0.94f, 0.82f); };
                lm.iese = () => s.color = m_Fila == k ? Color.white : new Color(0.68f, 0.64f, 0.62f);
                m_SemneImg.Add(s);
            }
            m_Pagina = Ui.Nou("Pagini", m_Carte);
            Ui.Umple(m_Pagina);

            // "Închide" on the blue band, as the other buttons out of the fight
            var inchide = Ui.Imagine("Inchide", m_Carte, m_Tema.banda != null ? m_Tema.banda : m_Tema.eticheta);
            inchide.type = Image.Type.Sliced;
            inchide.pixelsPerUnitMultiplier = m_Tema.banda != null ? 2.2f : 1f;
            Ui.Pune(inchide.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(200f, 52f), new Vector2(-160f, 84f));
            var it = Ui.Umbra(Ui.Text("Text", inchide.rectTransform, "Închide", 20f, new Color(1f, 0.84f, 0.5f), TextAlignmentOptions.Center, m_Tema.FontTitlu));
            Ui.Umple(it.rectTransform, 40f, 2f);
            var im = LaMouse.Buton(inchide.gameObject, 1.04f);
            im.clic = () => Arata(false);
            im.intra = () => inchide.color = new Color(1.2f, 1.15f, 1.05f);
            im.iese = () => inchide.color = Color.white;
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

        TextMeshProUGUI Text(string s, float marime, Vector2 pos, Vector2 size, TextAlignmentOptions al, bool titlu = false)
        {
            var t = Ui.Text("Text", m_Pagina, s, marime, Maro, al, titlu ? m_Tema.FontTitlu : m_Tema.font);
            Ui.Pune(t.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), size, pos);
            t.richText = true;
            if (titlu) t.fontStyle = FontStyles.Bold;
            return t;
        }

        void Titluri(string stanga, string dreapta)
        {
            Text(stanga, 29f, new Vector2(170f, -88f), new Vector2(540f, 40f), TextAlignmentOptions.Center, true);
            Text(dreapta, 29f, new Vector2(790f, -88f), new Vector2(560f, 40f), TextAlignmentOptions.Center, true);
        }

        void Fete(float y, Action<Grupul.Membru> ales)
        {
            var membri = Grupul.Membri.Where(x => x.fisa != null).ToList();
            // the rings apart, not touching (asked by the author)
            float pas = Medalion.Latime(58f, true) + 16f;
            float start = 440f - (membri.Count - 1) * pas / 2f;
            for (int i = 0; i < membri.Count; i++)
            {
                var mb = membri[i];
                var med = Medalion.Creeaza(m_Pagina, m_Tema, m_Forme, 58f, false, true);
                med.ArataMembru(mb);
                med.Marcheaza(mb == m_Ales ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                Ui.Pune((RectTransform)med.transform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(58f, 58f), new Vector2(start + i * pas, y));
                var lm = LaMouse.Pe(med.transform.Find("Fond").gameObject);
                lm.clic = () => ales(mb);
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
            ["Vale"] = "La 26 de ani, Vale a avut trezirea: în vis, Osaryon, dragonul primordial al morții, i-a spus să meargă la Altaris și să-i avertizeze de armata orcilor care vine spre ei.",
            ["Fratele Elian"] = "Când Vale i-a spus visul, a zis că nu e timp de pierdut: în două zile pleacă. Merge cu el până la Altaris.",
            ["Finn"] = "S-a alăturat grupului înainte de plecare. Poartă haine noi, din piele de mistreț, cusute de Miriam după eliberarea satului.",
        };

        // ---------------------------------------------------------------- the group

        void Grup()
        {
            Titluri("Grupul", m_Ales != null ? m_Ales.fisa.nume : "");
            Fete(-172f, mb => { m_Ales = mb; Fila(0); });
            var f = m_Ales?.fisa;
            if (f == null) return;
            // his portrait in the frame, and his numbers beside it
            var loc = Rama(new Vector2(180f, -228f), new Vector2(250f, 340f));
            var portret = Ui.Imagine("Portret", loc, f.portret != null ? f.portret : f.fata);
            portret.raycastTarget = false;
            var fit = portret.gameObject.AddComponent<AspectRatioFitter>();   // fills the frame, cut at the edges
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = portret.sprite != null ? portret.sprite.rect.width / portret.sprite.rect.height : 0.75f;
            var m = m_Ales;
            string cifre =
                $"<b>Viață</b> {m.viata}/{m.ViataMax}\n<b>Armură</b> {m.armura}{(f.armuraPeNivel > 0 ? $" <size=80%>(nivelul {f.NivelArmura})</size>" : "")}\n" +
                $"<b>Viteză</b> {f.viteza}\n<b>Precizie</b> {f.precizie}\n<b>Eschivă</b> {f.eschiva}\n<b>Daune</b> {f.dauneMin}–{f.dauneMax}\n<b>Critic</b> {f.critic}%";
            Text(cifre, 19f, new Vector2(450f, -242f), new Vector2(260f, 300f), TextAlignmentOptions.TopLeft);
            Ornament(440f, -590f);
            var abil = Text($"<u>Abilitățile lui</u> ›", 19f, new Vector2(170f, -650f), new Vector2(540f, 30f), TextAlignmentOptions.Center);
            abil.raycastTarget = true;
            LaMouse.Pe(abil.gameObject).clic = () => Fila(1);
            // his gear, in its own window (asked by the author: a button under "Abilitățile lui")
            var ech = Text($"<u>Echipamentul lui</u> ›", 19f, new Vector2(170f, -690f), new Vector2(540f, 30f), TextAlignmentOptions.Center);
            ech.raycastTarget = true;
            var mb = m_Ales;
            LaMouse.Pe(ech.gameObject).clic = () => m_Echipament?.Invoke(mb);   // it closes the book itself, and comes back to it

            // the right page: who he is, why he goes, how much he trusts Vale
            string s = $"<i>{f.descriere}</i>";
            if (k_PeDrum.TryGetValue(f.nume, out var pd)) s += $"\n\n{pd}";
            if (f.nume != "Vale")
            {
                int inc = Grupul.IncredereaLui(f.nume);   // the camp raises it (Vorba bună, Povestea de la foc)
                s += $"\n\n<b>Încrederea în Vale</b>  <size=120%>{new string('●', inc)}<color=#{Hex(MaroStins)}>{new string('○', 5 - inc)}</color></size>\n<size=85%><color=#{Hex(MaroStins)}><i>(provizorie, până vine încrederea din Actul 1)</i></color></size>";
            }
            Text(s, 20f, new Vector2(810f, -150f), new Vector2(520f, 600f), TextAlignmentOptions.TopLeft);
        }

        // ---------------------------------------------------------------- the abilities

        TextMeshProUGUI m_DetTitlu, m_DetText;
        Image m_DetImagine, m_DetUmbra, m_DetLumina;
        MiniGrila m_DetGrila;

        void Abilitati()
        {
            Titluri("Abilitățile", "Toate abilitățile");
            Fete(-172f, mb => { m_Ales = mb; Fila(1); });
            var f = m_Ales?.fisa;
            if (f == null) return;
            Text(f.nume, 27f, new Vector2(170f, -210f), new Vector2(540f, 38f), TextAlignmentOptions.Center, true);
            Text("<i>Cele active (se aleg înainte de luptă)</i>", 18f, new Vector2(170f, -250f), new Vector2(540f, 28f), TextAlignmentOptions.Center);
            for (int i = 0; i < 4; i++)
            {
                var a = i < f.active.Count ? f.active[i] : null;
                var b = Ui.Imagine("Activa", m_Pagina, m_Tema.buton);
                Ui.Pune(b.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(92f, 92f), new Vector2(232f + i * 106f, -282f));
                b.color = a != null ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                if (a == null) continue;
                var ic = Ui.Imagine("Iconita", b.rectTransform, a.iconita);
                Ui.Umple(ic.rectTransform, 15f, 15f);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                var ab = a;
                LaMouse.Pe(b.gameObject).intra = () => Detalii(ab);
            }
            Ornament(440f, -386f);
            // the ability under the mouse, explained, with its picture and its grids
            var ilustr = Rama(new Vector2(176f, -446f), new Vector2(208f, 300f));
            // he stands on the ground, as in the fight (asked by the author: not a sticker on the velvet): the picture
            // sits low in the frame, his feet on a pool of warm light, with a short dark shadow under them
            m_DetLumina = Ui.Imagine("Lumina", ilustr, m_Forme.pata, new Color(1f, 0.84f, 0.58f, 0.3f));
            m_DetLumina.raycastTarget = false;
            m_DetUmbra = Ui.Imagine("Umbra", ilustr, m_Forme.pata, new Color(0f, 0f, 0f, 0.85f));
            m_DetUmbra.raycastTarget = false;
            m_DetImagine = Ui.Imagine("Imagine", ilustr, null);
            m_DetImagine.preserveAspect = true;
            m_DetImagine.raycastTarget = false;
            m_DetTitlu = Text("", 22f, new Vector2(400f, -446f), new Vector2(320f, 32f), TextAlignmentOptions.TopLeft, true);
            m_DetText = Text("", 16.5f, new Vector2(400f, -482f), new Vector2(316f, 170f), TextAlignmentOptions.TopLeft);
            m_DetGrila = MiniGrila.Creeaza(m_Pagina, 15f, m_Tema.font, Maro);
            Ui.Pune((RectTransform)m_DetGrila.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), ((RectTransform)m_DetGrila.transform).sizeDelta, new Vector2(412f, -662f));

            // the right page: all of them, the ones not learned dimmed, with a lock
            Text("<i>Cele cu lacăt se învață pe drum.</i>", 16f, new Vector2(800f, -128f), new Vector2(540f, 26f), TextAlignmentOptions.Center);
            for (int i = 0; i < Mathf.Min(8, f.abilitati.Count); i++)
            {
                var a = f.abilitati[i];
                int col = i % 2, rand = i / 2;
                var c = Ui.Imagine("Carta", m_Pagina, null, new Color(0.55f, 0.4f, 0.22f, 0.12f));
                Ui.Pune(c.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(262f, 156f), new Vector2(806f + col * 276f, -166f - rand * 168f));
                bool stie = f.Stie(a), activa = f.active.Contains(a);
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
                var n = Ui.Text("Nume", c.rectTransform, a.nume, 17f, stie ? Maro : MaroStins, TextAlignmentOptions.TopLeft, m_Tema.FontTitlu);
                Ui.Pune(n.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(166f, 50f), new Vector2(94f, -10f));
                n.fontStyle = FontStyles.Bold;
                var st = Ui.Text("Stare", c.rectTransform, activa ? "<b>Activă</b>" : stie ? "Știută" : "Neînvățată", 14f, activa ? new Color(0.55f, 0.32f, 0.05f) : MaroStins, TextAlignmentOptions.TopLeft, m_Tema.font);
                st.richText = true;
                Ui.Pune(st.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(166f, 30f), new Vector2(94f, -64f));
                var g = MiniGrila.Creeaza(c.rectTransform, 10f, m_Tema.font, MaroStins);
                Ui.Pune((RectTransform)g.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), ((RectTransform)g.transform).sizeDelta, new Vector2(98f, -98f));
                g.Arata(a);
                var ab = a;
                var lm = LaMouse.Pe(c.gameObject);
                lm.intra = () => { Detalii(ab); c.color = new Color(0.55f, 0.4f, 0.22f, 0.28f); };
                lm.iese = () => c.color = new Color(0.55f, 0.4f, 0.22f, 0.12f);
            }
            Detalii(f.active.Count > 0 ? f.active[0] : f.abilitati.FirstOrDefault());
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
            m_DetTitlu.text = a.nume + (a.deHotarat ? $"  <size=60%><color=#{Hex(MaroStins)}>(provizorie)</color></size>" : "");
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

        class Misiune
        {
            public string titlu, text;
            public bool principala, gata;
            public List<(string text, bool gata, bool acum)> pasi = new List<(string, bool, bool)>();
        }

        int m_Misiunea;

        // PROVISIONAL (proposed by Claude): the missions of the demo, from what the author decided (jocul_nou.md),
        // until the story has its own
        List<Misiune> Misiunile()
        {
            bool plecat = Calatoria.Activa || (HartaSectorului.LoculGrupului != null && HartaSectorului.LoculGrupului != "baum");
            int ziua = TimpSat.Momentul != null ? TimpSat.Momentul.Ziua : 1;
            var drum = new Misiune
            {
                titlu = "Drumul spre Altaris",
                principala = true,
                text = "În vis, Osaryon, dragonul primordial al morții, i-a arătat lui Vale armata orcilor care merge spre Altaris. Capitala trebuie avertizată înainte să ajungă convoiul.",
            };
            // the tutorial (decided by the author, 19 December 2026): Elian, Kaia's map, the rations, who comes, then
            // one of the two ways to the hamlet: through the garrison's bridge or the detour
            bool ajuns = Povestea.Are("ajuns_satuc"), animale = Povestea.Are("animale");
            bool elian = Povestea.Are("vorbit_elian"), harta = Povestea.Are(InterfataSat.SemnHartaSectorului);
            int trebuie = Grupul.Membri.Count * 4;   // through the bridge: 3 nights and a supper on the way (about)
            bool ratii = Grupul.Ratii >= trebuie || plecat;
            drum.pasi.Add(("Vorbiți cu Fratele Elian despre vis (la biserică).", elian || plecat, !elian && !plecat));
            drum.pasi.Add(("Luați harta Sectorului 7 de la Kaia (la locul de campare din pădure).", harta || plecat, elian && !harta && !plecat));
            drum.pasi.Add(($"Strângeți rații pentru drum: una de om pe zi (aveți {Grupul.Ratii}; prin pod trebuie vreo {trebuie}, pe ocoliș vreo {Grupul.Membri.Count * 10}). Fiecare zi stată în Baum e o zi luată din ceasul convoiului.", ratii, harta && !ratii && !plecat));
            drum.pasi.Add(("Alegeți cine vine: Elian și Finn merg sigur; Roderick și Bram pot veni până la sătuc.", plecat, harta && ratii && !plecat));
            drum.pasi.Add(("Ajungeți la sătucul cu cai: prin pod, peste garnizoana orcilor (cam 3 zile și jumătate), sau pe ocoliș (cam 10).", ajuns, plecat && !ajuns));
            drum.pasi.Add(("Vorbiți cu boierul, în curtea conacului: calul și zimbracul.", animale, ajuns && !animale));
            drum.pasi.Add(($"Ajungeți la Altaris înaintea convoiului (mai are cam {Grupul.ZileConvoi(ziua)} de zile).", false, animale));
            var lista = new List<Misiune> { drum };
            // the missions of the talks (PovesteaSat), once started
            if (PovesteaSat.Instanta != null)
                foreach (var md in PovesteaSat.Instanta.misiuni)
                {
                    if (!Povestea.Are("misiune:" + md.id)) continue;
                    var m = new Misiune { titlu = md.titlu, text = md.text, principala = md.principala };
                    bool primul = true;
                    foreach (var p in md.pasi)
                    {
                        bool g = Povestea.Toate(p.semne);
                        m.pasi.Add((p.text, g, !g && primul));
                        if (!g) primul = false;
                    }
                    m.gata = m.pasi.Count > 0 && m.pasi.All(p => p.gata);
                    lista.Add(m);
                }
            return lista;
        }

        void Misiuni()
        {
            var lista = Misiunile();
            m_Misiunea = Mathf.Clamp(m_Misiunea, 0, lista.Count - 1);
            Titluri("Misiunile", lista[m_Misiunea].titlu);
            for (int i = 0; i < lista.Count; i++)
            {
                var m = lista[i];
                int k = i;
                string semn = m.gata ? $"<color=#{Hex(MaroStins)}>✓</color>" : "<color=#b07a10><b>!</b></color>";
                var t = Text($"{semn}  {(m.principala ? "<b>" : "")}{m.titlu}{(m.principala ? "</b>" : "")}" + (m.gata ? $" <size=80%><color=#{Hex(MaroStins)}>(încheiată)</color></size>" : ""),
                             22f, new Vector2(190f, -160f - i * 52f), new Vector2(500f, 44f), TextAlignmentOptions.MidlineLeft);
                t.raycastTarget = true;
                if (i == m_Misiunea)
                {
                    var f = Ui.Imagine("Ales", m_Pagina, null, new Color(0.55f, 0.4f, 0.22f, 0.18f));
                    f.raycastTarget = false;
                    Ui.Pune(f.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(520f, 46f), new Vector2(178f, -159f - i * 52f));
                    f.transform.SetAsFirstSibling();
                }
                LaMouse.Pe(t.gameObject).clic = () => { m_Misiunea = k; Fila(2); };
            }
            Text($"<size=85%><color=#{Hex(MaroStins)}><i>Misiunile sunt provizorii, după ce a hotărât autorul, până le scrie povestea.</i></color></size>", 16f,
                 new Vector2(190f, -760f), new Vector2(500f, 50f), TextAlignmentOptions.TopLeft);
            var ms = lista[m_Misiunea];
            string s = $"<i>{ms.text}</i>\n";
            foreach (var p in ms.pasi)
                s += p.gata ? $"\n<color=#{Hex(MaroStins)}>✓  <s>{p.text}</s></color>" : p.acum ? $"\n<b>•  {p.text}</b>" : $"\n<color=#{Hex(MaroStins)}>○  {p.text}</color>";
            Text(s, 20f, new Vector2(810f, -150f), new Vector2(520f, 640f), TextAlignmentOptions.TopLeft);
        }

        // ---------------------------------------------------------------- the journal

        void Jurnal()
        {
            Titluri("Jurnalul drumului", "");
            var intrari = JurnalulDrumului.Intrari;
            if (intrari.Count == 0)
            {
                Text("<i>Încă nimic. Jurnalul se scrie singur, pe drum: plecările și sosirile, nopțile în tabără, ce s-a întâmplat.</i>", 20f,
                     new Vector2(190f, -160f), new Vector2(500f, 200f), TextAlignmentOptions.TopLeft);
                return;
            }
            // the lines, day by day, laid on the pages two by two
            var linii = new List<string>();
            int ziua = -1;
            foreach (var e in intrari)
            {
                if (e.ziua != ziua)
                {
                    ziua = e.ziua;
                    var d = Calendar.Data(ziua);
                    if (linii.Count > 0) linii.Add("");
                    linii.Add($"<b>Ziua {ziua} · {d.ziSaptamana}, {d.zi} {d.luna}</b>");
                }
                int min = Mathf.RoundToInt(e.ora * 60f);
                linii.Add($"<color=#{Hex(MaroStins)}>{min / 60 % 24}:{min % 60:00}</color>  {e.text}");
            }
            var pagini = new List<string>();
            var proba = Ui.Text("Proba", m_Pagina, "", 18f, Maro, TextAlignmentOptions.TopLeft, m_Tema.font);
            proba.richText = true;
            string pagina = "";
            foreach (var l in linii)
            {
                string cu = pagina.Length == 0 ? l : pagina + "\n" + l;
                if (proba.GetPreferredValues(cu, 520f, 2000f).y > 640f && pagina.Length > 0)
                {
                    pagini.Add(pagina);
                    pagina = l;
                }
                else pagina = cu;
            }
            if (pagina.Length > 0) pagini.Add(pagina);
            Destroy(proba.gameObject);
            int perechi = (pagini.Count + 1) / 2;
            if (m_PaginaJurnal < 0 || m_PaginaJurnal >= perechi) m_PaginaJurnal = perechi - 1;   // the newest
            int i0 = m_PaginaJurnal * 2;
            Text(pagini[i0], 18f, new Vector2(185f, -150f), new Vector2(520f, 660f), TextAlignmentOptions.TopLeft);
            if (i0 + 1 < pagini.Count) Text(pagini[i0 + 1], 18f, new Vector2(805f, -150f), new Vector2(520f, 660f), TextAlignmentOptions.TopLeft);
            if (m_PaginaJurnal > 0) Sageata("‹  înapoi", new Vector2(190f, -800f), () => { m_PaginaJurnal--; Fila(3); });
            if (m_PaginaJurnal < perechi - 1) Sageata("înainte  ›", new Vector2(1000f, -800f), () => { m_PaginaJurnal++; Fila(3); });
        }

        void Sageata(string text, Vector2 pos, Action clic)
        {
            var t = Text($"<u>{text}</u>", 19f, pos, new Vector2(200f, 30f), TextAlignmentOptions.Center);
            t.raycastTarget = true;
            LaMouse.Pe(t.gameObject).clic = clic;
        }
    }
}
