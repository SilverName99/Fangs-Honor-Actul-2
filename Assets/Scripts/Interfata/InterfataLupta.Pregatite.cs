using System.Collections.Generic;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// What the foes have in mind, seen before their turn, while something can still be done about it (proposed by Claude):
    /// for a heavy blow made ready (Zdrobitorul's hammer, the boar's charge), the whole round, a great medallion over his head, red
    /// rings under those who would take it now and, for a charge, its line lit on the ground; over the one the thrower aims
    /// at, a small strip with the axe that would come now and, when a guard or a wall takes it, who does; with the mouse on an
    /// orc, a line to the one he bears a grudge against. What they choose, and why, is on their card
    /// (<see cref="FisaLuptator.regula"/>); the rules themselves are in <see cref="RegulaInamic"/>.
    /// </summary>
    public partial class InterfataLupta
    {
        /// <summary>A strip over the head of the one aimed at.</summary>
        class Tablita
        {
            public RectTransform rt;
            public UnityEngine.UI.Image icon;
            public TextMeshProUGUI text;
            public InLupta peste;
            public int rand;   // how many are under it, over the same head
        }

        /// <summary>Over the head of one with a heavy blow ready.</summary>
        class SemnPregatire
        {
            public RectTransform rt;
            public UnityEngine.UI.Image halou;
            public Stare ce;   // the blow it shows
            public float de;   // since when: it comes with a jump
        }

        /// <summary>The line of a charge, on the ground.</summary>
        class LiniaAprinsa
        {
            public SpriteRenderer halou;
            public readonly SpriteRenderer[] scantei = new SpriteRenderer[5];
        }

        const float k_TablitaH = 28f, k_PregatireD = 48f, k_InelAmenintat = 1.18f;   // that ring: wider than the one at turn's, so both are seen

        readonly List<Tablita> m_Tablite = new List<Tablita>();
        int m_CateTablite;   // how many show now
        RectTransform m_Ranchiuna, m_RanchiunaNume;
        readonly Dictionary<InLupta, SemnPregatire> m_Pregatiri = new Dictionary<InLupta, SemnPregatire>();
        readonly List<InLupta> m_Amenintati = new List<InLupta>();   // who would take the heavy blows now
        readonly Dictionary<InLupta, SpriteRenderer> m_IneleAmenintati = new Dictionary<InLupta, SpriteRenderer>();
        readonly Dictionary<InLupta, SpriteRenderer> m_LuminiAmenintati = new Dictionary<InLupta, SpriteRenderer>();   // the red light inside each ring
        readonly LiniaAprinsa[] m_Linii = new LiniaAprinsa[2];   // the low one, the high one
        readonly bool[] m_Aprinsa = new bool[2];

        // ---------------------------------------------------------------- whom, from the fighters as they are now

        void ActualizeazaPregatite()
        {
            m_CateTablite = 0;
            m_Amenintati.Clear();
            m_Aprinsa[0] = m_Aprinsa[1] = false;
            bool vede = asezare != null && !m_Intunecat && !m_Ascuns && !m_Sfarsit;
            if (vede)
                foreach (var l in asezare.inamiciPusi)
                {
                    if (!l.Viu || !l.gameObject.activeInHierarchy) continue;
                    if (l.Pregatita != null) Anunta(l, l.Pregatita);
                    if (!RegulaInamic.Ocheste(l)) continue;
                    var t = RegulaInamic.Tintit(l, asezare);
                    var topor = RegulaInamic.ToporulLui(l, t);
                    if (t == null || topor == null) continue;
                    var p = ReguliLupta.CinePrimeste(t, asezare);
                    Ocheste(t, "Ochit: " + topor.nume + (p != t ? $" · îl primește <b>{p.Nume}</b>" : ""));
                }
            for (int i = m_CateTablite; i < m_Tablite.Count; i++) m_Tablite[i].rt.gameObject.SetActive(false);
            foreach (var kv in m_Pregatiri) kv.Value.rt.gameObject.SetActive(vede && kv.Key.Viu && kv.Key.Pregatita != null);
            if (asezare != null) IneleleAmenintatilor();
            PunePregatite();
            CarteaDinNou();
        }

        string m_CarteaScrisa;   // how the one under the mouse was when his card was written

        /// <summary>The mouse often rests on somebody while he changes with no strike in between (he raises his hammer, he loses
        /// his turn, his grudge goes to another): his card is then written again. (A strike takes the mouse off him, and he is
        /// looked at anew after it.)</summary>
        void CarteaDinNou()
        {
            var l = m_SubMouse;
            if (l == null || m_Clipire) { m_CarteaScrisa = null; return; }
            string cine = l.GetHashCode() + "|";
            string acum = cine + $"{l.viata} {l.Armura} {(l.ranitDe != null ? l.ranitDe.GetHashCode() : 0)} {(l.ochit != null ? l.ochit.GetHashCode() : 0)} "
                        + string.Join(",", l.stari.ConvertAll(s => $"{s.efect} {s.tarie} {s.runde}"));
            string scrisa = m_CarteaScrisa;
            m_CarteaScrisa = acum;
            if (scrisa != null && scrisa != acum && scrisa.StartsWith(cine, System.StringComparison.Ordinal)) MouseLa(l.Viu ? l : null);   // (not at the first: it has just been written)
        }

        /// <summary>A heavy blow made ready: its sign over him, and whom it would strike now (a guard or a wall takes it for
        /// another here too, as when it falls).</summary>
        void Anunta(InLupta l, Stare p)
        {
            if (!m_Pregatiri.TryGetValue(l, out var m))
            {
                m_Pregatiri[l] = m = new SemnPregatire { rt = Ui.Nou("Lovitura pregatita", m_Bare) };
                m.halou = Ui.Imagine("Halou", m.rt, EfecteLumina.Halou);
                Ui.Umple(m.halou.rectTransform, -26f, -26f);
                m.halou.raycastTarget = false;
                var rama = Ui.Imagine("Rama", m.rt, RamaRotunda);
                Ui.Umple(rama.rectTransform);
                rama.raycastTarget = false;   // the mouse on it is on him (LuptatorLa): his card and, beside each one in a ring, what the blow would do
                var semn = InMedalion(rama.rectTransform, 5f);
                semn.sprite = tema.starePregatit;
                semn.enabled = tema.starePregatit != null;
            }
            if (m.ce != p)
            {
                m.ce = p;
                m.de = Time.unscaledTime;
            }
            if (p.linie >= 0) m_Aprinsa[p.linie] = true;
            foreach (var t in Socoteala.Primitori(p.cu, ReguliLupta.Amenintati(l, asezare), asezare))
                if (!m_Amenintati.Contains(t)) m_Amenintati.Add(t);
        }

        /// <summary>Whether a point of the screen is on the sign of his heavy blow.</summary>
        bool PeSemnulLui(InLupta l, Vector2 ecran) => m_Pregatiri.TryGetValue(l, out var m) && m.rt.gameObject.activeInHierarchy
                                                      && RectTransformUtility.RectangleContainsScreenPoint(m.rt, ecran, m_CamUi);

        /// <summary>The red rings under those who would take a heavy blow, wider than the gold one of the one at turn, with a
        /// red light on the ground inside them: the thin ring alone is lost on a brown road at noon.</summary>
        void IneleleAmenintatilor()
        {
            foreach (var l in asezare.aliatiPusi)
            {
                bool da = m_Amenintati.Contains(l);
                if (!m_IneleAmenintati.TryGetValue(l, out var sr) || sr == null)
                {
                    if (!da) continue;
                    sr = Neluminat(new GameObject("Inel amenintat").AddComponent<SpriteRenderer>());   // "Inel": not a picture of him (InLupta.AlLui)
                    sr.transform.SetParent(l.transform, false);
                    sr.sprite = tema.inelTinta;
                    sr.sortingOrder = -101;   // inside his sorting group, under the other ring
                    m_IneleAmenintati[l] = sr;
                    var lum = Neluminat(new GameObject("Inel amenintat: lumina").AddComponent<SpriteRenderer>());
                    lum.transform.SetParent(sr.transform, false);
                    lum.sprite = EfecteLumina.Halou;
                    lum.sortingOrder = -102;
                    Vector2 ib = sr.sprite.bounds.size, hb = lum.sprite.bounds.size;
                    lum.transform.localPosition = sr.sprite.bounds.center;
                    lum.transform.localScale = new Vector3(ib.x * 1.3f / hb.x, ib.y * 1.7f / hb.y, 1f);
                    m_LuminiAmenintati[l] = lum;
                }
                sr.enabled = m_LuminiAmenintati[l].enabled = da;
                if (!da) continue;
                var b = Cutia(l);
                float k = Mathf.Min(b.size.x * 0.95f, k_InelGol) * k_InelAmenintat / sr.sprite.bounds.size.x;
                sr.transform.position = new Vector3(b.center.x, b.min.y + 0.05f, l.transform.position.z);
                sr.transform.localScale = new Vector3(k / l.transform.lossyScale.x, k / l.transform.lossyScale.y, 1f);
            }
        }

        void Ocheste(InLupta t, string text)
        {
            if (m_CateTablite == m_Tablite.Count)
            {
                var noua = new Tablita { rt = Hartie("Ochit", m_Bare, new Rect(0.12f, 0.45f, 0.5f, 0.07f)) };
                Pergament.Chenar(noua.rt, new Color(0.62f, 0.13f, 0.07f), 2f);   // (what is on the panel's rim under it is of other things)
                noua.icon = Ui.Imagine("Topor", noua.rt, tema.stareOchit);
                noua.icon.enabled = tema.stareOchit != null;
                noua.icon.preserveAspect = true;
                noua.icon.raycastTarget = false;
                Ui.Pune(noua.icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f, 26f), new Vector2(4f, 0f));
                noua.text = Ui.Cerneala(Ui.Text("Text", noua.rt, "", 15f, FonturiActul1.Maro, TextAlignmentOptions.MidlineLeft, FonturiActul1.Georgia(tema.font)));
                noua.text.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Umple(noua.text.rectTransform);
                noua.text.rectTransform.offsetMin = new Vector2(33f, 0f);
                m_Tablite.Add(noua);
            }
            var tb = m_Tablite[m_CateTablite++];
            tb.peste = t;
            tb.rand = 0;
            for (int i = 0; i < m_CateTablite - 1; i++) if (m_Tablite[i].peste == t) tb.rand++;
            tb.text.text = text;
            tb.rt.sizeDelta = new Vector2(tb.text.GetPreferredValues(text).x + 43f, k_TablitaH);
            tb.rt.gameObject.SetActive(true);
        }

        // ---------------------------------------------------------------- where, as they breathe and move

        // He stands right before another one of his side: what is put over his head would lie on that one's chest, and seem to be his.
        bool InFataCuiva(InLupta l) => AsezareLupta.Loc(l.loc).linie == 0 && (l.aliat ? asezare.aliatiPusi : asezare.inamiciPusi).Exists(x => x.Viu && x.loc == l.loc + 1);

        void PunePregatite()
        {
            var cam = Camera.main;
            if (cam == null) return;
            for (int i = 0; i < m_CateTablite; i++)
            {
                var tb = m_Tablite[i];
                bool are = m_BareLuptatori.TryGetValue(tb.peste, out var b) && b.masurat;
                tb.rt.gameObject.SetActive(are);
                if (are && tb.rand == 0 && InFataCuiva(tb.peste))
                {
                    // at his feet, under his bar; in a window wider than 16:9 the panel leaves no room there: on his shins, over his
                    // states and his ring (judged from where he stands, not from where he is seen: the camera's turn must not send it up
                    // and down)
                    var jos = tb.peste.transform.position + b.jos;
                    var picioare = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(jos))) + new Vector2(Alaturi(tb.peste), 0f);
                    float sub = k_BaraL / k_BaraAspect + 3f;
                    bool incape = EcranLaCanvas(cam.WorldToScreenPoint(jos)).y - sub - k_TablitaH > m_Canvas.rect.yMin + k_PanouH - 6f;
                    if (incape) picioare.x = Mathf.Max(picioare.x, m_Canvas.rect.xMin + k_SteagL + 4f + tb.rt.sizeDelta.x * 0.5f);   // the last place's: clear of the panel's banner
                    Ui.Pune(tb.rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, incape ? 1f : 0f), tb.rt.sizeDelta,
                            picioare + new Vector2(0f, incape ? -sub : k_StareL + 8f));
                    continue;
                }
                if (!are) continue;
                var pos = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(Crestetul(tb.peste, b))));
                Ui.Pune(tb.rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), tb.rt.sizeDelta, pos + new Vector2(0f, PesteCap(tb.peste, b) + tb.rand * (k_TablitaH + 3f)));
            }
            float t = Time.unscaledTime;
            foreach (var kv in m_Pregatiri)
            {
                if (!kv.Value.rt.gameObject.activeSelf || !m_BareLuptatori.TryGetValue(kv.Key, out var b) || !b.masurat) continue;
                var pos = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(Crestetul(kv.Key, b))));
                Ui.Pune(kv.Value.rt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(k_PregatireD, k_PregatireD), pos + new Vector2(0f, PesteCap(kv.Key, b)));
                if (InFataCuiva(kv.Key))   // (Zdrobitorul in the palisade) at his feet, over the end of his bar
                    kv.Value.rt.anchoredPosition = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(kv.Key.transform.position + b.jos))) + new Vector2((k_BaraL - k_PregatireD) * 0.5f + Alaturi(kv.Key), 4f);
                float u = Mathf.Clamp01((t - kv.Value.de) / 0.3f);
                kv.Value.rt.localScale = Vector3.one * Mathf.Lerp(1.8f, 1f, Mathf.SmoothStep(0f, 1f, u));
                kv.Value.halou.color = new Color(1f, 0.26f, 0.1f, 0.55f + 0.2f * Mathf.Sin(t * 3.4f));
            }
            foreach (var l in m_Amenintati)
            {
                if (!m_IneleAmenintati.TryGetValue(l, out var inel) || inel == null) continue;
                inel.color = new Color(1f, 1f, 1f, 0.8f + 0.2f * Mathf.Sin(t * 3.4f));
                m_LuminiAmenintati[l].color = new Color(0.92f, 0.16f, 0.06f, 0.6f + 0.12f * Mathf.Sin(t * 3.4f));
            }
            for (int linie = 0; linie < 2; linie++) PuneLinia(linie, t);
            PuneRanchiuna(cam);
        }

        /// <summary>The line a charge is aimed at, on the ground, under all the fighters: a low red glow from the front place of
        /// the foes' side to past our last one, with sparks running along it the way he will.</summary>
        void PuneLinia(int linie, float t)
        {
            var a = m_Linii[linie];
            bool da = m_Aprinsa[linie];
            if (a == null)
            {
                if (!da) return;
                var ef = EfecteLumina.Toate;
                var sg = asezare.aliatiPusi[0].GetComponent<UnityEngine.Rendering.SortingGroup>();
                SpriteRenderer Nou(string nume, Sprite s, Material m, int ordine)
                {
                    var sr = new GameObject(nume).AddComponent<SpriteRenderer>();
                    sr.sprite = s;
                    if (m != null) sr.sharedMaterial = m;
                    if (sg != null) sr.sortingLayerID = sg.sortingLayerID;
                    sr.sortingOrder = ordine;
                    return sr;
                }
                m_Linii[linie] = a = new LiniaAprinsa { halou = Nou("Linia navalei", EfecteLumina.Halou, ef != null ? ef.neluminat : null, -3) };
                for (int i = 0; i < a.scantei.Length; i++) a.scantei[i] = Nou("Linia navalei: scanteie", EfecteLumina.Scanteie, ef != null ? ef.lumina : null, -2);
            }
            a.halou.enabled = da;
            foreach (var s in a.scantei) s.enabled = da;
            if (!da) return;
            Vector3 La(int loc, float mai)
            {
                var p = asezare.Locul(true, loc);
                return Vazut(new Vector3(p.x + mai, p.y + 0.05f, 0f));   // follows the camera's turn
            }
            Vector3 de = La(linie, 4.6f), pana = La(linie + 4, -2f), d = pana - de;   // our front places are the ones nearer to the middle
            var hb = EfecteLumina.Halou.bounds.size;
            a.halou.transform.SetPositionAndRotation((de + pana) * 0.5f, Quaternion.Euler(0f, 0f, Mathf.Atan2(-d.y, -d.x) * Mathf.Rad2Deg));
            a.halou.transform.localScale = new Vector3(d.magnitude * 1.3f / hb.x, 1.1f / hb.y, 1f);
            a.halou.color = new Color(0.92f, 0.16f, 0.06f, 0.62f + 0.12f * Mathf.Sin(t * 3.4f));
            var sb = EfecteLumina.Scanteie.bounds.size;
            for (int i = 0; i < a.scantei.Length; i++)
            {
                float u = Mathf.Repeat(t * 0.5f + i / (float)a.scantei.Length, 1f);
                a.scantei[i].transform.position = Vector3.Lerp(de, pana, u);
                a.scantei[i].transform.localScale = new Vector3(2.8f / sb.x, 0.55f / sb.y, 1f);
                a.scantei[i].color = new Color(1f, 0.62f, 0.3f, 0.95f * Mathf.Sin(u * Mathf.PI));
            }
        }

        /// <summary>How high over his head it is free: over his bar and what is on it on the high line; on the low one his bar is
        /// at his feet.</summary>
        static float PesteCap(InLupta l, Bara b)
        {
            float peste = AsezareLupta.Loc(l.loc).linie == 1 ? k_BaraL / k_BaraAspect + (b.ce[0] != null ? k_StareL + 5f : 0f) + 12f : 6f;
            return l.Are(Efect.Vanat) || l.Are(Efect.Orbit) ? Mathf.Max(peste, 96f) : peste;   // over the sign that floats there
        }

        /// <summary>How much of it the strips over him, or the sign of his heavy blow, take.</summary>
        float InaltimeaTablitelor(InLupta l)
        {
            float h = l.Pregatita != null && !InFataCuiva(l) ? k_PregatireD + 6f : 0f;
            for (int i = 0; i < m_CateTablite; i++) if (m_Tablite[i].peste == l) h += k_TablitaH + 3f;
            return h;
        }

        /// <summary>From the orc under the mouse to the one he will go for: who wounded him last.</summary>
        void PuneRanchiuna(Camera cam)
        {
            var l = m_SubMouse;
            // (not while he is aimed at: the blow turns him against whoever gives it)
            var t = l != null && l.Viu && !m_Intunecat && !m_Ascuns && !m_Sfarsit && asezare != null && (m_Aleasa == null || m_Muta) ? RegulaInamic.Ranchiuna(l, asezare) : null;
            if (m_Ranchiuna != null) m_Ranchiuna.gameObject.SetActive(t != null);
            if (m_RanchiunaNume != null) m_RanchiunaNume.gameObject.SetActive(t != null);
            if (t == null) return;
            if (m_Ranchiuna == null)
            {
                var rosu = new Color(0.75f, 0.17f, 0.1f, 0.92f);
                m_Ranchiuna = Ui.Nou("Ranchiuna", m_Bare);
                var linie = Ui.Imagine("Linie", m_Ranchiuna, null, rosu);
                linie.raycastTarget = false;
                Ui.Umple(linie.rectTransform);
                linie.rectTransform.offsetMax = new Vector2(-10f, 0f);
                var varf = Ui.Imagine("Varf", m_Ranchiuna, Varf, rosu);
                varf.raycastTarget = false;
                Ui.Pune(varf.rectTransform, new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22f, 20f), new Vector2(-10f, 0f));
                varf.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                m_RanchiunaNume = Hartie("Ranchiuna: numele", m_Bare, new Rect(0.12f, 0.45f, 0.5f, 0.07f));
                var nume = Ui.Cerneala(Ui.Text("Text", m_RanchiunaNume, "Ranchiună", 16f, FonturiActul1.Maro, TextAlignmentOptions.Center, FonturiActul1.Georgia(tema.font)));
                nume.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Umple(nume.rectTransform);
                m_RanchiunaNume.sizeDelta = new Vector2(nume.GetPreferredValues(nume.text).x + 24f, k_TablitaH);
            }
            Vector2 Piept(InLupta x)
            {
                var b = Cutia(x);
                return EcranLaCanvas(cam.WorldToScreenPoint(Vazut(new Vector3(b.center.x, b.min.y + b.size.y * 0.58f, 0f))));
            }
            Vector2 de = Piept(l), la = Piept(t), sens = (la - de).normalized;
            de += sens * 60f;
            la -= sens * 55f;
            Ui.Pune(m_Ranchiuna, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), new Vector2(Mathf.Max(30f, (la - de).magnitude), 3f), de);
            m_Ranchiuna.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(sens.y, sens.x) * Mathf.Rad2Deg);
            Ui.Pune(m_RanchiunaNume, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), m_RanchiunaNume.sizeDelta, (de + la) * 0.5f);
        }

        // ---------------------------------------------------------------- his card

        /// <summary>What a foe's card says: what he is, the rule he chooses by, his numbers, and whom he has in mind.</summary>
        string FisaInamicului(InLupta l)
        {
            var r = new List<string>();
            // (the rule says what he is by what he does; what he looks like is seen. Before the fight, a single kind has it whole on
            // the sheet at the right)
            bool peFoaie = m_Aseaza && asezare.inamiciPusi.TrueForAll(x => x.fisa == null || l.fisa != null && x.fisa.nume == l.fisa.nume);
            if (l.fisa != null && !string.IsNullOrEmpty(l.fisa.descriere) && string.IsNullOrEmpty(l.fisa.regula)) r.Add(Ui.Legat(l.fisa.descriere));
            if (l.fisa != null && !string.IsNullOrEmpty(l.fisa.regula) && !peFoaie) r.Add($"<color={k_Galben}>{Ui.Legat(l.fisa.regula)}</color>");
            r.Add((l.DePaie ? "" : $"Daune {l.DauneMin}–{l.DauneMax} · Critic {l.Critic}% · ") + $"Viteză {l.VitezaAcum} · Eschivă {l.Eschiva}");
            var t = RegulaInamic.Ranchiuna(l, asezare);
            if (t != null) r.Add($"<color={k_Rosu}>Ranchiună: {t.Nume}</color>");
            if (RegulaInamic.Ocheste(l) && (t = RegulaInamic.Tintit(l, asezare)) != null) r.Add($"<color={k_Rosu}>Ochit: {t.Nume}</color>");
            if (l.Pregatita != null)
                r.Add($"<color={k_Rosu}>{NumeStare(Efect.Pregatit)}: {l.Pregatita.cu.nume}</color>\n<color={k_Gri}>"
                      + (l.Are(Efect.Dezmeticire) ? "Acum nu prind nici Amețeala, nici Orbirea" : "Amețeala o amână · Orbirea o strică") + "</color>");
            var pazit = RegulaInamic.Pazit(l, asezare);
            if (pazit != null) r.Add($"<color={k_Otel}>Pavăza: îl păzește pe {pazit.Nume}</color>\n<color={k_Gri}>Amețeala și Orbirea o opresc</color>");
            var urmeaza = Urmeaza(l);
            if (urmeaza != null) r.Add(urmeaza);
            return string.Join("\n", r);
        }
    }
}
