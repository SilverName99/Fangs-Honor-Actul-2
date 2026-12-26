using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What is known of the road ahead, on the map (step C3; the form is PROVISIONAL, proposed by Claude): what was seen for
    /// today and for tomorrow (Finn's Iscoada, Kaia's tracks, a high place) has its disc on the dotted way, there where it will
    /// come; a day seen clear has green dots; and the places where the night has a name of its own (Calatoria.Popasuri.cs) have
    /// a small flame, as long as a way past them is shown. Under the mouse each says what it is. What was seen is on the road's
    /// band too, with the same card (BandaZilelor.Vazute).
    /// </summary>
    public partial class HartaSectorului
    {
        class Semn
        {
            public RectTransform rt;
            public Image icon;
            public CanvasGroup grup;
            public string titlu, text;
            public float ore;   // where it stands, in hours of walking
        }

        readonly List<Semn> m_Vazute = new List<Semn>(), m_Flacari = new List<Semn>();
        [Uitat("pictures, looked for once")] static readonly Dictionary<string, Sprite> s_IconVazut = new Dictionary<string, Sprite>();
        Semn m_SubSemn, m_FisaSemn;   // the one under the mouse; the one whose card is shown
        bool m_SemneMutate;           // one came, went or moved: the names, which keep clear of them, are to be put again

        // the i-th sign of a pool, on the map at (x, y) of the picture, over the dots and the tents, under the target and the marker
        Semn PuneSemnul(List<Semn> semne, int i, string nume, Sprite icon, float marime, Vector2 poz, float ore, string titlu, string text)
        {
            while (i >= semne.Count)
            {
                var d = Ui.Imagine(nume, m_Strat, m_Forme.disc, new Color(0.24f, 0.14f, 0.07f, 0.97f));
                var ic = Ui.Imagine("Iconita", d.rectTransform, null);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Umple(ic.rectTransform, 4f, 4f);
                var inel = Ui.Imagine("Inel", d.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, Auriu);
                inel.raycastTarget = false;
                Ui.Umple(inel.rectTransform, -2f, -2f);
                var nou = new Semn { rt = d.rectTransform, icon = ic, grup = d.gameObject.AddComponent<CanvasGroup>() };
                var lm = LaMouse.Pe(d.gameObject);
                lm.intra += () => m_SubSemn = nou;
                lm.iese += () =>
                {
                    if (m_SubSemn == nou) m_SubSemn = null;
                    SatNavigare.Instanta.interfata?.Fisa(null, null);
                };
                // (a click goes through to the place under it)
                lm.clic += () => Clic(SatNavigare.Instanta.CeEsteLa(SatNavigare.Instanta.cam.ScreenToWorldPoint(InterfataSat.Mouse)));
                d.gameObject.SetActive(false);
                semne.Add(nou);
            }
            var s = semne[i];
            var loc = new Vector2(poz.x, -poz.y);
            if (!s.rt.gameObject.activeSelf || s.rt.anchoredPosition != loc) m_SemneMutate = true;
            s.titlu = titlu;
            s.text = text;
            s.ore = ore;
            s.icon.sprite = icon;
            Ui.Pune(s.rt, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(marime, marime), loc);
            if (!s.rt.gameObject.activeSelf)
            {
                s.rt.gameObject.SetActive(true);
                s.rt.SetAsLastSibling();
                s.rt.SetSiblingIndex(m_Tinta.GetSiblingIndex());
            }
            return s;
        }

        // what waits there, in a picture: the beast's own face, a map for the rest (the orcs by their fire are only smoke from afar; and
        // where something else than the beast is seen, a log or a red rock, nobody knows yet that it is one)
        static Sprite IconVazut(Calatoria.Eveniment e, TemaInterfata tema)
        {
            if (s_IconVazut.TryGetValue(e.id, out var icon) && icon != null) return icon;
            string lupta = Calatoria.CuFiare(e) && !e.Cand.ContainsKey("vazut") ? e.optiuni.SelectMany(o => (o.efecte ?? "").Split(';')).Select(x => x.Trim()).FirstOrDefault(x => x.StartsWith("lupta=")) : null;
            string cine = lupta?.Substring(6).Split('*', ',')[0].Trim();
            var fata = cine != null ? ListaLuptatori.Incarca()?.inamici.Find(x => x != null && x.nume == cine)?.fata : null;
            return s_IconVazut[e.id] = fata != null ? fata : tema.iconHarta;
        }

        static string ZiuaVazuta(int zi, int azi) => zi == azi ? "Azi, pe drum" : "Mâine, pe drum";

        // what is seen of it from afar, as a title
        static string TextVazut(Calatoria.Eveniment e, string cine)
        {
            string ce = Calatoria.CeSeVede(e);
            return $"{char.ToUpper(ce[0])}{ce.Substring(1)}\n<size=85%><color=#{Culoare(Stins)}>{cine}</color></size>";
        }

        /// <summary>What is known of today's and tomorrow's road, for its band: an event, with its picture and the hour of walking
        /// it comes at (from = up to), or the piece of a day seen clear (no picture); and the card.</summary>
        public static List<(float de, float pana, Sprite icon, string titlu, string text)> CeSeStie(TemaInterfata tema)
        {
            var l = new List<(float, float, Sprite, string, string)>();
            int azi = Povestea.Azi;
            foreach (var (zi, e, ore, cine) in Calatoria.Prevazute(azi)) l.Add((ore, ore, IconVazut(e, tema), ZiuaVazuta(zi, azi), TextVazut(e, cine)));
            for (int zi = azi; zi <= azi + 1; zi++)
                if (Calatoria.ZiLibera(zi) && Calatoria.BucataZilei(zi) is (float de, float pana)) l.Add((de, pana, null, ZiuaVazuta(zi, azi), "Drumul e liber."));
            return l;
        }

        void AscundeDeLa(List<Semn> semne, int n)
        {
            for (int i = n; i < semne.Count; i++)
            {
                m_SemneMutate |= semne[i].rt.gameObject.activeSelf;
                semne[i].rt.gameObject.SetActive(false);
            }
        }

        // the card of the sign under the mouse: from LateUpdate, after everyone's Update (in the frame the mouse comes from
        // the map onto a sign, the map's own "nothing under the mouse" would hide it)
        void FisaSemnului()
        {
            if (m_SubSemn == m_FisaSemn) return;
            m_FisaSemn = m_SubSemn;
            if (m_SubSemn != null) SatNavigare.Instanta.interfata?.Fisa(m_SubSemn.titlu, m_SubSemn.text);
        }

        // the flames of the places' stops, over the way that is shown (both, on a sheet with two); the names are put after them
        void ArataFlacarile(Plan p, Plan alta)
        {
            AscundeDeLa(m_Flacari, 0);   // (put anew: over the tents just drawn)
            int n = 0;
            foreach (var cale in new[] { p, alta })
            {
                if (cale == null) continue;
                foreach (var x in popasuriCuNume)
                {
                    if (string.IsNullOrEmpty(x.nod) || !(cale.OreLaNod(x.nod) is float ore) || ore > cale.oreMers - 0.01f || m_Flacari.FindIndex(0, n, f => f.titlu == x.nume) >= 0) continue;
                    // a little over the dots, so that tonight's tent, when it stands right there, doesn't cover it
                    PuneSemnul(m_Flacari, n++, "Popas cu nume", m_Tema.iconFoc, 24f, cale.La(ore / cale.oreMers) - new Vector2(0f, 26f), ore, x.nume,
                        $"{x.rand}\n<size=85%><color=#{Culoare(Stins)}>Tabăra se face aici dacă seara cade prin apropiere.</color></size>").grup.alpha = 1f;
                }
            }
            m_SemneMutate = false;
        }

        // the discs of what was seen for today and for tomorrow, and the green dots of the days seen clear: at each step of the
        // walk, after the dots were painted (null = no way is under way)
        void ArataVazutele(Plan p)
        {
            int n = 0;
            if (p != null)
            {
                int azi = Momentul != null ? Momentul.Ziua : 1;
                foreach (var (zi, e, ore, cine) in Calatoria.Prevazute(azi))
                    PuneSemnul(m_Vazute, n++, "Văzut dinainte", IconVazut(e, m_Tema), 38f, p.La(ore / p.oreMers), ore, ZiuaVazuta(zi, azi), TextVazut(e, cine));
                for (int zi = azi; zi <= azi + 1; zi++)
                {
                    if (!Calatoria.ZiLibera(zi) || !(Calatoria.BucataZilei(zi) is (float de, float pana))) continue;
                    for (int i = 0; i < m_OrePuncte.Count && i < m_Puncte.Count; i++)
                    {
                        if (m_OrePuncte[i] <= Mathf.Max(de, Calatoria.Mers) || m_OrePuncte[i] > pana) continue;
                        var mijloc = m_Puncte[i].transform.GetChild(0).GetComponent<Image>();
                        mijloc.color = new Color(Verde.r, Verde.g, Verde.b, mijloc.color.a);
                    }
                }
                foreach (var f in m_Flacari) f.grup.alpha = f.ore < Calatoria.Mers ? 0.45f : 1f;   // (those behind fade, as the dots)
            }
            AscundeDeLa(m_Vazute, n);
            if (!m_SemneMutate) return;
            m_SemneMutate = false;
            AseazaNumele();
        }

        // the days seen clear, for the marker's card ("" = none)
        static string ZileLibere()
        {
            if (!Calatoria.Activa) return "";
            int azi = Momentul != null ? Momentul.Ziua : 1;
            string s = "";
            if (Calatoria.ZiLibera(azi)) s += $"\nPână la {(Calatoria.Popas < Calatoria.Plan.popasuri.Count ? "popasul de diseară" : Calatoria.Plan.spre.FaraArticol)}, drumul e liber.";
            if (Calatoria.ZiLibera(azi + 1)) s += "\nMâine, drumul e liber.";
            return s;
        }
    }
}
