using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Personaje;
using FangsHonor.Test;
using UnityEngine;
using UnityEngine.Rendering;

namespace FangsHonor.Sat
{
    /// <summary>
    /// A water crossed on the road seen up close (decided by the author, 28 December 2026): the stone bridge, or the ford. It
    /// stands on the road, painted over it (Assets/Resources/Treceri, cut by Surse/Drum/apa/straturi.py), and comes in with the
    /// ground; its water runs (Resources/Treceri/Apa.shader). On the bridge they walk behind the near parapet, up its hump and
    /// down again; at the ford they go down into the water, which covers their legs up to the knee and makes rings around them.
    /// Where it stands and when, DrumulDeAproape.Apa.cs knows.
    /// </summary>
    [DefaultExecutionOrder(-50)]   // (after they have walked, before their shadows look where they are)
    public class TrecereaApei : MonoBehaviour
    {
        public enum Fel { Pod, Vad }

        /// <summary>Half as wide as the widest of its pictures, in the scene's units.</summary>
        public const float Jumatate = 19.1f;

        /// <summary>From its middle to where the road ends at it: the bridge's posts, the water's edge.</summary>
        public static float Capat(Fel f) => f == Fel.Pod ? 13.5f : 14.6f;

        // The pictures: where the middle and the bottom edge of each are, from the crossing's middle and from the feet's line, and
        // how large (straturi.json, written by straturi.py)
        static readonly Vector4 k_Rau = new Vector4(1.4321f, 2.2018f, 19.8955f, 7.5466f), k_Tablier = new Vector4(-0.0257f, -2.6005f, 35.949f, 9.3303f),
                                k_Fata = new Vector4(-0.0086f, -4.47f, 38.0072f, 6.4489f), k_Vad = new Vector4(-0.0086f, -4.47f, 38.0072f, 10.2908f);

        const float k_Cocoasa = 0.9f;      // how high the bridge rises at its middle: the pictures are bent by the same line (Urcare)
        const float k_Adanc = 1.7f;        // the ford: up to a man's knee
        const float k_DeLa = 2.5f, k_PanaLa = 9.5f, k_Departe = 0.55f;   // the river behind the bridge: at the parapet it goes with the road, at the horizon with the fields (their parallax)
        const float k_Lat = 2.2f, k_LatAnimal = 5.2f;   // half the width of the water drawn over somebody's legs

        /// <summary>The name under which the running water will be heard, when there is a recording for it (Surse/Sunete): there is
        /// none yet, so nothing is heard.</summary>
        public const string Sunet = "apa_curgatoare";

        class Inel
        {
            public Transform sus, jos;     // the leg's two joints over and under the water (null: the robe, all of it)
            public Material spate, fata;
            public Transform inSpate, inFata;
            public float lat, tarie;
        }

        class Om
        {
            public Transform t;
            public SortingGroup grup;
            public int ordine;
            public float y;
            public bool animal;
            public Desene desene;
            public Material petic;
            public Transform peste;
            public readonly Dictionary<GameObject, List<Inel>> inele = new Dictionary<GameObject, List<Inel>>();   // of each of his drawings (walking, standing)
        }

        Fel m_Fel;
        bool m_Oglinda;
        MomentulZilei m_Ora;
        Transform m_Camera;
        SpriteRenderer m_Rau, m_Drum, m_Mijloc;        // the river behind; the road's own layers, for their colours
        readonly List<SpriteRenderer> m_Aproape = new List<SpriteRenderer>();
        readonly List<Material> m_Materiale = new List<Material>();
        readonly List<Om> m_Oameni = new List<Om>();
        readonly List<Renderer> m_Ascunse = new List<Renderer>();
        Texture2D m_Alb;
        Sprite m_AlbSprite;
        Shader m_Shader;

        /// <summary>A crossing with its middle at <paramref name="x"/>; <paramref name="oglinda"/>: seen from the other bank (they
        /// come back over it), its picture turned round. Null = its pictures are not in the project.</summary>
        public static TrecereaApei Pune(Fel fel, float x, bool oglinda, List<TestMers> grup, Transform camera)
        {
            var sh = Resources.Load<Shader>("Treceri/Apa");
            if (sh == null || Resources.Load<Sprite>(fel == Fel.Pod ? "Treceri/pod_fata" : "Treceri/vad") == null) return null;
            var t = new GameObject(fel == Fel.Pod ? "Podul de piatra" : "Vadul").AddComponent<TrecereaApei>();
            t.transform.position = new Vector3(x, 0f, 0f);
            (t.m_Fel, t.m_Oglinda, t.m_Shader, t.m_Camera, t.m_Ora) = (fel, oglinda, sh, camera, TimpSat.Momentul);
            t.Straturile();
            t.Oamenii(grup);
            t.LateUpdate();
            return t;
        }

