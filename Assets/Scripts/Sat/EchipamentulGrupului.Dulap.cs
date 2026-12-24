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
    // The gear on Act 1's cabinet (25 December 2026): on the velvet of the left door the group's faces, he in his gold frame
    // with his five places round him (Act 1's parchment squares, with its drawings in the empty ones) and his armour under
    // it; on the right, on the sheet, the pieces nobody wears and the hunter's set. The same drag, the same click.
    public partial class EchipamentulGrupului
    {
        Dulapul m_Dulap;
        bool m_PeDulap;

        // the places' top left corners on the stage, and how large they are
        const float k_Loc = 92f;
        static readonly Dictionary<Echipamentul.Loc, Vector2> k_LocuriDulap = new Dictionary<Echipamentul.Loc, Vector2>
        {
            [Echipamentul.Loc.Cap] = new Vector2(262f, -290f),
            [Echipamentul.Loc.Arma] = new Vector2(262f, -457f),
            [Echipamentul.Loc.Pantaloni] = new Vector2(262f, -624f),
            [Echipamentul.Loc.Haina] = new Vector2(746f, -336f),
            [Echipamentul.Loc.Mana] = new Vector2(746f, -516f),
        };

        static string DesenGol(Echipamentul.Loc loc) => loc switch
        {
            Echipamentul.Loc.Cap => "ui_slot_cap",
            Echipamentul.Loc.Haina => "ui_slot_haina",
            Echipamentul.Loc.Pantaloni => "ui_slot_pantaloni",
            Echipamentul.Loc.Arma => "ui_slot_arma_primara",
            _ => "ui_slot_arma_secundara",
        };

        void RefacePeDulap()
        {
            m_Dulap.Goleste();
            m_Locuri.Clear();
            m_Dulap.TitluMare("Echipament", true);
            m_Dulap.TitluMare("Rucsacul", false);
            UsaStanga();
            FoaiaPieselor();
            m_Dulap.Inchide(Inapoi != null ? "‹ Înapoi" : "Închide", Iesi);
        }

        void UsaStanga()
        {
            var p = m_Dulap.scena;
            // the group's faces, to choose whose gear, their names under them
            const float mijloc = 550f;
            var membri = Grupul.Membri.Where(x => x.fisa != null).ToList();
            float d = membri.Count > 5 ? 46f : 50f, pas = membri.Count > 5 ? 98f : 108f, start = mijloc - (membri.Count - 1) * pas / 2f;
            for (int i = 0; i < membri.Count; i++)
            {
                var mb = membri[i];
                var med = Medalion.Creeaza(p, m_Tema, m_Forme, d, false, true);
                med.ArataMembru(mb);
                med.Marcheaza(mb == m_Ales ? Medalion.Semn.Curent : Medalion.Semn.Niciunul);
                Ui.Pune((RectTransform)med.transform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(start + i * pas, -176f));
                LaMouse.Pe(med.transform.Find("Fond").gameObject).clic = () => { m_Ales = mb; Reface(); };
                var n = m_Dulap.Scrie(p, mb.fisa.nume.Replace("Fratele ", ""), 17f, mb == m_Ales ? Dulapul.Titlu : FonturiActul1.Crem, TextAlignmentOptions.Top,
                                      start + i * pas - 60f, 219f, 120f, 24f, true);
                n.textWrappingMode = TextWrappingModes.NoWrap;
            }
            var m = m_Ales;
            var f = m?.fisa;
            if (f == null) return;

            const float x0 = 380f, w = 340f;
            var corp = Corpul(membri, f, x0, -252f, w, 500f);
            foreach (Echipamentul.Loc loc in Enum.GetValues(typeof(Echipamentul.Loc)))
            {
                var poz = k_LocuriDulap[loc];
                if (Apoza(f.nume) != null) Linie(new Vector2(poz.x + (poz.x < x0 ? k_Loc : 0f), poz.y - k_Loc / 2f), PeCorp(corp, loc));   // (in his fighting stance the hands are elsewhere)
                m_Locuri.Add((CasetaPeDulap(p, poz, k_Loc, Echipamentul.Purtat(m, loc), loc), loc));
                m_Dulap.Scrie(p, Echipamentul.NumeLoc[(int)loc], 16f, FonturiActul1.Crem, TextAlignmentOptions.Top, poz.x - 24f, -poz.y + k_Loc + 3f, k_Loc + 48f, 22f);
            }

            // his armour, on a strip of parchment under him: the number he fights with, and where it comes from
            var fasie = Ui.Imagine("Armura", p, Dulapul.Forme.rotunjit, new Color(0.93f, 0.8f, 0.58f));
            fasie.type = Image.Type.Sliced;
            fasie.pixelsPerUnitMultiplier = 2f;
            fasie.raycastTarget = false;
            Ui.Pune(fasie.rectTransform, Vector2.up, new Vector2(0.5f, 1f), new Vector2(430f, 82f), new Vector2(mijloc, -768f));
            var chenar = m_Dulap.Cutie(fasie.transform, "Chenar", false, new Color(0.35f, 0.21f, 0.09f));
            Ui.Umple(chenar);
            int ech = Echipamentul.Armura(m);
            m_Dulap.Scrie(fasie.transform, m.armura < m.ArmuraMax ? $"Armură în luptă: {m.armura} / {m.ArmuraMax}" : $"Armură în luptă: {m.ArmuraMax}", 20f, Dulapul.Maro, TextAlignmentOptions.Center, 10f, 9f, 410f, 28f, true);
            var din = m_Dulap.Scrie(fasie.transform, $"{Mare(f.numeArmura)}: {f.ArmuraCuNivel}" + (ech > 0 ? $" · <b><color=#{Dulapul.Hex(Dulapul.Verde)}>+{ech} din echipament</color></b>" : ""),
                          16.5f, Dulapul.MaroText, TextAlignmentOptions.Center, 10f, 42f, 410f, 26f);
            din.enableAutoSizing = true;
            din.fontSizeMin = 14f;
            din.fontSizeMax = 16.5f;
        }

        static string Mare(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s.Substring(1);

        void FoaiaPieselor()
        {
            var m = m_Ales;
            var f = m_Dulap.Foaie("Rucsac", 1358f, 875f);
            f.gameObject.AddComponent<TintaPiesa>();   // a drop anywhere on the sheet: back into the backpack
            if (m?.fisa == null) return;
            const float pad = 60f, lat = Dulapul.LatimeFoaie - 2f * pad;
            float y = 74f;
            m_Dulap.Scrie(f, "<smallcaps>Echipament nepurtat</smallcaps>", 25f, Dulapul.Maro, TextAlignmentOptions.BottomLeft, pad, y, lat, 34f, true);
            m_Dulap.Scrie(f, "nu ține loc", 17f, Dulapul.MaroText, TextAlignmentOptions.BottomRight, pad, y, lat, 32f);
            y += 40f;
            m_Dulap.Linie(f, pad, y, lat);
            y += 9f;
            y += m_Dulap.Paragraf(f, $"Trage o piesă pe locul ei, la {m.fisa.nume.Replace("Fratele ", "")}; înapoi, trage-o pe foaie. Sau un clic.", 17f, Dulapul.MaroText, false, 1.2f, lat, pad, y) + 10f;

            // twelve squares, smaller when there are more pieces
            var piese = Echipamentul.Rucsac;
            int col = piese.Count > 12 ? 5 : 4, randuri = Mathf.Max(3, (piese.Count + col - 1) / col);
            float s = Mathf.Min((lat - (col - 1) * 9f) / col, (318f - (randuri - 1) * 9f) / randuri), pasX = (lat - s) / (col - 1);
            for (int i = 0; i < randuri * col; i++)
                CasetaPeDulap(f, new Vector2(pad + i % col * pasX, -y - i / col * (s + 9f)), s, i < piese.Count ? piese[i] : null, null);
            y += randuri * (s + 9f) + 6f;

            // the hunter's set: its three pieces, those he wears whole and ticked, and what the whole set gives
            m_Dulap.Linie(f, pad, y, lat, 0.3f);
            y += 8f;
            bool tot = Echipamentul.AreSetul(m);
            m_Dulap.Scrie(f, Echipamentul.SetVanator, 20f, Dulapul.Maro, TextAlignmentOptions.BottomLeft, pad, y, lat, 26f, true);
            m_Dulap.Scrie(f, tot ? $"întreg: +{Echipamentul.BonusSet} armură" : $"cu toate trei: +{Echipamentul.BonusSet} armură", 17f, tot ? Dulapul.Verde : Dulapul.MaroText,
                          TextAlignmentOptions.BottomRight, pad, y, lat, 25f, tot);
            y += 33f;
            var nume = new[] { "Căciulă de blană", "Mantie de lână", "Pantaloni de piele" };
            var ic = new[] { "Caciula", "Mantie", "PantaloniPiele" };
            for (int k = 0; k < 3; k++)
            {
                bool are = Echipamentul.Poarta(m, Echipamentul.PieseSetVanator[k]);
                float x = pad + k * lat / 3f;
                var im = Ui.Imagine("Set", f, Resources.Load<Sprite>("Echipament/" + ic[k]), are ? Color.white : new Color(1f, 1f, 1f, 0.42f));
                im.preserveAspect = true;
                im.raycastTarget = false;
                Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(48f, 48f), new Vector2(x, -y));
                m_Dulap.Scrie(f, nume[k], are ? 15f : 16.5f, are ? Dulapul.Verde : Dulapul.MaroText, TextAlignmentOptions.MidlineLeft, x + 53f, y, lat / 3f - 54f, 48f, are);
            }
        }

        // one of his places, or a square of the sheet, with its piece, which can be dragged
        Image CasetaPeDulap(Transform p, Vector2 poz, float s, Echipamentul.Piesa piesa, Echipamentul.Loc? loc)
        {
            var normal = FonturiActul1.Piesa("ui_slot_echipament");
            var sub = FonturiActul1.Piesa("ui_slot_echipament_hover");
            var stins = new Color(1f, 1f, 1f, 0.45f);
            var c = Ui.Imagine("Caseta", p, normal, piesa == null && !loc.HasValue ? stins : Color.white);
            Ui.Pune(c.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(s, s), poz + new Vector2(s / 2f, -s / 2f));
            var tinta = c.gameObject.AddComponent<TintaPiesa>();
            tinta.loc = loc;
            Sprite sp = piesa == null ? null : piesa.fixa && m_Ales?.fisa != null ? m_Ales.fisa.arma : piesa.Sprite;
            var desen = sp != null ? sp : loc.HasValue ? FonturiActul1.Piesa(DesenGol(loc.Value)) : null;
            if (desen != null)
            {
                var ic = Ui.Imagine("Iconita", c.rectTransform, desen, sp != null ? Color.white : new Color(1f, 1f, 1f, 0.5f));
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                Ui.Umple(ic.rectTransform, s * 0.17f, s * 0.17f);
            }
            var lm = LaMouse.Pe(c.gameObject);
            var (titlu, text) = TextCaseta(piesa, loc);
            lm.intra = () =>
            {
                if (m_Tras != null || titlu == null) return;
                c.sprite = sub;
                m_Dulap.Fisa(titlu, text);
            };
            lm.iese = () =>
            {
                if (m_Tras == null) c.sprite = normal;
                m_Dulap.Fisa(null, null);
            };
            lm.clic = () => ClicCaseta(piesa, loc);
            FaDeTras(c, piesa, loc, sp);
            return c;
        }

        // while a piece is dragged: the place it fits is lit, the others are dim
        void LumineazaLocurile(Echipamentul.Loc potrivit)
        {
            foreach (var (img, loc) in m_Locuri)
            {
                img.sprite = FonturiActul1.Piesa(loc == potrivit ? "ui_slot_echipament_hover" : "ui_slot_echipament");
                img.color = loc == potrivit ? Color.white : new Color(0.5f, 0.47f, 0.45f);
            }
        }
    }
}
