using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Sat
{
    // The inventory on Act 1's cabinet (25 December 2026): on the left door a wide sheet with the group, each one with his
    // health, armour, active abilities and the way to his gear (what the author asked there on 18 December), the rows
    // closer the more they are, up to six; on the right the backpack's sheet, the same as at the chest.
    public partial class InventarulGrupului
    {
        Dulapul m_Dulap;
        FoileRucsacului m_Foi;

        void ArataPeDulap(bool deNou)
        {
            if (m_Dulap == null)
            {
                m_Dulap = new Dulapul(m_Ui, (RectTransform)transform);
                m_Foi = new FoileRucsacului(m_Dulap, false, DeseneazaDulapul);
            }
            m_Dulap.scena.gameObject.SetActive(true);
            if (deNou) m_Foi.DeLaInceput();
            DeseneazaDulapul();
        }

        void DeseneazaDulapul()
        {
            m_Dulap.Goleste();
            m_Dulap.TitluMare("Grupul", true);
            m_Dulap.TitluMare("Inventar", false);
            FoaiaGrupului();
            m_Foi.Deseneaza();
            m_Dulap.Inchide("Închide", () => Arata(false));
        }

        void FoaiaGrupului()
        {
            const float lat = 672f, pad = 58f, sus = 58f, jos = 52f, w = lat - 2f * pad;
            var f = m_Dulap.Foaie("Foaie Grup", 547f, 875f, lat);
            var membri = Grupul.Membri.Where(m => m.fisa != null).ToList();
            if (membri.Count == 0) return;
            float rand = Mathf.Min(205f, (Dulapul.InaltimeFoaie - sus - jos) / membri.Count);
            for (int i = 0; i < membri.Count; i++)
            {
                if (i > 0) m_Dulap.Linie(f, pad, sus + i * rand, w, 0.3f);
                RandulLui(f, membri[i], pad, sus + i * rand, w, rand);
            }
        }

        void RandulLui(RectTransform f, Grupul.Membru m, float x, float y, float w, float h)
        {
            var fisa = m.fisa;
            // how close things stand: 0 with six rows, 1 with three or fewer
            float aer = Mathf.InverseLerp(104f, 170f, h);

            // the face, with its name centred under it (asked by the author)
            float d = Mathf.Lerp(46f, 72f, aer), dr = Medalion.Latime(d, true), litera = Mathf.Lerp(16f, 20f, aer), hn = litera * 1.3f;
            const float col = 132f;
            float ym = y + (h - dr - hn) / 2f;
            var med = Medalion.Creeaza(f, m_Tema, m_Forme, d, false, true);
            med.ArataMembru(m);
            var mt = (RectTransform)med.transform;
            Ui.Pune(mt, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(d, d), new Vector2(x + col / 2f, -ym - dr / 2f));
            var nume = m_Dulap.Scrie(f, fisa.nume, litera, Dulapul.Maro, TextAlignmentOptions.Top, x - 8f, ym + dr, col + 16f, hn, true);
            nume.textWrappingMode = TextWrappingModes.NoWrap;
            var lmf = LaMouse.Pe(med.transform.Find("Fond").gameObject);
            lmf.intra = () => { mt.localScale = Vector3.one * 1.07f; m_Dulap.Fisa(fisa.nume, "Un clic: în carte."); };
            lmf.iese = () => { mt.localScale = Vector3.one; m_Dulap.Fisa(null, null); };
            lmf.clic = () => m_Ui.DeschideCartea(0, m);

            // health and armour as bars, the armour's level as three diamonds, then his active abilities and his gear
            float x0 = x + col + 12f, lung = 190f, pas = Mathf.Lerp(24f, 32f, aer), ab = Mathf.Lerp(38f, 46f, aer), spatiu = Mathf.Lerp(3f, 12f, aer);
            float yb = y + (h - 2f * pas - spatiu - ab) / 2f;
            BaraPeFoaie(f, "Viață", x0, yb, lung, m.viata / (float)Mathf.Max(1, m.ViataMax), new Color(0.62f, 0.05f, 0.03f), $"{m.viata} / {m.ViataMax}");
            int nivel = Mathf.Clamp(fisa.NivelArmura, 1, FisaLuptator.NivelMaxim);
            float ya = yb + pas;
            BaraPeFoaie(f, "Armură", x0, ya, lung, m.ArmuraMax > 0 ? m.armura / (float)m.ArmuraMax : 0f, new Color(0.3f, 0.35f, 0.42f), m.ArmuraMax > 0 ? $"{m.armura} / {m.ArmuraMax}" : "0");
            for (int k = 0; k < FisaLuptator.NivelMaxim; k++)
            {
                var dm = Ui.Imagine("Nivel", f, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament, k < nivel ? Color.white : new Color(0.16f, 0.1f, 0.05f, 0.55f));
                dm.preserveAspect = true;
                Ui.Pune(dm.rectTransform, Vector2.up, Vector2.up, new Vector2(20f, 20f), new Vector2(x0 + 66f + lung + 76f + k * 21f, -ya));
                var lmd = LaMouse.Pe(dm.gameObject);
                lmd.intra = () => m_Dulap.Fisa(TitluArmura(fisa), TextArmura(m));
                lmd.iese = () => m_Dulap.Fisa(null, null);
            }

            float y3 = ya + pas + spatiu;
            m_Dulap.Scrie(f, "Active", 17f, Dulapul.MaroText, TextAlignmentOptions.MidlineLeft, x0, y3, 66f, ab);
            var active = fisa.ActiveLaInceput();   // with what he has learned since
            for (int k = 0; k < 4; k++)
            {
                var a = k < active.Count ? active[k] : null;
                var b = Ui.Imagine("Activa", f, m_Tema.buton, a != null ? Color.white : new Color(1f, 1f, 1f, 0.4f));
                Ui.Pune(b.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(ab, ab), new Vector2(x0 + 66f + ab / 2f + k * (ab + 5f), -y3 - ab / 2f));
                if (a == null) { b.raycastTarget = false; continue; }
                var ic = Ui.Imagine("Iconita", b.rectTransform, a.iconita);
                Ui.Umple(ic.rectTransform, ab * 0.15f, ab * 0.15f);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                var lma = LaMouse.Buton(b.gameObject, 1.1f);
                lma.intra = () => m_Dulap.Fisa(a.nume, InterfataLupta.TextAbilitate(a, null, true) + "\n<i>Un clic: abilitățile, în carte.</i>");
                lma.iese = () => m_Dulap.Fisa(null, null);
                lma.clic = () => m_Ui.DeschideCartea(1, m);
            }
            var eb = m_Dulap.ButonMic(f, "Echipament", () => m_Ui.DeschideEchipamentul(m), 17f, 17f, 8f);
            eb.name = "Echipamentul";
            Ui.Pune(eb, Vector2.up, new Vector2(1f, 0.5f), eb.sizeDelta, new Vector2(x + w, -y3 - ab / 2f));
            var lme = LaMouse.Pe(eb.gameObject);
            lme.intra += () => m_Dulap.Fisa($"Echipament: {fisa.nume.Replace("Fratele ", "")}", $"Ce poartă și cu ce luptă.{(Echipamentul.AreSetul(m) ? $"\n{Echipamentul.SetVanator}, întreg." : "")}");
            lme.iese += () => m_Dulap.Fisa(null, null);
        }

        static string TitluArmura(FisaLuptator f) => $"Armura: {f.numeArmura}";

        // where the armour he goes into a fight with comes from
        static string TextArmura(Grupul.Membru m)
        {
            int ech = Echipamentul.Armura(m);
            return $"{m.fisa.ArmuraCuNivel} armură{(ech > 0 ? $" și +{ech} din echipament: {m.ArmuraMax} în luptă" : "")}.\nNivelul ei: {Mathf.Clamp(m.fisa.NivelArmura, 1, FisaLuptator.NivelMaxim)} din {FisaLuptator.NivelMaxim}.";
        }

        void BaraPeFoaie(RectTransform f, string nume, float x, float y, float lung, float parte, Color c, string text)
        {
            m_Dulap.Scrie(f, nume, 17f, Dulapul.MaroText, TextAlignmentOptions.MidlineLeft, x, y, 66f, 20f);
            var fund = Ui.Imagine("Bara", f, null, new Color(0.05f, 0.025f, 0.012f));
            fund.raycastTarget = false;
            Ui.Pune(fund.rectTransform, Vector2.up, Vector2.up, new Vector2(lung, 14f), new Vector2(x + 66f, -y - 3f));
            var canal = Ui.Imagine("Canal", fund.rectTransform, null, new Color(0.5f, 0.32f, 0.15f, 0.6f));
            canal.raycastTarget = false;
            Ui.Umple(canal.rectTransform, 2f, 2f);
            var plin = Ui.Imagine("Plin", fund.rectTransform, null, c);
            plin.raycastTarget = false;
            Ui.Pune(plin.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(Mathf.Clamp01(parte) * (lung - 4f), 10f), new Vector2(2f, 0f));
            m_Dulap.Scrie(f, text, 17f, Dulapul.Maro, TextAlignmentOptions.MidlineLeft, x + 66f + lung + 10f, y, 90f, 20f, true).textWrappingMode = TextWrappingModes.NoWrap;
        }
    }
}