        float Semn => m_Oglinda ? -1f : 1f;

        /// <summary>How much higher than the road they walk at a place of the scene.</summary>
        float Urcare(float x)
        {
            if (m_Fel != Fel.Pod) return 0f;
            float c = Mathf.Cos(Mathf.PI * Mathf.Clamp((x - transform.position.x) / Capat(Fel.Pod), -1f, 1f) / 2f);
            return k_Cocoasa * c * c;
        }

        /// <summary>How deep the water is at a place of the scene (0 = dry).</summary>
        public float Adancime(float x)
        {
            if (m_Fel != Fel.Vad) return 0f;
            float d = (x - transform.position.x) * Semn;
            return k_Adanc * Lin(-14.8f, -8.2f, d) * (1f - Lin(7.4f, 14f, d));
        }

        static float Lin(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));

        /// <summary>For the shadows: how much higher the ground is at <paramref name="x"/> than under who stands at <paramref
        /// name="om"/>.</summary>
        public float Diferenta(float om, float x) => Urcare(x) - Urcare(om);

        // ---------------------------------------------------------------- the pictures

        void Straturile()
        {
            m_Drum = Strat("Drum");
            m_Mijloc = Strat("Mijloc");
            if (m_Fel == Fel.Pod)
            {
                m_Rau = Pictura("pod_rau", k_Rau, -29, true);
                m_Rau.sortingLayerName = m_Mijloc != null ? m_Mijloc.sortingLayerName : "Default";   // (no torch reaches it, as the fields)
                var b = m_Rau.localBounds;
                b.Expand(new Vector3(80f, 0f, 0f));   // (the shader leans it)
                m_Rau.localBounds = b;
                m_Aproape.Add(Pictura("pod_tablier", k_Tablier, -19, false));
                m_Aproape.Add(Pictura("pod_fata", k_Fata, 51, true));   // over them, and over the bushes nearest to us (50)
            }
            else
            {
                m_Aproape.Add(Pictura("vad", k_Vad, -19, true));
                var f = Pictura("vad", k_Vad, 51, true);   // the same water in front of the bushes nearest to us, from under the legs down
                f.sharedMaterial.SetVector("_Taie", new Vector4(-1.7f, -1f, 0f, 0f));
                m_Aproape.Add(f);
            }
            // the road's puddles under it
            if (m_Ora == null) return;
            foreach (var r in m_Ora.balti) Ascunde(r);
            foreach (var c in m_Ora.cercuri) if (c != null) Ascunde(c.GetComponent<Renderer>());
        }

        void Ascunde(Renderer r)
        {
            if (r == null || r.forceRenderingOff || Mathf.Abs(r.transform.position.x - transform.position.x) > Jumatate - 1f) return;
            r.forceRenderingOff = true;
            m_Ascunse.Add(r);
        }

        SpriteRenderer Strat(string nume) => m_Ora == null ? null
            : m_Ora.straturi.Where(s => s != null && s.name.StartsWith(nume)).OrderBy(s => s.name.Length).FirstOrDefault();

        SpriteRenderer Pictura(string nume, Vector4 loc, int ordine, bool curge)
        {
            var go = new GameObject(nume);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(loc.x * Semn, loc.y + loc.w / 2f, 0f);
            go.transform.localScale = new Vector3(Semn, 1f, 1f);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = Resources.Load<Sprite>("Treceri/" + nume);
            r.sortingOrder = ordine;
            if (curge) r.sharedMaterial = Apa(nume, loc);
            else if (m_Drum != null) r.sharedMaterial = m_Drum.sharedMaterial;
            return r;
        }

