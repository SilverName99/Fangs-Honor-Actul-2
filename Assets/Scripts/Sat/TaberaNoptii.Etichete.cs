using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    // The people at the fire as the evening's menu: over each one's head a leather tag with what he does tonight, the one
    // chosen in light, with the golden ring under his mat, the others a little darker. The tags keep their size however large
    // the camp's picture is; where two would touch they give way to one another, their points still at the heads. The
    // measures are the design's own (deseneaza.py: tabara, eticheta, CAP).
    public partial class TaberaNoptii
    {
        const float k_Desen = 84f, k_InaltEticheta = 8f + k_Desen + 56f, k_Peste = 16f;   // the drawing on a tag; how high the tag is, and how far over the head

        // where each one's head is, from his place at the fire, in widths of his picture (up is less); and by how much his
        // tag is pushed aside, in pixels
        static readonly Dictionary<string, (float x, float y, float laO_Parte)> k_Cap = new Dictionary<string, (float, float, float)>
        {
            ["Vale"] = (-0.231f, -0.484f, 0f), ["Elian"] = (0.092f, -0.477f, 0f), ["Finn"] = (0f, -0.459f, -18f), ["Roderick"] = (0.217f, -0.475f, 0f),
            ["Bram"] = (-0.235f, -0.489f, 0f), ["Kaia"] = (0.205f, -0.69f, 22f), ["Tessa"] = (0.088f, -0.482f, 32f),
        };

        /// <summary>His name in a word, as his pictures have it: "Elian", "Kaia".</summary>
        static string Numele(Grupul.Membru m) => m.fisa.Persoana.Replace("Fratele ", "").Split(' ')[0];

        // the light on one of them: a warm patch on the ground behind him, the ring under his mat, his own outline
        class Lumina
        {
            public LaSaltea om;
            public Image pata, inel, contur;
            public Material tare;   // brighter than his picture (a tint can only darken)
            public float cat, sub;  // chosen, or only under the mouse (0..1)
        }
        readonly List<Lumina> m_Lumini = new List<Lumina>();

        // somebody's tag, before it is drawn
        class Eticheta
        {
            public Grupul.Membru m;
            public string vorba;
            public int fel;
            public float capX, capY;       // his head, in the picture's pixels
            public float x, lat;           // the tag's middle, from the picture's middle, and its width, in the interface's pixels
            public float jos;              // its bottom, from the picture's middle, upwards
        }

        RectTransform m_Etaj, m_EticheteLa;

        // the place of one of them: his mat; without the data of the places (the older camp), one beside the other
        (float x, float y, float w) Locul_(Grupul.Membru m)
        {
            var o = m_LaFoc.Find(x => x.m == m);
            if (o != null) return (o.loc.x, o.loc.y, o.loc.latime);
            int i = m_Membri.IndexOf(m), n = m_Membri.Count;
            return (1920f * (i + 1) / (n + 1), 560f, 400f);
        }

        (float x, float y, float laO_Parte) Capul(Grupul.Membru m)
        {
            var (x, y, w) = Locul_(m);
            var c = k_Cap.TryGetValue(Numele(m), out var v) ? v : (0f, -0.48f, 0f);
            return (x + c.Item1 * w, y + c.Item2 * w, c.Item3);
        }

        // everything at the fire that the evening needs: the lights, where a click finds each, the tags' place
        void LaFocul()
        {
            m_LaRand = m_Membri.OrderBy(m => Capul(m).x).ToList();
            foreach (var o in m_LaFoc) Lumineaza(o);

            // as large as the camp's picture, over it
            m_Etaj = Ui.Nou("La foc", m_Panou);
            m_Etaj.pivot = k_PeLat;
            var fit = m_Etaj.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;
            foreach (var o in m_LaFoc)
            {
                var z = Ui.Imagine("Om " + Numele(o.m), m_Etaj, null, Color.clear);
                var de = o.sta.rectTransform;
                (z.rectTransform.anchorMin, z.rectTransform.anchorMax, z.rectTransform.offsetMin, z.rectTransform.offsetMax) = (de.anchorMin, de.anchorMax, Vector2.zero, Vector2.zero);
                Silueta.Pune(z.gameObject, Numele(o.m) + (m_Ploua ? "_sta_ploaie" : "_sta"));
                Mouse_(LaMouse.Pe(z.gameObject), o.m);
            }
            m_EticheteLa = Tava.Zona(m_Etaj, "Etichete");
        }

        // a click chooses him; under the mouse he and his tag are a little brighter
        void Mouse_(LaMouse lm, Grupul.Membru m)
        {
            lm.intra = () => m_Sub = m;
            lm.iese = () => { if (m_Sub == m) m_Sub = null; };
            lm.clic = () => Alege(m);
            lm.poate = () => m != m_Ales && !m_Dormit;   // (else the fingertip is lit and nothing comes of it)
        }

        Grupul.Membru m_Sub;

        // ---------------------------------------------------------------- the light

        void Lumineaza(LaSaltea o)
        {
            float x = o.loc.x, y = o.loc.y, w = o.loc.latime;
            var scena = (RectTransform)o.sta.transform.parent;
            var l = new Lumina { om = o };
            Image Sub(string nume, Sprite s)
            {
                var im = Ui.Imagine(nume, scena, s, Color.clear);
                im.raycastTarget = false;
                im.transform.SetSiblingIndex(o.sta.transform.GetSiblingIndex());   // over his shadow, under him
                return im;
            }
            l.pata = Sub("Lumina lui", m_Forme.pata);
            l.pata.transform.SetSiblingIndex(m_Cerc.transform.GetSiblingIndex() + 1);   // on the ground: not over those behind him
            Pune(l.pata.rectTransform, x, y - 0.19f * w, 1.32f * w, 0.78f * w);
            // the fight's ring, lying under the mat; it stays above the plank. (Its picture has a margin of some pixels)
            l.inel = Sub("Inelul lui", m_Tema.inel);
            float ew = 1.17f * w, eh = 0.25f * w;
            Pune(l.inel.rectTransform, x + 0.003f * ew, Mathf.Min(y - 0.045f * w, k_Scandura - 5f - eh / 2f) - 0.007f * eh, ew * 834f / 819f, eh * 213f / 210f);
            var contur = Tava.Piesa("Tabara/contur_" + Numele(o.m) + (m_Ploua ? "_sta_ploaie" : "_sta"));
            if (contur != null)
            {
                l.contur = Sub("Conturul lui", contur);
                float h = o.vechi ? w * o.sta.sprite.rect.height / o.sta.sprite.rect.width : w * k_Inalt, jos = y + (o.vechi ? 0f : w * k_SubSaltea);
                float afara = contur.border.x / Mathf.Max(1f, contur.rect.width - 2f * contur.border.x) * w;
                PuneJos(l.contur.rectTransform, x, jos + afara, w + 2f * afara, h + 2f * afara);
            }
            l.tare = new Material(o.sta.material);
            o.sta.material = l.tare;
            m_Lumini.Add(l);
        }

        // each frame: the light goes from the one before to the one chosen now
        void Luminile(float foc)
        {
            foreach (var l in m_Lumini)
            {
                l.cat = Mathf.MoveTowards(l.cat, !m_Dormit && l.om.m == m_Ales ? 1f : 0f, Time.unscaledDeltaTime / 0.22f);
                l.sub = Mathf.MoveTowards(l.sub, !m_Dormit && l.om.m == m_Sub ? 1f : 0f, Time.unscaledDeltaTime / 0.15f);
                float k = Mathf.SmoothStep(0f, 1f, l.cat), t = Mathf.Lerp(1f, 1.076f, k * foc);
                l.pata.color = new Color(1f, 0.68f, 0.30f, k * (l.om.loc.latime < 480f ? 0.20f : 0.12f));
                l.inel.color = new Color(1f, 1f, 1f, k * 0.95f);
                l.pata.enabled = l.inel.enabled = k > 0f;
                if (l.contur != null)
                {
                    l.contur.color = new Color(1f, 0.76f, 0.36f, k);
                    l.contur.enabled = k > 0f;
                }
                // (at dawn, more blue than there is in a picture painted by the fire)
                l.tare.color = Color.Lerp(new Color(t, t, t, 1f), new Color(1.02f, 1.08f, 1.2f, 1f), m_Zori);
            }
        }

        // somebody's tint: the others a little out of the light while one is chosen, the one chosen as he is painted
        Color Ton(LaSaltea o, Color c, float foc)
        {
            var l = m_Lumini.Find(x => x.om == o);
            if (l == null) return c;
            var altul = c * Mathf.Lerp(1f, m_Dormit ? k_TonNoaptea : 0.80f, foc);
            return Color.Lerp(altul, Color.Lerp(new Color(0.80f, 0.80f, 0.84f), Color.white, foc), Mathf.Max(Mathf.SmoothStep(0f, 1f, l.cat), 0.3f * l.sub));
        }

        const float k_TonNoaptea = 0.88f;

        void OnDestroy()
        {
            foreach (var l in m_Lumini) if (l.tare != null) Destroy(l.tare);
        }

        // ---------------------------------------------------------------- the tags

        Vector2 m_Forma;   // how large the camp's picture was when the tags were put over it (Taste looks if it still is)

        void Etichetele(SocotealaNoptii s)
        {
            Tava.Goleste(m_EticheteLa);
            m_Forma = m_Etaj.rect.size;
            float k = m_Etaj.rect.width / 1920f;
            var toate = new List<Eticheta>();
            foreach (var m in m_LaRand)
            {
                var (vorba, fel) = s.PeEticheta(m);
                var (x, y, laO_Parte) = Capul(m);
                float lat = Mathf.Round(Mathf.Max(k_Desen + 24f, m_T.Lat(Numele(m), m_T.fb, 22f) + 22f, m_T.Lat(vorba, m_T.f, 20f) + 22f));
                toate.Add(new Eticheta { m = m, vorba = vorba, fel = fel, capX = x, capY = y, x = (x - 960f) * k + laO_Parte, lat = lat, jos = (540f - y) * k + k_Peste });
            }
            Departeaza(toate, k);
            foreach (var e in toate.OrderBy(e => e.m == m_Ales)) PuneEticheta(e, k, s.flamanzi.Contains(e.m));
        }

        // two tags that would touch each other step aside, by halves, as far as their points can follow; and none leaves the
        // screen
        void Departeaza(List<Eticheta> l, float k)
        {
            const float gol = 5f, varf = 20f;
            float margine = m_Panou.rect.width / 2f - 8f;
            // (on a very wide screen the heads at the back are near the upper edge)
            float sus = m_Etaj.InverseTransformPoint(m_Panou.TransformPoint(new Vector3(0f, m_Panou.rect.yMax))).y - m_Etaj.rect.center.y - 8f - k_InaltEticheta;
            foreach (var e in l) e.jos = Mathf.Min(e.jos, sus);
            for (int tur = 0; tur < 12; tur++)
                for (int i = 0; i < l.Count; i++)
                {
                    for (int j = i + 1; j < l.Count; j++)
                    {
                        Eticheta a = l[i], b = l[j];
                        if (a.x > b.x) (a, b) = (b, a);
                        float peste = a.x + a.lat / 2f + gol - (b.x - b.lat / 2f);
                        if (peste <= 0f || Mathf.Abs(a.jos - b.jos) > k_InaltEticheta + 14f + gol) continue;
                        a.x -= peste / 2f;
                        b.x += peste / 2f;
                    }
                    var e = l[i];
                    float cap = (e.capX - 960f) * k, pana = e.lat / 2f - varf;
                    e.x = Mathf.Clamp(Mathf.Clamp(e.x, cap - pana, cap + pana), -margine + e.lat / 2f, margine - e.lat / 2f);
                }
        }

        void PuneEticheta(Eticheta e, float k, bool flamand)
        {
            bool ales = e.m == m_Ales;
            string coada = ales ? "_ales" : "";
            float w = e.lat, h = k_InaltEticheta, varf = (e.capX - 960f) * k - e.x + w / 2f;   // where its point is, from its left
            var t = Ui.Nou("Eticheta " + Numele(e.m), m_EticheteLa);
            Ui.Pune(t, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(w, h), new Vector2(e.x, e.jos));
            if (ales) InJur(t, "Tabara/lumina_", w, h, varf, LuminaAles, 0f);
            InJur(t, "Tabara/umbra_", w, h, varf, Color.black, 4f);
            var piele = Tava.Pune(t, "Tabara/eticheta" + coada, 0f, 0f, w, h, null, true);
            piele.raycastTarget = true;
            Tava.Pune(t, "Tabara/varf" + coada, varf - 13f, h - 4f, 26f, 18f);
            var info = TreburiTabara.Toate[m_Treburi[e.m]];
            Tava.Desen(t, Iconita(info.icon), new Rect(w / 2f - k_Desen / 2f, 8f, k_Desen, k_Desen), ales ? Color.white : Tava.Rgb(221, 224, 232));
            if (flamand || e.m.noptiRanaGrea > 0) Semn(t, flamand ? m_Tema.stareFlamand : m_Tema.RanaGrea, w / 2f + 40f, 78f);
            m_T.Rand(t, Numele(e.m), m_T.fb, 22f, ales ? Tava.Aur : Tava.Crem, w / 2f, 8f + k_Desen + 15f, 0.5f);
            m_T.Rand(t, e.vorba, m_T.f, 20f, Culoarea(e.fel), w / 2f, 8f + k_Desen + 39f, 0.5f);
            Mouse_(LaMouse.Buton(t.gameObject, ales ? 1f : 1.03f), e.m);
        }

        // the light or the shadow round a tag, and round its point
        static void InJur(RectTransform t, string fel, float w, float h, float varf, Color c, float maiJos)
        {
            var v = Tava.Piesa(fel + "varf");
            if (v == null) return;
            Moale(t, fel + "eticheta", w, h, v.rect.width / 2f - 11f, c, maiJos);
            Tava.Pune(t, fel + "varf", varf - v.rect.width / 2f, h - 6f + maiJos, v.rect.width, v.rect.height, c);
        }

        // a soft edge that reaches so far over a piece of any size (its picture is as large as it is on the screen)
        static void Moale(RectTransform t, string piesa, float w, float h, float afara, Color c, float maiJos) =>
            Tava.Pune(t, piesa, -afara, -afara + maiJos, w + 2f * afara, h + 2f * afara, c, true).pixelsPerUnitMultiplier = 1f;

        // a small sign at the corner of the drawing: the empty bowl of who goes to sleep hungry, else his heavy wound
        static void Semn(RectTransform t, Sprite s, float x, float y)
        {
            if (s == null) return;
            Tava.Umbra(t, x, y + 3f, 27f, 24f, 0.75f);
            Tava.Desen(t, s, Tava.Potrivit(s, x, y, 40f, 60f));
        }
    }

    /// <summary>Somebody painted at the fire takes the mouse only where he is, not in the empty corners of his picture: his
    /// shape as a small map of bits (Resources/Tabara/siluete.txt, written by Tools/img/tabara_piese.py).</summary>
    public class Silueta : MonoBehaviour, ICanvasRaycastFilter
    {
        const int k_Lat = 64, k_Inalt = 32;
        ulong[] m_Randuri;

        /// <summary>On an object as large as the picture; without its shape, the whole rectangle takes the mouse.</summary>
        public static void Pune(GameObject go, string nume)
        {
            var f = Resources.Load<TextAsset>("Tabara/siluete");
            var rand = f == null ? null : f.text.Split('\n').FirstOrDefault(r => r.StartsWith(nume + " "));
            var p = rand?.Trim().Split(' ');
            if (p == null || p.Length != k_Inalt + 1) return;
            go.AddComponent<Silueta>().m_Randuri = p.Skip(1).Select(x => Convert.ToUInt64(x, 16)).ToArray();
        }

        public bool IsRaycastLocationValid(Vector2 punct, Camera cam)
        {
            var rt = (RectTransform)transform;
            if (m_Randuri == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, punct, cam, out var p)) return false;
            var r = rt.rect;
            int x = Mathf.FloorToInt((p.x - r.xMin) / r.width * k_Lat), y = Mathf.FloorToInt((r.yMax - p.y) / r.height * k_Inalt);
            return x >= 0 && x < k_Lat && y >= 0 && y < k_Inalt && (m_Randuri[y] >> (k_Lat - 1 - x) & 1UL) != 0UL;
        }
    }
}
