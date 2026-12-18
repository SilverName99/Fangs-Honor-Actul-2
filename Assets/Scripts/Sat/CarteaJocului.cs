using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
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

        public static CarteaJocului Creeaza(RectTransform canvas, TemaInterfata tema)
        {
            var root = Ui.Nou("Cartea", canvas);
            Ui.Umple(root);
            var c = root.gameObject.AddComponent<CarteaJocului>();
            c.m_Tema = tema;
            c.m_Forme = new Forme();
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.6f));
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
            Ui.Pune(m_Carte, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_L, k_H), new Vector2(0f, -6f));
            // the bookmarks, sticking out over the top of the book
            for (int i = 0; i < k_Semne.Length; i++)
            {
                int k = i;
                var s = Ui.Imagine("Semn " + k_Semne[i], m_Carte, m_Tema.eticheta);
                s.type = Image.Type.Sliced;
                Ui.Pune(s.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(200f, 54f), new Vector2(250f + i * 230f, -38f));
                s.transform.SetAsFirstSibling();   // behind the book: they come out from between its pages
                var t = Ui.Text("Text", s.rectTransform, k_Semne[i], 21f, new Color(0.97f, 0.9f, 0.76f), TextAlignmentOptions.Center, m_Tema.FontTitlu);
                Ui.Umple(t.rectTransform, 8f, 4f);
                var lm = LaMouse.Pe(s.gameObject);
                lm.clic = () => Fila(k);
                lm.intra = () => { if (m_Fila != k) s.color = new Color(1f, 0.92f, 0.78f); };
                lm.iese = () => s.color = m_Fila == k ? Color.white : new Color(0.72f, 0.66f, 0.6f);
                m_SemneImg.Add(s);
            }
            m_Pagina = Ui.Nou("Pagini", m_Carte);
            Ui.Umple(m_Pagina);

            var inchide = Ui.Imagine("Inchide", m_Carte, m_Tema.eticheta);
            inchide.type = Image.Type.Sliced;
            Ui.Pune(inchide.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(180f, 56f), new Vector2(-170f, 86f));
            var it = Ui.Text("Text", inchide.rectTransform, "Închide", 19f, new Color(0.97f, 0.9f, 0.76f), TextAlignmentOptions.Center, m_Tema.FontTitlu);
            Ui.Umple(it.rectTransform, 8f, 4f);
            var im = LaMouse.Pe(inchide.gameObject);
            im.clic = () => Arata(false);
            im.intra = () => inchide.color = new Color(1f, 0.92f, 0.75f);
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
                m_SemneImg[k].color = k == i ? Color.white : new Color(0.72f, 0.66f, 0.6f);
                m_SemneImg[k].rectTransform.anchoredPosition = new Vector2(250f + k * 230f, k == i ? -30f : -38f);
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
            Text(stanga, 34f, new Vector2(170f, -86f), new Vector2(540f, 44f), TextAlignmentOptions.Center, true);
            Text(dreapta, 34f, new Vector2(790f, -86f), new Vector2(560f, 44f), TextAlignmentOptions.Center, true);
        }

        void Fete(float y, Action<Grupul.Membru> ales)
        {
            var membri = Grupul.Membri.Where(x => x.fisa != null).ToList();
            float start = 440f - (membri.Count - 1) * 40f;
            for (int i = 0; i < membri.Count; i++)
            {
                var mb = membri[i];
                var med = Medalion.Creeaza(m_Pagina, m_Tema, m_Forme, 58f, false, true);
                med.ArataMembru(mb);
                med.Marcheaza(mb == m_Ales ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                Ui.Pune((RectTransform)med.transform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(58f, 58f), new Vector2(start + i * 80f, y));
                var lm = LaMouse.Pe(med.transform.Find("Fond").gameObject);
                lm.clic = () => ales(mb);
            }
        }

        void Ornament(float x, float y)
        {
            if (m_Tema.ornament == null) return;
            var o = Ui.Imagine("Ornament", m_Pagina, m_Tema.ornament);
            o.raycastTarget = false;
            Ui.Pune(o.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(180f, 52f), new Vector2(x, y));
        }

        // PROVISIONAL (proposed by Claude, until Act 1's trust is carried over): how much each one trusts Vale, 0..5
        static readonly Dictionary<string, int> k_Incredere = new Dictionary<string, int> { ["Fratele Elian"] = 3, ["Finn"] = 4 };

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
            var rama = Ui.Imagine("Rama", m_Pagina, m_Tema.rama);
            rama.raycastTarget = false;
            Ui.Pune(rama.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(250f, 340f), new Vector2(180f, -228f));
            var fond = Ui.Imagine("Fond", rama.rectTransform, null, new Color(0.18f, 0.12f, 0.08f, 1f));
            Ui.Umple(fond.rectTransform, 16f, 16f);
            fond.gameObject.AddComponent<RectMask2D>();
            fond.raycastTarget = false;
            var portret = Ui.Imagine("Portret", fond.rectTransform, f.portret != null ? f.portret : f.fata);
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

            // the right page: who he is, why he goes, how much he trusts Vale
            string s = $"<i>{f.descriere}</i>";
            if (k_PeDrum.TryGetValue(f.nume, out var pd)) s += $"\n\n{pd}";
            if (f.nume != "Vale")
            {
                int inc = k_Incredere.TryGetValue(f.nume, out var v) ? v : 2;
                s += $"\n\n<b>Încrederea în Vale</b>  <size=120%>{new string('●', inc)}<color=#{Hex(MaroStins)}>{new string('○', 5 - inc)}</color></size>\n<size=85%><color=#{Hex(MaroStins)}><i>(provizorie, până vine încrederea din Actul 1)</i></color></size>";
            }
            Text(s, 20f, new Vector2(810f, -150f), new Vector2(520f, 600f), TextAlignmentOptions.TopLeft);
        }

        // ---------------------------------------------------------------- the abilities

        TextMeshProUGUI m_DetTitlu, m_DetText;
        Image m_DetImagine;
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
            var ilustr = Ui.Imagine("Ilustratie", m_Pagina, m_Tema.rama);
            Ui.Pune(ilustr.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(208f, 300f), new Vector2(176f, -446f));
            ilustr.raycastTarget = false;
            var fond = Ui.Imagine("Fond", ilustr.rectTransform, null, new Color(0.18f, 0.12f, 0.08f, 1f));
            Ui.Umple(fond.rectTransform, 16f, 16f);
            fond.gameObject.AddComponent<RectMask2D>();
            fond.raycastTarget = false;
            m_DetImagine = Ui.Imagine("Imagine", fond.rectTransform, null);
            Ui.Umple(m_DetImagine.rectTransform);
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
                Ui.Pune(st.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(166f, 36f), new Vector2(94f, -60f));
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
            m_DetTitlu.text = a.nume + (a.deHotarat ? $"  <size=60%><color=#{Hex(MaroStins)}>(provizorie)</color></size>" : "");
            var s = InterfataLupta.TextAbilitate(a, null, true);
            if (!f.Stie(a)) s += $"\n<color=#{Hex(Rosu)}><i>Neînvățată. {a.seInvata}</i></color>";
            m_DetText.text = s;
            m_DetGrila.Arata(a);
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
            drum.pasi.Add(("Plecați din Baum, cu Elian și Finn.", plecat, !plecat));
            drum.pasi.Add(("Ajungeți la sătucul cu cai, unde vă așteaptă Kaia (cam 10 zile pe jos).", false, plecat));
            drum.pasi.Add(($"Ajungeți la Altaris înaintea convoiului (mai are cam {Grupul.ZileConvoi(ziua)} de zile).", false, false));
            var ramas = new Misiune
            {
                titlu = "Rămas-bun",
                text = "Elian a zis că nu e timp de pierdut: în două zile pleacă. Până atunci, Vale trece pe la fiecare om drag din Baum și vorbește cu el.",
                gata = plecat,
            };
            ramas.pasi.Add(("Vorbiți cu oamenii din sat (se leagă de dialogurile satului).", plecat, !plecat));
            return new List<Misiune> { drum, ramas };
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
