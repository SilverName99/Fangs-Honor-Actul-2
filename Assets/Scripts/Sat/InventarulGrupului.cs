using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The inventory (interfata_actul2.md): the group's backpack, with more room from the zimbrac's saddle and the horse
    /// (decided by the author: the saddle gives room in the inventory); each one's gear, not only Vale's: the weapon,
    /// the set (head, coat, trousers; with the whole set the character looks different) and the armour's level (1–3);
    /// the rations and the fight items (potions, bandages) in sight. In the fight interface's family: the slate window,
    /// the gold frames of the abilities, the count in a small badge. Opened from the backpack's button or the key I;
    /// closed with "Închide", Esc, I or a click beside it. While it is open, the walk waits.
    /// </summary>
    public class InventarulGrupului : MonoBehaviour
    {
        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);
        static Color Stins => new Color(0.72f, 0.68f, 0.6f);

        /// <summary>The inventory is open somewhere (the walk waits, Esc closes it).</summary>
        public static bool Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = false;

        // the backpack's room: on foot, then what the saddles add (PROVISIONAL, proposed by Claude)
        const int k_Coloane = 6, k_PeJos = 12, k_Sa = 6, k_Cal = 6;

        TemaInterfata m_Tema;
        ObiecteGrup m_Obiecte;
        InterfataSat m_Ui;
        Forme m_Forme;
        RectTransform m_Panou, m_Continut;

        public static InventarulGrupului Creeaza(InterfataSat ui, RectTransform canvas, TemaInterfata tema, ObiecteGrup obiecte)
        {
            var root = Ui.Nou("Inventarul", canvas);
            Ui.Umple(root);
            var inv = root.gameObject.AddComponent<InventarulGrupului>();
            inv.m_Ui = ui;
            inv.m_Tema = tema;
            inv.m_Obiecte = obiecte;
            inv.m_Forme = new Forme();
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.35f));   // over the blurred screen
            Ui.Umple(umbra.rectTransform, -10f, -10f);
            LaMouse.Pe(umbra.gameObject).clic = () => inv.Arata(false);
            inv.Construieste();
            root.gameObject.SetActive(false);
            return inv;
        }

        public bool Activ => gameObject.activeSelf;

        void Construieste()
        {
            var f = Ui.Imagine("Panou", transform, m_Tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.1f;
            m_Panou = f.rectTransform;
            Ui.Pune(m_Panou, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1500f, 760f), new Vector2(0f, -44f));
            // the name on the band, over the window's top edge
            var b = Ui.Imagine("Banda", m_Panou, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 1.5f;
            b.raycastTarget = false;
            Ui.Pune(b.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(350f, 62f), new Vector2(0f, 0f));
            // the letters 15% smaller, the band as it was (asked by the author)
            var t = Ui.Umbra(Ui.Text("Titlu", b.rectTransform, "Inventarul", 25.5f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            Ui.Umple(t.rectTransform, 70f, 6f);
            m_Continut = Ui.Nou("Continut", m_Panou);
            Ui.Umple(m_Continut);

            var inchide = Ui.Imagine("Inchide", m_Panou, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            inchide.type = Image.Type.Sliced;
            inchide.pixelsPerUnitMultiplier = 2.2f;
            Ui.Pune(inchide.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(200f, 54f), new Vector2(-30f, 26f));
            var it = Ui.Umbra(Ui.Text("Text", inchide.rectTransform, "Închide", 21f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            Ui.Umple(it.rectTransform, 40f, 2f);
            var lm = LaMouse.Buton(inchide.gameObject, 1.04f);
            lm.clic = () => Arata(false);
            lm.intra = () => inchide.color = new Color(1.2f, 1.15f, 1.05f);
            lm.iese = () => inchide.color = Color.white;
        }

        public void Arata(bool da)
        {
            gameObject.SetActive(da);
            Deschis = da;
            if (!da) return;
            transform.SetAsLastSibling();
            foreach (Transform c in m_Continut) Destroy(c.gameObject);
            Echipament();
            Rucsac();
        }

        void OnDisable() => Deschis = false;

        TextMeshProUGUI Text(Transform p, string s, float marime, Color c, Vector2 pos, Vector2 size, TextAlignmentOptions al, bool titlu = false)
        {
            var t = Ui.Text("Text", p, s, marime, c, al, titlu ? m_Tema.FontTitlu : m_Tema.font);
            t.richText = true;
            Ui.Pune(t.rectTransform, Vector2.up, Vector2.up, size, pos);
            return t;
        }

        // a box like the abilities' and the fight items': sunk in, with a gold frame; something in it, or empty
        Image Caseta(Transform p, Vector2 pos, float m, Sprite ce, bool gol, string titlu, string text, int cate = 0)
        {
            var fund = Ui.Imagine("Fund", p, null, new Color(0f, 0f, 0f, gol ? 0.75f : 0.4f));
            fund.raycastTarget = false;
            Ui.Pune(fund.rectTransform, Vector2.up, Vector2.up, new Vector2(m - 10f, m - 10f), pos + new Vector2(5f, -5f));
            var r = Ui.Imagine("Caseta", p, m_Tema.ramaAbilitate != null ? m_Tema.ramaAbilitate : m_Tema.slot, gol ? new Color(0.5f, 0.45f, 0.4f) : Color.white);
            Ui.Pune(r.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(m, m), pos + new Vector2(m / 2f, -m / 2f));
            if (ce != null)
            {
                var ic = Ui.Imagine("Iconita", r.rectTransform, ce);
                Ui.Umple(ic.rectTransform, m * 0.13f, m * 0.13f);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
            }
            if (cate > 1)
            {
                var bul = Ui.Imagine("Bulina", r.rectTransform, m_Forme.disc, new Color(0.1f, 0.08f, 0.07f, 0.95f));
                bul.raycastTarget = false;
                Ui.Pune(bul.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(30f, 30f), new Vector2(-3f, 3f));
                var inel = Ui.Imagine("Inel", bul.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, Auriu);
                inel.raycastTarget = false;
                Ui.Umple(inel.rectTransform, -1f, -1f);
                var t = Ui.Text("Cate", bul.rectTransform, cate.ToString(), 15f, Crem, TextAlignmentOptions.Center, m_Tema.font);
                t.fontStyle = FontStyles.Bold;
                Ui.Umple(t.rectTransform);
            }
            if (titlu != null)
            {
                var lm = gol ? LaMouse.Pe(r.gameObject) : LaMouse.Buton(r.gameObject, 1.06f);
                lm.intra = () => { r.color = gol ? new Color(0.65f, 0.6f, 0.55f) : new Color(1.2f, 1.15f, 1.05f); m_Ui.Fisa(titlu, text); };
                lm.iese = () => { r.color = gol ? new Color(0.5f, 0.45f, 0.4f) : Color.white; m_Ui.Fisa(null, null); };
            }
            else r.raycastTarget = false;
            return r;
        }

        // ---------------------------------------------------------------- the group

        static Color Rosu => new Color(0.78f, 0.16f, 0.12f);
        static Color Otel => new Color(0.62f, 0.66f, 0.72f);
        static Color Verde => new Color(0.55f, 0.95f, 0.45f);
        static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);

        // a bar in a fine gold frame: the dark channel, filled to a part, and a number beside it
        void Bara(Vector2 pos, float lung, float parte, Color c, string text)
        {
            var fund = Ui.Imagine("Bara", m_Continut, null, new Color(0f, 0f, 0f, 0.6f));
            fund.raycastTarget = false;
            Ui.Pune(fund.rectTransform, Vector2.up, Vector2.up, new Vector2(lung, 14f), pos);
            var plin = Ui.Imagine("Plin", fund.rectTransform, null, c);
            plin.raycastTarget = false;
            Ui.Pune(plin.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(Mathf.Clamp01(parte) * (lung - 4f), 10f), new Vector2(2f, 0f));
            if (m_Tema.celula != null)
            {
                var r = Ui.Imagine("Rama", fund.rectTransform, m_Tema.celula);
                r.type = Image.Type.Sliced;
                r.pixelsPerUnitMultiplier = 13f;
                r.raycastTarget = false;
                Ui.Umple(r.rectTransform, -2f, -2f);
            }
            Text(m_Continut, text, 16f, Crem, new Vector2(pos.x + lung + 12f, pos.y + 4f), new Vector2(170f, 24f), TextAlignmentOptions.TopLeft);
        }

        // the left half (asked by the author: not the weapon and the set, something else): each one with his face, his
        // health and armour, his active abilities, and the way to his gear
        void Echipament()
        {
            Text(m_Continut, "Grupul", 22f, Auriu, new Vector2(40f, -46f), new Vector2(640f, 36f), TextAlignmentOptions.TopLeft, true);
            Text(m_Continut, "<i>Viața, armura și abilitățile active ale fiecăruia. Echipamentul se schimbă în fereastra lui.</i>", 16f, Stins,
                 new Vector2(40f, -84f), new Vector2(680f, 44f), TextAlignmentOptions.TopLeft);
            var membri = Grupul.Membri.Where(m => m.fisa != null).ToList();
            for (int i = 0; i < membri.Count; i++)
            {
                var m = membri[i];
                var f = m.fisa;
                float y = -132f - i * 196f;
                // the face, with its name centred under it (asked by the author)
                const float cx = 104f;
                var med = Medalion.Creeaza(m_Continut, m_Tema, m_Forme, 70f, false, true);
                med.ArataMembru(m);
                Ui.Pune((RectTransform)med.transform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(70f, 70f), new Vector2(cx, y - 52f));
                var nume = Ui.Umbra(Text(m_Continut, f.nume, 21f, Auriu, new Vector2(cx - 80f, y - 106f), new Vector2(160f, 56f), TextAlignmentOptions.Top, true));
                nume.lineSpacing = -12f;
                var mb = m;
                var mt = med.transform;
                var lmf = LaMouse.Pe(med.transform.Find("Fond").gameObject);
                lmf.intra = () => { mt.localScale = Vector3.one * 1.07f; m_Ui.Fisa(f.nume, "Un clic îl deschide în carte."); };
                lmf.iese = () => { mt.localScale = Vector3.one; m_Ui.Fisa(null, null); };
                lmf.clic = () => m_Ui.DeschideCartea(0, mb);

                // health and armour, as bars
                const float x0 = 214f, lung = 250f;
                Text(m_Continut, "Viață", 16f, Stins, new Vector2(x0, y - 2f), new Vector2(80f, 24f), TextAlignmentOptions.TopLeft);
                Bara(new Vector2(x0 + 78f, y - 6f), lung, m.viata / (float)Mathf.Max(1, m.ViataMax), Rosu, $"{m.viata} / {m.ViataMax}");
                int ech = Echipamentul.Armura(m);
                Text(m_Continut, "Armură", 16f, Stins, new Vector2(x0, y - 36f), new Vector2(80f, 24f), TextAlignmentOptions.TopLeft);
                Bara(new Vector2(x0 + 78f, y - 40f), lung, m.ArmuraMax > 0 ? m.armura / (float)m.ArmuraMax : 0f, Otel,
                     $"{m.armura}{(ech > 0 ? $" <color=#{Hex(Verde)}>+{ech}</color>" : "")}");
                // the armour's level, as three diamonds, after it
                int nivel = Mathf.Clamp(f.NivelArmura, 1, FisaLuptator.NivelMaxim);
                for (int k = 0; k < FisaLuptator.NivelMaxim; k++)
                {
                    var d = Ui.Imagine("Nivel", m_Continut, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament, k < nivel ? Color.white : new Color(0.3f, 0.28f, 0.26f, 0.9f));
                    d.preserveAspect = true;
                    Ui.Pune(d.rectTransform, Vector2.up, Vector2.up, new Vector2(22f, 22f), new Vector2(x0 + 78f + lung + 70f + k * 24f, y - 36f));
                    var lmd = LaMouse.Pe(d.gameObject);
                    lmd.intra = () => m_Ui.Fisa($"Armura: {f.numeArmura}", $"{f.ArmuraCuNivel} armură{(ech > 0 ? $", și +{ech} din echipament" : "")}.\nNivelul ei: {nivel} din {FisaLuptator.NivelMaxim}. Se îmbunătățește la fierar.");
                    lmd.iese = () => m_Ui.Fisa(null, null);
                }

                // his active abilities (chosen before a fight), small; a click opens them in the book
                Text(m_Continut, "Active", 16f, Stins, new Vector2(x0, y - 84f), new Vector2(80f, 24f), TextAlignmentOptions.TopLeft);
                for (int k = 0; k < 4; k++)
                {
                    var ab = k < f.active.Count ? f.active[k] : null;
                    var b = Ui.Imagine("Activa", m_Continut, m_Tema.buton, ab != null ? Color.white : new Color(1f, 1f, 1f, 0.35f));
                    Ui.Pune(b.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(52f, 52f), new Vector2(x0 + 78f + 26f + k * 58f, y - 92f));
                    if (ab == null) { b.raycastTarget = false; continue; }
                    var ic = Ui.Imagine("Iconita", b.rectTransform, ab.iconita);
                    Ui.Umple(ic.rectTransform, 8f, 8f);
                    ic.preserveAspect = true;
                    ic.raycastTarget = false;
                    var lma = LaMouse.Buton(b.gameObject, 1.1f);
                    lma.intra = () => m_Ui.Fisa(ab.nume, InterfataLupta.TextAbilitate(ab, null, true) + "\n<i>Un clic: abilitățile lui, în carte.</i>");
                    lma.iese = () => m_Ui.Fisa(null, null);
                    lma.clic = () => m_Ui.DeschideCartea(1, mb);
                }

                // his gear, in its own window ("Înapoi" comes back here)
                var eb = Ui.Imagine("Echipamentul", m_Continut, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
                eb.type = Image.Type.Sliced;
                eb.pixelsPerUnitMultiplier = 3.6f;   // small pointed ends: the letters stay clear of them
                Ui.Pune(eb.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(206f, 46f), new Vector2(632f, y - 92f));
                var et = Ui.Umbra(Ui.Text("Text", eb.rectTransform, "Echipamentul", 15.5f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu));
                Ui.Umple(et.rectTransform, 44f, 2f);
                et.textWrappingMode = TextWrappingModes.NoWrap;
                et.enableAutoSizing = true;
                et.fontSizeMin = 12f;
                et.fontSizeMax = 15.5f;
                var lme = LaMouse.Buton(eb.gameObject, 1.05f);
                lme.intra = () => { eb.color = new Color(1.2f, 1.15f, 1.05f); m_Ui.Fisa($"Echipamentul lui {f.nume.Replace("Fratele ", "")}", $"Ce poartă: capul, haina, arma, pantalonii, mâna a doua.{(Echipamentul.AreSetul(m) ? $"\n<color=#{Hex(Verde)}>{Echipamentul.SetVanator}, întreg.</color>" : "")}"); };
                lme.iese = () => { eb.color = Color.white; m_Ui.Fisa(null, null); };
                lme.clic = () => m_Ui.DeschideEchipamentul(mb);
            }
            // the line between the two halves
            var linie = Ui.Imagine("Linie", m_Continut, null, new Color(1f, 0.84f, 0.5f, 0.35f));
            linie.raycastTarget = false;
            Ui.Pune(linie.rectTransform, Vector2.up, Vector2.up, new Vector2(2f, 660f), new Vector2(735f, -60f));
        }

        // ---------------------------------------------------------------- the backpack

        void Rucsac()
        {
            float x0 = 770f;
            Text(m_Continut, "Rucsacul grupului", 22f, Auriu, new Vector2(x0, -46f), new Vector2(460f, 36f), TextAlignmentOptions.TopLeft, true);
            // the coins, beside the title
            var mon = Ui.Imagine("Monede", m_Continut, m_Tema.iconMonede);
            mon.preserveAspect = true;
            mon.raycastTarget = false;
            Ui.Pune(mon.rectTransform, Vector2.up, Vector2.up, new Vector2(34f, 34f), new Vector2(x0 + 520f, -44f));
            Text(m_Continut, $"{Grupul.Monede} <size=75%>monede</size>", 22f, Auriu, new Vector2(x0 + 560f, -46f), new Vector2(160f, 36f), TextAlignmentOptions.TopLeft);

            // what is in it: the rations and the wood, then the fight items
            // in the style of Act 1's items (asked by the author)
            Sprite Item(string n, Sprite altfel) => Resources.Load<Sprite>("Echipament/" + n) ?? altfel;
            var lucruri = new List<(Sprite icon, int cate, string nume, string text)>
            {
                (Item("Ratii", m_Tema.iconRatii), Grupul.Ratii, "Rații", $"Mâncare și băutură: una pe personaj pe zi. Ajung {Grupul.ZileRatii} {(Grupul.ZileRatii == 1 ? "zi" : "zile")}.\n<i>Se fac din merinde: {Ratia.TextReteta}.</i>"),
                (Item("Lemne", m_Tema.iconLemne), Grupul.Lemne, "Lemne", "Brațe de lemne uscate: unul arde o noapte la tabără."),
            };
            // the food and the drink the rations are made of (a click picks it for the next ration)
            int primulMerinde = lucruri.Count;
            var merinde = Ratia.Lucruri.Where(x => Ratia.Cate(x.id) > 0).ToList();
            foreach (var x in merinde)
                lucruri.Add((x.Imagine, Ratia.Cate(x.id), x.nume, $"{x.text}\n<i>{char.ToUpper(x.Fel[0]) + x.Fel.Substring(1)} pentru rații. Un clic: o alegeți pentru rație.</i>"));
            if (m_Obiecte != null)
                foreach (var o in m_Obiecte.obiecte)
                    if (o != null && o.cate > 0) lucruri.Add((o.iconita, o.cate, o.nume, o.descriere + "\n<i>Se folosește în luptă.</i>"));
            // the gear nobody wears takes no place in the backpack (decided by the author, 20 December 2026): it is put
            // on from each one's "Echipamentul", where it shows; here, only a line saying so
            int piese = Echipamentul.Rucsac.Count;
            if (piese > 0)
                Text(m_Continut, $"<i>Echipamentul nepurtat ({(piese == 1 ? "o piesă" : $"{piese} piese")}) nu ocupă loc în rucsac: se pune din „Echipamentul” fiecăruia.</i>", 15f, Stins,
                     new Vector2(x0, -80f), new Vector2(660f, 24f), TextAlignmentOptions.TopLeft);
            lucruri.RemoveAll(l => l.cate <= 0);

            const float m = 100f, pas = 110f;
            int total = k_PeJos + k_Sa + k_Cal;
            // the saddles open once the boyar of the hamlet gives the zimbrac and the horse (PovesteaSat)
            bool zimbrac = Povestea.Are("zimbrac"), cal = Povestea.Are("cal");
            int j = 0;
            for (int i = 0; i < total; i++)
            {
                int col = i % k_Coloane, rand = i / k_Coloane;
                // the rows of the saddles a little apart, under their names
                var pos = new Vector2(x0 + col * pas, -110f - rand * pas - (rand >= 2 ? 40f : 0f) - (rand >= 3 ? 40f : 0f));
                bool deschisa = i < k_PeJos || (i < k_PeJos + k_Sa ? zimbrac : cal);
                if (deschisa)
                {
                    var l = j < lucruri.Count ? lucruri[j] : default;
                    bool are = j < lucruri.Count;
                    int k = j - primulMerinde;
                    j++;
                    var cas = Caseta(m_Continut, pos, m, are ? l.icon : null, !are, are ? l.nume : null, are ? l.text : null, are ? l.cate : 0);
                    // a thing of food or drink: picked for the ration with a click, in a gold glow
                    if (are && k >= 0 && k < merinde.Count) Alegere(cas, merinde[k].id);
                }
                else
                {
                    // the room the saddles will give: closed, with what opens it
                    var c = Caseta(m_Continut, pos, m, null, true, i < k_PeJos + k_Sa ? "Șaua zimbracului" : "Șaua calului",
                                   i < k_PeJos + k_Sa ? $"Încă {k_Sa} locuri, cu zimbracul de la sătucul cu cai." : $"Încă {k_Cal} locuri, cu un cal.");
                    c.color = new Color(0.4f, 0.37f, 0.34f, 0.7f);
                    var lacat = Ui.Imagine("Lacat", c.rectTransform, m_Tema.lacat);
                    lacat.preserveAspect = true;
                    lacat.raycastTarget = false;
                    lacat.color = new Color(1f, 1f, 1f, 0.7f);
                    Ui.Pune(lacat.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(40f, 40f), Vector2.zero);
                }
                if (i == k_PeJos || i == k_PeJos + k_Sa)
                {
                    bool sa = i == k_PeJos;
                    var ic = Ui.Imagine("Sa", m_Continut, sa ? m_Tema.iconZimbrac : m_Tema.iconCal);
                    ic.preserveAspect = true;
                    ic.raycastTarget = false;
                    Ui.Pune(ic.rectTransform, Vector2.up, Vector2.up, new Vector2(26f, 26f), new Vector2(x0, pos.y + 30f));
                    Text(m_Continut, sa ? (zimbrac ? "Șaua zimbracului" : "Șaua zimbracului <size=80%>(după sătucul cu cai)</size>") : "Șaua calului", 16f, Stins,
                         new Vector2(x0 + 32f, pos.y + 31f), new Vector2(560f, 26f), TextAlignmentOptions.TopLeft);
                }
            }
            // making the rations (decided by the author: from the inventory; the recipe, PROVISIONAL, is in Ratia.cs)
            m_Alese.RemoveAll(a => Ratia.Cate(a) <= 0);
            var alese = string.Join(" + ", m_Alese.Select(a => Ratia.Al(a)?.nume));
            Text(m_Continut, $"<b>Rația</b> = {Ratia.TextReteta}. " + (m_Alese.Count > 0 ? $"Ales: {alese}." : "Alegeți-le în rucsac."), 16f, Crem,
                 new Vector2(x0, -634f), new Vector2(380f, 44f), TextAlignmentOptions.TopLeft);
            bool poate = Ratia.SePoateFace(m_Alese);
            ButonMic("Fă rația", new Vector2(x0 + 390f, -626f), 150f, poate, () =>
            {
                if (Ratia.Fa(m_Alese)) Arata(true);
            });
            bool oricare = Ratia.Lucruri.Any(x => x.fel == "mancare" && Ratia.Cate(x.id) > 0) && Ratia.Lucruri.Any(x => x.fel == "bautura" && Ratia.Cate(x.id) > 0);
            ButonMic("Toate", new Vector2(x0 + 548f, -626f), 110f, oricare, () =>
            {
                int n = Ratia.FaToate();
                m_Alese.Clear();
                Arata(true);
                if (n > 0) m_Ui.Mesaj("Rații", $"Ați făcut {n} {(n == 1 ? "rație" : "rații")}.");
            });
        }

        readonly List<string> m_Alese = new List<string>();

        // a thing of food or drink: a click picks it for the ration (one of each kind the recipe asks), again unpicks it
        void Alegere(Image cas, string id)
        {
            var aur = Ui.Imagine("Ales", cas.rectTransform, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, new Color(1f, 0.85f, 0.4f, 0.9f));
            aur.raycastTarget = false;
            aur.type = Image.Type.Simple;
            Ui.Umple(aur.rectTransform, -6f, -6f);
            aur.gameObject.SetActive(m_Alese.Contains(id));
            var lm = cas.GetComponent<LaMouse>();
            if (lm == null) return;
            lm.clic = () =>
            {
                if (m_Alese.Contains(id)) m_Alese.Remove(id);
                else
                {
                    // one of each kind: picking another of the same kind takes the place of the first
                    string fel = Ratia.Al(id)?.fel;
                    int cate = Ratia.Reteta.Where(r => r.fel == fel).Select(r => r.cate).FirstOrDefault();
                    var deAcelasi = m_Alese.Where(a => Ratia.Al(a)?.fel == fel).ToList();
                    if (cate > 0 && deAcelasi.Count >= cate) m_Alese.Remove(deAcelasi[0]);
                    m_Alese.Add(id);
                }
                Arata(true);
            };
        }

        // a small button on the blue band, greyed when it can't be used
        void ButonMic(string text, Vector2 pos, float latime, bool activ, System.Action clic)
        {
            var b = Ui.Imagine("Buton " + text, m_Continut, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa, activ ? Color.white : new Color(0.55f, 0.52f, 0.5f));
            b.type = Image.Type.Sliced;
            b.pixelsPerUnitMultiplier = 2.2f;
            Ui.Pune(b.rectTransform, Vector2.up, Vector2.up, new Vector2(latime, 46f), pos);
            var t = Ui.Umbra(Ui.Text("Text", b.rectTransform, text, 19f, activ ? Auriu : Stins, TextAlignmentOptions.Center, m_Tema.FontTitlu));
            Ui.Umple(t.rectTransform, 12f, 2f);
            if (!activ) return;
            var lm = LaMouse.Buton(b.gameObject, 1.04f);
            lm.clic = clic;
            lm.intra = () => b.color = new Color(1.2f, 1.15f, 1.05f);
            lm.iese = () => b.color = Color.white;
        }
    }
}