        // the running water's material, of a picture
        Material Apa(string nume, Vector4 loc)
        {
            var m = Material();
            m.SetTexture("_Apa", Resources.Load<Sprite>("Treceri/" + nume).texture);
            m.SetTexture("_Curs", Resources.Load<Texture2D>("Treceri/" + nume + "_curs"));
            m.SetTexture("_Zgomot", Resources.Load<Texture2D>("Treceri/apa_zgomot"));
            m.SetVector("_Loc", new Vector4(transform.position.x + loc.x * Semn - loc.z / 2f, transform.position.y + loc.y, loc.z, loc.w));
            m.SetFloat("_Oglinda", m_Oglinda ? 1f : 0f);
            return m;
        }

        Material Material()
        {
            var m = new Material(m_Shader) { name = "Apa" };
            m_Materiale.Add(m);
            return m;
        }

        // ---------------------------------------------------------------- those who cross it

        void Oamenii(List<TestMers> grup)
        {
            foreach (var g in grup)
            {
                var o = new Om { t = g.transform, y = g.transform.position.y, desene = g.GetComponent<Desene>(), grup = g.GetComponent<SortingGroup>() };
                o.animal = g.GetComponentsInChildren<Transform>(true).Any(x => x.name.StartsWith("copita_"));
                m_Oameni.Add(o);
                if (m_Fel != Fel.Vad) continue;
                if (o.grup != null)
                {
                    o.ordine = o.grup.sortingOrder;
                    o.grup.sortingOrder = o.ordine * 4;   // room for the water before and behind each one's legs
                }
                o.petic = Apa("vad", k_Vad);
                o.petic.SetFloat("_Fel", 1f);
                o.peste = Alb("Apa peste picioare", o.petic, o.ordine * 4 + 1);
            }
        }

        // the leg's joints: at the knee and at the ankle; an animal's, at the knee and at the fetlock
        List<Inel> Inelele(Om o)
        {
            var desen = o.desene != null && o.desene.Jos != null ? o.desene.Jos : o.t.gameObject;
            if (o.inele.TryGetValue(desen, out var l)) return l;
            o.inele[desen] = l = new List<Inel>();
            var oase = desen.GetComponentsInChildren<Transform>(true);
            void Unul(string sus, string jos, float lat, float tarie)
            {
                Transform a = oase.FirstOrDefault(x => x.name == sus), b = oase.FirstOrDefault(x => x.name == jos);
                if (sus != null && (a == null || b == null)) return;
                var i = new Inel { sus = a, jos = b, lat = lat, tarie = tarie, spate = Material(), fata = Material() };
                foreach (var m in new[] { i.spate, i.fata }) m.SetFloat("_Fel", 2f);
                i.inSpate = Alb("Inel in spate", i.spate, o.ordine * 4 - 1);
                i.inFata = Alb("Inel in fata", i.fata, o.ordine * 4 + 2);
                l.Add(i);
            }
            if (o.animal)
                foreach (var (picior, tarie) in new[] { ("f_a", 0.55f), ("s_a", 0.55f), ("f_d", 0.35f), ("s_d", 0.35f) }) Unul("fluier_" + picior, "copita_" + picior, 0.34f, tarie);
            else if (o.t.name.StartsWith("Elian")) Unul(null, null, 1.25f, 0.5f);   // (his robe, down to the ground)
            else
                foreach (var picior in new[] { "fata", "spate" })
                {
                    string laba = oase.Any(x => x.name == "laba_" + picior) ? "laba_" : "cizma_";
                    Unul("gamba_" + picior, laba + picior, 0.3f, picior == "fata" ? 0.55f : 0.4f);
                }
            return l;
        }

        // a white square with a material of the water's, set each frame where it is needed
        Transform Alb(string nume, Material m, int ordine)
        {
            if (m_AlbSprite == null)
            {
                m_Alb = new Texture2D(4, 4, TextureFormat.RGBA32, false) { name = "Alb" };
                m_Alb.SetPixels32(Enumerable.Repeat(new Color32(255, 255, 255, 255), 16).ToArray());
                m_Alb.Apply();
                m_AlbSprite = Sprite.Create(m_Alb, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f, 0, SpriteMeshType.FullRect);
            }
            var go = new GameObject(nume);
            go.transform.SetParent(transform, false);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = m_AlbSprite;
            r.sharedMaterial = m;
            r.sortingOrder = ordine;
            m_Aproape.Add(r);
            return go.transform;
        }

