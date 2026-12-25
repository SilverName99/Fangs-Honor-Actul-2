using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>What a thing of the backpack is for, as the small round sign in its square's corner says.</summary>
    public enum Folosinta { Niciuna, Merinde, Lupta, Marfa }

    // The pieces of the frame: a thing with its shadow, a square, a button, the signs and the numbers, the cloth sign.
    public partial class Tava
    {
        // ---------------------------------------------------------------- a thing

        // what is seen of each picture, as a part of it, from its top left: the pictures have margins, and what lies on the
        // plank must touch it. Written by Tools/img/inventar_piese.py: the picture's name and its file's size, then x, y,
        // width, height in the file's pixels. Two of the same name (the two breads) are told apart by their shape, not by
        // their size: the import may have made the picture smaller than its file
        static readonly Dictionary<string, List<(float forma, Rect vazut)>> k_Vazut = new Dictionary<string, List<(float, Rect)>>();

        static void CitesteVazut()
        {
            k_Vazut[""] = null;   // (read once, even if there is nothing to read)
            var fisier = Resources.Load<TextAsset>("Inventar/vazut");
            if (fisier == null) return;
            foreach (var rand in fisier.text.Split('\n'))
            {
                var p = rand.Trim().Split(' ');
                var n = new int[7];
                if (p.Length != 7 || !Enumerable.Range(1, 6).All(i => int.TryParse(p[i], out n[i]) && (i > 2 || n[i] > 0))) continue;
                if (!k_Vazut.TryGetValue(p[0], out var alLui)) k_Vazut[p[0]] = alLui = new List<(float, Rect)>();
                float w = n[1], h = n[2];
                alLui.Add((w / h, new Rect(n[3] / w, n[4] / h, n[5] / w, n[6] / h)));
            }
        }

        static string Numele(Sprite s) => s.texture != null ? s.texture.name : s.name;

        // the part of a sprite that is seen (its import may have cut the picture's margins, or a part of them)
        static Rect Vazut(Sprite s)
        {
            if (k_Vazut.Count == 0) CitesteVazut();
            var t = s.texture;
            if (t != null && k_Vazut.TryGetValue(t.name, out var alLui))
                foreach (var (forma, v) in alLui)
                {
                    float w = t.width, h = t.height;
                    if (Mathf.Abs(w / h - forma) > 0.02f) continue;
                    var r = s.rect;
                    return new Rect((v.x * w - r.x) / r.width, (v.y * h - (h - r.yMax)) / r.height, v.width * w / r.width, v.height * h / r.height);
                }
            return new Rect(0f, 0f, 1f, 1f);
        }

        /// <summary>Where a picture stands when what is seen of it goes into a box: by the box's middle, and by its top,
        /// middle or bottom (<paramref name="jos"/> 0, 0.5, 1).</summary>
        public static Rect Potrivit(Sprite s, float x, float y, float w, float h, float jos = 0.5f)
        {
            var v = Vazut(s);
            float lat = s.rect.width * v.width, inalt = s.rect.height * v.height, k = Mathf.Min(w / lat, h / inalt);
            return new Rect(x - lat * k / 2f, y - inalt * k * jos, lat * k, inalt * k);
        }

        /// <summary>A picture whose seen part fills a rectangle.</summary>
        public static Image Desen(Transform p, Sprite s, Rect la, Color? c = null)
        {
            var v = Vazut(s);
            var im = Ui.Imagine("Iconita", p, s, c);
            im.raycastTarget = false;
            La(im.rectTransform, la.x - la.width * v.x / v.width, la.y - la.height * v.y / v.height, la.width / v.width, la.height / v.height);
            return im;
        }

        /// <summary>The shadow of a thing (a small one's 3 px under it, a large one's 6), or a plain one where its picture has
        /// none of its own.</summary>
        public static Image UmbraLui(Transform p, Sprite s, Rect la, float maiJos, float alfa)
        {
            var im = Contur(p, "umbra_" + Numele(s), la, new Color(0f, 0f, 0f, alfa), maiJos);
            return im != null ? im : Umbra(p, la.x + la.width / 2f, la.y + la.height * 0.9f, la.width * 0.6f, la.height * 0.2f, alfa);
        }

        /// <summary>The light round a thing picked where it lies large.</summary>
        public static void LuminaLui(Transform p, Sprite s, Rect la)
        {
            if (Contur(p, "lumina_" + Numele(s), la, Rgb(255, 190, 84, 0.69f)) == null)
                Lumina(p, la.x + la.width / 2f, la.y + la.height / 2f, la.width * 0.8f, la.height * 0.8f, Rgb(255, 190, 84, 0.4f));
        }

        // ---------------------------------------------------------------- a square

        /// <summary>A square with what is in it.</summary>
        public class Casuta
        {
            public RectTransform rt;
            public Image fond, desen, umbra, lumina;
            /// <summary>The ring over it: under the mouse, or round a piece that fits.</summary>
            public Image rama;
            public bool ales, incercuit;
            /// <summary>The colour of its picture at rest.</summary>
            public Color culoare = Color.white;
            string m_Piesa;

            public Casuta(RectTransform rt, string piesa = null)
            {
                this.rt = rt;
                m_Piesa = piesa;
            }

            /// <summary>Its hollow: lit from inside or not; and it is no longer the one picked (something else is in the hand).</summary>
            public void Stinge(bool plin)
            {
                if (fond == null) return;
                ales = false;
                if (lumina != null) lumina.enabled = false;
                fond.sprite = Piesa(m_Piesa + (plin ? "plin" : "gol"));
            }

            /// <summary>What is in it is in the hand now: only a trace of it stays; or it is back.</summary>
            public void Ridicata(bool da)
            {
                if (desen != null) desen.color = da ? new Color(1f, 1f, 1f, 0.3f) : culoare;
                if (umbra != null) umbra.enabled = !da;
            }

            /// <summary>The mouse came over it, or left it.</summary>
            public void Rama(bool da)
            {
                if (rama != null) rama.enabled = !ales && (da || incercuit);
            }

            /// <summary>A ring that stays (a piece that fits, the other half of a ration), or no longer.</summary>
            public void Incercuieste(bool da = true)
            {
                incercuit = da;
                rama.color = Rgb(255, 214, 130, 0.9f);
                Rama(false);
            }
        }

        /// <summary>A square of the tray: a hollow in the leather, lit from inside when something is in it
        /// (<paramref name="plin"/>), with a gold edge and a light round it when it is the one picked.</summary>
        /// <param name="cat">How much of the square its thing takes.</param>
        /// <param name="alfa">How much of the thing is seen (the drawing of an empty place, what is being dragged).</param>
        public Casuta Loc(Transform p, string nume, float x, float y, float d, Sprite s, float cat, bool plin, bool ales, float alfa = 1f, int cate = 0)
        {
            string mic = d < 95f ? "loc_mic_" : "loc_";
            var c = new Casuta(Ui.Nou(nume, p), mic) { ales = ales };
            La(c.rt, x, y, d, d);
            if (ales) c.lumina = Strat(c.rt, "lumina_margine", 29f, 0f, Rgb(255, 190, 84, 0.725f));
            c.fond = Strat(c.rt, mic + (ales ? "ales" : plin ? "plin" : "gol"), 0f, 0f, Color.white, false);
            c.fond.raycastTarget = true;
            if (s != null)
            {
                var la = Potrivit(s, d / 2f, d / 2f, d * cat, d * cat);
                c.umbra = UmbraLui(c.rt, s, la, 3f, 0.9f * alfa);
                c.desen = Desen(c.rt, s, la, c.culoare = new Color(1f, 1f, 1f, alfa));
            }
            if (cate > 1)
            {
                // (Georgia's line under the letters is 0.219 of them)
                float m = d > 90f ? 24f : 20f;
                var t = Ui.Text("Cate", c.rt, cate.ToString(), m, Rgb(255, 246, 222), TextAlignmentOptions.BottomRight, fb);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Umbreste(t, true);
                La(t.rectTransform, 0f, 0f, d - 7f, d - 10f + 0.219f * m);
            }
            c.rama = Strat(c.rt, "loc_rama", 0f, 0f, Rgb(255, 214, 130, 0.55f));
            c.rama.enabled = false;
            return c;
        }

        // a layer of a square or a button: it stands out by so much, a little lower
        static Image Strat(RectTransform p, string piesa, float afara, float maiJos, Color c, bool felie = true)
        {
            var im = Ui.Imagine(piesa, p, Piesa(piesa), c);
            im.raycastTarget = false;
            if (felie)
            {
                im.type = Image.Type.Sliced;
                im.pixelsPerUnitMultiplier = 2f;
            }
            Ui.Umple(im.rectTransform, -afara, -afara);
            im.rectTransform.anchoredPosition = new Vector2(0f, -maiJos);
            return im;
        }

        /// <summary>The sign of what a thing is for, on a small dark disc at its square's top left: a fork and a knife (the
        /// rations are made of it), two swords (used in a fight), or a coin, with what is given for one of it.</summary>
        public void Semn(Casuta c, Folosinta f, int pret = 0)
        {
            if (f == Folosinta.Niciuna) return;
            bool mic = c.rt.sizeDelta.x < 95f;
            float d = mic ? 23f : 28f;
            Pune(c.rt, f == Folosinta.Marfa ? "folos_marfa" : f == Folosinta.Lupta ? "folos_lupta" : "folos_merinde", 4f, 4f, d, d).name = "Semn";
            if (pret > 0) Umbreste(Rand(c.rt, pret.ToString(), fb, mic ? 17f : 20f, Aur, 7f + d, 4f + d / 2f), true);
        }

        // ---------------------------------------------------------------- a button

        /// <summary>A button: of dark leather with a bronze edge, or, the one deed of the screen (<paramref name="aprins"/>), of
        /// lit parchment. One that can't be pressed (<paramref name="clic"/> null) is faded.</summary>
        public RectTransform Buton(Transform p, string text, float x, float y, float w, float h, float marime, Action clic, bool aprins = false)
        {
            bool poate = clic != null;
            aprins &= poate;
            var b = Ui.Nou("Buton " + text, p);
            Ui.Pune(b, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(w, h), new Vector2(x + w / 2f, -y - h / 2f));   // (it grows from its middle)
            var lumina = Strat(b, "lumina_margine", 29f, 0f, Rgb(255, 186, 80, aprins ? 0.327f : 0.16f));
            lumina.enabled = aprins;
            Strat(b, "umbra_margine", 12f, 3f, new Color(0f, 0f, 0f, poate ? 0.915f : 0.5f));
            var fond = Strat(b, aprins ? "buton_aprins" : w >= 160f ? "buton_inchis" : w > 60f ? "buton_inchis_mic" : "buton_patrat", 0f, 0f, new Color(1f, 1f, 1f, poate ? 1f : 0.37f));
            fond.raycastTarget = true;
            Rand(b, text, fb, marime, aprins ? Cerneala : poate ? Crem : Stins, w / 2f, h / 2f - 1f, 0.5f, w - 14f, !aprins);
            if (!poate) return b;
            var lm = LaMouse.Buton(b.gameObject, 1.03f);
            lm.intra = () =>
            {
                lumina.enabled = true;
                lumina.color = Rgb(255, 186, 80, aprins ? 0.62f : 0.16f);
            };
            lm.iese = () =>
            {
                lumina.enabled = aprins;
                lumina.color = Rgb(255, 186, 80, aprins ? 0.327f : 0.16f);
            };
            lm.clic = clic;
            return b;
        }

        // ---------------------------------------------------------------- the signs and the numbers

        /// <summary>The thin line between two parts of the tray.</summary>
        public static void Despart(Transform p, float x) => Pune(p, "despartitor", x, 764f, 1.5f, 272f, Rgb(196, 148, 80));

        /// <summary>The coins and a number beside them, from the left; how wide they are.</summary>
        public float Monede(Transform p, float x, float y, string cate, float marime, float lat, Color? c = null)
        {
            Desen(p, ui.tema.iconMonede, Potrivit(ui.tema.iconMonede, x + lat / 2f, y, lat, 200f));
            return lat + 10f + Lat(Rand(p, cate, fb, marime, c ?? Aur, x + lat + 10f, y));
        }

        /// <summary>The bar of somebody's health.</summary>
        public static void Bara(Transform p, float x, float y, float w, float h, float parte)
        {
            Pune(p, "bara_rama", x - 2f, y - 2f, w + 4.5f, h + 4.5f, null, true);
            var b = Pune(p, "bara_plina", x, y, w, h);
            b.type = Image.Type.Filled;
            b.fillMethod = Image.FillMethod.Horizontal;
            b.fillAmount = Mathf.Clamp01(parte);
        }

        /// <summary>The small shield and the armour, or what it is and what it would become; how wide they are (measured
        /// only, with <paramref name="p"/> null).</summary>
        public float Armura(Transform p, float x, float y, string acum, string apoi, bool maiBine, float marime, float scut)
        {
            float l = scut * 0.95f + 6f;
            if (p != null) Desen(p, ui.tema.scutMic, Potrivit(ui.tema.scutMic, x + scut * 0.443f, y, 200f, scut));
            float a = Lat(acum, fb, marime);
            if (p != null) Rand(p, acum, fb, marime, apoi != null ? CremStins : Crem, x + l, y - 1f);
            l += a;
            if (apoi == null) return l;
            var c = maiBine ? Verde : Rosu;
            if (p != null)
            {
                Pune(p, "sageata", x + l + 5f, y - 8f, 22f, 16f, c);
                Rand(p, apoi, fb, marime, c, x + l + 32f, y - 1f);
            }
            return l + 32f + Lat(apoi, fb, marime);
        }

        /// <summary>The level of his armour, as three diamonds.</summary>
        public static void Romburi(Transform p, float x, float y, int cate, int din)
        {
            for (int i = 0; i < din; i++) Pune(p, i < cate ? "romb_plin" : "romb_gol", x + i * 25f - 12f, y - 12f, 24f, 24f);
        }

        // ---------------------------------------------------------------- who stands behind the plank, the cloth sign

        /// <summary>Somebody's half-figure behind the plank (the portrait of the talk), in a warm light.</summary>
        /// <param name="x">The middle of it; or, with <paramref name="stanga"/>, its left end, where the portrait is cut: from
        /// the screen's edge, not the stage's, or on a wider screen the cut would be seen.</param>
        public void Chipul(Transform p, Sprite s, float x, float h, bool stanga = false, bool intors = false)
        {
            float w = h * s.rect.width / s.rect.height, margine = stanga ? Margine : 0f, x0 = stanga ? x - margine : x - w / 2f;
            LuminaMare(p, stanga ? 300f - margine : x + 16f, stanga ? 360f : 330f, 520f, 460f, Rgb(255, 174, 90, 0.233f));
            var om = Ui.Nou("Chipul", p);
            Ui.Pune(om, Vector2.up, new Vector2(0.5f, 0f), new Vector2(w, h), new Vector2(x0 + w / 2f, -YScandura - 8f));
            Contur(om, "contur_" + Numele(s), new Rect(0f, 0f, w, h), Rgb(255, 206, 120, 0.235f));
            var im = Ui.Imagine("Portret", om, s);
            im.raycastTarget = false;
            La(im.rectTransform, 0f, 0f, w, h);
            if (intors) om.localScale = new Vector3(-1f, 1f, 1f);
        }

        /// <summary>The cloth sign in the screen's corner (Act 1's): it opens the story's things, or goes back to the group.</summary>
        public void Steagul(string unu, string doi, Action clic)
        {
            var s = Ui.Nou("Semnul de panza", m_Colt);
            Ui.Pune(s, Vector2.one, new Vector2(0.5f, 1f), new Vector2(162f, 222f), new Vector2(-95f, 14f));
            Contur(s, "umbra_semn", new Rect(0f, 0f, 162f, 222f), new Color(0f, 0f, 0f, 0.9f), 5f);
            Pune(s, "semn", 0f, 0f, 162f, 222f).raycastTarget = true;
            Rand(s, unu, fb, 20f, Crem, 81f, 91f, 0.5f, 126f);
            Rand(s, doi, fb, 20f, Crem, 81f, 116f, 0.5f, 126f);
            LaMouse.Buton(s.gameObject, 1.05f).clic = clic;
        }

        // ---------------------------------------------------------------- what the mouse carries

        /// <summary>Something is being dragged (no card at the mouse meanwhile).</summary>
        public bool SeTrage => m_Dus != null;

        RectTransform m_Dus;
        Image m_DusDesen;
        GameObject m_DusNu;

        /// <summary>A thing is picked up: its picture goes with the mouse, a little over the hand.</summary>
        public void Ridica(Sprite s)
        {
            LasaJos();
            FaraFisa();
            m_Dus = Ui.Nou("Fantoma", root);
            m_Dus.sizeDelta = Vector2.zero;
            var la = Potrivit(s, 0f, 0f, 104f, 104f);
            UmbraLui(m_Dus, s, la, 8f, 0.948f);
            m_DusDesen = Desen(m_Dus, s, la);
            m_DusNu = Pune(m_Dus, "nu_se_poate", 24f, -64f, 40f, 40f).gameObject;
            m_DusNu.SetActive(false);
        }

        /// <summary>It follows the mouse; over somebody who can't have it (<paramref name="nu"/>), with the sign that says
        /// so.</summary>
        public void Duce(PointerEventData e, bool nu = false)
        {
            if (m_Dus == null) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, e.position, e.pressEventCamera, out var p);
            m_Dus.anchoredPosition = p + new Vector2(-14f, 20f);
            m_DusNu.SetActive(nu);
            m_DusDesen.color = nu ? Rgb(191, 191, 191) : Color.white;
        }

        public void LasaJos()
        {
            if (m_Dus != null) UnityEngine.Object.Destroy(m_Dus.gameObject);
            m_Dus = null;
        }

        /// <summary>The mouse is over the tray, not over what is behind the plank.</summary>
        public bool PesteTava(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(fata, e.position, e.pressEventCamera, out var p);
            return fata.rect.yMax - p.y > YScandura + 18f;
        }

        // ---------------------------------------------------------------- the card at the mouse

        /// <summary>The card at the mouse; or, with <paramref name="deasupra"/> (down the stage), standing on that line over the
        /// mouse, where what is written under it must stay in sight.</summary>
        public void Fisa(string titlu, string text, float deasupra = 0f)
        {
            if (m_Fisa != null && !SeTrage) m_Fisa.Arata(titlu, text, deasupra);
        }

        public void FaraFisa()
        {
            if (m_Fisa != null) m_Fisa.gameObject.SetActive(false);
        }

        /// <summary>The card of an ability, as in the fight, with the numbers of the one who has it.</summary>
        public void FisaAbilitatii(Abilitate a, FisaLuptator cine)
        {
            if (m_Fisa != null && !SeTrage) m_Fisa.Arata(a, cine);
        }
    }

    /// <summary>The card beside the mouse: a small piece of the tray's leather, with a title and a few lines; for an ability,
    /// the fight's card: the places it is used from and whom it reaches, its name and kind, its numbers and effects.</summary>
    public class FisaTava : MonoBehaviour
    {
        const float k_Px = 18f, k_Py = 14f, k_Lat = 300f, k_LatAbilitate = 270f;

        RectTransform m_Rt, m_Root;
        TextMeshProUGUI m_Titlu, m_Fel, m_Text;
        MiniGrila m_Grila;

        public static FisaTava Creeaza(Tava t)
        {
            var rt = Ui.Nou("Fisa tavei", t.root);
            var a = rt.gameObject.AddComponent<FisaTava>();
            a.m_Rt = rt;
            a.m_Root = t.root;
            Felie("umbra_margine", rt, 14f, new Color(0f, 0f, 0f, 0.95f));
            Felie("buton_inchis", rt, 0f, Color.white);
            a.m_Titlu = Ui.Text("Titlu", rt, "", 20f, Tava.Aur, TextAlignmentOptions.TopLeft, t.fb);
            a.m_Fel = Ui.Text("Fel", rt, "", 16f, Tava.CremStins, TextAlignmentOptions.Top, t.fi);
            a.m_Text = Ui.Text("Text", rt, "", 17f, Tava.Crem, TextAlignmentOptions.TopLeft, t.f);
            a.m_Text.richText = true;
            a.m_Grila = MiniGrila.Creeaza(rt, 14f, t.ui.tema.font, Tava.Crem, "", "");
            a.m_Grila.FaraNume();
            rt.gameObject.SetActive(false);
            return a;
        }

        static void Felie(string piesa, RectTransform p, float afara, Color c)
        {
            var im = Ui.Imagine(piesa, p, Tava.Piesa(piesa), c);
            im.type = Image.Type.Sliced;
            im.pixelsPerUnitMultiplier = 2f;
            im.raycastTarget = false;
            Ui.Umple(im.rectTransform, -afara, -afara);
        }

        float m_Deasupra;

        public void Arata(string titlu, string text, float deasupra = 0f)
        {
            m_Deasupra = deasupra;
            gameObject.SetActive(true);   // (a hidden text is measured wrong)
            Aseaza(titlu, null, text ?? "", null);
        }

        public void Arata(Abilitate a, FisaLuptator cine)
        {
            m_Deasupra = 0f;
            gameObject.SetActive(true);
            Aseaza(a.nume, InterfataLupta.FelAbilitate(a), Randurile(a, cine), a);
        }

        // the fight's lines; the numbers, which there are those of somebody in the fight, from his sheet
        static string Randurile(Abilitate a, FisaLuptator f)
        {
            var r = new List<string>();
            if (a.PeInamici) r.Add(a.sigur ? "Nu ratează" : $"Precizie {f.precizie + a.precizie}");
            if (a.Loveste)
            {
                r.Add($"Daune {Mathf.Max(1, Mathf.RoundToInt(f.dauneMin * a.daune))}–{Mathf.Max(1, Mathf.RoundToInt(f.dauneMax * a.daune))}");
                r.Add($"Critic {f.critic + a.critic}%");
            }
            string rest = InterfataLupta.RanduriAbilitate(a, null, true);
            if (rest.Length > 0) r.Add(rest);
            return string.Join("\n", r);
        }

        void Aseaza(string titlu, string fel, string text, Abilitate a)
        {
            bool la_mijloc = a != null;
            if (!la_mijloc) text = Ui.Legat(text);   // (no word alone on its last row)
            float max = la_mijloc ? k_LatAbilitate : k_Lat, y = k_Py;
            m_Titlu.alignment = la_mijloc ? TextAlignmentOptions.Top : TextAlignmentOptions.TopLeft;
            m_Text.alignment = la_mijloc ? TextAlignmentOptions.Top : TextAlignmentOptions.TopLeft;
            m_Grila.gameObject.SetActive(la_mijloc);
            m_Fel.gameObject.SetActive(la_mijloc);
            var toate = new List<(TextMeshProUGUI t, string s, float dupa)> { (m_Titlu, titlu, 4f) };
            if (la_mijloc) toate.Add((m_Fel, fel, 6f));
            if (text.Length > 0) toate.Add((m_Text, text, 0f));
            m_Text.gameObject.SetActive(text.Length > 0);
            foreach (var (t, s, _) in toate) t.text = s;
            var marimi = toate.Select(x => x.t.GetPreferredValues(x.s, max, 600f)).ToList();
            var grila = (RectTransform)m_Grila.transform;
            float w = Mathf.Min(max, marimi.Max(m => m.x) + 2f);
            if (la_mijloc)
            {
                w = Mathf.Max(w, grila.sizeDelta.x + 20f);
                m_Grila.Arata(a);
                Ui.Pune(grila, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), grila.sizeDelta, new Vector2(0f, -y));
                y += grila.sizeDelta.y - 4f;
            }
            for (int i = 0; i < toate.Count; i++)
            {
                Tava.La(toate[i].t.rectTransform, k_Px, y, w, marimi[i].y + 1f);
                y += marimi[i].y + toate[i].dupa;
            }
            Ui.Pune(m_Rt, Vector2.zero, Vector2.up, new Vector2(w + 2f * k_Px, y + k_Py), Vector2.zero);
            transform.SetAsLastSibling();
            LateUpdate();
        }

        // beside the mouse, kept on the screen
        void LateUpdate()
        {
            var r = m_Root.rect;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Root, InterfataSat.Mouse, null, out var p);
            p -= r.min;
            var s = m_Rt.sizeDelta;
            float x = p.x + 26f, y = p.y - 22f;
            if (x + s.x > r.width - 8f) x = p.x - 18f - s.x;
            if (y - s.y < 8f) y = Mathf.Min(r.height - 8f, p.y + 18f + s.y);
            if (m_Deasupra > 0f) (x, y) = (Mathf.Clamp(p.x - s.x / 2f, 8f, r.width - 8f - s.x), 1080f - m_Deasupra + s.y);
            m_Rt.anchoredPosition = new Vector2(x, y);
        }
    }
}
