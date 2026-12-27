using System;
using System.Collections.Generic;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The group's panel, as in DD: an open book (the Act 1 book). On the left page, the group's faces (pick one), his
    /// name and numbers, his 4 active abilities, and the ability under the mouse explained in words, with its picture
    /// (his image in the strike) and its 2×3 grids (from where it is used, whom it reaches). On the right page, all his
    /// abilities: the known ones (click one to make it active or not; the rule: <see cref="AbilitatiActive"/>) and the ones
    /// not learned yet, dimmed, with a lock and where they are learned. The active ones are chosen before a fight (decided by
    /// the author): on the road, from the screen „Pregătirea”; in the fight itself the book is only read. In a try-out (F2) it
    /// changes them at once, to try them.
    /// </summary>
    public class PanoulGrupului : MonoBehaviour
    {
        const float k_L = 1500f, k_H = 939f;   // the book on screen; its pages, from the book image
        static Color Maro => new Color(0.24f, 0.15f, 0.08f);
        static Color MaroStins => new Color(0.45f, 0.36f, 0.27f);

        TemaInterfata m_Tema;
        Forme m_Forme;
        AsezareLupta m_Asezare;
        Action m_Schimbat;
        Action<Medalion> m_Cer;   // puts the background behind a face
        RectTransform m_Carte, m_Fete;
        TextMeshProUGUI m_Nume, m_Cifre, m_Mesaj, m_DetTitlu, m_DetText, m_TitluActive, m_Ajutor;
        UnityEngine.UI.Image m_DetImagine;
        MiniGrila m_DetGrila;
        readonly UnityEngine.UI.Image[] m_Active = new UnityEngine.UI.Image[4], m_ActiveIco = new UnityEngine.UI.Image[4];
        readonly List<Carta> m_Carti = new List<Carta>();
        readonly List<Medalion> m_MedFete = new List<Medalion>();
        InLupta m_Ales;

        /// <summary>The fight has not begun: the active abilities are chosen now (InterfataLupta, before it opens the book).</summary>
        public bool SeAleg { get; set; }

        /// <summary>A fight on the road, begun: the active abilities stay as he came with them.</summary>
        bool DoarDeCitit => LuptaPeRunde.PeDrum && !SeAleg;

        class Carta
        {
            public UnityEngine.UI.Image fond, buton, iconita, lacat;
            public TextMeshProUGUI nume, stare;
            public MiniGrila grila;
            public Abilitate abilitate;
        }

        public bool Deschis => gameObject.activeSelf;

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        /// <summary>The book, hidden; <paramref name="cer"/> gives the sky behind the faces (after the weather and the night).</summary>
        public static PanoulGrupului Creeaza(Transform canvas, TemaInterfata tema, Forme forme, AsezareLupta asezare, Action schimbat, Action<Medalion> cer = null)
        {
            var root = Ui.Nou("Panoul grupului", canvas);
            Ui.Umple(root);
            var p = root.gameObject.AddComponent<PanoulGrupului>();
            p.m_Tema = tema;
            p.m_Forme = forme;
            p.m_Asezare = asezare;
            p.m_Schimbat = schimbat;
            p.m_Cer = cer;
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.55f));
            Ui.Umple(umbra.rectTransform);
            LaMouse.Pe(umbra.gameObject).clic = () => p.Arata(false);
            p.Construieste();
            root.gameObject.SetActive(false);
            return p;
        }

        void Construieste()
        {
            var carte = Ui.Imagine("Cartea", transform, m_Tema.cartea);
            m_Carte = carte.rectTransform;
            Ui.Pune(m_Carte, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_L, k_H), new Vector2(0f, 20f));

            // left page: the faces, name and numbers, the active abilities, the explanation
            var titlu = Text("Titlu", "Grup", 34f, new Vector2(170f, -86f), new Vector2(540f, 44f), TextAlignmentOptions.Center);
            titlu.font = m_Tema.FontTitlu;
            titlu.fontStyle = FontStyles.Bold;
            m_Fete = Ui.Nou("Fete", m_Carte);
            Ui.Pune(m_Fete, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(540f, 80f), new Vector2(170f, -132f));
            m_Nume = Text("Nume", "", 27f, new Vector2(170f, -218f), new Vector2(540f, 38f), TextAlignmentOptions.Center);
            m_Nume.font = m_Tema.FontTitlu;
            m_Nume.fontStyle = FontStyles.Bold;
            m_Cifre = Text("Cifre", "", 18f, new Vector2(190f, -256f), new Vector2(500f, 50f), TextAlignmentOptions.Center);
            m_TitluActive = Text("Active", "", 19f, new Vector2(170f, -306f), new Vector2(540f, 28f), TextAlignmentOptions.Center);
            m_TitluActive.fontStyle = FontStyles.Italic;
            for (int i = 0; i < 4; i++)
            {
                int k = i;
                m_Active[i] = Ui.Imagine("Activa", m_Carte, m_Tema.buton);
                Ui.Pune(m_Active[i].rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(92f, 92f), new Vector2(232f + i * 106f, -338f));
                m_ActiveIco[i] = Ui.Imagine("Iconita", m_Active[i].rectTransform, null);
                Ui.Umple(m_ActiveIco[i].rectTransform, 15f, 15f);
                m_ActiveIco[i].preserveAspect = true;
                m_ActiveIco[i].raycastTarget = false;
                var m = LaMouse.Pe(m_Active[i].gameObject);
                m.intra = () => { if (m_Ales != null && k < m_Ales.active.Count) Detalii(m_Ales.active[k]); };
                m.clic = () => { if (m_Ales != null && k < m_Ales.active.Count) Comuta(m_Ales.active[k]); };
                m.poate = () => !DoarDeCitit && m_Ales != null && k < m_Ales.active.Count;
            }
            m_Mesaj = Text("Mesaj", "", 17f, new Vector2(170f, -438f), new Vector2(540f, 26f), TextAlignmentOptions.Center);
            m_Mesaj.color = new Color(0.55f, 0.15f, 0.08f);
            var orn = Ui.Imagine("Ornament", m_Carte, m_Tema.ornament);
            Ui.Pune(orn.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 1f), new Vector2(180f, 52f), new Vector2(440f, -462f));
            orn.raycastTarget = false;

            // the explanation of the ability under the mouse, with its picture
            var ilustr = Ui.Imagine("Ilustratie", m_Carte, m_Tema.rama);
            Ui.Pune(ilustr.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(208f, 300f), new Vector2(176f, -520f));
            ilustr.raycastTarget = false;
            var fond = Ui.Imagine("Fond", ilustr.rectTransform, null, new Color(0.18f, 0.12f, 0.08f, 1f));
            Ui.Umple(fond.rectTransform, 16f, 16f);
            fond.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            fond.raycastTarget = false;
            m_DetImagine = Ui.Imagine("Imagine", fond.rectTransform, null);
            Ui.Umple(m_DetImagine.rectTransform);
            m_DetImagine.preserveAspect = true;
            m_DetImagine.raycastTarget = false;
            m_DetTitlu = Text("Titlu ab", "", 22f, new Vector2(400f, -520f), new Vector2(320f, 32f), TextAlignmentOptions.TopLeft);
            m_DetTitlu.font = m_Tema.FontTitlu;
            m_DetTitlu.fontStyle = FontStyles.Bold;
            m_DetText = Text("Text ab", "", 16.5f, new Vector2(400f, -556f), new Vector2(316f, 160f), TextAlignmentOptions.TopLeft);
            m_DetGrila = MiniGrila.Creeaza(m_Carte, 15f, m_Tema.font, Maro);
            Ui.Pune((RectTransform)m_DetGrila.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), ((RectTransform)m_DetGrila.transform).sizeDelta, new Vector2(412f, -726f));

            // right page: all his abilities
            var t2 = Text("Titlu2", "Abilități", 34f, new Vector2(790f, -86f), new Vector2(560f, 44f), TextAlignmentOptions.Center);
            t2.font = m_Tema.FontTitlu;
            t2.fontStyle = FontStyles.Bold;
            m_Ajutor = Text("Ajutor", "", 16f, new Vector2(800f, -128f), new Vector2(540f, 26f), TextAlignmentOptions.Center);
            m_Ajutor.fontStyle = FontStyles.Italic;
            for (int i = 0; i < 8; i++)
            {
                var c = new Carta();
                int col = i % 2, rand = i / 2;
                var pos = new Vector2(806f + col * 276f, -166f - rand * 168f);
                c.fond = Ui.Imagine("Carta", m_Carte, null, new Color(0.55f, 0.4f, 0.22f, 0.12f));
                Ui.Pune(c.fond.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(262f, 156f), pos);
                c.buton = Ui.Imagine("Buton", c.fond.rectTransform, m_Tema.buton);
                Ui.Pune(c.buton.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(78f, 78f), new Vector2(8f, -10f));
                c.buton.raycastTarget = false;
                c.iconita = Ui.Imagine("Iconita", c.buton.rectTransform, null);
                Ui.Umple(c.iconita.rectTransform, 13f, 13f);
                c.iconita.preserveAspect = true;
                c.iconita.raycastTarget = false;
                c.lacat = Ui.Imagine("Lacat", c.buton.rectTransform, m_Tema.lacat);
                Ui.Pune(c.lacat.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(34f, 34f), new Vector2(-6f, 8f));
                c.lacat.preserveAspect = true;
                c.lacat.raycastTarget = false;
                c.nume = Ui.Text("Nume", c.fond.rectTransform, "", 17f, Maro, TextAlignmentOptions.TopLeft, m_Tema.FontTitlu);
                Ui.Pune(c.nume.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(166f, 50f), new Vector2(94f, -10f));
                c.nume.fontStyle = FontStyles.Bold;
                c.stare = Ui.Text("Stare", c.fond.rectTransform, "", 14f, MaroStins, TextAlignmentOptions.TopLeft, m_Tema.font);
                Ui.Pune(c.stare.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(166f, 36f), new Vector2(94f, -60f));
                c.grila = MiniGrila.Creeaza(c.fond.rectTransform, 10f, m_Tema.font, MaroStins);
                Ui.Pune((RectTransform)c.grila.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), ((RectTransform)c.grila.transform).sizeDelta, new Vector2(98f, -98f));
                var cc = c;
                var m = LaMouse.Pe(c.fond.gameObject);
                m.intra = () => { if (cc.abilitate != null) { Detalii(cc.abilitate); cc.fond.color = new Color(0.55f, 0.4f, 0.22f, 0.28f); } };
                m.iese = () => cc.fond.color = new Color(0.55f, 0.4f, 0.22f, 0.12f);
                m.clic = () => { if (cc.abilitate != null) Comuta(cc.abilitate); };
                m.poate = () => !DoarDeCitit && cc.abilitate != null && m_Ales != null && m_Ales.fisa.Stie(cc.abilitate);
                m_Carti.Add(c);
            }

            var inchide = Ui.Imagine("Inchide", m_Carte, m_Tema.eticheta);
            inchide.type = UnityEngine.UI.Image.Type.Sliced;
            Ui.Pune(inchide.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(180f, 56f), new Vector2(-170f, 86f));
            var it = Ui.Text("Text", inchide.rectTransform, "Închide", 19f, new Color(0.97f, 0.9f, 0.76f), TextAlignmentOptions.Center, m_Tema.FontTitlu);
            Ui.Umple(it.rectTransform, 8f, 4f);
            var im = LaMouse.Pe(inchide.gameObject);
            im.clic = () => Arata(false);
            im.intra = () => inchide.color = new Color(1f, 0.92f, 0.75f);
            im.iese = () => inchide.color = Color.white;
        }

        TextMeshProUGUI Text(string nume, string s, float marime, Vector2 pos, Vector2 size, TextAlignmentOptions al)
        {
            var t = Ui.Text(nume, m_Carte, s, marime, Maro, al, m_Tema.font);
            Ui.Pune(t.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), size, pos);
            t.richText = true;
            return t;
        }

        /// <summary>Opens or closes the book (opening on the one at turn, or the first of the group).</summary>
        public void Arata(bool da, InLupta pe = null)
        {
            gameObject.SetActive(da);
            if (!da) return;
            transform.SetAsLastSibling();
            var grup = m_Asezare != null ? m_Asezare.aliatiPusi : new List<InLupta>();
            if (pe == null || !pe.aliat) pe = m_Ales != null && grup.Contains(m_Ales) ? m_Ales : grup.Count > 0 ? grup[0] : null;
            m_Ales = pe;
            m_Mesaj.text = "";
            Reface();
        }

        void Reface()
        {
            m_TitluActive.text = "Abilitățile active" + (DoarDeCitit ? "" : $" (cel mult {AbilitatiActive.CelMult})");
            m_Ajutor.text = (DoarDeCitit ? "Se aleg înainte de luptă." : "Un clic pe una știută: activă sau nu.") + " Cele cu lacăt sunt încă de învățat.";
            var grup = m_Asezare != null ? m_Asezare.aliatiPusi : new List<InLupta>();
            while (m_MedFete.Count < grup.Count)
            {
                var med = Medalion.Creeaza(m_Fete, m_Tema, m_Forme, 58f, false);
                var mm = LaMouse.Pe(med.transform.Find("Fond").gameObject);
                mm.clic = () => { m_Ales = med.luptator; m_Mesaj.text = ""; Reface(); };
                mm.poate = () => m_Ales != med.luptator;
                m_MedFete.Add(med);
            }
            float start = 270f - (grup.Count - 1) * 40f;
            for (int i = 0; i < m_MedFete.Count; i++)
            {
                var med = m_MedFete[i];
                med.gameObject.SetActive(i < grup.Count);
                if (i >= grup.Count) continue;
                med.Arata(grup[i]);
                m_Cer?.Invoke(med);
                med.Marcheaza(grup[i] == m_Ales ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                Ui.Pune((RectTransform)med.transform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(58f, 58f), new Vector2(start + i * 80f, 0f));
            }
            var l = m_Ales;
            var f = l != null ? l.fisa : null;
            m_Nume.text = f != null ? (grup.Count > 1 ? $"{f.nume} <size=70%>({grup.IndexOf(l) + 1})</size>" : f.nume) : "";
            m_Cifre.text = f != null
                ? $"Viață {l.viata}/{l.viataMax} · Armură {l.Armura}{(f.armuraPeNivel > 0 ? $" <size=80%>(nivelul {f.NivelArmura})</size>" : "")} · Viteză {l.VitezaAcum}\nPrecizie {l.PrecizieAcum} · Eschivă {l.Eschiva} · Critic {l.Critic}% · Daune {l.DauneMin}–{l.DauneMax}"
                : "";
            for (int i = 0; i < 4; i++)
            {
                var a = l != null && i < l.active.Count ? l.active[i] : null;
                m_ActiveIco[i].enabled = a != null;
                if (a != null) m_ActiveIco[i].sprite = a.iconita;
                m_Active[i].color = a != null ? Color.white : new Color(1f, 1f, 1f, 0.45f);
            }
            for (int i = 0; i < m_Carti.Count; i++)
            {
                var c = m_Carti[i];
                var a = f != null && i < f.abilitati.Count ? f.abilitati[i] : null;
                c.abilitate = a;
                c.fond.gameObject.SetActive(a != null);
                if (a == null) continue;
                bool stie = f.Stie(a), activa = l.active.Contains(a);
                c.iconita.sprite = a.iconita;
                c.iconita.color = stie ? Color.white : new Color(0.55f, 0.5f, 0.45f, 0.75f);
                c.buton.sprite = activa ? m_Tema.butonHover : m_Tema.buton;
                c.buton.color = stie ? Color.white : new Color(0.6f, 0.55f, 0.5f, 1f);
                c.lacat.enabled = !stie;
                c.nume.text = a.nume;
                c.nume.color = stie ? Maro : MaroStins;
                c.stare.text = activa ? "<b>Activă</b>" : stie ? "Știută" : "Neînvățată";
                c.stare.color = activa ? new Color(0.55f, 0.32f, 0.05f) : MaroStins;
                c.grila.Arata(a);
            }
            Detalii(l != null && l.active.Count > 0 ? l.active[0] : f != null && f.abilitati.Count > 0 ? f.abilitati[0] : null);
            m_Schimbat?.Invoke();
        }

        void Detalii(Abilitate a)
        {
            bool are = a != null;
            m_DetImagine.enabled = are;
            m_DetGrila.gameObject.SetActive(are);
            if (!are) { m_DetTitlu.text = m_DetText.text = ""; return; }
            var img = a.imagine != null && a.imagine.sprite != null ? a.imagine.sprite : m_Ales?.imagini?.lovitura.sprite;
            m_DetImagine.sprite = img;
            m_DetImagine.enabled = img != null;
            bool stie = m_Ales != null && m_Ales.fisa.Stie(a);
            m_DetTitlu.text = a.nume;
            var s = InterfataLupta.TextAbilitate(a, m_Ales, true);
            if (a.efect == Efect.Aparat) s += "\nȚine până la tura următoare.";
            else if (a.efect == Efect.ScutLumina && a.efectRunde >= Socoteala.FaraTermen) s += "\nȚine până oprește o lovitură.";
            else if (a.efect == Efect.ScutLumina) s += $"\nȚine cel mult {a.efectRunde} {(a.efectRunde == 1 ? "rundă" : "runde")}.";
            else if (a.efect != Efect.Niciunul && !Socoteala.Rana(a.efect) && a.efectRunde > 0) s += $"\nȚine {a.efectRunde} {(a.efectRunde == 1 ? "rundă" : "runde")}.";
            if (!stie) s += $"\n<color=#8a2a1a><i>Neînvățată. {a.seInvata}</i></color>";
            m_DetText.text = s;
            m_DetGrila.Arata(a);
        }

        /// <summary>Makes a known ability active or not, or says why it can't be.</summary>
        void Comuta(Abilitate a)
        {
            var l = m_Ales;
            if (l == null || l.fisa == null) return;
            string nu = DoarDeCitit && l.fisa.Stie(a) ? "În luptă nu se mai schimbă: cele active se aleg înainte de ea."
                                                      : AbilitatiActive.Comuta(l.fisa, l.active, a, tineMinte: LuptaPeRunde.PeDrum);
            m_Mesaj.text = nu ?? "";
            if (nu != null) return;
            Reface();
            Detalii(a);
        }
    }
}
