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
            var umbra = Ui.Imagine("Umbra", root, null, new Color(0f, 0f, 0f, 0.6f));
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
            Ui.Pune(b.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(290f, 53f), new Vector2(0f, 0f));
            var t = Ui.Text("Titlu", b.rectTransform, "Inventarul", 25.5f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu);
            Ui.Umple(t.rectTransform, 60f, 5f);
            m_Continut = Ui.Nou("Continut", m_Panou);
            Ui.Umple(m_Continut);

            var inchide = Ui.Imagine("Inchide", m_Panou, m_Tema.banda != null ? m_Tema.banda : m_Tema.placa);
            inchide.type = Image.Type.Sliced;
            inchide.pixelsPerUnitMultiplier = 2.2f;
            Ui.Pune(inchide.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(200f, 54f), new Vector2(-30f, 26f));
            var it = Ui.Text("Text", inchide.rectTransform, "Închide", 21f, Auriu, TextAlignmentOptions.Center, m_Tema.FontTitlu);
            Ui.Umple(it.rectTransform, 40f, 2f);
            var lm = LaMouse.Pe(inchide.gameObject);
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
            Ui.Pune(r.rectTransform, Vector2.up, Vector2.up, new Vector2(m, m), pos);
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
                var lm = LaMouse.Pe(r.gameObject);
                lm.intra = () => { r.color = gol ? new Color(0.65f, 0.6f, 0.55f) : new Color(1.2f, 1.15f, 1.05f); m_Ui.Fisa(titlu, text); };
                lm.iese = () => { r.color = gol ? new Color(0.5f, 0.45f, 0.4f) : Color.white; m_Ui.Fisa(null, null); };
            }
            else r.raycastTarget = false;
            return r;
        }

        // ---------------------------------------------------------------- each one's gear

        void Echipament()
        {
            Text(m_Continut, "Echipamentul", 22f, Auriu, new Vector2(40f, -46f), new Vector2(640f, 36f), TextAlignmentOptions.TopLeft, true);
            Text(m_Continut, "<i>Arma, setul (cap, haină, pantaloni: cu tot setul, personajul arată altfel) și armura, cu nivelul ei.</i>", 16f, Stins,
                 new Vector2(40f, -84f), new Vector2(660f, 44f), TextAlignmentOptions.TopLeft);
            var membri = Grupul.Membri.Where(m => m.fisa != null).ToList();
            for (int i = 0; i < membri.Count; i++)
            {
                var m = membri[i];
                var f = m.fisa;
                float y = -140f - i * 200f;
                var med = Medalion.Creeaza(m_Continut, m_Tema, m_Forme, 70f, false, true);
                med.ArataMembru(m);
                Ui.Pune((RectTransform)med.transform, Vector2.up, Vector2.up, new Vector2(70f, 70f), new Vector2(54f, y - 14f));
                Text(m_Continut, f.nume, 22f, Auriu, new Vector2(40f, y - 104f), new Vector2(130f, 60f), TextAlignmentOptions.Top, true);
                // the weapon
                Caseta(m_Continut, new Vector2(190f, y), 112f, f.arma, f.arma == null, "Arma",
                       $"Daune {f.dauneMin}–{f.dauneMax}  ·  Precizie {f.precizie}  ·  Critic {f.critic}%");
                Text(m_Continut, "Arma", 15f, Stins, new Vector2(190f, y - 116f), new Vector2(112f, 22f), TextAlignmentOptions.Center);
                // the set: the hunter's, if he wears it whole; a click opens his gear in the book
                bool areSet = Echipamentul.AreSetul(m);
                int piese = Echipamentul.PieseSetVanator.Count(id => Echipamentul.Poarta(m, id));
                var cs = Caseta(m_Continut, new Vector2(320f, y), 112f, areSet ? Resources.Load<Sprite>("Echipament/Mantie") : null, !areSet,
                                areSet ? Echipamentul.SetVanator : "Fără set întreg",
                                (areSet ? $"Capul, haina și pantalonii, împreună: +{Echipamentul.BonusSet} armură, iar personajul arată altfel." : $"{Echipamentul.SetVanator}: {piese} din 3 piese.") +
                                "\n<i>Un clic: echipamentul lui.</i>");
                var mb = m;
                LaMouse.Pe(cs.gameObject).clic = () => { Arata(false); m_Ui.DeschideEchipamentul(mb); };
                Text(m_Continut, "Setul", 15f, Stins, new Vector2(320f, y - 116f), new Vector2(112f, 22f), TextAlignmentOptions.Center);
                // the armour and its level, as three diamonds
                int nivel = Mathf.Clamp(f.NivelArmura, 1, FisaLuptator.NivelMaxim);
                int ech = Echipamentul.Armura(m);
                Text(m_Continut, $"<b>Armura</b>\n{(string.IsNullOrEmpty(f.numeArmura) ? "—" : f.numeArmura)}\n<color=#{ColorUtility.ToHtmlStringRGB(Stins)}>{f.ArmuraCuNivel} armură{(ech > 0 ? $" + {ech} din echipament" : "")}</color>", 18f, Crem,
                     new Vector2(456f, y - 4f), new Vector2(240f, 80f), TextAlignmentOptions.TopLeft);
                for (int k = 0; k < FisaLuptator.NivelMaxim; k++)
                {
                    var d = Ui.Imagine("Nivel", m_Continut, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament, k < nivel ? Color.white : new Color(0.3f, 0.28f, 0.26f, 0.9f));
                    d.preserveAspect = true;
                    Ui.Pune(d.rectTransform, Vector2.up, Vector2.up, new Vector2(30f, 30f), new Vector2(456f + k * 34f, y - 86f));
                    var lm = LaMouse.Pe(d.gameObject);
                    lm.intra = () => m_Ui.Fisa($"Nivelul armurii: {nivel} din {FisaLuptator.NivelMaxim}", "Armura se îmbunătățește la fierar.");
                    lm.iese = () => m_Ui.Fisa(null, null);
                }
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
                (Item("Ratii", m_Tema.iconRatii), Grupul.Ratii, "Rații", $"Mâncare și băutură: una pe personaj pe zi. Ajung {Grupul.ZileRatii} {(Grupul.ZileRatii == 1 ? "zi" : "zile")}."),
                (Item("Lemne", m_Tema.iconLemne), Grupul.Lemne, "Lemne", "Brațe de lemne uscate: unul arde o noapte la tabără."),
            };
            if (m_Obiecte != null)
                foreach (var o in m_Obiecte.obiecte)
                    if (o != null && o.cate > 0) lucruri.Add((o.iconita, o.cate, o.nume, o.descriere + "\n<i>Se folosește în luptă.</i>"));
            // the gear nobody wears (put on in the book, on the page of each one's gear)
            foreach (var p in Echipamentul.Rucsac)
                lucruri.Add((p.Sprite, 1, p.nume, (p.armura > 0 ? $"+{p.armura} armură. " : "") + p.descriere + $"\n<i>Se poartă la: {Echipamentul.NumeLoc[(int)p.loc].ToLowerInvariant()}; se pune din echipament (un clic pe set).</i>"));
            lucruri.RemoveAll(l => l.cate <= 0);

            const float m = 100f, pas = 110f;
            int total = k_PeJos + k_Sa + k_Cal;
            for (int i = 0; i < total; i++)
            {
                int col = i % k_Coloane, rand = i / k_Coloane;
                // the rows of the saddles a little apart, under their names
                var pos = new Vector2(x0 + col * pas, -110f - rand * pas - (rand >= 2 ? 40f : 0f) - (rand >= 3 ? 40f : 0f));
                if (i < k_PeJos)
                {
                    var l = i < lucruri.Count ? lucruri[i] : default;
                    bool are = i < lucruri.Count;
                    Caseta(m_Continut, pos, m, are ? l.icon : null, !are, are ? l.nume : null, are ? l.text : null, are ? l.cate : 0);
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
                    Text(m_Continut, sa ? "Șaua zimbracului <size=80%>(după sătucul cu cai)</size>" : "Șaua calului", 16f, Stins,
                         new Vector2(x0 + 32f, pos.y + 31f), new Vector2(560f, 26f), TextAlignmentOptions.TopLeft);
                }
            }
            Text(m_Continut, $"<i>Pe jos, rucsacul are {k_PeJos} locuri; șaua zimbracului și a calului dau încă {k_Sa + k_Cal}.</i>", 15f, Stins,
                 new Vector2(x0, -660f), new Vector2(560f, 40f), TextAlignmentOptions.TopLeft);
        }
    }
}
