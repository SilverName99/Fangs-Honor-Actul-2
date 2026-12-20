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
    /// ? grey in progress, ? gold ready) and "La revedere." A click, Space or Enter goes on; 1–9 choose. The lines are
    /// Claude's drafts (Surse/Baum/dialoguri.txt), to be changed by the author. The old talks (the hamlet's) show here
    /// too, as one line with its choices.
    /// </summary>
    public class DialogSat : MonoBehaviour
    {
        // the pieces of Act 1's dialogue keep their proportions: the frame is 1640 px wide on the 1920 × 1080 scene
        const float k_Latime = 1640f;
        const float k = k_Latime / 2306f;
        const float k_TextMarime = 32f, k_AlegereMarime = 27f;

        static Color Crem => new Color(0.953f, 0.902f, 0.784f);
        static Color Auriu => new Color(1f, 0.81f, 0.29f);
        static Color Gri => new Color(0.73f, 0.73f, 0.73f);

        static DialogSat s_Activ;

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
        int m_Ales = -1;
        List<PovesteaSat.Alegere> m_Alegeri = new List<PovesteaSat.Alegere>();
        readonly List<(string text, bool bine)> m_Primite = new List<(string, bool)>();
        string m_DupaVedere;
        float m_Pulsa;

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
            s_Activ = d;
            PovesteaSat.PuneDeschisa(true);
            ui.Fisa(null, null);
            return d;
        }

        void Inchide()
        {
            if (s_Activ == this) s_Activ = null;
            PovesteaSat.PuneDeschisa(false);
            StopAllCoroutines();
            string vedere = m_DupaVedere;
            Destroy(gameObject);
            if (!string.IsNullOrEmpty(vedere) && SatNavigare.Instanta != null) SatNavigare.Instanta.Mergi(vedere);
        }

        void OnDestroy()
        {
            if (s_Activ == this)
            {
                s_Activ = null;
                PovesteaSat.PuneDeschisa(false);
            }
        }

        // ---------------------------------------------------------------- the pieces

        void Construieste()
        {
            // the scene behind darkens a little, so the eye stays on the talk
            var umbra = Ui.Imagine("Umbra", m_Root, null, new Color(0f, 0f, 0f, 0.45f));
            Ui.Umple(umbra.rectTransform, -20f, -20f);
            LaMouse.Pe(umbra.gameObject).clic = () => m_Continua = true;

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
            var fund = Ui.Imagine("Fund", m_Caseta, null, new Color(18f / 255f, 12f / 255f, 7f / 255f, 0.86f));
            Ui.Umple(fund.rectTransform, 14f, 14f);
            LaMouse.Pe(fund.gameObject).clic = () => m_Continua = true;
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
            m_NumePlaca = placa.rectTransform;
            Ui.Pune(m_NumePlaca, new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(739f * k * 0.82f, 112f * k * 0.82f), new Vector2(44f, 0f));
            m_Nume = Ui.Umbra(Ui.Text("Text", m_NumePlaca, "", 27f, Crem, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            m_Nume.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(m_Nume.rectTransform, 30f, 2f);

            m_Text = Ui.Umbra(Ui.Text("Replica", m_Caseta, "", k_TextMarime, Crem, TextAlignmentOptions.TopLeft, m_Tema.font), 0.6f);
            m_Text.richText = true;
            m_Text.lineSpacing = -4f;
            Ui.Pune(m_Text.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_Latime - 110f, 100f), new Vector2(55f, -48f));

            // the choices, under the line; more than three scroll
            m_Vizor = Ui.Nou("Alegeri", m_Caseta);
            m_Vizor.gameObject.AddComponent<RectMask2D>();
            m_Scroll = m_Vizor.gameObject.AddComponent<ScrollRect>();
            m_Scroll.horizontal = false;
            m_Scroll.movementType = ScrollRect.MovementType.Clamped;
            m_Scroll.scrollSensitivity = 30f;
            m_Lista = Ui.Nou("Lista", m_Vizor);
            m_Lista.anchorMin = new Vector2(0f, 1f);
            m_Lista.anchorMax = new Vector2(1f, 1f);
            m_Lista.pivot = new Vector2(0.5f, 1f);
            m_Scroll.content = m_Lista;
            m_Scroll.viewport = m_Vizor;

            // "go on": Act 1's arrow, at half size, beating in the corner
            m_Sageata = Ui.Imagine("Sageata", m_Caseta, m_P.dialogSageata);
            m_Sageata.preserveAspect = true;
            m_Sageata.raycastTarget = false;
            Ui.Pune(m_Sageata.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(416f * k * 0.5f, 160f * k * 0.5f), new Vector2(-30f, 18f));
            if (m_P.dialogSageata == null) m_Sageata.enabled = false;

            // what was received, rising over the frame (on the village's canvas: it outlives the talk)
            m_Castiguri = Ui.Nou("Primite", m_Ui.Panza);
            Ui.Pune(m_Castiguri, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(900f, 200f), new Vector2(0f, 30f + 430f * k + 70f));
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

        void Arata(PovesteaSat.Replica r, List<PovesteaSat.Alegere> alegeri)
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
            string dreapta = m_InDreapta ?? m_Om;
            Portret(m_Stanga, m_StangaRt, m_P.PortretAl("vale", m_EmotieVale), true, !vale);
            Portret(m_Dreapta, m_DreaptaRt, dreapta != null && dreapta != "vale" ? m_P.PortretAl(dreapta, m_InDreapta != null ? m_EmotieDreapta : "normal") : null,
                     false, vale || r == null || string.IsNullOrEmpty(r.cine));

            bool cuNume = r != null && !string.IsNullOrEmpty(r.cine);
            m_NumePlaca.gameObject.SetActive(cuNume);
            m_Nume.text = cuNume ? NumeAl(r.cine) : "";
            m_Text.text = r == null ? "" : r.gand ? $"<i>{r.text}</i>" : r.text;
            m_Text.fontStyle = FontStyles.Normal;

            // the choices
            foreach (Transform c in m_Lista) Destroy(c.gameObject);
            m_Alegeri = alegeri ?? new List<PovesteaSat.Alegere>();
            m_Ales = -1;
            float hAlegere = 97f * k, pas = hAlegere + 10f;
            for (int i = 0; i < m_Alegeri.Count; i++) Buton(i, m_Alegeri[i], -i * pas, hAlegere);
            m_Lista.sizeDelta = new Vector2(0f, Mathf.Max(0f, m_Alegeri.Count * pas - 10f));
            m_Lista.anchoredPosition = Vector2.zero;

            // the frame's height: the line, then the choices (three in sight, a piece of the fourth)
            float latText = k_Latime - 110f;
            float hText = string.IsNullOrEmpty(m_Text.text) ? 0f : m_Text.GetPreferredValues(m_Text.text, latText, 1000f).y + 6f;
            Ui.Pune(m_Text.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(latText, hText), new Vector2(55f, -48f));
            float hLista = m_Alegeri.Count == 0 ? 0f : m_Alegeri.Count > 3 ? 3 * pas + hAlegere * 0.4f : m_Alegeri.Count * pas - 10f;
            float y = 48f + hText + (m_Alegeri.Count > 0 ? 16f : 0f);
            Ui.Pune(m_Vizor, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(k_Latime - 80f, hLista), new Vector2(40f, -y));
            m_Scroll.vertical = m_Alegeri.Count > 3;
            float h = Mathf.Max(430f * k, y + hLista + 34f);
            m_Caseta.sizeDelta = new Vector2(k_Latime, h);
            m_Castiguri.anchoredPosition = new Vector2(0f, 30f + h + 60f);
            m_Sageata.gameObject.SetActive(m_Alegeri.Count == 0 && m_P.dialogSageata != null);
        }

        void Buton(int i, PovesteaSat.Alegere a, float y, float h)
        {
            string deCeNu = Calatoria.DeCeNu(new Calatoria.Optiune { cere = a.cere });
            bool poate = deCeNu == null;
            var b = Ui.Imagine("Alegere " + (i + 1), m_Lista, m_P.dialogAlegere != null ? m_P.dialogAlegere : m_Tema.placa, poate ? Color.white : new Color(0.6f, 0.58f, 0.55f));
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1f / k;
            var rt = b.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(2126f * k, h);
            rt.anchoredPosition = new Vector2(12f, y);
            // the hover: Act 1's glowing choice, its own size, over the choice and under its words
            Image sub = null;
            if (m_P.dialogAlegereSub != null)
            {
                sub = Ui.Imagine("Sub", rt, m_P.dialogAlegereSub);
                sub.raycastTarget = false;
                Ui.Pune(sub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(2165f * k, 129f * k), Vector2.zero);
                sub.gameObject.SetActive(false);
            }
            string semn = a.semn == "nou" ? $" <color=#{ColorUtility.ToHtmlStringRGB(Auriu)}><b>!</b></color>"
                        : a.semn == "gata" ? $" <color=#{ColorUtility.ToHtmlStringRGB(Auriu)}><b>?</b></color>"
                        : a.semn == "lucru" ? $" <color=#{ColorUtility.ToHtmlStringRGB(Gri)}><b>?</b></color>" : "";
            string text = $"{i + 1}. {a.text}{semn}" + (poate ? "" : $" <size=80%><i>({deCeNu})</i></size>");
            var t = Ui.Umbra(Ui.Text("Text", rt, text, k_AlegereMarime, poate ? Crem : new Color(0.7f, 0.66f, 0.6f), TextAlignmentOptions.MidlineLeft, m_Tema.font), 0.6f);
            t.richText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis;
            Ui.Umple(t.rectTransform, 26f, 0f);
            if (!poate) return;
            var lm = LaMouse.Pe(b.gameObject);
            lm.intra = () => { if (sub != null) sub.gameObject.SetActive(true); else b.color = new Color(1.2f, 1.15f, 1.05f); };
            lm.iese = () => { if (sub != null) sub.gameObject.SetActive(false); else b.color = Color.white; };
            lm.clic = () => m_Ales = i;
        }

        // ---------------------------------------------------------------- the keys

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) m_Continua = true;
                for (int i = 0; i < 9 && i < m_Alegeri.Count; i++)
                    if (kb[Key.Digit1 + i].wasPressedThisFrame || kb[Key.Numpad1 + i].wasPressedThisFrame)
                    {
                        if (Calatoria.DeCeNu(new Calatoria.Optiune { cere = m_Alegeri[i].cere }) == null) m_Ales = i;
                    }
            }
            if (m_Sageata != null && m_Sageata.gameObject.activeSelf)
            {
                m_Pulsa += Time.unscaledDeltaTime;
                m_Sageata.color = new Color(1f, 1f, 1f, 0.55f + 0.45f * (0.5f + 0.5f * Mathf.Sin(m_Pulsa * 5.2f)));
            }
        }

        IEnumerator AsteaptaContinua()
        {
            yield return null;
            m_Continua = false;
            while (!m_Continua) yield return null;
            m_Continua = false;
        }

        IEnumerator AsteaptaAlegerea()
        {
            yield return null;
            m_Ales = -1;
            m_Continua = false;
            while (m_Ales < 0) yield return null;
        }

        // ---------------------------------------------------------------- what happens

        // the effects of a line or a choice: the rations, the coins, the signs, the group, the food; what came is kept
        // to rise over the frame when the branch ends
        void Efecte(string efecte)
        {
            if (string.IsNullOrEmpty(efecte)) return;
            foreach (var bucata in efecte.Split(';'))
            {
                var b = bucata.Trim();
                if (b.StartsWith("vedere=")) m_DupaVedere = b.Substring(7).Trim();
                if (b == "somn") Dormi();
            }
            var linii = Calatoria.Aplica(new Calatoria.Optiune { efecte = efecte }, out float ore, out _);
            m_Primite.AddRange(linii);
            if (ore > 0f && TimpSat.Momentul != null) TimpSat.Momentul.AvanseazaOra(ore, 0.6f);
        }

        // asleep in his bed until the morning, at 7 (each day spent in Baum is a day off the convoy's clock); the
        // group wakes rested
        void Dormi()
        {
            var mz = TimpSat.Momentul;
            if (mz == null) return;
            float ora = Mathf.Repeat(mz.OraTotala, 24f);
            float pana = ora < 7f ? 7f - ora : 31f - ora;
            mz.AvanseazaOra(pana, 2.5f);
            foreach (var m in Grupul.Membri)
            {
                m.viata = m.ViataMax;
                m.obosit = false;
            }
            int ziua = mz.Ziua + (ora < 7f ? 0 : 1);
            m_Primite.Add(($"Convoiul orcilor mai are cam {Grupul.ZileConvoi(ziua)} de zile până la Altaris", false));
        }

        void SpunePrimite()
        {
            if (m_Primite.Count == 0) return;
            for (int i = 0; i < m_Primite.Count; i++)
            {
                var (text, bine) = m_Primite[i];
                var t = Ui.Umbra(Ui.Text("Primit", m_Castiguri, text, 26f, bine ? new Color(0.75f, 1f, 0.6f) : new Color(1f, 0.6f, 0.5f), TextAlignmentOptions.Center, m_Tema.FontTitlu));
                Ui.Pune(t.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(900f, 36f), new Vector2(0f, i * 34f));
                m_Castiguri.GetComponent<Urcare>().Adauga(t);
            }
            m_Primite.Clear();
        }

        /// <summary>The texts of what was received rise and fade; the holder goes when they are all gone.</summary>
        class Urcare : MonoBehaviour
        {
            readonly List<(TextMeshProUGUI t, Vector2 start, float s)> m_T = new List<(TextMeshProUGUI, Vector2, float)>();
            public bool Gol => m_T.Count == 0;

            public void Adauga(TextMeshProUGUI t) => m_T.Add((t, t.rectTransform.anchoredPosition, 0f));

            void Update()
            {
                for (int i = m_T.Count - 1; i >= 0; i--)
                {
                    var (t, start, s) = m_T[i];
                    s += Time.unscaledDeltaTime;
                    if (t == null || s >= 2.6f)
                    {
                        if (t != null) Destroy(t.gameObject);
                        m_T.RemoveAt(i);
                        continue;
                    }
                    t.rectTransform.anchoredPosition = start + new Vector2(0f, s * 22f);
                    var c = t.color;
                    c.a = s < 1.8f ? 1f : 1f - (s - 1.8f) / 0.8f;
                    t.color = c;
                    m_T[i] = (t, start, s);
                }
                if (m_T.Count == 0 && s_Activ == null) Destroy(gameObject);
            }
        }

        // ---------------------------------------------------------------- a talk with someone of the village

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
                    Efecte(rep.efecte);
                    ultima = rep;
                    bool ultimaDinRamura = i == r.replici.Count - 1;
                    if (ultimaDinRamura && (r.alegeri.Count > 0 || (string.IsNullOrEmpty(r.apoi) && !r.sfarsit))) break;
                    Arata(rep, null);
                    yield return AsteaptaContinua();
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
                Arata(ultima, alegeri);
                yield return AsteaptaAlegerea();
                var ales = alegeri[m_Ales];
                Efecte(ales.efecte);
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
            var vorbe = m_P.vorbe.Where(v => v.cine == m_Om && Povestea.Indeplinite(v.cere)).ToList();
            if (vorbe.Count > 0)
            {
                var noi = vorbe.Where(v => !Povestea.Are($"auzit:{m_Om}/{v.ramura}")).ToList();
                var din = noi.Count > 0 ? noi : vorbe;
                var v = din[Random.Range(0, din.Count)];
                var om = m_P.OmCu(m_Om);
                lista.Add(new PovesteaSat.Alegere { text = om != null && !string.IsNullOrEmpty(om.intrebare) ? om.intrebare : "Ce mai faci?", spre = v.ramura });
            }
            foreach (var m in m_P.meniuri)
                if (m.cine == m_Om && Povestea.Indeplinite(m.cere))
                    lista.Add(new PovesteaSat.Alegere { text = m.text, cere = m.cere, efecte = m.efecte, spre = m.ramura, semn = m.semn });
            var cu = m_P.OmCu(m_Om);
            lista.Add(new PovesteaSat.Alegere { text = cu != null && !string.IsNullOrEmpty(cu.iesire) ? cu.iesire : "La revedere.", inchide = true });
            return lista;
        }

        // ---------------------------------------------------------------- the old talks (the hamlet's)

        IEnumerator RuleazaDiscutia(PovesteaSat.Discutie d)
        {
            while (d != null)
            {
                var r = new PovesteaSat.Replica { cine = d.cine, text = d.text };
                var optiuni = d.optiuni.Where(Calatoria.Vizibila).ToList();
                var alegeri = optiuni.Select(o => new PovesteaSat.Alegere { text = o.text, cere = o.cere }).ToList();
                if (alegeri.Count == 0)
                {
                    Arata(r, null);
                    yield return AsteaptaContinua();
                    break;
                }
                Arata(r, alegeri);
                yield return AsteaptaAlegerea();
                var o2 = optiuni[m_Ales];
                Efecte(o2.efecte);
                SpunePrimite();
                if (!string.IsNullOrEmpty(o2.urmare))
                {
                    Arata(new PovesteaSat.Replica { cine = d.cine, text = o2.urmare }, null);
                    yield return AsteaptaContinua();
                }
                d = string.IsNullOrEmpty(o2.apoi) ? null : m_P.discutii.FirstOrDefault(x => x.id == o2.apoi.Trim());
            }
            Inchide();
        }
    }
}