        static void Aseaza(Transform t, float x0, float x1, float y0, float y1)
        {
            t.position = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, 0f);
            t.localScale = new Vector3(x1 - x0, y1 - y0, 1f);
        }

        void LateUpdate()
        {
            float x = transform.position.x;
            if (m_Rau != null)
            {
                if (m_Camera != null) m_Rau.sharedMaterial.SetVector("_Forfecare", new Vector4(k_Departe / (k_PanaLa - k_DeLa) * (m_Camera.position.x - x), k_DeLa, 0f, 0f));
                Culoare(m_Rau, m_Mijloc);
            }
            foreach (var r in m_Aproape) Culoare(r, m_Drum);
            float luciu = Mathf.Lerp(0.16f, 0.1f, TimpSat.Noapte) * (1f - 0.35f * TimpSat.Acoperit), ploaie = TimpSat.Ploaie;
            foreach (var m in m_Materiale)
            {
                m.SetFloat("_Luciu", luciu);
                m.SetFloat("_Ploaie", ploaie);
            }
            foreach (var o in m_Oameni)
            {
                if (o.t == null) continue;
                var p = o.t.position;
                float adanc = Adancime(p.x);
                o.t.position = new Vector3(p.x, o.y + Urcare(p.x) - adanc, p.z);
                if (o.animal)   // it leans with the hump, a little with the ford's bank
                {
                    float panta = m_Fel == Fel.Pod ? Urcare(p.x + 1.6f) - Urcare(p.x - 1.6f) : 0.4f * (Adancime(p.x - 1.6f) - Adancime(p.x + 1.6f));
                    o.t.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(panta, 3.2f) * Mathf.Rad2Deg);
                }
                if (m_Fel == Fel.Vad) Apa(o, adanc);
            }
        }

        // the water over one's legs, from the line where he goes into it, and the rings around them
        void Apa(Om o, float adanc)
        {
            bool da = adanc > 0.02f && o.t.gameObject.activeInHierarchy;
            o.peste.gameObject.SetActive(da);
            var acum = da ? Inelele(o) : null;
            foreach (var l in o.inele.Values)
                foreach (var i in l)
                {
                    i.inSpate.gameObject.SetActive(l == acum);
                    i.inFata.gameObject.SetActive(l == acum);
                }
            if (!da) return;
            float x = o.t.position.x, lat = o.animal ? k_LatAnimal : k_Lat;
            o.petic.SetVector("_Picior", new Vector4(x, o.y, adanc, lat));
            Aseaza(o.peste, x - lat, x + lat, o.y - adanc - 0.75f, o.y + 0.12f);
            float tare = Mathf.Clamp01(adanc / 0.25f);
            for (int n = 0; n < acum.Count; n++)
            {
                var i = acum[n];
                float la = x;
                if (i.sus != null)
                {
                    Vector2 a = i.sus.position, b = i.jos.position;
                    la = Mathf.Lerp(b.x, a.x, Mathf.InverseLerp(b.y, a.y, o.y));
                }
                foreach (var (m, t, spate) in new[] { (i.spate, i.inSpate, 1f), (i.fata, i.inFata, 0f) })
                {
                    m.SetVector("_Picior", new Vector4(la, o.y, i.lat, n * 0.37f + o.y));
                    m.SetVector("_Inel", new Vector4(spate, i.tarie * tare, 0f, 0f));
                    Aseaza(t, la - i.lat - 1.3f, la + i.lat + 1.3f, o.y - 1.4f, o.y + 0.7f);
                }
            }
        }

        static void Culoare(SpriteRenderer r, SpriteRenderer ca)
        {
            if (ca == null) return;
            var c = ca.color;
            r.color = new Color(c.r, c.g, c.b, 1f);
        }

        // they walk on as on any road
        void OnDestroy()
        {
            foreach (var o in m_Oameni)
            {
                if (o.t == null) continue;
                o.t.position = new Vector3(o.t.position.x, o.y, o.t.position.z);
                if (o.animal) o.t.rotation = Quaternion.identity;
                if (m_Fel == Fel.Vad && o.grup != null) o.grup.sortingOrder = o.ordine;
            }
            foreach (var r in m_Ascunse) if (r != null) r.forceRenderingOff = false;
            foreach (var m in m_Materiale) Destroy(m);
            if (m_AlbSprite != null) Destroy(m_AlbSprite);
            if (m_Alb != null) Destroy(m_Alb);
        }
    }
}
