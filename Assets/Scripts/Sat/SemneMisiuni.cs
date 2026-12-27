using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Act 1's signs over whoever has something for the player, worked out from the talks' own data, so they never tell
    /// another story than the talks: a gold "!" at the main mission's step of now and at whoever has a mission to give,
    /// a gold "?" where a mission in progress can go on now, a grey "?" at whoever gave one and waits for news. On the
    /// maps and in the zones the sign stands on the building, the door or the path that leads there, only if they will
    /// still be there when one arrives. One sign for a place, the weightiest. Drawn over the picture and under the
    /// interface; nothing to click. They hide while one talks and under an open window.
    /// </summary>
    public class SemneMisiuni : MonoBehaviour
    {
        /// <summary>What a sign says, from the lightest to the weightiest (as in Act 1: hand in &gt; new &gt; in progress).</summary>
        public enum Semn { Nimic, Asteapta, Nou, Merge }

        class Afisat
        {
            public RectTransform rt;
            public Image halo;
            public TextMeshProUGUI text;
            public Vector2 px;      // where its foot stands, in the picture's pixels
            public Semn semn;
        }

        const float k_Pas = 0.25f;           // how often they are worked out again, in seconds
        const float k_Marime = 84f;
        const float k_SusMin = 178f;         // the picture's pixels: a sign on a tall building stays under the place's name

        const float k_StangaMin = 530f, k_DreaptaMin = 290f;   // the same under the pinned note, and under the clock
        const float k_Placa = 23f;           // half the height of a way's plate ("Spre pădure")

        static Color Aur => new Color(1f, 207f / 255f, 74f / 255f);
        static Color Gri => new Color(201f / 255f, 201f / 255f, 201f / 255f);

        RectTransform m_Panza;
        Forme m_Forme;
        CanvasGroup m_Grup;
        InterfataSat m_Ui;
        readonly List<Afisat> m_Semne = new List<Afisat>();
        readonly Dictionary<VedereSat, TintaSat[]> m_Tinte = new Dictionary<VedereSat, TintaSat[]>();
        VedereSat m_Vedere;
        float m_Pana;

        public static SemneMisiuni Creeaza(InterfataSat ui, RectTransform panza)
        {
            var rt = Ui.Nou("Semnele misiunilor", panza);
            rt.SetSiblingIndex(0);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(1920f, 1080f);
            var s = rt.gameObject.AddComponent<SemneMisiuni>();
            s.m_Ui = ui;
            s.m_Panza = panza;
            s.m_Forme = new Forme();
            s.m_Grup = rt.gameObject.AddComponent<CanvasGroup>();
            s.m_Grup.blocksRaycasts = false;
            s.m_Grup.interactable = false;
            return s;
        }

        // ---------------------------------------------------------------- what someone has for the player

        /// <summary>The sign of someone (or of a place with a talk) now, wherever they are.</summary>
        public static Semn Al(string cine)
        {
            var p = PovesteaSat.Instanta;
            if (p == null || string.IsNullOrEmpty(cine) || cine.StartsWith("@")) return Semn.Nimic;
            var s = Semn.Nimic;
            void Mai(Semn x) { if (x > s) s = x; }

            // the main mission's step of now: the same one the book and the pinned note show
            if (Misiunile.DrumulDuceLa(cine)) Mai(Semn.Nou);

            // a side mission's step of now, with him at this hour; or one he would begin (the talk that would open)
            if (Misiunile.DuceLa(cine)) Mai(Semn.Merge);
            var st = p.starturi.FirstOrDefault(x => x.cine == cine && Povestea.Indeplinite(x.cere));
            if (st != null && st.ramuri.Any(r => IncepeMisiune(p.RamuraCu(r)) || r is "dar_tarc" or "dar_grajd")) Mai(Semn.Nou);   // (a journey from before the gift's scenes has the animals, not yet these two talks)

            // the choices of someone's menu that carry a sign of their own (Surse/Baum/dialoguri.txt)
            foreach (var m in p.meniuri)
                if (m.cine == cine && !string.IsNullOrEmpty(m.semn) && Povestea.Indeplinite(m.cere))
                    Mai(m.semn == "gata" ? Semn.Merge : m.semn == "nou" ? Semn.Nou : Semn.Asteapta);

            // the talk that would open now: a mission to take, or a step of one in progress to do here
            var d = p.discutii.FirstOrDefault(x => x.cine == cine && Povestea.Indeplinite(x.cere));
            if (d != null)
                foreach (var o in d.optiuni)
                {
                    if (!Calatoria.Vizibila(o)) continue;
                    if (Efecte(o, "misiune").Any(m => !Povestea.Are("misiune:" + m))) Mai(Semn.Nou);
                    if (Efecte(o, "semn").Any(PasNefacut)) Mai(Semn.Merge);
                }

            // whoever a mission in progress ends with waits for news
            if (s == Semn.Nimic)
                foreach (var m in Misiunile.Toate)
                {
                    if (!Povestea.Are("misiune:" + m.id) || m.pasi.Count == 0) continue;
                    var ultimul = m.pasi[m.pasi.Count - 1];
                    if (Povestea.Toate(ultimul.semne)) continue;
                    var cer = Lista(ultimul.semne);
                    if (p.discutii.Any(x => x.cine == cine && x.optiuni.Any(o => Efecte(o, "semn").Any(cer.Contains)))) Mai(Semn.Asteapta);
                }
            return s;
        }

        // a branch with misiune= of one not begun yet, on a line or on a choice
        static bool IncepeMisiune(PovesteaSat.Ramura r)
        {
            if (r == null) return false;
            foreach (var ef in r.replici.Select(x => x.efecte).Concat(r.alegeri.Select(x => x.efecte)))
                if (!string.IsNullOrEmpty(ef))
                    foreach (var b in ef.Split(';'))
                        if (b.Trim().StartsWith("misiune=") && !Povestea.Are("misiune:" + b.Trim().Substring(8).Trim())) return true;
            return false;
        }

        static List<string> Lista(string s) =>
            string.IsNullOrEmpty(s) ? new List<string>() : s.Split(',').Select(x => x.Trim()).Where(x => x != "").ToList();

        static IEnumerable<string> Efecte(Calatoria.Optiune o, string cheie)
        {
            if (string.IsNullOrEmpty(o.efecte)) yield break;
            foreach (var b in o.efecte.Split(';'))
            {
                int eq = b.IndexOf('=');
                if (eq > 0 && b.Substring(0, eq).Trim() == cheie)
                    foreach (var v in Lista(b.Substring(eq + 1))) yield return v;
            }
        }

        // a sign still missing from a step of a mission in progress
        static bool PasNefacut(string semn) => !Povestea.Are(semn) && Misiunile.Toate.Any(m =>
            Povestea.Are("misiune:" + m.id) && m.pasi.Any(p => Lista(p.semne).Contains(semn)));

        // ---------------------------------------------------------------- where it stands

        TintaSat[] Tinte(VedereSat v)
        {
            if (!m_Tinte.TryGetValue(v, out var t)) m_Tinte[v] = t = v.GetComponentsInChildren<TintaSat>(true);
            return t;
        }

        /// <summary>The weightiest sign of what a place of the current view leads to or holds.</summary>
        public Semn SemnulLui(TintaSat t, float ora)
        {
            var nav = SatNavigare.Instanta;
            if (string.IsNullOrEmpty(t.vedere))
            {
                var om = t.GetComponent<PersonajSat>();
                return om != null && !om.AiciLa(ora) ? Semn.Nimic : Al(t.discutie);
            }
            var spre = nav.Gaseste(t.vedere);
            // the way back (Marginea satului has one to the village's map) tells nothing
            for (var x = nav.Curenta; x != null; x = string.IsNullOrEmpty(x.parinte) ? null : nav.Gaseste(x.parinte))
                if (x == spre) return Semn.Nimic;
            return SemnulVederii(t, spre, ora, 0);
        }

        // a view behind a door, with all the ones further in; the way to each takes its minutes
        Semn SemnulVederii(TintaSat usa, VedereSat v, float ora, int adanc)
        {
            if (v == null || adanc > 5) return Semn.Nimic;
            if (ProgramSat.Al != null && usa.blocaje.Any(b => ProgramSat.Al.Este(b.loc, b.cand, ora))) return Semn.Nimic;
            float acolo = Mathf.Repeat(ora + v.minute / 60f, 24f);
            var s = Semn.Nimic;
            foreach (var t in Tinte(v))
            {
                Semn x;
                if (string.IsNullOrEmpty(t.vedere))
                {
                    var om = t.GetComponent<PersonajSat>();
                    x = om != null && !om.AiciLa(acolo) ? Semn.Nimic : Al(t.discutie);
                }
                else
                {
                    var spre = SatNavigare.Instanta.Gaseste(t.vedere);
                    x = spre != null && spre.parinte == v.id ? SemnulVederii(t, spre, acolo, adanc + 1) : Semn.Nimic;
                }
                if (x > s) s = x;
            }
            return s;
        }

        void Actualizeaza(VedereSat v)
        {
            int k = 0;
            // (not on the big maps: there the pinned note and the places' cards say where to)
            if (v.id != "aldenor" && v.GetComponent<HartaSectorului>() == null)
                foreach (var t in Tinte(v))
                {
                    if (!t.isActiveAndEnabled) continue;
                    var s = SemnulLui(t, TimpSat.Ora);
                    if (s == Semn.Nimic) continue;
                    var b = t.Margini;
                    // over a head or a building; a place without a picture of its own (a path, the forest's edge) holds
                    // it in its middle
                    bool contur = !string.IsNullOrEmpty(t.vedere) && t.GetComponentInChildren<PolygonCollider2D>() != null && t.vizibila;
                    float wy = contur ? b.center.y : b.max.y;
                    if (!string.IsNullOrEmpty(t.eticheta))
                    {
                        // a way with its name on a plate: the sign stands at the plate's right
                        Pune(k++, new Vector2(t.etichetaLa.x + t.EtichetaLatime * 0.5f + 28f, t.etichetaLa.y + k_Marime * 0.5f), s);
                        continue;
                    }
                    var px = new Vector2((b.center.x + 9.6f) * 100f, (5.4f - wy) * 100f);
                    if (contur) px.y += k_Marime * 0.5f;
                    // a building on the map holds it on its roof: above it, where the houses stand close, it would seem to belong to
                    // the yard behind (the inn at Rast, before the messengers' house)
                    else if (!string.IsNullOrEmpty(t.vedere)) px.y += k_Marime * 0.5f;
                    // clear of the interface: the name at the top, the group's plates and the pinned note, the clock
                    px.y = Mathf.Max(px.y, px.x < 340f ? k_StangaMin : px.x > 1230f ? k_DreaptaMin : k_SusMin);
                    px.x = Mathf.Clamp(px.x, 40f, 1880f);
                    if (px.x >= 340f && px.x < 415f && px.y < 300f) px.x = 415f;   // beside the rations' plate, not on its end
                    // under the plate of a way behind the building, not over its name (the tavern, before "Spre pădure")
                    foreach (var p in Tinte(v))
                        if (p.EtichetaLatime > 0f && p.isActiveAndEnabled && Mathf.Abs(px.x - p.etichetaLa.x) < p.EtichetaLatime * 0.5f + 22f
                            && px.y - 86f < p.etichetaLa.y + k_Placa && px.y - 16f > p.etichetaLa.y - k_Placa)
                            px.y = p.etichetaLa.y + k_Placa + 88f;
                    Pune(k++, px, s);
                }
            for (int i = k; i < m_Semne.Count; i++) m_Semne[i].rt.gameObject.SetActive(false);
        }

        void Pune(int i, Vector2 px, Semn s)
        {
            if (i >= m_Semne.Count)
            {
                var a = new Afisat { rt = Ui.Nou("Semn", transform) };
                Ui.Pune(a.rt, Vector2.up, new Vector2(0.5f, 0f), new Vector2(80f, k_Marime * 1.1f), Vector2.zero);
                a.halo = Ui.Imagine("Halo", a.rt, m_Forme.pata);
                a.halo.raycastTarget = false;
                Ui.Pune(a.halo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(56f, 108f), Vector2.zero);
                a.text = Ui.Umbra(Ui.Text("Text", a.rt, "", k_Marime, Aur, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(m_Ui.tema != null ? m_Ui.tema.FontTitlu : null)));
                a.text.textWrappingMode = TextWrappingModes.NoWrap;
                a.text.overflowMode = TextOverflowModes.Overflow;
                Ui.Umple(a.text.rectTransform);
                m_Semne.Add(a);
            }
            var x = m_Semne[i];
            x.px = px;
            x.semn = s;
            x.text.text = s == Semn.Nou ? "!" : "?";
            x.text.color = s == Semn.Asteapta ? Gri : Aur;
            x.halo.color = s == Semn.Asteapta ? new Color(0f, 0f, 0f, 0.35f) : new Color(1f, 190f / 255f, 60f / 255f, 0.22f);
            x.halo.rectTransform.sizeDelta = new Vector2(s == Semn.Nou ? 56f : 84f, 108f);   // close round the letter, as in Act 1
            x.rt.gameObject.SetActive(true);
        }

        /// <summary>Tests: the signs in sight ("! 960,178").</summary>
        public string Lista() => m_Grup.alpha < 0.5f ? "hidden" : string.Join("; ", m_Semne.Where(s => s.rt.gameObject.activeSelf)
            .Select(s => $"{s.semn} {s.px.x:0},{s.px.y:0}"));

        // ---------------------------------------------------------------- shown, hidden, floating

        /// <summary>Lays a 1920×1080 layer of the canvas (anchored in its middle, its pivot at the top left) over the
        /// picture, so that its places are the picture's pixels: the camera shows the whole picture.</summary>
        public static void PesteImagine(RectTransform rt, RectTransform panza, Camera cam)
        {
            var a = cam.WorldToScreenPoint(new Vector3(-9.6f, 5.4f, 0f));
            var b = cam.WorldToScreenPoint(new Vector3(9.6f, -5.4f, 0f));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(panza, a, null, out var la);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(panza, b, null, out var lb);
            float k = (lb.x - la.x) / 1920f;
            rt.anchoredPosition = la;
            rt.localScale = new Vector3(k, k, 1f);
        }

        void LateUpdate()
        {
            var nav = SatNavigare.Instanta;
            var v = nav != null ? nav.Curenta : null;
            bool arata = v != null && nav.cam != null && PovesteaSat.Instanta != null && !m_Ui.HudAscuns
                         && !PanouEveniment.Deschis && !TaberaNoptii.Deschisa && !PovesteaSat.Deschisa && !m_Ui.SePriveste;
            m_Grup.alpha = arata ? 1f : 0f;
            if (!arata)
            {
                m_Pana = 0f;
                return;
            }
            m_Pana -= Time.unscaledDeltaTime;
            if (v != m_Vedere || m_Pana <= 0f)
            {
                m_Vedere = v;
                m_Pana = k_Pas;
                Actualizeaza(v);
            }
            PesteImagine((RectTransform)transform, m_Panza, nav.cam);
            // they float a little (Act 1: 10 px, 1.8 s)
            float sus = 5f - 5f * Mathf.Cos(Time.unscaledTime * 2f * Mathf.PI / 1.8f);
            foreach (var s in m_Semne)
                if (s.rt.gameObject.activeSelf) s.rt.anchoredPosition = new Vector2(s.px.x, -s.px.y + sus);
        }
    }
}
