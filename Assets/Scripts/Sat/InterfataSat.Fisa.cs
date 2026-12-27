using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The card under the mouse, on Act 1's parchment. Of a place it tells how long the way takes and when one gets there, whose
    /// faces are there, what each does, until when and what he has to give, or why the door is shut; of someone or of a
    /// thing, who he is, until when he is here and what the click does. It stands beside what it speaks of, never over it.
    /// </summary>
    public partial class InterfataSat
    {
        const float k_FisaLat = 372f, k_FisaX = 26f, k_FisaY = 20f;   // its widest; the paper round what is written

        RectTransform m_FisaCorp;   // the rows of a place's card, made anew for each
        TintaSat m_FisaTinta;       // what the card stands beside (null: beside the mouse)
        RectTransform m_FisaPiesa;  // the interface's plate it stands under (the clock, the convoy)
        readonly List<TintaSat> m_FisaVecini = new List<TintaSat>();   // the others one can speak with there: not over them either

        void FaFisa()
        {
            var f = Pergament.Foaie("Fisa", m_Canvas, 2.6f);
            f.raycastTarget = false;
            m_Fisa = f.rectTransform;
            m_FisaGrup = f.gameObject.AddComponent<CanvasGroup>();
            m_FisaGrup.blocksRaycasts = false;
            m_FisaGrup.alpha = 0f;
            Ui.Pune(m_Fisa, Vector2.zero, new Vector2(0f, 1f), new Vector2(280f, 100f), Vector2.zero);
            m_FisaTitlu = Pergament.Scrie(m_Fisa, tema, "Titlu", "", 24f, Pergament.Maro, Pergament.Litera.Groasa, k_FisaX, k_FisaY, 100f, 30f);
            m_FisaText = Pergament.Scrie(m_Fisa, tema, "Text", "", 17f, Pergament.Maro, Pergament.Litera.Dreapta, k_FisaX, k_FisaY, 100f, 30f);
            m_FisaText.lineSpacing = -4f;
        }

        // the plain card: a title and a text, as large as they ask
        void ScrieFisa(string titlu, string text)
        {
            m_FisaTinta = null;
            m_FisaPiesa = null;
            if (m_FisaCorp != null)
            {
                m_FisaCorp.gameObject.SetActive(false);   // (it goes only at the end of the frame)
                Destroy(m_FisaCorp.gameObject);
            }
            m_FisaCorp = null;
            text = Pergament.Legat(Cerneala(text));
            m_FisaTitlu.text = titlu;
            m_FisaText.text = text;
            const float lat = k_FisaLat - 2f * k_FisaX, litera = 24f;
            // a title a little too long for one row is set smaller, not broken in two ("Miercuri, 17 / Brumărel 1112")
            m_FisaTitlu.fontSize = litera;
            float rand = m_FisaTitlu.GetPreferredValues(titlu, 2000f, 200f).x;
            if (rand > lat && rand * 20f < lat * litera) m_FisaTitlu.fontSize = litera * (lat - 2f) / rand;
            var mt = m_FisaTitlu.GetPreferredValues(titlu, lat, 200f);
            var mx = string.IsNullOrEmpty(text) ? Vector2.zero : m_FisaText.GetPreferredValues(text, lat, 600f);
            float w = Mathf.Clamp(Mathf.Max(mt.x, mx.x) + 4f, 110f, lat);
            m_FisaTitlu.rectTransform.sizeDelta = new Vector2(w, mt.y + 4f);
            m_FisaText.rectTransform.sizeDelta = new Vector2(w, mx.y + 4f);
            m_FisaText.rectTransform.anchoredPosition = new Vector2(k_FisaX, -k_FisaY - mt.y - 5f);
            m_Fisa.sizeDelta = new Vector2(w + 2f * k_FisaX, 2f * k_FisaY + mt.y + (mx.y > 0f ? 5f + mx.y : 0f));
        }

        // the inks that others put in their texts were picked for a dark card: on parchment the pale ones are made darker,
        // until they can be read, in their own colour
        static string Cerneala(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf("<color=#") < 0) return s ?? "";
            return Regex.Replace(s, "<color=#([0-9a-fA-F]{6})(?:[0-9a-fA-F]{2})?>", m =>
            {
                ColorUtility.TryParseHtmlString("#" + m.Groups[1].Value, out var c);
                float l = 0.2126f * c.linear.r + 0.7152f * c.linear.g + 0.0722f * c.linear.b;
                if (l <= 0.11f) return m.Value;
                Color.RGBToHSV(c, out _, out float sat, out _);
                if (sat < 0.35f) return $"<color=#{Pergament.Hex(Pergament.MaroStins)}>";   // a pale grey: the thinner ink
                var d = (c.linear * (0.09f / l)).gamma;
                return $"<color=#{Pergament.Hex(d)}>";
            });
        }

        // ---------------------------------------------------------------- a place, someone, a thing

        class Randuri
        {
            public RectTransform corp;
            public TemaInterfata tema;
            public float y, w;   // how far down it has got; how wide it asked to be

            public TextMeshProUGUI Scrie(string text, float marime, Color c, Pergament.Litera fel, float x = 0f, float spatiu = 0f)
            {
                y += spatiu;
                var t = Pergament.Scrie(corp, tema, "Rand", text, marime, c, fel, x, y, 10f, 10f);
                t.lineSpacing = -4f;
                float lat = k_FisaLat - 2f * k_FisaX - x;
                var m = t.GetPreferredValues(text, lat, 600f);
                t.rectTransform.sizeDelta = new Vector2(Mathf.Min(m.x, lat) + 3f, m.y + 3f);
                y += m.y;
                w = Mathf.Max(w, x + Mathf.Min(m.x, lat) + 3f);
                return t;
            }

            // a small painted sign at the beginning of a row
            public void Semn(Sprite s, float yRand, float x, float d = 19f)
            {
                if (s == null) return;
                var im = Ui.Imagine("Semn", corp, s);
                im.preserveAspect = true;
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(d, d), new Vector2(x, -yRand - 1f));
            }

            // a row that begins with a sign
            public void CuSemn(Sprite s, string text, float x, Color c, float spatiu)
            {
                y += spatiu;
                float yr = y;
                Scrie(text, 16.5f, c, Pergament.Litera.Dreapta, x + (s != null ? 25f : 0f));
                Semn(s, yr, x);
            }

            public void Linie()
            {
                y += 7f;
                var l = Pergament.Linie(corp, 0f, y, 10f, 1.5f, 0.45f);
                l.color = new Color(Pergament.Aur.r, Pergament.Aur.g, Pergament.Aur.b, 0.75f);
                l.name = "LinieLata";
                y += 8f;
            }
        }

        void FisaTintei(TintaSat t)
        {
            m_FisaText.text = "";
            m_FisaCorp = Ui.Nou("Randurile", m_Fisa);
            var r = new Randuri { corp = m_FisaCorp, tema = tema, w = m_FisaTitlu.rectTransform.sizeDelta.x, y = m_FisaTitlu.rectTransform.sizeDelta.y - 2f };
            Ui.Pune(m_FisaCorp, Vector2.up, Vector2.up, new Vector2(10f, 10f), new Vector2(k_FisaX, -k_FisaY));
            if (string.IsNullOrEmpty(t.vedere)) FisaCuiva(t, r);
            else FisaUnuiLoc(t, r);
            float w = Mathf.Max(r.w, 180f);
            foreach (Transform c in m_FisaCorp)
                if (c.name == "LinieLata") ((RectTransform)c).sizeDelta = new Vector2(w, 1.5f);
            m_Fisa.sizeDelta = new Vector2(w + 2f * k_FisaX, r.y + 2f * k_FisaY);
            m_FisaTinta = t;
            m_FisaVecini.Clear();
            var v = SatNavigare.Instanta != null ? SatNavigare.Instanta.Curenta : null;
            if (v == null) return;
            foreach (var x in v.GetComponentsInChildren<TintaSat>())
            {
                var p = x.GetComponent<PersonajSat>();
                if (x != t && p != null && p.Aici) m_FisaVecini.Add(x);
            }
        }

        static string Un(string clic) => $"Un clic: {clic}.";

        void FisaUnuiLoc(TintaSat t, Randuri r)
        {
            float ora = CineEUnde.Acum;
            var v = CineEUnde.Vedere(t);
            string blocat = t.blocat?.Invoke();
            if (v == null || blocat != null)
            {
                r.Linie();
                foreach (var s in CineEUnde.Randuri(t, ora, new List<CineEUnde.Om>())) r.Scrie(Pergament.Legat(s), 17f, Pergament.Maro, Pergament.Litera.Dreapta);
                r.Scrie(Pergament.Legat(blocat ?? "Până acolo e cale lungă."), 16.5f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 3f);
                return;
            }
            if (CineEUnde.EInapoi(t))
            {
                // (the way back takes no time)
                r.Scrie(Un("te întorci"), 16f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 2f);
                return;
            }
            // how long the way is; the minutes behind a door are too few to tell the hour
            bool drum = v.minute >= 5f;
            if (v.minute > 0f)
                r.CuSemn(tema.actiuneAsteapta, drum ? $"{CineEUnde.Ore(v.minute / 60f)} de mers · ajungi la {CineEUnde.Ceas(ora + v.minute / 60f)}" : CineEUnde.Ore(v.minute / 60f), 0f, Pergament.Maro, 1f);
            r.Linie();

            var acolo = CineEUnde.Acolo(t, ora);
            var randuri = CineEUnde.Randuri(t, ora + v.minute / 60f, acolo);
            var treburi = CineEUnde.Treburi(t, ora);
            for (int i = 0; i < acolo.Count; i++) Persoana(acolo[i], r, i > 0 ? 7f : 0f);
            float sp = acolo.Count > 0 ? 8f : 0f;
            foreach (var s in randuri)
            {
                r.Scrie(Pergament.Legat(s), 17f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, sp);
                sp = 3f;
            }
            foreach (var (x, la) in treburi)
            {
                string ce = ProgramSat.Al != null ? ProgramSat.Al.Despre(x.discutie)?.ce : null;
                if (string.IsNullOrEmpty(ce)) continue;
                r.Scrie(Pergament.Legat($"{Sus(ce)}{Ore(x.discutie, la, ": ")}."), 17f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, sp);
                sp = 3f;
            }
            if (acolo.Count == 0 && randuri.Count == 0 && CineEUnde.Urmatorul(t, ora) is CineEUnde.Om vine)
            {
                string nimeni = CineEUnde.CinevaAcum(t, ora) ? "Când ajungi, nu mai e nimeni." : "Nimeni acum.";
                r.Scrie(Pergament.Legat(CineEUnde.Cunoscut(vine.cine, v) ? $"{nimeni} {CineEUnde.Vine(vine, ora + v.minute / 60f)}." : nimeni), 17f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, sp);
            }
            r.Scrie(Un(drum ? "mergi acolo" : "intri"), 16f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 8f);
        }

        // someone on a place's card: the face, the name, what he does there and until when, what he has to give
        void Persoana(CineEUnde.Om om, Randuri r, float spatiu)
        {
            const float d = 52f, x = d + 17f;
            r.y += spatiu;
            float sus = r.y;
            var fata = FataOm.Creeaza(r.corp, tema, om.cine, om.nume, d);
            Ui.Pune(fata, Vector2.up, Vector2.up, new Vector2(d, d), new Vector2(4f, -sus - 5f));
            r.Scrie(om.nume, 19f, Pergament.Maro, Pergament.Litera.Groasa, x);
            string face = om.face != "" ? om.face : ProgramSat.Al?.Despre(om.cine)?.ce ?? "";
            r.Scrie(Pergament.Legat((face != "" ? face + ", " : "") + CineEUnde.Pana(om.pana)), 16f, Pergament.MaroStins, Pergament.Litera.Inclinata, x);
            CeDa(om.cine, om.ora, r, x);
            r.y = Mathf.Max(r.y, sus + d + 10f);
        }

        // what someone sells, what work he has, at an hour
        void CeDa(string cine, float ora, Randuri r, float x)
        {
            string vinde = CineEUnde.Vinde(cine, ora);
            if (vinde != "") r.CuSemn(tema.iconMonede, vinde, x, Pergament.Maro, 2f);
            string ore = Ore(cine, ora, "");
            if (ore != "") r.CuSemn(tema.actiuneAsteapta, "de lucru: " + ore, x, Pergament.Maro, 2f);
        }

        static string Ore(string cine, float ora, string inainte)
        {
            var o = CineEUnde.OreDeLucru(cine, ora).Distinct().ToList();
            return o.Count == 0 ? "" : inainte + string.Join(" sau ", o.Select(CineEUnde.Ore));
        }

        static string Sus(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

        void FisaCuiva(TintaSat t, Randuri r)
        {
            float ora = CineEUnde.Acum;
            var stiut = ProgramSat.Al != null ? ProgramSat.Al.Despre(t.discutie) : null;
            var om = t.GetComponent<PersonajSat>();
            if (string.IsNullOrEmpty(t.discutie))
            {
                r.Scrie(SatNavigare.SpreAltaris(t) ? Un("pornești spre Altaris") : SatNavigare.Departe(t), 16.5f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 2f);
                return;
            }
            bool raspunde = t.discutie.StartsWith("@") || PovesteaSat.AreCeSpune(t.discutie);
            if (om != null && PovesteaSat.EOm(t.discutie))   // (the zimbrac at the gate is looked at, as a thing is)
            {
                var v = SatNavigare.Instanta != null ? SatNavigare.Instanta.Curenta : null;
                string pana = v != null ? CineEUnde.Pana(CineEUnde.PanaCand(t, v, ora)) : "";
                // (whoever goes with Vale is still at his own work in the village, at his hours)
                bool cuNoi = System.Array.Exists(GrupulPeDrum.Cuvinte, c => c.id == t.discutie && Lupta.Grupul.InGrup(c.nume));
                string cine = stiut?.ce ?? "", aici = $"aici {pana}".Replace(' ', '\u00A0');   // (whole on its row)
                // three pieces take two rows: who he is and that he comes along, then until when (all in one, the first row ended in a "·")
                if (cuNoi)
                {
                    r.Scrie(Pergament.Legat((cine == "" ? "" : cine + ", ") + "vine\u00A0cu\u00A0tine"), 16.5f, Pergament.MaroStins, Pergament.Litera.Inclinata);
                    r.Scrie(Pergament.Legat(aici), 16.5f, Pergament.MaroStins, Pergament.Litera.Inclinata);
                }
                else r.Scrie(Pergament.Legat(cine == "" ? "e " + aici : $"{cine} · {aici}"), 16.5f, Pergament.MaroStins, Pergament.Litera.Inclinata);
                r.Linie();
                CeDa(t.discutie, ora, r, 0f);
                r.Scrie(raspunde ? Un("stai de vorbă") : "Acum nu are nimic de spus.", 16.5f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, 2f);
                return;
            }
            string ore = Ore(t.discutie, ora, "");
            if (ore != "") r.CuSemn(tema.actiuneAsteapta, ore, 0f, Pergament.Maro, 1f);
            r.Scrie(Un(!string.IsNullOrEmpty(stiut?.fapta) && CineEUnde.AreTreaba(t.discutie, ora) ? stiut.fapta : "te uiți mai aproape"), 16.5f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, 3f);
        }

        // ---------------------------------------------------------------- where it stands

        readonly Vector3[] m_Colturi = new Vector3[4];

        // a rectangle of the canvas, from its bottom left corner
        Rect PePanza(RectTransform rt)
        {
            rt.GetWorldCorners(m_Colturi);
            Vector2 a = m_Canvas.InverseTransformPoint(m_Colturi[0]), b = m_Canvas.InverseTransformPoint(m_Colturi[2]);
            return new Rect(a - m_Canvas.rect.min, b - a);
        }

        Rect PePanza(Bounds b)
        {
            var cam = SatNavigare.Instanta.cam;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, cam.WorldToScreenPoint(b.min), null, out var p);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Canvas, cam.WorldToScreenPoint(b.max), null, out var q);
            return new Rect(p - m_Canvas.rect.min, q - p);
        }

        /// <summary>The card on the screen now is this one's.</summary>
        public bool FisaPe(TintaSat t) => t != null && m_FisaTinta == t && m_FisaGrup.alpha > 0f;

        /// <summary>The pieces of the interface that a card or a plate over the picture would rather not cover.</summary>
        public IEnumerable<RectTransform> Piesele()
        {
            foreach (var p in m_Patrate) yield return p;
            yield return m_Placa;
            yield return m_Inapoi;
            if (m_Harta != null) yield return m_Harta;
            if (m_Vestea != null && m_Vestea.SeVede) yield return m_Vestea.Rt;
            if (m_Bara != null)
                foreach (Transform c in m_Bara.transform)
                    if (c.name != "Fetele") yield return (RectTransform)c;
                    else foreach (Transform f in c) if (f.Find("Rama") is RectTransform rama) yield return rama;   // (the faces stand on a wide empty layer)
            if (m_Semne == null) yield break;
            foreach (Transform c in m_Semne.transform) yield return (RectTransform)c;
            yield return m_Semne.Ora;
        }

        static float Comun(Rect a, Rect b) =>
            Mathf.Max(0f, Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin)) * Mathf.Max(0f, Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin));

        // the card just shown stands under a plate of the interface (unless a message has kept it)
        void SubPiesa(RectTransform piesa)
        {
            if (LiberaPentru(false)) m_FisaPiesa = piesa;
        }

        // beside its target: under a building or at its side; beside someone; where it fits whole and covers the least of the
        // interface. False: no room anywhere (a zone as large as the screen), so it goes to the mouse as before
        bool LangaTinta(Rect ecran)
        {
            if (m_FisaPiesa != null)
            {
                var pr = PePanza(m_FisaPiesa);
                float lat = m_Fisa.sizeDelta.x;
                m_Fisa.anchoredPosition = new Vector2(Mathf.Clamp(pr.center.x - lat / 2f, 8f, ecran.width - 8f - lat), pr.yMin - 6f);
                return true;
            }
            var nav = SatNavigare.Instanta;
            if (m_FisaTinta == null || nav == null || nav.cam == null || !m_FisaTinta.isActiveAndEnabled) return false;
            var t = PePanza(m_FisaTinta.Margini);
            var s = m_Fisa.sizeDelta;
            const float gol = 16f, margine = 8f;
            float w = ecran.width, h = ecran.height;
            // (a target that goes out of the screen: only what is seen of it)
            t = Rect.MinMaxRect(Mathf.Max(t.xMin, 0f), Mathf.Max(t.yMin, 0f), Mathf.Min(t.xMax, w), Mathf.Min(t.yMax, h));
            bool om = m_FisaTinta.GetComponent<PersonajSat>() != null;
            float mx = Mathf.Clamp(t.center.x - s.x / 2f, margine, w - margine - s.x);
            float my = Mathf.Clamp(om ? t.yMax : t.center.y + s.y / 2f, margine + s.y, h - margine);   // the top edge, at its sides
            var jos = new Vector2(mx, t.yMin - gol);
            var sus = new Vector2(mx, t.yMax + gol + s.y);
            var dreapta = new Vector2(t.xMax + gol, my);
            var stanga = new Vector2(t.xMin - gol - s.x, my);
            // (the last two only when each of the four stands over something: under it still, but toward one of its ends. The card of the
            // zimbraci's pen stood over the plate of the great road)
            float X(float x) => Mathf.Clamp(x, margine, w - margine - s.x);
            var alese = om ? new[] { dreapta, stanga, sus, jos } : new[] { jos, dreapta, stanga, sus, new Vector2(X(t.xMax - s.x), jos.y), new Vector2(X(t.xMin), jos.y) };
            var semne = m_Canvas.Find("Semnele misiunilor");   // (the "!" and "?" over heads and roofs)
            var drumuri = SePriveste ? null : m_Canvas.Find("Numele drumurilor");   // (the wooden signs of the ways without a building)
            float bun = float.MaxValue;
            var unde = Vector2.zero;
            foreach (var a in alese)
            {
                if (a.x < margine || a.x + s.x > w - margine || a.y > h - margine || a.y - s.y < margine) continue;
                var fisa = new Rect(a.x, a.y - s.y, s.x, s.y);
                float peste = 0f;
                foreach (var p in Piesele())
                {
                    if (p == null || !p.gameObject.activeInHierarchy) continue;
                    peste += Comun(fisa, PePanza(p));
                }
                foreach (var x in m_FisaVecini)
                {
                    if (x == null) continue;
                    var r = PePanza(x.Margini);
                    r.yMin += 0.4f * r.height;   // (from the waist up: the rest is often behind a table)
                    peste += 0.5f * Comun(fisa, r);
                }
                if (semne != null)
                    foreach (Transform x in semne) if (x.gameObject.activeSelf) peste += 0.5f * Comun(fisa, PePanza((RectTransform)x));
                if (drumuri != null)
                    foreach (Transform x in drumuri) peste += Comun(fisa, PePanza((RectTransform)x));
                if (peste >= bun) continue;
                bun = peste;
                unde = a;
                if (peste <= 0f) break;
            }
            if (bun == float.MaxValue) return false;
            m_Fisa.anchoredPosition = unde;
            return true;
        }
    }
}
