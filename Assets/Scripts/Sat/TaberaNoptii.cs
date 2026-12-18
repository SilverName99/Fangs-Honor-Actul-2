using System.Collections;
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
    /// The night's camp (decided by the author): each night's stop on the way is a camp, calm, quiet and safe; the rations
    /// are eaten, the wounds tended, stories told at the fire; the fire needs wood; near a forest someone can gather wood
    /// or hunt, and some are better at it than others. Over the map or the road: the camp painted at night (in the
    /// forest or in the open, with the fire burning or out), its sound, and at the bottom the camp's panel: for each in
    /// the group, what they do tonight (rest, gather wood, hunt, tend the wounds); the fire, the supper and the stories.
    /// "Dormiți" shows how the night went; "La drum" lets the night pass. How good each one is and what the night gives
    /// are PROVISIONAL (proposed by Claude).
    /// </summary>
    public class TaberaNoptii : MonoBehaviour
    {
        /// <summary>The camp is on the screen (the map's icon hides under it).</summary>
        public static bool Deschisa => s_Cate > 0;
        static int s_Cate;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaDeschisa() => s_Cate = 0;

        void OnEnable() => s_Cate++;
        void OnDisable() => s_Cate = Mathf.Max(0, s_Cate - 1);

        public enum Treaba { Odihna, Lemne, Vanat, Oblojit }

        // how good each is at gathering wood, hunting and tending wounds, 0..3 (PROVISIONAL, proposed by Claude)
        static readonly Dictionary<string, (int lemne, int vanat, int oblojit)> k_Pricepere = new Dictionary<string, (int, int, int)>
        {
            ["Vale"] = (2, 1, 1),
            ["Fratele Elian"] = (1, 0, 3),
            ["Finn"] = (2, 2, 1),
            ["Roderick"] = (2, 1, 1),
            ["Bram"] = (3, 0, 1),
            ["Kaia și Ember"] = (2, 3, 1),
        };

        // what the land gives: wood and game (a forest the most)
        static (float lemne, float vanat, string cum) Locul(string teren) => teren switch
        {
            "padure" => (1f, 1f, "pădure: lemne și vânat din belșug"),
            "podis" => (0.6f, 0.6f, "podiș: câțiva copaci, ceva vânat"),
            _ => (0.35f, 0.5f, "loc deschis: puține lemne, vânat rar"),
        };

        // a little talk at the fire, only among those in the group (PROVISIONAL, proposed by Claude)
        static readonly (string cine, string text)[][] k_Povesti =
        {
            new[] { ("Finn", "Dacă tot nu dormim, cine știe o poveste?"), ("Fratele Elian", "Una veche: despre lumina care a ținut piept primei ierni."), ("Vale", "Spune-o, frate. Noaptea e lungă.") },
            new[] { ("Vale", "Mama spunea că focul ține lupii departe."), ("Finn", "Și pe hoți. În afară de mine.") },
            new[] { ("Fratele Elian", "Mâine, la prima rază, ne rugăm, apoi plecăm."), ("Finn", "Voi vă rugați. Eu mai dorm puțin.") },
            new[] { ("Finn", "Mama m-a pus să-i jur că mănânc la timp."), ("Vale", "Și ții jurământul?"), ("Finn", "La cină, da. La prânz mai uit.") },
            new[] { ("Vale", "Kaia o fi ajuns de mult la sătuc."), ("Fratele Elian", "Ne așteaptă. Și noi nu ne grăbim degeaba.") },
        };

        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);
        static Color Verde => new Color(0.55f, 0.95f, 0.45f);
        static Color Rosu => new Color(1f, 0.45f, 0.36f);

        /// <summary>"La drum" was clicked: the night can pass.</summary>
        public bool Gata { get; private set; }

        TemaInterfata m_Tema;
        InterfataSat m_Ui;
        Forme m_Forme;
        CanvasGroup m_Grup;
        Image m_Aprins, m_Stins, m_Caldura;
        AudioSource m_Sunet;
        RectTransform m_Panou, m_Coloane;
        TextMeshProUGUI m_Foc, m_Cina, m_Povesti, m_Rezumat;
        RectTransform m_Dormiti;
        TextMeshProUGUI m_DormitiText;
        readonly Dictionary<Grupul.Membru, Treaba> m_Treburi = new Dictionary<Grupul.Membru, Treaba>();
        readonly Dictionary<Grupul.Membru, Image[]> m_Butoane = new Dictionary<Grupul.Membru, Image[]>();
        string m_Teren;
        bool m_Dormit;

        /// <summary>The camp over <paramref name="panza"/>, under the rest of the interface (at <paramref name="loc"/> among its children).</summary>
        public static TaberaNoptii Arata(InterfataSat ui, int loc)
        {
            var root = Ui.Nou("Tabara", ui.Panza);
            Ui.Umple(root);
            root.SetSiblingIndex(Mathf.Clamp(loc, 0, ui.Panza.childCount - 1));
            var t = root.gameObject.AddComponent<TaberaNoptii>();
            t.m_Ui = ui;
            t.m_Tema = ui.tema;
            t.m_Forme = new Forme();
            t.m_Teren = Calatoria.Teren ?? "campie";
            t.Construieste(root);
            return t;
        }

        static (int lemne, int vanat, int oblojit) Pricepere(Grupul.Membru m) =>
            m.fisa != null && k_Pricepere.TryGetValue(m.fisa.nume, out var p) ? p : (1, 1, 1);

        static string Stele(int n) => new string('★', n) + new string('☆', 3 - n);

        void Construieste(RectTransform root)
        {
            m_Grup = root.gameObject.AddComponent<CanvasGroup>();
            m_Grup.alpha = 0f;
            // the camp painted at night: the fire burning, and the same camp with the fire out over it
            bool padure = m_Teren == "padure";
            var (aprins, stins) = padure ? (Calatoria.TaberaPadure, Calatoria.TaberaPadureStinsa) : (Calatoria.TaberaCamp, Calatoria.TaberaCampStinsa);
            m_Aprins = Fundal("Focul arde", root, aprins);
            m_Stins = Fundal("Focul stins", root, stins);
            // the fire's warmth breathing a little over the picture
            m_Caldura = Ui.Imagine("Caldura", root, null, new Color(1f, 0.55f, 0.2f, 0f));
            Ui.Umple(m_Caldura.rectTransform);
            m_Caldura.raycastTarget = false;
            if (Calatoria.TaberaSunet != null)
            {
                m_Sunet = root.gameObject.AddComponent<AudioSource>();
                m_Sunet.clip = Calatoria.TaberaSunet;
                m_Sunet.loop = true;
                m_Sunet.volume = 0f;
                m_Sunet.Play();
            }

            // the panel at the bottom
            var f = Ui.Imagine("Panoul taberei", root, m_Tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.3f;
            m_Panou = f.rectTransform;
            var membri = Grupul.Membri.Where(m => m.fisa != null).ToList();
            float col = Mathf.Clamp(820f / Mathf.Max(1, membri.Count), 200f, 280f);
            float latime = 40f + col * membri.Count + 430f;
            Ui.Pune(m_Panou, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(latime, 300f), new Vector2(0f, 26f));

            var mz = TimpSat.Momentul;
            var cal = Calendar.Data(mz != null ? mz.Ziua : 1);
            string d = $"{cal.ziSaptamana}, {cal.zi} {cal.luna}";
            var titlu = Ui.Umbra(Ui.Text("Titlu", m_Panou, $"Tabăra de noapte <size=70%><color=#{ColorUtility.ToHtmlStringRGB(Crem)}>· {d}</color></size>", 24f, Auriu, TextAlignmentOptions.TopLeft, m_Tema.FontTitlu));
            titlu.richText = true;
            Ui.Pune(titlu.rectTransform, Vector2.up, Vector2.up, new Vector2(latime - 60f, 40f), new Vector2(30f, -20f));

            m_Coloane = Ui.Nou("Grupul", m_Panou);
            Ui.Pune(m_Coloane, Vector2.up, Vector2.up, new Vector2(col * membri.Count, 220f), new Vector2(30f, -66f));
            var loc = Locul(m_Teren);
            for (int i = 0; i < membri.Count; i++)
            {
                var m = membri[i];
                var pr = Pricepere(m);
                // what each does by default: the best at it gathers wood if there is little, the healer tends wounds
                m_Treburi[m] = Treaba.Odihna;
                Coloana(m, i, col, loc);
            }
            Implicit(membri, loc);

            // the fire, the supper, the stories
            float x = 30f + col * membri.Count + 20f;
            m_Foc = Rand("Foc", m_Tema.iconFoc, x, -70f, 380f);
            m_Cina = Rand("Cina", m_Tema.iconRatii, x, -118f, 380f);
            m_Povesti = Rand("Povesti", m_Tema.iconPovesti, x, -166f, 380f);
            m_Rezumat = Ui.Text("Rezumat", m_Panou, "", 19f, Crem, TextAlignmentOptions.TopLeft, m_Tema.font);
            m_Rezumat.richText = true;
            m_Rezumat.gameObject.SetActive(false);
            m_Dormiti = Buton("Dormiți", m_Tema.iconCort, () => { if (!m_Dormit) Dormiti(); else Gata = true; }, out m_DormitiText);
            Ui.Pune(m_Dormiti, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(300f, 54f), new Vector2(-22f, 24f));
            Actualizeaza();
            StartCoroutine(Intra());
        }

        Image Fundal(string nume, RectTransform root, Sprite s)
        {
            var im = Ui.Imagine(nume, root, s, s != null ? Color.white : new Color(0.03f, 0.04f, 0.08f));
            im.raycastTarget = nume == "Focul arde";   // the camp takes the clicks, not the map under it
            var fit = im.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;
            return im;
        }

        TextMeshProUGUI Rand(string nume, Sprite icon, float x, float y, float w)
        {
            var ic = Ui.Imagine(nume, m_Panou, icon);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            Ui.Pune(ic.rectTransform, Vector2.up, new Vector2(0f, 0.5f), new Vector2(34f, 34f), new Vector2(x, y - 20f));
            var t = Ui.Text(nume + " text", m_Panou, "", 19f, Crem, TextAlignmentOptions.MidlineLeft, m_Tema.font);
            t.richText = true;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 42f), new Vector2(x + 44f, y + 1f));
            return t;
        }

        void Coloana(Grupul.Membru m, int i, float col, (float lemne, float vanat, string cum) loc)
        {
            var c = Ui.Nou("Membru", m_Coloane);
            Ui.Pune(c, Vector2.up, Vector2.up, new Vector2(col, 220f), new Vector2(i * col, 0f));
            var med = Medalion.Creeaza(c, m_Tema, m_Forme, 64f, false, true);
            Ui.Pune((RectTransform)med.transform, Vector2.up, Vector2.up, new Vector2(64f, 64f), new Vector2(14f, -14f));
            med.ArataMembru(m);
            m_Medalioane[m] = med;
            var n = Ui.Umbra(Ui.Text("Nume", c, m.fisa.nume, 20f, Auriu, TextAlignmentOptions.MidlineLeft, m_Tema.FontTitlu));
            n.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(n.rectTransform, Vector2.up, Vector2.up, new Vector2(col - 100f, 30f), new Vector2(98f, -20f));
            var ce = Ui.Text("Ce face", c, "", 16f, Stins, TextAlignmentOptions.MidlineLeft, m_Tema.font);
            ce.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(ce.rectTransform, Vector2.up, Vector2.up, new Vector2(col - 100f, 26f), new Vector2(98f, -50f));
            m_CeFace[m] = ce;

            var pr = Pricepere(m);
            var treburi = new (Treaba t, Sprite icon, string nume, string cum)[]
            {
                (Treaba.Odihna, m_Tema.iconCort, "Se odihnește", "Își trage sufletul: viață înapoi, mai multă la foc."),
                (Treaba.Lemne, m_Tema.iconLemne, "Adună lemne", $"Pricepere {Stele(pr.lemne)}. Aici: {loc.cum}."),
                (Treaba.Vanat, m_Tema.iconVanatoare, "Vânează", $"Pricepere {Stele(pr.vanat)}. Aici: {loc.cum}."),
                (Treaba.Oblojit, m_Tema.iconPansament, "Oblojește rănile", $"Pricepere {Stele(pr.oblojit)}. Îl îngrijește pe cel mai rănit."),
            };
            var imagini = new Image[treburi.Length];
            for (int k = 0; k < treburi.Length; k++)
            {
                var tr = treburi[k];
                var b = Ui.Imagine(tr.nume, c, m_Tema.sectiune);
                b.type = Image.Type.Sliced;
                b.pixelsPerUnitMultiplier = 3f;
                Ui.Pune(b.rectTransform, Vector2.up, Vector2.up, new Vector2(52f, 52f), new Vector2(14f + k * 58f, -96f));
                var ic = Ui.Imagine("Iconita", b.rectTransform, tr.icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Umple(ic.rectTransform, 9f, 9f);
                var lm = LaMouse.Buton(b.gameObject, 1.1f);
                var membru = m;
                lm.intra += () => m_Ui.Fisa($"{m.fisa.nume}: {tr.nume.ToLowerInvariant()}", tr.cum);
                lm.iese += () => m_Ui.Fisa(null, null);
                lm.clic += () => { if (m_Dormit) return; m_Treburi[membru] = tr.t; Actualizeaza(); };
                // the one chosen: a gold edge round it
                var o = b.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(1f, 0.82f, 0.4f, 0.95f);
                o.effectDistance = new Vector2(2.5f, -2.5f);
                o.enabled = false;
                imagini[k] = b;
            }
            m_Butoane[m] = imagini;
        }

        readonly Dictionary<Grupul.Membru, Medalion> m_Medalioane = new Dictionary<Grupul.Membru, Medalion>();
        readonly Dictionary<Grupul.Membru, TextMeshProUGUI> m_CeFace = new Dictionary<Grupul.Membru, TextMeshProUGUI>();

        // the first plan for the night: the best healer tends the wounds if someone is hurt, the best one gathers wood
        // when there is little, the best hunter hunts in a forest; the rest rest
        void Implicit(List<Grupul.Membru> membri, (float lemne, float vanat, string cum) loc)
        {
            var liberi = new List<Grupul.Membru>(membri);
            bool raniti = membri.Any(m => m.viata < m.ViataMax);
            if (raniti && liberi.Count > 0)
            {
                var b = liberi.OrderByDescending(m => Pricepere(m).oblojit).First();
                m_Treburi[b] = Treaba.Oblojit;
                liberi.Remove(b);
            }
            if (Grupul.Lemne < 2 && liberi.Count > 0)
            {
                var b = liberi.OrderByDescending(m => Pricepere(m).lemne).First();
                m_Treburi[b] = Treaba.Lemne;
                liberi.Remove(b);
            }
            if (loc.vanat >= 0.6f && liberi.Count > 1)
            {
                var b = liberi.OrderByDescending(m => Pricepere(m).vanat).First();
                if (Pricepere(b).vanat > 0)
                {
                    m_Treburi[b] = Treaba.Vanat;
                    liberi.Remove(b);
                }
            }
        }

        RectTransform Buton(string text, Sprite icon, System.Action clic, out TextMeshProUGUI t)
        {
            var im = Ui.Imagine("Buton", m_Panou, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = m_Tema.banda != null ? 2.2f : 1.4f;
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", im.rectTransform, icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(26f, 24f), new Vector2(50f, 0f));
            }
            t = Ui.Umbra(Ui.Text("Text", im.rectTransform, text, 21f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(t.rectTransform, 2f, 2f);
            t.rectTransform.offsetMin = new Vector2(icon != null ? 80f : 44f, t.rectTransform.offsetMin.y);
            t.rectTransform.offsetMax = new Vector2(-44f, t.rectTransform.offsetMax.y);
            var lm = LaMouse.Buton(im.gameObject, 1.04f);
            lm.intra += () => im.color = new Color(1.2f, 1.15f, 1.05f);
            lm.iese += () => im.color = Color.white;
            lm.clic += () => clic?.Invoke();
            return im.rectTransform;
        }

        // the wood there will be tonight: what is carried, and what those gathering are likely to bring
        float LemneAsteptate()
        {
            var loc = Locul(m_Teren);
            float l = Grupul.Lemne;
            foreach (var kv in m_Treburi)
                if (kv.Value == Treaba.Lemne) l += Pricepere(kv.Key).lemne * loc.lemne;
            return l;
        }

        bool Foc => LemneAsteptate() >= 0.7f;

        void Actualizeaza()
        {
            foreach (var kv in m_Butoane)
            {
                var ales = m_Treburi[kv.Key];
                for (int k = 0; k < kv.Value.Length; k++)
                {
                    bool e = (int)ales == k;
                    kv.Value[k].color = e ? new Color(1.3f, 1.2f, 0.85f) : new Color(0.5f, 0.5f, 0.55f);
                    kv.Value[k].GetComponent<Outline>().enabled = e;
                    kv.Value[k].transform.GetChild(0).GetComponent<Image>().color = e ? Color.white : new Color(0.65f, 0.65f, 0.65f);
                }
                m_CeFace[kv.Key].text = ales switch
                {
                    Treaba.Lemne => "adună lemne",
                    Treaba.Vanat => "vânează",
                    Treaba.Oblojit => "oblojește rănile",
                    _ => "se odihnește",
                };
            }
            int membri = m_Treburi.Count;
            m_Foc.text = Foc
                ? $"Focul arde <size=85%><color=#{ColorUtility.ToHtmlStringRGB(Stins)}>(lemne: {Grupul.Lemne}{(LemneAsteptate() > Grupul.Lemne + 0.01f ? " + ce se adună" : "")})</color></size>"
                : $"<color=#{ColorUtility.ToHtmlStringRGB(Rosu)}>Fără lemne, fără foc</color> <size=85%><color=#{ColorUtility.ToHtmlStringRGB(Stins)}>(trimiteți pe cineva)</color></size>";
            int cina = Mathf.Min(Grupul.Ratii, membri);
            m_Cina.text = cina >= membri
                ? $"Cina: −{HartaSectorului.Cate(membri, "rație", "rații")} <size=85%><color=#{ColorUtility.ToHtmlStringRGB(Stins)}>(rămân {Grupul.Ratii - membri})</color></size>"
                : $"<color=#{ColorUtility.ToHtmlStringRGB(Rosu)}>Nu ajung rațiile: {membri - cina} rămân flămânzi</color>";
            m_Povesti.text = Foc ? "Povești la foc" : $"<color=#{ColorUtility.ToHtmlStringRGB(Stins)}>Fără foc, nimeni nu povestește</color>";
        }

        void Update()
        {
            if (m_Aprins == null) return;
            // the fire, burning or out, changes slowly
            float tinta = (m_Dormit ? m_ArdeAzi : Foc) ? 1f : 0f;
            var c = m_Stins.color;
            c.a = Mathf.MoveTowards(c.a, 1f - tinta, Time.deltaTime / 0.8f);
            m_Stins.color = c;
            m_Caldura.color = new Color(1f, 0.55f, 0.2f, (1f - c.a) * (0.025f + 0.02f * Mathf.PerlinNoise(Time.time * 2.3f, 0.3f)));
        }

        bool m_ArdeAzi;

        // the night: who did what, the supper, the fire, the wounds, the stories
        void Dormiti()
        {
            m_Dormit = true;
            var loc = Locul(m_Teren);
            var linii = new List<string>();
            string V(string s) => $"<color=#{ColorUtility.ToHtmlStringRGB(Verde)}>{s}</color>";
            string R(string s) => $"<color=#{ColorUtility.ToHtmlStringRGB(Rosu)}>{s}</color>";

            // the wood and the game, brought before dark
            var vanat = new List<string>();
            foreach (var kv in m_Treburi.ToList())
            {
                var m = kv.Key;
                var pr = Pricepere(m);
                if (kv.Value == Treaba.Lemne)
                {
                    int brate = Mathf.RoundToInt(pr.lemne * loc.lemne * Random.Range(0.8f, 1.4f));
                    Grupul.Lemne += brate;
                    linii.Add(brate > 0 ? $"{m.fisa.nume} a adunat {HartaSectorului.Cate(brate, "braț", "brațe")} de lemne. {V($"+{brate} lemne")}" : $"{m.fisa.nume} n-a găsit lemne uscate pe aici.");
                }
                else if (kv.Value == Treaba.Vanat)
                {
                    bool prins = Random.value < Mathf.Min(0.9f, 0.3f * pr.vanat * loc.vanat + 0.05f);
                    int r = prins ? 1 + pr.vanat : 0;
                    Grupul.Ratii += r;
                    string ce = pr.vanat >= 2 ? "un iepure" : "o potârniche";
                    linii.Add(prins ? $"{m.fisa.nume} a prins {ce}. {V($"+{HartaSectorului.Cate(r, "rație", "rații")}")}" : $"{m.fisa.nume} s-a întors cu mâna goală.");
                    vanat.Add(prins ? $"{m.fisa.nume} a prins {ce}" : $"{m.fisa.nume} n-a prins nimic");
                }
            }
            // the fire
            m_ArdeAzi = Grupul.Lemne >= 1;
            if (m_ArdeAzi)
            {
                Grupul.Lemne--;
                linii.Add($"Focul arde toată noaptea. {R("−1 lemne")}");
            }
            else linii.Add(R("Fără foc: o noapte rece, se odihnesc prost."));
            // the supper
            int membri = m_Treburi.Count, mancat = Calatoria.Tabara();
            linii.Add(mancat >= membri ? $"Cina în jurul focului. {R($"−{HartaSectorului.Cate(mancat, "rație", "rații")}")}" : R($"Nu ajung rațiile: {membri - mancat} se culcă flămânzi (−3 viață)."));
            var flamanzi = m_Treburi.Keys.Skip(mancat).ToList();
            // the wounds and the rest
            foreach (var kv in m_Treburi.ToList())
            {
                var m = kv.Key;
                if (kv.Value != Treaba.Oblojit) continue;
                var cel = m_Treburi.Keys.Where(x => x.Viu && x.viata < x.ViataMax).OrderBy(x => (float)x.viata / x.ViataMax).FirstOrDefault();
                if (cel == null)
                {
                    m_Treburi[m] = Treaba.Odihna;
                    linii.Add($"{m.fisa.nume} n-a avut pe cine obloji și s-a odihnit.");
                    break;
                }
                int cat = 2 + 2 * Pricepere(m).oblojit + (m_ArdeAzi ? 2 : 0);
                int inainte = cel.viata;
                cel.viata = Mathf.Min(cel.ViataMax, cel.viata + cat);
                linii.Add(cel == m ? $"{m.fisa.nume} și-a oblojit rănile. {V($"+{cel.viata - inainte} viață")}" : $"{m.fisa.nume} i-a oblojit rănile lui {cel.fisa.nume}. {V($"+{cel.viata - inainte} viață")}");
            }
            int odihna = 0;
            foreach (var kv in m_Treburi)
            {
                var m = kv.Key;
                int cat = kv.Value == Treaba.Odihna ? (m_ArdeAzi ? 4 : 1) : (m_ArdeAzi ? 1 : 0);
                if (flamanzi.Contains(m)) cat -= 3;
                int inainte = m.viata;
                m.viata = Mathf.Clamp(m.viata + cat, 1, m.ViataMax);
                odihna += m.viata - inainte;
            }
            if (odihna > 0) linii.Add($"Somnul îi pune pe picioare. {V($"+{odihna} viață în total")}");
            foreach (var kv in m_Medalioane) kv.Value.ArataMembru(kv.Key);

            // the stories at the fire
            string poveste = "";
            if (m_ArdeAzi)
            {
                var nume = new HashSet<string>(m_Treburi.Keys.Select(x => x.fisa.nume));
                var bune = k_Povesti.Where(p => p.All(r => nume.Contains(r.cine))).ToList();
                if (bune.Count > 0)
                {
                    var p = bune[Random.Range(0, bune.Count)];
                    poveste = "\n<i>" + string.Join("\n", p.Select(r => $"<color=#{ColorUtility.ToHtmlStringRGB(Auriu)}>{(r.cine == "Fratele Elian" ? "Elian" : r.cine)}:</color> {r.text}")) + "</i>";
                }
            }

            // the journal: where they camped, the fire, the game, the hungry
            string unde = m_Teren == "padure" ? "în pădure" : "în câmp";
            var jurnal = new List<string> { $"Tabără {unde}" + (m_ArdeAzi ? ", la foc" : ", fără foc") };
            jurnal.AddRange(vanat);
            if (flamanzi.Count > 0) jurnal.Add($"{flamanzi.Count} s-au culcat flămânzi");
            JurnalulDrumului.Scrie(string.Join("; ", jurnal) + ".");

            // the panel shows how the night went
            m_Coloane.gameObject.SetActive(false);
            foreach (var nume in new[] { "Foc", "Cina", "Povesti" })
            {
                var ic = m_Panou.Find(nume);
                if (ic != null) ic.gameObject.SetActive(false);
            }
            m_Foc.gameObject.SetActive(false);
            m_Cina.gameObject.SetActive(false);
            m_Povesti.gameObject.SetActive(false);
            m_Rezumat.gameObject.SetActive(true);
            m_Rezumat.text = string.Join("\n", linii) + (poveste.Length > 0 ? "\n" + poveste : "");
            float w = m_Panou.sizeDelta.x - 60f;
            float h = m_Rezumat.GetPreferredValues(m_Rezumat.text, w - 280f, 1000f).y + 8f;
            Ui.Pune(m_Rezumat.rectTransform, Vector2.up, Vector2.up, new Vector2(w - 280f, h), new Vector2(30f, -66f));
            m_Panou.sizeDelta = new Vector2(m_Panou.sizeDelta.x, Mathf.Max(300f, 66f + h + 30f));
            m_DormitiText.text = "La drum, în zori";
        }

        IEnumerator Intra()
        {
            for (float a = 0f; a < 1f; a += Time.deltaTime / 0.8f)
            {
                m_Grup.alpha = a;
                if (m_Sunet != null) m_Sunet.volume = 0.8f * a;
                yield return null;
            }
            m_Grup.alpha = 1f;
        }

        /// <summary>The camp fades away (the night is over).</summary>
        public IEnumerator Iesi()
        {
            for (float a = 1f; a > 0f; a -= Time.deltaTime / 0.8f)
            {
                m_Grup.alpha = a;
                if (m_Sunet != null) m_Sunet.volume = 0.8f * a;
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
