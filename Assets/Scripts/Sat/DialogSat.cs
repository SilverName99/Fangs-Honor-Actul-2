using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The dialogue as in Act 1 (decided by the author, 19 December 2026; Act 1's src/dialog.js): Vale on the left, the
    /// other on the right, with their feelings; the gold frame at the bottom with the speaker's name on its plate and the
    /// choices under the line; the one who doesn't speak is darkened. A talk with someone of the village starts as
    /// <see cref="PovesteaSat.Start"/> says and ends in his menu: "Ce mai faci?", the missions with their sign (! new,
    /// ? grey in progress, ? gold ready) and "La revedere." A click, Space or Enter goes on; the wheel turned up takes it back a line; 1–9 choose; Esc is "La
    /// revedere." in his menu and nothing anywhere else (a talk can't be closed halfway, as in Act 1). The lines are
    /// Claude's drafts (Surse/Baum/dialoguri.txt), to be changed by the author. The old talks (the hamlet's) show here
    /// too, as one line with its choices.
    /// </summary>
    public partial class DialogSat : MonoBehaviour
    {
        // the pieces of Act 1's dialogue keep their proportions: the frame is 1640 px wide on the 1920 × 1080 scene
        const float k_Latime = 1640f;
        const float k = k_Latime / 2306f;
        const float k_TextMarime = 32f, k_AlegereMarime = 27f;
        const int k_Intregi = 5;   // how many answers are shown whole

        static Color Crem => new Color(0.953f, 0.902f, 0.784f);
        static Color Auriu => new Color(1f, 0.81f, 0.29f);
        static Color Gri => new Color(0.73f, 0.73f, 0.73f);

        static DialogSat s_Activ => Ferestre.Cea<DialogSat>();

        void OnEnable() => Ferestre.Deschide(this, Ferestre.Fel.Fereastra);
        void OnDisable() => Ferestre.Inchide(this);

        [Uitat("shapes drawn by the code")] static Forme s_FormeCache;
        static Forme s_Forme => s_FormeCache != null && s_FormeCache.disc != null ? s_FormeCache : s_FormeCache = new Forme();   // (as Pergament.Forme: the pictures go with a Play)

        public static bool Deschis => s_Activ != null;

        PovesteaSat m_P;
        InterfataSat m_Ui;
        TemaInterfata m_Tema;
        RectTransform m_Root, m_Caseta, m_Lista, m_Vizor, m_NumePlaca, m_StangaRt, m_DreaptaRt, m_Castiguri;
        Image m_Stanga, m_Dreapta, m_Sageata;
        TextMeshProUGUI m_Nume, m_Text;
        ScrollRect m_Scroll;

        // the talk now
        string m_Om;                                   // with whom (on the right, as long as nobody else speaks)
        string m_NumeOm;                               // his name, when he isn't one of the dialogues' people (the hamlet's)
        string m_InDreapta, m_EmotieDreapta = "normal";
        string m_EmotieVale = "normal";
        bool m_Continua;
        bool m_InMeniu;   // someone's menu is on the screen ("Ce mai faci?", his missions, "La revedere.")
        int m_Ales = -1;
        List<PovesteaSat.Alegere> m_Alegeri = new List<PovesteaSat.Alegere>();
        readonly List<(string text, bool bine)> m_Primite = new List<(string, bool)>();
        string m_DupaVedere;
        bool m_DupaLectie;   // the talk ends at the dummies (the effect lectie=)
        string m_DupaSeara;  // the evening that goes on from this talk, a branch by itself (the effect seara=)
        float m_Pulsa;
        Image m_Umbra, m_Ochi, m_OchiHalo;
        bool m_Ascuns;
        // the line and the answers one was chosen from just now (null: something else was read since; "": the talk has only begun)
        string m_Replica, m_Raspunsuri = "";
        CufarulSat m_Magazin;   // his goods, open over the talk

        // ---------------------------------------------------------------- starting and closing

        /// <summary>A talk with someone (his start), or a branch by itself with him on the right.</summary>
        public static bool Porneste(PovesteaSat p, string cine, string ramura)
        {
            if (s_Activ != null || p == null) return false;
            string prima = ramura;
            if (prima == null)
            {
                var st = p.starturi.FirstOrDefault(s => s.cine == cine && Povestea.Indeplinite(s.cere));
                if (st == null || st.ramuri.Count == 0) return false;
                prima = st.ramuri[Random.Range(0, st.ramuri.Count)];
            }
            if (p.RamuraCu(prima) == null) return false;
            var d = Creeaza(p);
            if (d == null) return false;
            d.m_Om = cine;
            d.StartCoroutine(d.Ruleaza(p.RamuraCu(prima)));
            return true;
        }

        /// <summary>An old talk (the hamlet's: a title, a text, options): one line of the one who speaks, with the
        /// options as choices; what an option brings is said by him, then his next talk, if any.</summary>
        public static bool PornesteDiscutia(PovesteaSat p, PovesteaSat.Discutie disc)
        {
            if (s_Activ != null || p == null || disc == null) return false;
            var d = Creeaza(p);
            if (d == null) return false;
            d.m_Om = disc.cine;
            d.m_NumeOm = disc.titlu;
            d.StartCoroutine(d.RuleazaDiscutia(disc));
            return true;
        }

        public static void InchideTot()
        {
            if (s_Activ != null) s_Activ.Inchide();
        }

        static DialogSat Creeaza(PovesteaSat p)
        {
            var ui = SatNavigare.Instanta != null ? SatNavigare.Instanta.interfata : null;
            if (ui == null || ui.Panza == null || ui.tema == null) return null;
            var root = Ui.Nou("Dialogul", ui.Panza);
            Ui.Umple(root);
            root.SetAsLastSibling();
            var d = root.gameObject.AddComponent<DialogSat>();
            d.m_P = p;
            d.m_Ui = ui;
            d.m_Tema = ui.tema;
            d.m_Root = root;
            d.Construieste();
            ui.Fisa(null, null);
            return d;
        }

        // the eye: the frame, the portraits and the dark backdrop away, so the scene shows; back with any click, or with any key
        // of the talk, which does nothing else then
        void Ascunde(bool da)
        {
            m_Ascuns = da;
            Ferestre.Schimbat();
            m_Caseta.gameObject.SetActive(!da);
            m_Stanga.gameObject.SetActive(!da);
            m_Dreapta.gameObject.SetActive(!da);
            m_Umbra.color = new Color(0f, 0f, 0f, da ? 0.001f : FonturiActul1.Voal(0.45f));
            m_Ochi.color = da ? Color.white : new Color(1f, 1f, 1f, 0.7f);
            m_OchiHalo.color = new Color(1f, 0.78f, 0.31f, da ? 0.8f : 0f);
        }

        void Inchide()
        {
            m_Ui.AscundeHud(false);
            Ferestre.Inchide(this);
            StopAllCoroutines();
            string vedere = m_DupaVedere;
            bool lectie = m_DupaLectie;
            string seara = m_DupaSeara;
            Destroy(gameObject);
            if (!string.IsNullOrEmpty(vedere) && SatNavigare.Instanta != null && SatNavigare.Instanta.Curenta?.id != vedere) SatNavigare.Instanta.Mergi(vedere);
            // (what was paid for the evening is saved when it is over)
            if (!string.IsNullOrEmpty(seara) && m_P.RamuraCu(seara) != null)
            {
                m_P.StartCoroutine(Seara(seara));
                return;
            }
            // (the lesson at the dummies ends with a talk of its own: saved then)
            if (!lectie || !LectiaLuiRoderick.Incepe()) Salvare.DacaSACerut("after a talk");
        }

        // the evening, once the talk it goes on from is gone and the place it is had in is there
        static IEnumerator Seara(string ramura)
        {
            do yield return null;
            while (SatNavigare.Instanta != null && SatNavigare.Instanta.Trece || !PovesteaSat.DeschideRamura(ramura));
        }

        void OnDestroy()
        {
            if (m_Ui != null) m_Ui.AscundeHud(false);
        }

        // ---------------------------------------------------------------- the pieces

        void Construieste()
        {
            // the scene behind darkens a little, so the eye stays on the talk
            var umbra = Ui.Imagine("Umbra", m_Root, null, new Color(0f, 0f, 0f, FonturiActul1.Voal(0.45f)));
            Ui.Umple(umbra.rectTransform, -20f, -20f);
            m_Umbra = umbra;
            var lmu = LaMouse.Pe(umbra.gameObject);
            lmu.clic = () => { if (m_Ascuns) Ascunde(false); else if (InTrecut) Muta(1); else m_Continua = true; };
            lmu.poate = () => m_Ascuns || InTrecut || m_Alegeri.Count == 0;   // (with the choices under it, a line doesn't go on by a click)

            m_Stanga = Ui.Imagine("Stanga", m_Root, null);
            m_Stanga.preserveAspect = true;
            m_Stanga.raycastTarget = false;
            m_StangaRt = m_Stanga.rectTransform;
            m_Dreapta = Ui.Imagine("Dreapta", m_Root, null);
            m_Dreapta.preserveAspect = true;
            m_Dreapta.raycastTarget = false;
            m_DreaptaRt = m_Dreapta.rectTransform;

            // the frame: dark inside, Act 1's gold frame over it
            m_Caseta = Ui.Nou("Caseta", m_Root);
            Ui.Pune(m_Caseta, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(k_Latime, 430f * k), new Vector2(0f, 30f));
            // Act 1: the dark inside reaches 6 px from the frame's outer edge, with round corners (.caseta::before)
            var fund = Ui.Imagine("Fund", m_Caseta, s_Forme.rotunjit, new Color(18f / 255f, 12f / 255f, 7f / 255f, FonturiActul1.Voal(0.72f)));
            fund.type = Image.Type.Sliced;
            Ui.Umple(fund.rectTransform, 6f, 6f);
            var lmf = LaMouse.Pe(fund.gameObject);
            lmf.clic = () => { if (InTrecut) Muta(1); else m_Continua = true; };
            lmf.poate = () => InTrecut || m_Alegeri.Count == 0;
            var rama = Ui.Imagine("Rama", m_Caseta, m_P.dialogChenar != null ? m_P.dialogChenar : m_Tema.fereastra);
            rama.type = Image.Type.Sliced;
            rama.pixelsPerUnitMultiplier = 1f / k;
            rama.raycastTarget = false;
            Ui.Umple(rama.rectTransform);
            if (m_P.dialogOrnament != null)
            {
                var orn = Ui.Imagine("Ornament", m_Caseta, m_P.dialogOrnament);
                orn.raycastTarget = false;
                Ui.Pune(orn.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(285f * k, 83f * k), new Vector2(0f, 4f));
            }

            // the speaker's name on its plate, over the frame's top edge
            var placa = Ui.Imagine("Nume", m_Caseta, m_P.dialogNume != null ? m_P.dialogNume : (m_Tema.banda != null ? m_Tema.banda : m_Tema.placa));
            placa.raycastTarget = false;
            placa.type = Image.Type.Sliced;
            placa.pixelsPerUnitMultiplier = 1f / k;
            m_NumePlaca = placa.rectTransform;
            Ui.Pune(m_NumePlaca, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(739f * k, 112f * k), new Vector2(36f, 0f));
            m_Nume = Ui.Text("Text", m_NumePlaca, "", 28f, Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Tema.font));
            m_Nume.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(m_Nume.rectTransform, 20f, 0f);

            // the line: Georgia 32, line height 1.4, cream (Act 1's .caseta: padding 44 50 26)
            m_Text = Ui.Text("Replica", m_Caseta, "", k_TextMarime, Crem, TextAlignmentOptions.TopLeft, FonturiActul1.Georgia(m_Tema.font));
            m_Text.richText = true;
            m_Text.lineSpacing = 16f;
            Ui.Pune(m_Text.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_Latime - 100f, 100f), new Vector2(50f, -44f));

            // the choices, under the line; more than five scroll (DialogSat.Lista.cs)
            m_Vizor = Ui.Nou("Alegeri", m_Caseta);
            m_Vizor.gameObject.AddComponent<RectMask2D>();
            m_Scroll = m_Vizor.gameObject.AddComponent<ScrollRect>();
            m_Scroll.horizontal = false;
            m_Scroll.movementType = ScrollRect.MovementType.Clamped;
            m_Lista = Ui.Nou("Lista", m_Vizor);
            m_Lista.anchorMin = new Vector2(0f, 1f);
            m_Lista.anchorMax = new Vector2(1f, 1f);
            m_Lista.pivot = new Vector2(0.5f, 1f);
            m_Scroll.content = m_Lista;
            m_Scroll.viewport = m_Vizor;
            FaLista();

            // "go on": Act 1's arrow, at half size, beating in the corner
            m_Sageata = Ui.Imagine("Sageata", m_Caseta, m_P.dialogSageata);
            m_Sageata.preserveAspect = true;
            m_Sageata.raycastTarget = false;
            Ui.Pune(m_Sageata.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(416f * k * 0.5f, 160f * k * 0.5f), new Vector2(-26f, 14f));
            if (m_P.dialogSageata == null) m_Sageata.enabled = false;

            // the eye, at the bottom left (Act 1: 84 × 84, half seen; brighter and glowing under the mouse): it hides
            // the frame and the portraits so the scene shows; another click anywhere brings them back
            var ochi = Ui.Imagine("Ochi", m_Root, FonturiActul1.Piesa("ui_icon_ochi"), new Color(1f, 1f, 1f, 0.7f));
            ochi.preserveAspect = true;
            Ui.Pune(ochi.rectTransform, Vector2.zero, Vector2.zero, new Vector2(84f, 84f), new Vector2(30f, 30f));
            var halo = Ui.Imagine("Halou", ochi.rectTransform, s_Forme.halo, new Color(1f, 0.78f, 0.31f, 0f));
            halo.raycastTarget = false;
            Ui.Umple(halo.rectTransform, -22f, -22f);
            halo.transform.SetAsFirstSibling();
            var lmo = LaMouse.Pe(ochi.gameObject);
            lmo.intra = () => { ochi.color = Color.white; halo.color = new Color(1f, 0.78f, 0.31f, 0.8f); };
            lmo.iese = () => { if (!m_Ascuns) { ochi.color = new Color(1f, 1f, 1f, 0.7f); halo.color = new Color(1f, 0.78f, 0.31f, 0f); } };
            lmo.clic = () => { InPrezent(); Ascunde(!m_Ascuns); };
            m_Ochi = ochi;
            m_OchiHalo = halo;
            FaCititul();

            // the screen's buttons, the way back and the clock hide while one talks (Act 1)
            m_Ui.AscundeHud(true);

            // what was received, rising between the two who talk, where it did in Act 1: at 38% of the height, over the frame
            // however many answers it has (on the village's canvas: it outlives the talk)
            m_Castiguri = Ui.Nou("Primite", m_Ui.Panza);
            Ui.Pune(m_Castiguri, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(900f, 200f), new Vector2(0f, m_Ui.Panza.rect.height * 0.62f - k_Poza / 2f));
            m_Castiguri.gameObject.AddComponent<Urcare>();
        }

        // a portrait on its side: 88% of the screen's height, at the bottom
        void Portret(Image im, RectTransform rt, Sprite s, bool stanga, bool tacut)
        {
            im.enabled = s != null;
            if (s == null) return;
            im.sprite = s;
            float h = m_Root.rect.height * 0.88f;
            float w = h * s.rect.width / Mathf.Max(1f, s.rect.height);
            Ui.Pune(rt, new Vector2(stanga ? 0f : 1f, 0f), new Vector2(stanga ? 0f : 1f, 0f), new Vector2(w, h), Vector2.zero);
            im.color = tacut ? new Color(0.55f, 0.55f, 0.55f) : Color.white;
        }

        string NumeAl(string cine)
        {
            if (cine == "vale") return "Vale";
            if (cine == m_Om && !string.IsNullOrEmpty(m_NumeOm)) return m_NumeOm;
            var om = m_P.OmCu(cine);
            if (om != null && !string.IsNullOrEmpty(om.nume)) return om.nume;
            return string.IsNullOrEmpty(cine) ? "" : char.ToUpper(cine[0]) + cine.Substring(1);
        }

        // ---------------------------------------------------------------- one line, and the choices under it

        // the hamlet's talks mix the telling (Vale's: "Boierul ne privește lung...") with what the man says, between
        // „ ”; when the text starts with the telling, his name plate hides, or it would seem that he tells it
        static bool Povestire(string text) => !string.IsNullOrEmpty(text) && !text.TrimStart().StartsWith("„");

        void Arata(PovesteaSat.Replica r, List<PovesteaSat.Alegere> alegeri, bool faraNume = false)
        {
            bool vale = r != null && r.cine == "vale";
            if (r != null)
            {
                if (vale) m_EmotieVale = string.IsNullOrEmpty(r.emotie) ? "normal" : r.emotie;
                else if (!string.IsNullOrEmpty(r.cine))
                {
                    m_InDreapta = r.cine;
                    m_EmotieDreapta = string.IsNullOrEmpty(r.emotie) ? "normal" : r.emotie;
                }
            }
            var c = new Clipa
            {
                r = r, alegeri = alegeri ?? new List<PovesteaSat.Alegere>(), faraNume = faraNume,
                emotieVale = m_EmotieVale, dreapta = m_InDreapta ?? m_Om, emotieDreapta = m_InDreapta != null ? m_EmotieDreapta : "normal",
            };
            Noteaza(c);
            Deseneaza(c, false);
        }

        // what stands on the screen with a line; one looked at again (DialogSat.Trecute.cs) is paler, and cannot be answered
        void Deseneaza(Clipa c, bool trecut)
        {
            var r = c.r;
            bool vale = r != null && r.cine == "vale";
            Portret(m_Stanga, m_StangaRt, m_P.PortretAl("vale", c.emotieVale), true, !vale);
            Portret(m_Dreapta, m_DreaptaRt, c.dreapta != null && c.dreapta != "vale" ? m_P.PortretAl(c.dreapta, c.emotieDreapta) : null,
                     false, vale || r == null || string.IsNullOrEmpty(r.cine));

            bool cuNume = !c.faraNume && r != null && !string.IsNullOrEmpty(r.cine);
            m_NumePlaca.gameObject.SetActive(cuNume);
            m_Nume.text = cuNume ? NumeAl(r.cine) : "";
            m_Text.text = r == null ? "" : Ui.Legat(r.text);
            bool gand = r != null && r.gand;
            m_Text.font = gand ? FonturiActul1.GeorgiaItalic(m_Tema.font) : FonturiActul1.Georgia(m_Tema.font);
            m_Text.color = gand ? CremPal : Crem;
            m_Text.alpha = trecut ? 0.66f : 1f;

            // the choices
            m_Alegeri = c.alegeri;
            if (trecut && m_Alegeri.Count > 0) (m_ListaCui, m_Unde) = (m_Alegeri[0].text, c.unde);
            m_Ales = -1;
            float latText = k_Latime - 110f;
            float hText = string.IsNullOrEmpty(m_Text.text) ? 0f : m_Text.GetPreferredValues(m_Text.text, latText, 1000f).y + 6f;
            // many answers, or a long line over them: the answers stand a little lower and closer, so the frame does not
            // climb over the faces
            float hAlegere = 97f * k, gol = 10f;
            if (48f + hText + 16f + Mathf.Min(m_Alegeri.Count, k_Intregi) * (hAlegere + gol) > 400f)
            {
                hAlegere = m_Alegeri.Count > 4 ? 50f : 57f;
                gol = m_Alegeri.Count > 4 ? 4f : 5f;
            }

            // the frame's height: the line, then the choices
            Ui.Pune(m_Text.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(latText, hText), new Vector2(55f, -48f));
            float y = 48f + hText + (m_Alegeri.Count > 0 ? 16f : 0f);
            float hLista = Aseaza(y, hAlegere, gol);
            Costurile();
            float h = Mathf.Max(430f * k, y + hLista + 34f);
            m_Caseta.sizeDelta = new Vector2(k_Latime, h);
            m_Sageata.gameObject.SetActive(!trecut && m_Alegeri.Count == 0 && m_P.dialogSageata != null);
            m_Citit.gameObject.SetActive(trecut);
        }

        RectTransform Buton(int i, PovesteaSat.Alegere a, RectTransform unde, Vector2 loc, float h)
        {
            bool ales = InTrecut && i == m_Clipe[m_InUrma].ales;   // (looked at again: what he answered is lit, the others are out, none is pressed)
            string deCeNu = InTrecut ? null : Calatoria.DeCeNu(new Calatoria.Optiune { cere = a.cere });
            bool poate = deCeNu == null;
            var b = Ui.Imagine("Alegere " + (i + 1), unde, m_P.dialogAlegere != null ? m_P.dialogAlegere : m_Tema.placa, poate ? Color.white : new Color(0.6f, 0.58f, 0.55f, 0.8f));
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1f / k;
            var rt = b.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(2126f * k, h);
            rt.anchoredPosition = loc;
            // the hover: Act 1's glowing choice, its own size, over the choice and under its words
            Image sub = null;
            if (m_P.dialogAlegereSub != null)
            {
                sub = Ui.Imagine("Sub", rt, m_P.dialogAlegereSub);
                sub.raycastTarget = false;
                Ui.Pune(sub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(2165f * k, h * 129f / 97f), Vector2.zero);
                sub.gameObject.SetActive(ales);
            }
            if (InTrecut) b.color = new Color(1f, 1f, 1f, !ales ? 0.35f : sub != null ? 0f : 1f);
            string semn = a.semn == "nou" ? $"  <color=#FFCF4A><size=115%><b>!</b></size></color>"
                        : a.semn == "gata" ? $"  <color=#FFCF4A><size=115%><b>?</b></size></color>"
                        : a.semn == "lucru" ? $"  <color=#B9B9B9><size=115%><b>?</b></size></color>" : "";
            string text = $"{i + 1}. {a.text}{semn}" + (poate ? "" : $" <size=80%><i>· {deCeNu}</i></size>");
            var t = Ui.Text("Text", rt, text, 28f, !poate ? new Color(0.7f, 0.66f, 0.6f) : m_Auzite.Contains(a) ? CremStins : Crem, TextAlignmentOptions.MidlineLeft, FonturiActul1.Georgia(m_Tema.font));
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis;
            Ui.Umple(t.rectTransform, 24f, 0f);
            if (InTrecut)
            {
                b.raycastTarget = false;
                t.alpha = ales ? 1f : 0.4f;
            }
            if (!poate || InTrecut) return rt;
            t.rectTransform.offsetMax = new Vector2(-24f - Nota(rt, a), 0f);
            var lm = LaMouse.Pe(b.gameObject);
            // Act 1: under the mouse the plain picture goes and the glowing one comes, no fading
            lm.intra = () => { if (sub != null) { sub.gameObject.SetActive(true); b.color = new Color(1f, 1f, 1f, 0f); } else b.color = new Color(1.2f, 1.15f, 1.05f); };
            lm.iese = () => { if (sub != null) sub.gameObject.SetActive(false); b.color = Color.white; };
            lm.clic = () => m_Ales = i;
            return rt;
        }

        // ---------------------------------------------------------------- the keys

        void Update()
        {
            if (!Ferestre.Aude(this)) return;   // his goods are open over the talk: the keys are theirs
            var kb = Keyboard.current;
            if (Trecutele(kb)) return;   // a line already read is on the screen: the keys and the wheel go through those
            if (m_Ascuns)
            {
                if (OTasta(kb) || Ferestre.Inapoi(this)) Ascunde(false);
                kb = null;
            }
            if (kb != null)
            {
                bool devreme = Ferestre.PreaDevreme;
                if (!devreme && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)) m_Continua = true;
                for (int i = 0; !devreme && i < 9 && i < m_Alegeri.Count; i++)
                    if (kb[Key.Digit1 + i].wasPressedThisFrame || kb[Key.Numpad1 + i].wasPressedThisFrame)
                    {
                        if (Calatoria.DeCeNu(new Calatoria.Optiune { cere = m_Alegeri[i].cere }) == null) m_Ales = i;
                    }
                // Esc: in someone's menu it is "La revedere." (its key is written on that choice). Anywhere
                // else in a talk it does nothing, and neither does the right button: a talk is not cut short (as in
                // Act 1), its lines do things one by one (hours of work, then the bread; the map at the fourth line)
                if (m_InMeniu && kb.escapeKey.wasPressedThisFrame)
                {
                    int iesire = m_Alegeri.FindIndex(a => a.inchide);
                    if (iesire >= 0) m_Ales = iesire;
                }
            }
            if (m_Sageata != null && m_Sageata.gameObject.activeSelf)
            {
                m_Pulsa += Time.unscaledDeltaTime;
                m_Sageata.color = new Color(1f, 1f, 1f, 0.725f + 0.275f * Mathf.Cos(m_Pulsa * Mathf.PI * 2f / 1.2f));
            }
        }

        // one of the keys a talk answers to
        static bool OTasta(Keyboard kb)
        {
            if (kb == null) return false;
            for (int i = 0; i < 9; i++)
                if (kb[Key.Digit1 + i].wasPressedThisFrame || kb[Key.Numpad1 + i].wasPressedThisFrame) return true;
            return kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame;
        }

        // (the second click of a double one, on somebody or on an answer, is not the going on past the first line that follows; whoever
        // hurries through the lines is heard right after: there is no choice in them)
        IEnumerator AsteaptaContinua()
        {
            if (m_Raspunsuri != null) Ferestre.Schimbat(true);
            m_Raspunsuri = null;
            yield return null;
            m_Continua = false;
            while (!m_Continua) yield return null;
            m_Continua = false;
        }

        // (the click that hurried the line before is no choice among the answers that came under it, however long that hand goes on. The
        // same answers once more wait only until their new line is seen, and with the same line not at all: the bread of five days is five
        // clicks on one answer)
        IEnumerator AsteaptaAlegerea()
        {
            string replica = m_Text.text, raspunsuri = string.Join("\n", m_Alegeri.Select(a => a.text));
            bool iar = raspunsuri == m_Raspunsuri;
            if (!iar || replica != m_Replica) Ferestre.Schimbat(iar);
            yield return null;
            m_Ales = -1;
            m_Continua = false;
            while (m_Ales < 0) yield return null;
            NoteazaAlegerea();
            m_Replica = replica;
            m_Raspunsuri = raspunsuri;
        }

        // ---------------------------------------------------------------- what happens

        // the effects of a line or a choice: the rations, the coins, the signs, the group, the food; what came is kept
        // to rise over the frame when the branch ends
        // An effect with a picture (imagine=vaci: Vale at that work, asleep at the inn): it covers the screen, the rest of them happen
        // behind it, and the talk goes on when it is gone
        static bool CuImagine(string efecte) => efecte != null && efecte.Contains("imagine=");

        IEnumerator Fapta(string efecte)
        {
            string poza = efecte.Split(';').Select(e => e.Trim()).First(e => e.StartsWith("imagine=")).Substring(8).Trim();
            if (poza == "somn_taverna") poza = InterfataSat.PozaSomnului(false);
            bool gata = false;
            ImagineaFaptei.Arata(m_Ui, poza, () =>
            {
                m_Caseta.gameObject.SetActive(false);   // (the next line comes when the picture is gone)
                int inainte = LipsaVietii;
                Efecte(efecte);
                if (TimpSat.Momentul != null && TimpSat.Momentul.OraSeMisca) TimpSat.Momentul.AvanseazaOra(0f, 2.2f);   // (the same hours, at the picture's pace)
                m_Primite.RemoveAll(p => p.text.StartsWith("trec"));   // (the dial has just shown it)
                var aduce = m_Ui.CuInima(inainte - LipsaVietii) ?? new List<(Sprite, string)>();
                aduce.AddRange(m_Ui.CuPoze(m_Primite));
                return aduce;
            }, () => gata = true);
            while (!gata) yield return null;
            m_Caseta.gameObject.SetActive(true);
        }

        // how much whoever of the group lacks the most is short of
        static int LipsaVietii => Mathf.Max(0, Grupul.Membri.Max(m => m.ViataMax - m.viata));

        void Efecte(string efecte)
        {
            if (string.IsNullOrEmpty(efecte)) return;
            bool pat = false;
            foreach (var bucata in efecte.Split(';'))
            {
                var b = bucata.Trim();
                if (b.StartsWith("vedere=")) m_DupaVedere = b.Substring(7).Trim();
                if (b.StartsWith("lectie=")) m_DupaLectie = true;
                if (b == "somn") Dormi();
                if (b == "magazin") m_Magazin = CufarulSat.Magazinul(m_Ui, NumeAl(m_Om), m_P.PortretAl(m_Om, "normal"), m_P.MarfaLui(m_Om));
                if (b.StartsWith("asteapta=")) Asteapta(b.Substring(9));
                if (b.StartsWith("seara=")) m_DupaSeara = b.Substring(6).Trim();
                if (b.StartsWith("pana=")) PanaSeara(b.Substring(5));
                if (b.StartsWith("fata=")) (m_InDreapta, m_EmotieDreapta) = (b.Substring(5).Trim(), "normal");   // whom Vale's thought is of
                if (b == "pat") pat = true;
            }
            var linii = Calatoria.Aplica(new Calatoria.Optiune { efecte = efecte }, out float ore, out _);
            m_Primite.AddRange(linii);
            var mz = TimpSat.Momentul;
            if (pat && mz != null)
            {
                // a bed at an inn for the hours paid: a whole night's sleep, as at home
                int trezire = 1 + Mathf.FloorToInt((mz.OraTotalaTinta + ore + 0.01f) / 24f);
                foreach (var m in Grupul.Membri) m.DormitInSat(trezire);
                m_Primite.Add(("Viața și armura, refăcute", true));
                Salvare.Cere("slept at an inn");
            }
            if (ore > 0f && mz != null) mz.AvanseazaOra(ore, 0.6f);
        }

        // asleep in his bed until the morning, at 7 (each day spent in Baum is a day off the convoy's clock); the
        // group wakes rested
        void Dormi()
        {
            var mz = TimpSat.Momentul;
            if (mz == null) return;
            float acum = CineEUnde.LaMinut(mz.OraTotalaTinta), ora = Mathf.Repeat(acum, 24f);
            int ziua = 1 + Mathf.FloorToInt(acum / 24f) + (ora < 7f ? 0 : 1);
            float pana = ora < 7f ? 7f - ora : 31f - ora;
            mz.AvanseazaOra(pana, 2.5f);
            foreach (var m in Grupul.Membri) m.DormitInSat(ziua);
            Salvare.Cere("slept");   // written when the talk is over
        }

        // waiting on a bench until an hour (asteapta=21): the time passes and nothing heals, for whoever has no coins for
        // the inn's bed or comes after it has closed
        void Asteapta(string panaLa)
        {
            var mz = TimpSat.Momentul;
            if (mz == null || !float.TryParse(panaLa, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float ora)) return;
            float ore = Mathf.Repeat(ora - mz.OraTotalaTinta, 24f);
            if (ore < 0.01f) return;
            mz.AvanseazaOra(ore, 2.5f);
            Salvare.Cere("waited");
            int h = Mathf.RoundToInt(ore);
            m_Primite.Add((h < 1 ? "trece mai puțin de o oră" : h == 1 ? "trece o oră" : $"trec {HartaSectorului.Cate(h, "oră", "ore")}", false));
        }

        // a scene of the evening (pana=19): by day the hours pass until then while its line is read, the light going down
        // behind the talk; from then on, and at night, nothing
        void PanaSeara(string ora)
        {
            var mz = TimpSat.Momentul;
            if (mz == null || !float.TryParse(ora, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float seara)) return;
            float acum = Mathf.Repeat(mz.OraTotalaTinta, 24f);
            if (acum >= 5f && acum < seara) mz.AvanseazaOra(seara - acum, 1.6f);
        }

        // the talk waits while his goods are open; then, what he says of the last thing bought or sold (null = nothing was)
        IEnumerator AsteaptaMagazinul()
        {
            while (CufarulSat.Deschis != null) yield return null;
            m_Continua = false;
            m_Raspunsuri = null;
        }

        string VorbaDupaMagazin()
        {
            string vorba = m_Magazin.Ultima?.vorba;   // (it is closed, but it still knows)
            m_Magazin = null;
            return string.IsNullOrEmpty(vorba) ? null : vorba;
        }

        // Act 1's sizes and colours (its joc.js, "arataCastiguri", and stil.css, ".castiguri"): the picture, what is between it and its
        // number, and between two things
        const float k_Poza = 72f, k_LaPoza = 10f, k_Intre = 42f;
        static readonly Color k_Castig = new Color(1f, 0.878f, 0.541f), k_Pierdere = new Color(1f, 0.478f, 0.416f);

        // As in Act 1: the number, large, and the thing's own picture after it, all on one row, what came before what went; the same
        // thing twice in a talk is one number. What has no picture (somebody who joins, a map, the hours) in words, over that row
        void SpunePrimite()
        {
            if (m_Primite.Count == 0) return;
            var urcare = m_Castiguri.GetComponent<Urcare>();
            var font = FonturiActul1.GeorgiaBold(m_Tema.font);
            var lucruri = new List<(Sprite poza, int cate)>();
            foreach (var p in m_Primite.ToList())
            {
                var g = System.Text.RegularExpressions.Regex.Match(p.text, @"^[+−](\d+) (?:de )?(.+)$");
                var poza = g.Success ? m_Ui.PozaLui(g.Groups[2].Value) : null;
                if (poza == null) continue;
                m_Primite.Remove(p);
                int cate = int.Parse(g.Groups[1].Value) * (p.bine ? 1 : -1), i = lucruri.FindIndex(l => l.poza == poza);
                if (i < 0) lucruri.Add((poza, cate));
                else lucruri[i] = (poza, lucruri[i].cate + cate);
            }
            for (int i = m_Primite.Count - 1; i >= 0; i--)
            {
                // (what somebody's trust has just opened is a row of its own, under it: in one row both were set too small)
                var (text, bine) = m_Primite[i];
                int nou = text.IndexOf(". De acum", System.StringComparison.Ordinal);
                if (nou < 0) continue;
                m_Primite[i] = (text.Substring(nou + 2).TrimEnd('.'), bine);
                m_Primite.Insert(i + 1, (text.Substring(0, nou), bine));
            }
            var numere = new List<TextMeshProUGUI>();
            float lat = 0f;
            foreach (var (poza, cate) in lucruri.Where(l => l.cate != 0).OrderBy(l => l.cate > 0 ? 0 : 1))
            {
                if (lat > 0f) lat += k_Intre;
                var n = Ui.Umbra(Ui.Text("Primit", m_Castiguri, $"{(cate > 0 ? "+" : "−")}{Mathf.Abs(cate)}", 54f, cate > 0 ? k_Castig : k_Pierdere, TextAlignmentOptions.MidlineLeft, font));
                n.textWrappingMode = TextWrappingModes.NoWrap;
                float w = n.GetPreferredValues(n.text, 1000f, 100f).x;
                Ui.Pune(n.rectTransform, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(w, k_Poza), new Vector2(lat, 0f));
                var im = Ui.Imagine("Poza", n.rectTransform, poza);
                im.preserveAspect = true;
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, new Vector2(1f, 0.5f), new Vector2(0f, 0.5f), new Vector2(k_Poza, k_Poza), new Vector2(k_LaPoza, 0f));
                lat += w + k_LaPoza + k_Poza;
                numere.Add(n);
            }
            float rand = numere.Count > 0 ? k_Poza + 8f : 0f, mic = Mathf.Min(1f, 740f / Mathf.Max(1f, lat));   // (five things: smaller, still between the two faces)
            urcare.FaLoc(rand + m_Primite.Count * 38f);
            foreach (var n in numere)
            {
                n.rectTransform.anchoredPosition = new Vector2((n.rectTransform.anchoredPosition.x - lat / 2f) * mic, 0f);
                n.rectTransform.localScale = Vector3.one * mic;
                urcare.Adauga(n);
            }
            for (int i = 0; i < m_Primite.Count; i++)
            {
                var (text, bine) = m_Primite[i];
                // (the hours, the convoy's days and who stays at home are no loss: in the talk's own cream)
                var t = Ui.Umbra(Ui.Text("Primit", m_Castiguri, text, 29f, bine ? k_Castig : text.StartsWith("−") || text.Contains($" {GrupulPeDrum.Scade}:") ? k_Pierdere : Crem, TextAlignmentOptions.Center, font));
                // (a long row is set smaller, between the two who talk: the convoy's went over both faces)
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.enableAutoSizing = true;
                t.fontSizeMax = 29f;
                t.fontSizeMin = 19f;
                Ui.Pune(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(680f, 40f), new Vector2(0f, rand + i * 38f));
                urcare.Adauga(t);
            }
            m_Primite.Clear();
        }

        /// <summary>The texts of what was received rise and fade; the holder goes when they are all gone.</summary>
        class Urcare : MonoBehaviour
        {
            class Primit
            {
                public TextMeshProUGUI t;
                public Vector2 start;
                public float s;               // for how long it has been rising
                public float peste, urca;     // lifted over the ones that came after it: how far, and how much of it is done
                public float Y => start.y + s * 22f + peste;
            }

            readonly List<Primit> m_T = new List<Primit>();
            public bool Gol => m_T.Count == 0;

            public void Adauga(TextMeshProUGUI t) => m_T.Add(new Primit { t = t, start = t.rectTransform.anchoredPosition });

            /// <summary>Those still on the screen go up over rows <paramref name="inalt"/> high that come under them (three things
            /// bought one after another were written one over another).</summary>
            public void FaLoc(float inalt)
            {
                float jos = float.MaxValue;
                foreach (var x in m_T) jos = Mathf.Min(jos, x.Y);
                if (jos >= inalt) return;
                foreach (var x in m_T) x.peste += inalt - jos;
            }

            void Update()
            {
                for (int i = m_T.Count - 1; i >= 0; i--)
                {
                    var x = m_T[i];
                    x.s += Time.unscaledDeltaTime;
                    if (x.t == null || x.s >= 3.2f)
                    {
                        if (x.t != null) Destroy(x.t.gameObject);
                        m_T.RemoveAt(i);
                        continue;
                    }
                    x.urca = Mathf.Lerp(x.urca, x.peste, 1f - Mathf.Exp(-22f * Time.unscaledDeltaTime));
                    x.t.rectTransform.anchoredPosition = x.start + new Vector2(0f, x.s * 22f + x.urca);
                    var c = x.t.color;
                    c.a = Mathf.Min(1f, x.s / 0.2f, (3.2f - x.s) / 0.95f);   // (Act 1's 3.2 seconds)
                    x.t.color = c;
                    foreach (var im in x.t.GetComponentsInChildren<Image>()) im.color = new Color(1f, 1f, 1f, c.a);
                }
                if (m_T.Count == 0 && s_Activ == null) Destroy(gameObject);
            }
        }

        // ---------------------------------------------------------------- a talk with someone of the village

        // a scene by itself (the arrival, the evening at the inn): it has no menu to come back to, so what a line or a choice
        // brings rises at once; at its end the morning's own panel lay over it
        bool Scena => string.IsNullOrEmpty(m_Om);

        IEnumerator Ruleaza(PovesteaSat.Ramura r)
        {
            PovesteaSat.Replica ultima = null;
            while (true)
            {
                if (r == null) break;
                // the lines, one after another; the last one stays, with the choices (or the menu) under it
                for (int i = 0; i < r.replici.Count; i++)
                {
                    var rep = r.replici[i];
                    bool adoarme = rep.efecte != null && rep.efecte.Contains("imagine=somn");   // (first what he thinks as he falls asleep, then his sleep)
                    if (!CuImagine(rep.efecte)) Efecte(rep.efecte);
                    else if (!adoarme) yield return Fapta(rep.efecte);
                    if (Scena) SpunePrimite();
                    ultima = rep;
                    bool ultimaDinRamura = i == r.replici.Count - 1;
                    if (ultimaDinRamura && (r.alegeri.Count > 0 || (string.IsNullOrEmpty(r.apoi) && !r.sfarsit))) break;
                    Arata(rep, null);
                    yield return AsteaptaContinua();
                    if (adoarme) yield return Fapta(rep.efecte);
                }
                var alegeri = r.alegeri.Where(a => Povestea.Indeplinite(a.cere)).ToList();
                if (alegeri.Count == 0 && !string.IsNullOrEmpty(r.apoi))
                {
                    r = m_P.RamuraCu(r.apoi);
                    continue;
                }
                bool meniu = alegeri.Count == 0;
                if (meniu)
                {
                    SpunePrimite();
                    if (r.sfarsit || string.IsNullOrEmpty(m_Om))
                    {
                        if (r.replici.Count > 0 && ultima == r.replici[r.replici.Count - 1] && !r.sfarsit)
                        {
                            Arata(ultima, null);
                            yield return AsteaptaContinua();
                        }
                        break;
                    }
                    alegeri = Meniu();
                }
                m_InMeniu = meniu;   // there Esc is the way out
                Arata(ultima, alegeri);
                yield return AsteaptaAlegerea();
                m_InMeniu = false;
                var ales = alegeri[m_Ales];
                if (CuImagine(ales.efecte)) yield return Fapta(ales.efecte);
                else Efecte(ales.efecte);
                if (Scena) SpunePrimite();
                if (m_Magazin != null)
                {
                    // back in his menu, with a word about what was bought (a branch, or the words themselves)
                    yield return AsteaptaMagazinul();
                    string vorba = VorbaDupaMagazin();
                    r = vorba == null ? new PovesteaSat.Ramura()
                        : m_P.RamuraCu(vorba) ?? new PovesteaSat.Ramura { replici = { new PovesteaSat.Replica { cine = m_Om, text = vorba } } };
                    continue;
                }
                if (ales.inchide)
                {
                    SpunePrimite();
                    break;
                }
                // "Ce mai faci?" is remembered as heard
                if (!string.IsNullOrEmpty(ales.spre)) Povestea.Pune($"auzit:{m_Om}/{ales.spre}");
                r = string.IsNullOrEmpty(ales.spre) ? null : m_P.RamuraCu(ales.spre);
                // a choice that leads nowhere: the menu again, under the same line
                if (r == null) r = new PovesteaSat.Ramura();
            }
            Inchide();
        }

        /// <summary>Someone's menu (Act 1): "Ce mai faci?", his missions and other things, "La revedere."</summary>
        List<PovesteaSat.Alegere> Meniu()
        {
            var lista = new List<PovesteaSat.Alegere>();
            m_Auzite.Clear();
            var vorbe = m_P.vorbe.Where(v => v.cine == m_Om && Povestea.Indeplinite(v.cere)).ToList();
            if (vorbe.Count > 0)
            {
                var noi = vorbe.Where(v => !Povestea.Are($"auzit:{m_Om}/{v.ramura}")).ToList();
                var din = noi.Count > 0 ? noi : vorbe;
                var v = din[Random.Range(0, din.Count)];
                var om = m_P.OmCu(m_Om);
                lista.Add(new PovesteaSat.Alegere { text = om != null && !string.IsNullOrEmpty(om.intrebare) ? om.intrebare : "Ce mai faci?", spre = v.ramura });
                if (noi.Count == 0) m_Auzite.Add(lista[0]);
            }
            foreach (var m in m_P.meniuri)
                if (m.cine == m_Om && Povestea.Indeplinite(m.cere))
                {
                    lista.Add(new PovesteaSat.Alegere { text = m.text, cere = m.cere, efecte = m.efecte, spre = m.ramura, semn = m.semn });
                    DacaAuzita(lista[lista.Count - 1]);
                }
            var cu = m_P.OmCu(m_Om);
            lista.Add(new PovesteaSat.Alegere { text = cu != null && !string.IsNullOrEmpty(cu.iesire) ? cu.iesire : "La revedere.", inchide = true });
            return lista;
        }

        // ---------------------------------------------------------------- the old talks (the hamlet's)

        IEnumerator RuleazaDiscutia(PovesteaSat.Discutie d)
        {
            while (d != null)
            {
                var r = new PovesteaSat.Replica { cine = d.cine, emotie = d.emotie, text = d.text };
                var optiuni = d.optiuni.Where(Calatoria.Vizibila).ToList();
                var alegeri = Alegeri(d, optiuni);
                if (alegeri.Count == 0)
                {
                    Arata(r, null, Povestire(d.text));
                    yield return AsteaptaContinua();
                    break;
                }
                m_InMeniu = true;   // Esc is his "La revedere." too, when he has one
                Arata(r, alegeri, Povestire(d.text));
                yield return AsteaptaAlegerea();
                m_InMeniu = false;
                var o2 = optiuni[m_Ales];
                if (Intrebare(o2)) Povestea.Pune(SemnAuzit(d, o2));
                if (CuImagine(o2.efecte)) yield return Fapta(o2.efecte);
                else Efecte(o2.efecte);
                string urmare = o2.urmare, chip = o2.emotie;
                if (m_Magazin != null)
                {
                    yield return AsteaptaMagazinul();
                    urmare = VorbaDupaMagazin() ?? "";
                    chip = null;
                }
                SpunePrimite();
                if (!string.IsNullOrEmpty(urmare))
                {
                    Arata(new PovesteaSat.Replica { cine = d.cine, emotie = chip, text = urmare }, null, Povestire(urmare));
                    yield return AsteaptaContinua();
                }
                d = string.IsNullOrEmpty(o2.apoi) ? null : m_P.discutii.FirstOrDefault(x => x.id == o2.apoi.Trim());
            }
            Inchide();
        }
    }
}
