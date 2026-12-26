using System.Collections.Generic;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// What the fight's interface says before a blow (proposed by Claude): on a strip of Act 1's parchment beside the one
    /// under the mouse, the chance to hit, the damage, the critical and what is left of him, or how much a power of ours
    /// gives back; a small strip beside each other one it would strike. On a foe's turn, in the middle of the panel, his
    /// blow, at whom and with what chance. The numbers are <see cref="Socoteala"/>'s, the ones the dice use. Also the
    /// numbers at the end of each health bar and the sign over the one at turn.
    /// </summary>
    public partial class InterfataLupta
    {
        class Atac { public InLupta cine; public Abilitate cu; public List<Prognoza> ce; public bool pregatita; public string inLocul; }   // inLocul: who takes it for another, in words

        static readonly Color k_InelAjutor = new Color(0.8f, 1f, 0.5f);   // over the gold ring: greenish gold
        static readonly Color k_Putina = new Color(1f, 0.3f, 0.22f);
        const float k_ProgL = 320f, k_AtacL = 440f, k_AtacH = 212f;

        Atac m_Atacul;   // the blow a foe is about to give
        RectTransform m_Prog, m_AtacRT, m_SemnRand;
        TextMeshProUGUI m_ProgTitlu, m_ProgMare, m_ProgSub, m_ProgDreapta, m_ProgJos, m_AtacCine, m_AtacNume, m_AtacCifre, m_AtacNota;
        RectTransform m_Sageata;
        readonly List<Medalion> m_AtacFete = new List<Medalion>();
        readonly List<(RectTransform rt, TextMeshProUGUI text)> m_Etichete = new List<(RectTransform, TextMeshProUGUI)>();
        readonly List<InLupta> m_EticheteLa = new List<InLupta>();   // beside whom each small strip stands
        InLupta m_ProgLa;   // beside whom the big one stands (null: hidden)
        readonly Dictionary<InLupta, Bounds> m_Cutii = new Dictionary<InLupta, Bounds>();   // his box, from where he stands (taken once)

        // ---------------------------------------------------------------- building

        /// <summary>A piece of Act 1's parchment (the inside of its frame, <paramref name="bucata"/> of the picture) with a
        /// thin brown edge.</summary>
        RectTransform Hartie(string nume, Transform parinte, Rect bucata)
        {
            var margine = Ui.Imagine(nume, parinte, null, new Color(0.62f, 0.43f, 0.16f));
            margine.raycastTarget = false;
            var hartie = Ui.Nou("Hartie", margine.rectTransform).gameObject.AddComponent<UnityEngine.UI.RawImage>();
            Ui.Umple(hartie.rectTransform, 1.5f, 1.5f);
            hartie.raycastTarget = false;
            if (tema.explicatie != null)
            {
                hartie.texture = tema.explicatie.texture;
                hartie.uvRect = bucata;
            }
            else hartie.color = FonturiActul1.Crem;
            return margine.rectTransform;
        }

        void ConstruiestePrognoza()
        {
            var georgia = FonturiActul1.Georgia(tema.font);
            var bold = FonturiActul1.GeorgiaBold(tema.font);
            var italic = FonturiActul1.GeorgiaItalic(tema.font);
            var sters = new Color(0.36f, 0.25f, 0.15f);
            TextMeshProUGUI T(string nume, RectTransform p, float marime, Color c, TextAlignmentOptions al, TMP_FontAsset f, Vector2 cat, Vector2 poz)
            {
                var t = Ui.Cerneala(Ui.Text(nume, p, "", marime, c, al, f), f == bold ? 0.06f : 0.16f);
                Ui.Pune(t.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), cat, poz);
                return t;
            }

            // beside the target
            m_Prog = Hartie("Prognoza", m_Canvas, new Rect(0.12f, 0.3f, 0.76f, 0.4f));
            m_ProgTitlu = T("Titlu", m_Prog, 17f, sters, TextAlignmentOptions.MidlineLeft, italic, new Vector2(k_ProgL - 28f, 22f), new Vector2(14f, -8f));
            m_ProgTitlu.textWrappingMode = TextWrappingModes.NoWrap;
            m_ProgTitlu.enableAutoSizing = true;
            m_ProgTitlu.fontSizeMin = 13f;
            m_ProgTitlu.fontSizeMax = 17f;
            m_ProgMare = T("Mare", m_Prog, 38f, FonturiActul1.Maro, TextAlignmentOptions.MidlineLeft, bold, new Vector2(118f, 44f), new Vector2(14f, -31f));
            m_ProgMare.textWrappingMode = TextWrappingModes.NoWrap;
            m_ProgMare.enableAutoSizing = true;
            m_ProgMare.fontSizeMin = 20f;
            m_ProgMare.fontSizeMax = 38f;
            m_ProgSub = T("Sub", m_Prog, 16f, sters, TextAlignmentOptions.TopLeft, georgia, new Vector2(118f, 20f), new Vector2(14f, -76f));
            m_ProgSub.textWrappingMode = TextWrappingModes.NoWrap;
            m_ProgDreapta = T("Dreapta", m_Prog, 16f, FonturiActul1.Maro, TextAlignmentOptions.TopLeft, georgia, new Vector2(k_ProgL - 152f, 64f), new Vector2(140f, -34f));
            m_ProgJos = T("Jos", m_Prog, 17f, FonturiActul1.Maro, TextAlignmentOptions.TopLeft, georgia, new Vector2(k_ProgL - 28f, 20f), new Vector2(14f, -104f));
            m_Prog.gameObject.SetActive(false);

            // a foe's blow, in the middle of the panel
            m_AtacRT = Hartie("Atacul inamicului", m_Panou, new Rect(0.12f, 0.2f, 0.76f, 0.5f));
            Ui.Pune(m_AtacRT, Vector2.zero, Vector2.zero, new Vector2(k_AtacL, k_AtacH), new Vector2(802f, 34f));
            m_AtacCine = T("Cine", m_AtacRT, 17f, sters, TextAlignmentOptions.Center, italic, new Vector2(k_AtacL - 24f, 24f), new Vector2(12f, -8f));
            m_AtacNume = T("Nume", m_AtacRT, 28f, FonturiActul1.Maro, TextAlignmentOptions.Center, bold, new Vector2(k_AtacL - 24f, 36f), new Vector2(12f, -31f));
            m_AtacCifre = T("Cifre", m_AtacRT, 18f, FonturiActul1.Maro, TextAlignmentOptions.Center, bold, new Vector2(k_AtacL - 24f, 26f), new Vector2(12f, -139f));
            m_AtacNota = T("Nota", m_AtacRT, 15f, sters, TextAlignmentOptions.Top, georgia, new Vector2(k_AtacL - 24f, 40f), new Vector2(12f, -166f));
            foreach (var t in new[] { m_AtacCifre, m_AtacNota })
            {
                t.enableAutoSizing = true;
                t.fontSizeMax = t.fontSize;
                t.fontSizeMin = 12f;
            }
            // the arrow from him to the one he goes for
            m_Sageata = Ui.Nou("Sageata", m_AtacRT);
            var linie = Ui.Imagine("Linie", m_Sageata, null, sters);
            linie.raycastTarget = false;
            Ui.Pune(linie.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 3f), Vector2.zero);
            linie.rectTransform.anchorMax = new Vector2(1f, 0.5f);   // as long as the arrow, up to its head
            linie.rectTransform.offsetMax = new Vector2(-16f, 1.5f);
            var varf = Ui.Imagine("Varf", m_Sageata, Varf, sters);
            varf.raycastTarget = false;
            Ui.Pune(varf.rectTransform, new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(18f, 16f), new Vector2(-8f, 0f));
            varf.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            m_AtacRT.gameObject.SetActive(false);

            // over the one at turn: his ring on the ground hides behind the one in front of him
            m_SemnRand = Ui.Nou("Semnul celui la rand", m_Bare);
            m_SemnRand.sizeDelta = new Vector2(34f, 30f);
            var halou = Ui.Imagine("Halou", m_SemnRand, EfecteLumina.Halou, new Color(1f, 0.78f, 0.32f, 0.5f));
            Ui.Umple(halou.rectTransform, -20f, -20f);
            halou.raycastTarget = false;
            var margine = Ui.Imagine("Margine", m_SemnRand, Varf, new Color(0.2f, 0.1f, 0.03f));
            Ui.Umple(margine.rectTransform);
            margine.raycastTarget = false;
            var aur = Ui.Imagine("Aur", m_SemnRand, VarfAur);
            Ui.Umple(aur.rectTransform, 4f, 3.5f);
            aur.rectTransform.anchoredPosition += new Vector2(0f, 1f);
            aur.raycastTarget = false;
            m_SemnRand.gameObject.SetActive(false);
        }

        static Sprite s_Varf, s_VarfAur;

        static float InVarf(float x, float y) => Mathf.Clamp01(((y + 1f) * 0.5f - Mathf.Abs(x)) * 14f) * Mathf.Clamp01((1f - y) * 20f);

        /// <summary>A point facing down, white (tinted by the image).</summary>
        static Sprite Varf => s_Varf != null ? s_Varf : s_Varf = Desen("Varf", 64, (x, y) => new Color(1f, 1f, 1f, InVarf(x, y)));

        /// <summary>The same in gold, cut in two facets, the left one in the light.</summary>
        static Sprite VarfAur => s_VarfAur != null ? s_VarfAur : s_VarfAur = Desen("Varf aur", 64, (x, y) =>
        {
            var c = Color.Lerp(new Color(1f, 0.9f, 0.55f), new Color(0.86f, 0.58f, 0.18f), Mathf.Clamp01(0.5f + x * 6f));
            c = Color.Lerp(c, new Color(1f, 0.96f, 0.75f), 0.6f * Mathf.Clamp01((y - 0.72f) * 6f));
            return new Color(c.r, c.g, c.b, InVarf(x, y));
        });

        // ---------------------------------------------------------------- the numbers in words

        static string Interval(int min, int max) => min == max ? $"{min}" : $"{min}–{max}";

        /// <summary>The colours of the dark cards, darker, for the parchment.</summary>
        static string PePergament(string s) => s == null ? null : s.Replace(k_Gri, "#5c4632").Replace(k_Rosu, "#96200f").Replace(k_Verde, "#3d5f10")
            .Replace(k_Galben, "#7a4604").Replace(k_Otel, "#2f4a68").Replace(k_Albastru, "#27507c");

        /// <summary>What changes the precision on the ability's card: the ability itself, the weather.</summary>
        static string DeUndePrecizia(Abilitate a)
        {
            int vreme = EfectVreme.Precizie(EfectVreme.Acum, a.deDeparte);
            string s = a.precizie != 0 ? $"{a.precizie:+0;−0}" : "";
            if (vreme != 0) s += (s.Length > 0 ? ", " : "") + $"vremea −{vreme}";
            return s.Length > 0 ? $" <color={k_Gri}>({s})</color>" : "";
        }

        /// <summary>What his armour does to that damage (nothing: null).</summary>
        static string CeOpreste(Prognoza p)
        {
            int arm = p.tinta.Armura;
            if (arm <= 0 || p.daunaMax <= 0 || p.oprit || p.prinGol) return null;
            if (p.prinArmura) return "trece prin armură";
            return arm >= p.daunaMax ? "armura o oprește toată" : $"armura oprește {arm}";
        }

        /// <summary>What is left of his health after it ("rămâne cu 16–20 din 24, fără critic").</summary>
        static string CeRamane(Prognoza p)
        {
            var t = p.tinta;
            int mult = t.viata - p.Pierde(p.daunaMin), putin = t.viata - p.Pierde(p.daunaMax);
            string fara = p.critic > 0 && p.critic < 100 ? ", fără critic" : "";
            if (mult <= 0) return "<b>cade</b>";
            if (putin <= 0) return $"<b>cade</b> sau rămâne cu cel mult {mult}{fara}";
            return $"rămâne cu <b>{Interval(putin, mult)}</b> din {t.viataMax}{fara}";
        }

        /// <summary>Who takes the blow in another's place; with the mouse on that one himself, when it was meant for both, that he
        /// takes it for the other too.</summary>
        string CinePrimeste(Prognoza p) => p.vizat == p.tinta ? null
            : p.tinta == m_SubMouse ? $"o primește și pentru <b>{p.vizat.Nume}</b>" : $"o primește <b>{p.tinta.Nume}</b> în locul lui";

        /// <summary>The health or the armour given back, in short ("+5–7 viață"; null when it gives none).</summary>
        static string CatDa(Prognoza p, Abilitate a) =>
            a.Vindeca ? (p.vindecaMax > 0 ? $"+{Interval(p.vindecaMin, p.vindecaMax)} viață" : "viață plină")
            : a.RefaceArmura ? (p.armuraMax > 0 ? $"+{Interval(p.armuraMin, p.armuraMax)} armură" : "armură întreagă") : null;

        /// <summary>What the ability would leave on this one, or why it would not catch (null: nothing to say).</summary>
        static string EfectulPe(Prognoza p, Abilitate a)
        {
            if (p.oprit || p.prinGol || a.Loveste && p.tinta.viata <= p.Pierde(p.daunaMin)) return null;   // the shield stops it, it goes through empty air, or he falls anyway
            if (p.prinderea == Prinderea.Dezmeticit) return $"{NumeStare(Efect.Dezmeticire)}: nu prinde";
            if (p.prinderea == Prinderea.ArmuraATinut) return "Armura ține: fără sângerare";
            if (Socoteala.IaTura(a.efect) && p.tinta.Pregatita != null)
                return $"{EfectScurt(a)}\nÎi {(a.efect == Efect.Orbit ? "strică" : "amână")} lovitura pregătită";
            if (!a.PeInamici || !Socoteala.Rana(a.efect)) return EfectScurt(a);
            int are = p.tinta.Suma(a.efect);
            string s = $"<color={(a.efect == Efect.Otrava ? k_Verde : k_Rosu)}>{NumeStare(a.efect)} {a.efectTarie}</color>";
            if (a.efect == Efect.Otrava) s += ", prin armură";
            if (are > 0) s += $" · ajunge la {Mathf.Min(Socoteala.RanaMax, are + a.efectTarie)}";   // they add up
            return p.poateNu ? s + "\nArmura poate ține: fără sângerare" : s;
        }

        /// <summary>A small strip's words: the chance and the damage.</summary>
        static string Scurt(Prognoza p, Abilitate a)
        {
            if (!a.PeInamici) return CatDa(p, a);
            if (p.prinGol) return "trece prin gol";
            if (p.oprit) return $"{p.sansa}% · oprită de scut";
            string sansa = a.sigur ? "nu ratează" : $"{p.sansa}%";
            return a.Loveste ? $"{sansa} · {Interval(p.daunaMin, p.daunaMax)}" : sansa;
        }

        // ---------------------------------------------------------------- showing them

        /// <summary>A foe's blow, chosen, before he gives it: shown in the middle of the panel till it lands.
        /// <paramref name="pregatita"/>: he only makes it ready now, it comes at his next turn.</summary>
        public void Atacul(InLupta cine, Abilitate cu, List<InLupta> tinte, bool pregatita = false)
        {
            m_Atacul = cine == null || cu == null || tinte == null ? null
                     : new Atac { cine = cine, cu = cu, ce = Socoteala.Prognozele(cine, cu, tinte, asezare), pregatita = pregatita, inLocul = InLocul(cu, tinte, pregatita) };
            if (m_Gata) Actualizeaza();
        }

        /// <summary>The strips beside the targets and the foe's blow in the panel, from the fighters as they are now.</summary>
        void ActualizeazaPrognoza()
        {
            if (m_Prog == null) return;
            bool vede = !m_Intunecat && !m_Ascuns && !m_Sfarsit;
            bool alege = vede && m_AlJucatorului && m_Aleasa != null && !m_Muta && m_Curent != null && m_SubMouse != null && m_Tinte.Contains(m_SubMouse);
            m_ProgLa = null;
            m_EticheteLa.Clear();
            if (alege)
            {
                var a = m_Aleasa;
                var ce = Socoteala.Prognozele(m_Curent, a, ReguliLupta.Loviti(m_Curent, a, m_SubMouse, asezare), asezare);
                int i = ce.FindIndex(p => p.vizat == m_SubMouse);
                if (i < 0) i = ce.FindIndex(p => p.tinta == m_SubMouse);
                if (i < 0) i = 0;
                if (ce.Count > 0)
                {
                    m_ProgLa = m_SubMouse;
                    ScriePrognoza(ce[i], a, ce);
                    for (int k = 0; k < ce.Count; k++)
                        if (k != i) Eticheta(ce[k].tinta, Scurt(ce[k], a));
                }
            }
            else if (vede && m_Clipire && m_Atacul != null)
                foreach (var p in m_Atacul.ce)
                {
                    // (the blow's name is in the panel, large; none: he strikes nobody, a roar or a drum)
                    Eticheta(p.tinta, Scurt(p, m_Atacul.cu) ?? $"<b>{m_Atacul.cu.nume}</b>");
                }
            else if (vede && m_SubMouse != null && m_SubMouse.Viu && m_SubMouse.Pregatita != null)   // the mouse on one with a heavy blow ready: what it would do now
            {
                var cu = m_SubMouse.Pregatita.cu;
                foreach (var p in Socoteala.Prognozele(m_SubMouse, cu, ReguliLupta.Amenintati(m_SubMouse, asezare), asezare))
                    Eticheta(p.tinta, Scurt(p, cu));   // (its name is on his card)
            }
            m_Prog.gameObject.SetActive(m_ProgLa != null);
            for (int k = m_EticheteLa.Count; k < m_Etichete.Count; k++) m_Etichete[k].rt.gameObject.SetActive(false);
            // the strip takes the place of his card; before the fight, one of ours only lights up (he is to be moved, and the
            // panel says the rest of him)
            m_CarteL.gameObject.SetActive(m_SubMouse != null && m_ProgLa == null && !(m_Aseaza && m_SubMouse.aliat));

            bool atac = vede && m_Atacul != null && !m_AlJucatorului;
            m_AtacRT.gameObject.SetActive(atac);
            if (atac) ScrieAtacul(m_Atacul);
            PunePrognoza();
            PuneSemnulRandului();
        }

        /// <summary>The big strip: what it does to the one under the mouse (<paramref name="ce"/>: to all it would strike).</summary>
        void ScriePrognoza(Prognoza p, Abilitate a, List<Prognoza> ce)
        {
            m_ProgTitlu.text = $"{a.nume} · {m_SubMouse.Nume}";
            var dr = new List<string>();
            var jos = new List<string>();
            var cine = CinePrimeste(p);
            if (cine != null) jos.Add(cine);
            if (a.PeInamici)
            {
                m_ProgMare.text = $"{p.sansa}%";
                m_ProgSub.text = a.sigur && !p.prinGol ? "nu ratează" : "să nimerești";
                if (a.Loveste && !p.prinGol)
                {
                    dr.Add($"<size=120%><b>{Interval(p.daunaMin, p.daunaMax)} daune</b></size>");
                    dr.Add(p.critic >= 100 ? "critic sigur" : $"critic {p.critic}%");
                    var arm = CeOpreste(p);
                    if (arm != null) dr.Add($"<color=#2f4a68>{arm}</color>");
                }
                var ceata = DespreCeata(p, a);
                if (ceata != null) jos.Add(ceata);
                if (p.oprit) jos.Add("Scutul de lumină o oprește");
                else if (a.Loveste && !p.prinGol) jos.Add(CeRamane(p));
            }
            else
            {
                var t = p.tinta;
                bool da = a.Vindeca ? p.vindecaMax > 0 : a.RefaceArmura && p.armuraMax > 0;
                if (a.Vindeca || a.RefaceArmura)
                {
                    m_ProgMare.text = !da ? "+0" : "+" + (a.Vindeca ? Interval(p.vindecaMin, p.vindecaMax) : Interval(p.armuraMin, p.armuraMax));
                    m_ProgSub.text = a.Vindeca ? "viață" : "armură";
                    if (a.Vindeca)
                    {
                        int v = Mathf.Max(0, t.viata);
                        jos.Add(!da ? "are viața plină" : (p.ridica ? "<b>îl ridică</b>, cu " : "ajunge la ") + $"<b>{Interval(v + p.vindecaMin, v + p.vindecaMax)}</b> din {t.viataMax}");
                    }
                    else jos.Add(!da ? "armura e întreagă" : $"ajunge la <b>{Interval(t.armura + p.armuraMin, t.armura + p.armuraMax)}</b> din {t.armuraMax}");
                }
                else
                {
                    m_ProgMare.text = m_ProgSub.text = "";
                    if (a.toateDeodata) jos.Add("Pentru toți cei cu inel.");
                }
                if (a.peSine) jos.Add("Un clic pe el, ca să pornească.");
            }
            var e = EfectulPe(p, a);
            if (e != null) jos.Add(PePergament(e));
            foreach (var rand in DespreOrci(p, a, ce)) jos.Add(PePergament(rand));
            foreach (var rand in DespreGrup(p, a)) jos.Add(PePergament(rand));
            bool cuMare = m_ProgMare.text.Length > 0;
            m_ProgDreapta.text = Ui.Legat(string.Join("\n", dr));
            m_ProgJos.text = Ui.Legat(string.Join("\n", jos));   // (no word alone at a row's end: "fără critic" stays whole)
            float y = 32f;
            if (cuMare) y = Mathf.Max(98f, 36f + m_ProgDreapta.GetPreferredValues(m_ProgDreapta.text, k_ProgL - 152f, 0f).y);
            float h = jos.Count > 0 ? m_ProgJos.GetPreferredValues(m_ProgJos.text, k_ProgL - 28f, 0f).y : 0f;
            m_ProgDreapta.rectTransform.sizeDelta = new Vector2(k_ProgL - 152f, y - 34f);
            m_ProgJos.rectTransform.sizeDelta = new Vector2(k_ProgL - 28f, h);
            m_ProgJos.rectTransform.anchoredPosition = new Vector2(14f, -y);
            m_Prog.sizeDelta = new Vector2(k_ProgL, y + h + 11f);
        }

        /// <summary>A small strip beside a fighter (none for no words).</summary>
        void Eticheta(InLupta la, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            int i = m_EticheteLa.Count;
            if (i >= m_Etichete.Count)
            {
                var rt = Hartie("Eticheta", m_Canvas, new Rect(0.12f, 0.45f, 0.5f, 0.07f));
                var t = Ui.Cerneala(Ui.Text("Text", rt, "", 17f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.Georgia(tema.font)));
                Ui.Umple(t.rectTransform, 6f, 2f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                m_Etichete.Add((rt, t));
            }
            m_EticheteLa.Add(la);
            var (r, tx) = m_Etichete[i];
            r.gameObject.SetActive(true);
            tx.text = text;
            r.sizeDelta = new Vector2(tx.GetPreferredValues(text).x + 26f, 32f);
        }

        void ScrieAtacul(Atac at)
        {
            m_AtacCine.text = m_Face;
            m_AtacNume.text = at.cu.nume;
            int n = at.cu.peSine ? 0 : Mathf.Min(at.ce.Count, 4);   // on himself: only his own face
            while (m_AtacFete.Count < n + 1)
            {
                var m = Medalion.Creeaza(m_AtacRT, tema, m_Forme, k_DFata, false, false);
                SetRaycast(m.gameObject, false);
                m_AtacFete.Add(m);
            }
            // (four struck, by the Pietros coming down: closer together, the arrow shorter, so all of them stand on the parchment)
            float pas = n > 3 ? 74f : 78f, sag = n > 3 ? 54f : 84f;
            float x = n > 0 ? -(n * pas + sag) * 0.5f : 0f;
            m_Sageata.gameObject.SetActive(n > 0);
            for (int i = 0; i < m_AtacFete.Count; i++)
            {
                var m = m_AtacFete[i];
                m.gameObject.SetActive(i <= n);
                if (i > n) continue;
                var l = i == 0 ? at.cine : at.ce[i - 1].tinta;
                m.Arata(l);
                CerPe(m);
                if (l.aliat) m.PuneRama(tema.medalion, 0.84f); else m.PuneRama(tema.inelRosu, 0.84f);
                Ui.Pune((RectTransform)m.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(k_DFata, k_DFata), new Vector2(x, -103f));
                if (i == 0) Ui.Pune(m_Sageata, new Vector2(0.5f, 1f), new Vector2(0f, 0.5f), new Vector2(n > 3 ? 36f : 66f, 18f), new Vector2(x + (n > 3 ? 43f : 48f), -103f));
                x += i == 0 ? pas + sag - 6f : pas;
            }
            var efect = at.ce.Count == 1 ? EfectulPe(at.ce[0], at.cu) : EfectScurt(at.cu);
            if (!at.cu.PeInamici)   // he strikes nobody (a roar, a drum): what it gives, in place of the numbers
            {
                (m_AtacCifre.text, m_AtacNota.text) = FaptaPentruAiLui(at, PePergament(efect) ?? "");
                return;
            }
            // one: his numbers; several: from the least to the most
            int sMin = 100, sMax = 0, dMin = int.MaxValue, dMax = 0;
            foreach (var p in at.ce)
            {
                sMin = Mathf.Min(sMin, p.sansa);
                sMax = Mathf.Max(sMax, p.sansa);
                dMin = Mathf.Min(dMin, p.daunaMin);
                dMax = Mathf.Max(dMax, p.daunaMax);
            }
            var a = at.cu;
            string cifre = a.sigur ? "nu ratează" : $"{Interval(sMin, sMax)}% să nimerească";
            if (a.Loveste) cifre += $" · {Interval(dMin, dMax)} daune · critic {at.ce[0].critic}%";
            m_AtacCifre.text = cifre;
            var nota = new List<string>();
            if (at.pregatita) nota.Add("Cade abia la tura lui următoare.");
            if (at.inLocul != null) nota.Add(at.inLocul);
            if (a.Loveste && at.cine.Are(Efect.Ceata)) nota.Add($"Din ceață, cu {at.cine.Suma(Efect.Ceata)}% mai tare");
            if (at.ce.Count == 1)
            {
                var p = at.ce[0];
                if (p.oprit) nota.Add(ScutulOpreste(at, p));
                else
                {
                    var arm = CeOpreste(p);
                    if (arm != null) nota.Add(arm + (p.critic > 0 && p.critic < 100 && arm.EndsWith("toată") ? ", fără critic" : ""));
                }
            }
            if (efect != null) nota.Add(PePergament(efect).Replace("\n", " · "));
            m_AtacNota.text = string.Join(nota.Count > 2 ? " · " : "\n", nota);
        }

        // ---------------------------------------------------------------- where they stand

        /// <summary>His box from where he stands, measured once, so what is beside him does not move with his breath.</summary>
        Bounds Cutia(InLupta l)
        {
            if (!m_Cutii.TryGetValue(l, out var b))
            {
                b = l.Margini();
                b.center -= l.transform.position;
                m_Cutii[l] = b;
            }
            b.center += l.transform.position + new Vector3(l.Semne != null ? l.Semne.MutatCerut : 0f, 0f, 0f);   // (in another drawing: beside that one)
            return b;
        }

        /// <summary>Beside a fighter, on the outer side of the field (the other one when there is no room), at his chest,
        /// inside the screen and over the panel.</summary>
        void PuneLanga(RectTransform rt, InLupta l)
        {
            var cam = Camera.main;
            if (cam == null || l == null) return;
            var b = Cutia(l);
            var r = m_Canvas.rect;
            Vector2 La(float fx) => EcranLaCanvas(cam.WorldToScreenPoint(Vazut(new Vector3(b.center.x + fx * b.extents.x * 0.85f, b.min.y + b.size.y * 0.66f, 0f))));
            float w = rt.sizeDelta.x, h = rt.sizeDelta.y, sens = l.aliat ? -1f : 1f;
            float x = La(sens).x + sens * (w * 0.5f + 8f);
            if (x - w * 0.5f < r.xMin + 8f || x + w * 0.5f > r.xMax - 8f) x = La(-sens).x - sens * (w * 0.5f + 8f);
            x = Mathf.Clamp(x, r.xMin + w * 0.5f + 8f, r.xMax - w * 0.5f - 8f);
            float y = Mathf.Clamp(La(0f).y, r.yMin + k_PanouH + h * 0.5f + 8f, r.yMax - h * 0.5f - 8f);
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), rt.sizeDelta, new Vector2(x, y));
        }

        void PunePrognoza()
        {
            if (m_ProgLa != null) PuneLanga(m_Prog, m_ProgLa);
            for (int i = 0; i < m_EticheteLa.Count; i++)
                if (m_ProgLa != null) PuneLanga(m_Etichete[i].rt, m_EticheteLa[i]);
                else PePiept(m_Etichete[i].rt, m_EticheteLa[i]);
        }

        /// <summary>On his own chest: beside him it lay on the one who stands there, and seemed to be his.</summary>
        void PePiept(RectTransform rt, InLupta l)
        {
            var cam = Camera.main;
            if (cam == null || l == null) return;
            var b = Cutia(l);
            var p = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(new Vector3(b.center.x, b.min.y + b.size.y * 0.66f, 0f))));
            var r = m_Canvas.rect;
            float w = rt.sizeDelta.x / 2f + 8f;
            Ui.Pune(rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), rt.sizeDelta, new Vector2(Mathf.Clamp(p.x, r.xMin + w, r.xMax - w), p.y));
        }

        /// <summary>The gold point over the one at turn, bobbing: over his bar (and its statuses) on the high line, over his
        /// head on the low one, whose bar is at his feet.</summary>
        void PuneSemnulRandului()
        {
            var cam = Camera.main;
            var l = m_Curent;
            Bara b = null;
            bool vede = cam != null && l != null && l.Viu && l.gameObject.activeInHierarchy && !m_Sfarsit && !SubPanou(l) && m_BareLuptatori.TryGetValue(l, out b) && b.masurat;
            m_SemnRand.gameObject.SetActive(vede);
            bool laBara = vede && InFataCuiva(l);   // at the left end of his bar, pointing at it
            m_SemnRand.localRotation = Quaternion.Euler(0f, 0f, laBara ? 90f : 0f);
            if (laBara)
            {
                var bj = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(l.transform.position + b.jos)));
                float disc = b.disc != null ? 26f : 0f;   // the number of one of several alike stands there
                Ui.Pune(m_SemnRand, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), m_SemnRand.sizeDelta, bj + new Vector2(Alaturi(l) - k_BaraL * 0.5f - 22f - disc + 4f * Mathf.Sin(Time.unscaledTime * 3f), -9f));
                return;
            }
            if (!vede) return;
            var pos = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(Crestetul(l, b))));
            float peste = PesteCap(l, b) + InaltimeaTablitelor(l);
            Ui.Pune(m_SemnRand, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), m_SemnRand.sizeDelta, pos + new Vector2(0f, peste + 4f * Mathf.Sin(Time.unscaledTime * 3f)));
        }

        // ---------------------------------------------------------------- the numbers at the end of the bars

        void CifreleBarei(Bara b)
        {
            b.cifra = Ui.Umbra(Ui.Text("Viata in cifre", b.root, "", 21f, Crem, TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(tema.font)), 1f);
            b.cifraArmura = Ui.Umbra(Ui.Text("Armura in cifre", b.root, "", 18f, new Color(0.83f, 0.86f, 0.92f), TextAlignmentOptions.MidlineLeft, FonturiActul1.GeorgiaBold(tema.font)), 1f);
            b.cifra.textWrappingMode = b.cifraArmura.textWrappingMode = TextWrappingModes.NoWrap;
            b.scut = Ui.Imagine("Scut", b.root, tema.scutMic);
            b.scut.preserveAspect = true;
            b.scut.raycastTarget = false;
        }

        /// <summary>His health at the bar's end and, if he has any, his armour beside a small shield, with the guard on him
        /// apart, in gold ("4+6": it goes first, and it goes with its rounds); under a third of his health the number is red
        /// and the bar's frame pulses.</summary>
        void ScrieCifrele(Bara b, InLupta l)
        {
            bool putina = l.viata * 3 < l.viataMax;
            b.rama.color = putina ? Color.Lerp(Color.white, k_Putina, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.4f)) : Color.white;
            int garda = l.Suma(Efect.Garda);
            if (b.viataScrisa == l.viata && b.armuraScrisa == l.armura && b.gardaScrisa == garda) return;
            b.viataScrisa = l.viata;
            b.armuraScrisa = l.armura;
            b.gardaScrisa = garda;
            b.cifra.text = l.viata.ToString();
            b.cifra.color = putina ? k_Putina : Crem;
            float w = b.cifra.GetPreferredValues(b.cifra.text).x;
            var dreapta = new Vector2(1f, 0.5f);
            Ui.Pune(b.cifra.rectTransform, dreapta, new Vector2(0f, 0.5f), new Vector2(w + 4f, 26f), new Vector2(6f, 0f));
            bool are = l.Armura > 0;
            b.scut.enabled = b.cifraArmura.enabled = are;
            if (!are) return;
            b.cifraArmura.text = (l.armura > 0 ? l.armura.ToString() : "") + (garda > 0 ? $"<color={k_Galben}>+{garda}</color>" : "");
            float wa = b.cifraArmura.GetPreferredValues(b.cifraArmura.text).x;
            Ui.Pune(b.scut.rectTransform, dreapta, new Vector2(0f, 0.5f), new Vector2(17f, 17f), new Vector2(w + 9f, 0f));
            Ui.Pune(b.cifraArmura.rectTransform, dreapta, new Vector2(0f, 0.5f), new Vector2(wa + 4f, 24f), new Vector2(w + 27f, 0f));
        }

        /// <summary>The statuses with no square of their own, all on one card ("+2" under the mouse).</summary>
        (string, string) RestulStarilor(Bara b)
        {
            InLupta l = null;
            foreach (var kv in m_BareLuptatori) if (kv.Value == b) l = kv.Key;
            var r = new List<string>();
            if (l != null)
            {
                var toate = new List<Stare>();
                Socoteala.InOrdine(l.stari, toate);
                toate.RemoveAll(s => IconitaStare(s.efect) == null);
                for (int i = k_Stari; i < toate.Count; i++)
                {
                    var (titlu, text) = ExplicaStare(toate[i]);
                    r.Add($"{titlu}: {text}");
                }
            }
            return ("Mai are", string.Join("\n", r));
        }
    }
}
