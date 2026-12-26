using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// "Arată pe hartă", from a mission's page: the place of its step of now, lit on the map of the village (or of the
    /// sector), with its name and who is there until when. The map is only looked at: no way is drawn and no time passes.
    /// Esc, the right button or the book's own key opens the book again at the same page, in the same place; any other window
    /// opened over it stands over that place again, too. A click on a place goes there, as always.
    /// </summary>
    public class LoculMisiunii : MonoBehaviour
    {
        /// <summary>Where a step is done: on which map, on which of its places, and what the plate over it says ("" = the
        /// map has its name written there already).</summary>
        public class Loc
        {
            public VedereSat harta;
            public TintaSat tinta;
            public Vector2? poz;      // (on the sector's map the place has a spot of its own, px)
            public string nume = "", rand = "";
        }

        const float k_Halo = 190f, k_PlacaInalt = 40f, k_PlacaDoua = 64f, k_Capat = 38f;

        InterfataSat m_Ui;
        RectTransform m_Panza, m_Strat, m_Halo, m_Placa, m_Banda;
        Image m_HaloImg;
        TextMeshProUGUI m_Nume, m_Rand, m_Jos;
        CanvasGroup m_Grup, m_PlacaGrup;
        Loc m_Loc;
        VedereSat m_Inapoi;
        string m_Misiune;
        int m_DeAsezat;   // the plate looks for its spot in the map's first frames, once its names and signs are on it
        float m_De;       // when it was lit
        Vector2 m_Mouse;  // where the mouse was then, on the book's link
        bool m_Miscat;    // it has moved since
        readonly Vector3[] m_Colturi = new Vector3[4];

        // ---------------------------------------------------------------- where a step is done

        /// <summary>Where a mission's step of now is done (null: on no map, or none can be shown now: the group is on its way, an
        /// event's panel lies over them).</summary>
        public static Loc Al(Misiunile.Stare s)
        {
            var nav = SatNavigare.Instanta;
            var pas = s?.Acum;
            var sector = nav != null ? nav.Gaseste("sector") : null;
            var h = sector != null ? sector.GetComponent<HartaSectorului>() : null;
            if (pas == null || h == null || !nav.StaPeLoc || PanouEveniment.Deschis) return null;
            float ora = CineEUnde.Acum;
            foreach (var cine in Oamenii(pas))
            {
                var om = CineEUnde.UndeE(cine, ora);
                string rand = om != null ? $"{om.nume}, {CineEUnde.Pana(om.pana)}" : null;
                if (om == null && (om = MaiTarziu(cine, ora)) != null) rand = CineEUnde.Vine(om, ora);
                if (om == null && (om = Lucru(cine)) != null) rand = om.nume;
                var sat = om != null ? InterfataSat.Asezarea(om.vedere) : null;
                if (sat == null) continue;
                if (sat.id == h.UndeEste?.vedere)
                {
                    var usa = Usa(sat, om.vedere) ?? om.tinta;
                    return new Loc { harta = sat, tinta = usa, nume = string.IsNullOrEmpty(usa.eticheta) ? usa.nume : "", rand = usa == om.tinta ? "" : rand };
                }
                return PeSector(sector, h.locuri.Find(l => l.vedere == sat.id), om.nume);   // (in the other village: only the way there)
            }
            return PeSector(sector, h.LoculPasului(pas.pas.semne), "");
        }

        // (without Kaia's map there is no map of the sector)
        static Loc PeSector(VedereSat sector, HartaSectorului.Loc l, string rand) =>
            l == null || !Povestea.Are(InterfataSat.SemnHartaSectorului) ? null
                : new Loc { harta = sector, tinta = Tinte(sector).FirstOrDefault(t => t.loc == l.id), poz = l.poz, rand = rand };

        static TintaSat[] Tinte(VedereSat v) => v.GetComponentsInChildren<TintaSat>(true);

        // who the step is with: those it names, else whoever's talk sets the sign it waits for
        static IEnumerable<string> Oamenii(Misiunile.PasStare p)
        {
            if (!string.IsNullOrEmpty(p.cine)) return p.cine.Split(',').Select(x => x.Trim());
            var pov = PovesteaSat.Instanta;
            var semne = (p.pas.semne ?? "").Split(',').Select(x => x.Trim()).Where(x => x != "" && !x.StartsWith("@")).ToList();
            return pov == null ? Enumerable.Empty<string>()
                : pov.discutii.Where(d => d.optiuni.Any(o => CineEUnde.Efecte(o.efecte).Any(e => e.cheie == "semn" && e.val.Split(',').Any(x => semne.Contains(x.Trim())))))
                              .Select(d => d.cine).Distinct();
        }

        // where someone who can't be spoken with now comes first
        static CineEUnde.Om MaiTarziu(string cine, float ora)
        {
            CineEUnde.Om ales = null;
            foreach (var v in SatNavigare.Instanta.vederi)
                foreach (var t in Tinte(v))
                {
                    var p = t.discutie == cine ? t.GetComponent<PersonajSat>() : null;
                    if (p == null || !Povestea.Indeplinite(p.cere)) continue;
                    float peste = Mathf.Repeat(p.de - ora, 24f);
                    if (ales == null || peste < ales.peste) ales = new CineEUnde.Om { cine = cine, nume = t.nume, tinta = t, vedere = v, peste = peste };
                }
            return ales;
        }

        // a thing, not a person: the messengers' board, the horses' fence
        static CineEUnde.Om Lucru(string cine) =>
            SatNavigare.Instanta.vederi.SelectMany(v => Tinte(v).Where(t => t.discutie == cine && t.GetComponent<PersonajSat>() == null)
                .Select(t => new CineEUnde.Om { cine = cine, nume = t.nume, tinta = t, vedere = v })).FirstOrDefault();

        // the door or the path on a village's map that leads to a view of it (null: the view is the map)
        static TintaSat Usa(VedereSat sat, VedereSat v)
        {
            var nav = SatNavigare.Instanta;
            while (v != null && v != sat && v.parinte != sat.id) v = nav.Gaseste(v.parinte);
            return v == null || v == sat ? null : Tinte(sat).FirstOrDefault(t => t.vedere == v.id);
        }

        // ---------------------------------------------------------------- on the map

        public static LoculMisiunii Creeaza(InterfataSat ui, RectTransform panza)
        {
            var root = Ui.Nou("Locul misiunii", panza);
            root.SetSiblingIndex(0);   // over the picture, under the interface
            Ui.Umple(root);
            var l = root.gameObject.AddComponent<LoculMisiunii>();
            l.m_Ui = ui;
            l.m_Panza = panza;
            l.m_Grup = root.gameObject.AddComponent<CanvasGroup>();
            l.m_Grup.alpha = 0f;
            l.m_Grup.interactable = false;
            Ui.Umple(Ui.Imagine("Voal", root, null, Color.clear).rectTransform);   // (takes the mouse until it moves: LateUpdate)
            l.m_Strat = Ui.Nou("Pe harta", root);
            Ui.Pune(l.m_Strat, new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(1920f, 1080f), Vector2.zero);
            l.m_HaloImg = Ui.Imagine("Halo", l.m_Strat, Pergament.Forme.halo);
            l.m_Halo = l.m_HaloImg.rectTransform;
            l.m_Placa = Ui.Nou("Placa", l.m_Strat);
            l.m_PlacaGrup = l.m_Placa.gameObject.AddComponent<CanvasGroup>();
            var fond = Pergament.Placuta("Foaia", l.m_Placa, 56f);
            Ui.Umple(fond.rectTransform);
            l.m_Nume = Pergament.Scrie(l.m_Placa, ui.tema, "Nume", "", 21f, Pergament.Maro, Pergament.Litera.Groasa, 0f, 0f, 0f, 0f, TextAlignmentOptions.Center);
            l.m_Rand = Pergament.Scrie(l.m_Placa, ui.tema, "Rand", "", 16f, Pergament.MaroStins, Pergament.Litera.Inclinata, 0f, 0f, 0f, 0f, TextAlignmentOptions.Center);
            l.m_Nume.textWrappingMode = l.m_Rand.textWrappingMode = TextWrappingModes.NoWrap;

            // the strip at the bottom, as under Tab's names (PrivireAnsamblu): the key and what a click does
            l.m_Banda = Pergament.Placuta("Banda", root, 52f).rectTransform;
            var tasta = Ui.Imagine("Tasta", l.m_Banda, Pergament.Forme.rotunjit, new Color(0.2f, 0.13f, 0.08f));
            tasta.type = Image.Type.Sliced;
            tasta.pixelsPerUnitMultiplier = 2.4f;
            Ui.Pune(tasta.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(50f, 28f), new Vector2(46f, 0f));
            Ui.Umple(Ui.Text("Text", tasta.rectTransform, "Esc", 17f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(ui.tema.font)).rectTransform);
            l.m_Jos = Pergament.Scrie(l.m_Banda, ui.tema, "Rand", "", 18f, Pergament.Maro, Pergament.Litera.Dreapta, 0f, 0f, 0f, 0f, TextAlignmentOptions.Left);
            l.m_Jos.textWrappingMode = TextWrappingModes.NoWrap;
            return l;
        }

        /// <summary>Lights a place on its map (<paramref name="misiune"/>: the page one goes back to).</summary>
        public void Arata(Loc loc, string misiune)
        {
            var nav = SatNavigare.Instanta;
            m_Loc = loc;
            m_Misiune = misiune;
            m_Inapoi = nav.Curenta;
            if (nav.Curenta != loc.harta) nav.Arata(loc.harta);

            m_Nume.text = loc.nume;
            m_Rand.text = loc.rand;
            bool nume = loc.nume != "", rand = loc.rand != "", doua = nume && rand;
            float w = nume ? m_Nume.GetPreferredValues(loc.nume, 900f, 40f).x + 2f : 0f, wr = rand ? m_Rand.GetPreferredValues(loc.rand, 900f, 40f).x + 2f : 0f;
            Ui.Pune(m_Nume.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(w, 26f), new Vector2(0f, doua ? -9f : -7f));
            Ui.Pune(m_Rand.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(wr, 22f), new Vector2(0f, doua ? -33f : -8f));
            m_Placa.sizeDelta = new Vector2(Mathf.Max(w, wr) + 2f * (doua ? k_Capat + 6f : k_Capat), doua ? k_PlacaDoua : k_PlacaInalt);
            m_Placa.gameObject.SetActive(nume || rand);

            m_Jos.text = loc.poz.HasValue ? "Înapoi la carte. Un clic pe loc: drumul până acolo." : "Înapoi la carte. Un clic pe loc: mergi acolo.";
            float lat = m_Jos.GetPreferredValues(m_Jos.text, 1200f, 40f).x + 4f;
            Ui.Pune(m_Jos.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(lat, 30f), new Vector2(110f, 0f));
            Ui.Pune(m_Banda, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(110f + lat + 46f, 52f), new Vector2(0f, 24f));
            m_DeAsezat = 3;
            m_De = Time.unscaledTime;
            m_Mouse = InterfataSat.Mouse;
            m_Miscat = false;
        }

        /// <summary>It is on the screen.</summary>
        public bool Deschisa => m_Loc != null;

        /// <summary>Esc or the right button: back where one was, with the book at the same page (false: it was not open).</summary>
        public bool Inchide()
        {
            if (m_Loc == null) return false;
            LaLoc();
            m_Ui.DeschideCartea(Noutati.Misiuni, null, m_Misiune);
            return true;
        }

        /// <summary>Back where one was, without the book: something else opens.</summary>
        public void LaLoc()
        {
            if (m_Loc == null) return;
            var v = m_Inapoi;
            Stinge();
            if (v != null && v != SatNavigare.Instanta.Curenta) SatNavigare.Instanta.Arata(v);
        }

        void Stinge()
        {
            if (m_Loc?.tinta != null) m_Loc.tinta.Sub = false;
            m_Loc = null;
            if (SatNavigare.Instanta != null) SatNavigare.Instanta.SubDinNou();
        }

        // the glow round the building, the plate over its roof, or under the wooden plaque that has its name: at the nearest
        // free spot, clear of the interface, of the plaques and of the signs
        void Aseaza()
        {
            var t = m_Loc.tinta;
            Vector2 mij = m_Loc.poz ?? new Vector2(960f, 540f), marime = new Vector2(k_Halo, k_Halo) * 0.7f;
            if (!m_Loc.poz.HasValue && t != null)
            {
                var b = t.Margini;
                mij = new Vector2((b.center.x + 9.6f) * 100f, (5.4f - b.center.y) * 100f);
                marime = new Vector2(b.size.x, b.size.y) * 100f;
            }
            bool placuta = !m_Loc.poz.HasValue && t != null && !string.IsNullOrEmpty(t.eticheta);
            if (placuta) (mij, marime) = (t.etichetaLa, new Vector2(k_Halo, k_Halo));   // (a path's outline is often half under the interface)
            float d = Mathf.Clamp(Mathf.Max(marime.x, marime.y) * 1.25f, k_Halo * 0.8f, 520f);
            // (a plate: a pool of light along it, behind it; a ring there was a yellow band painted on the wood)
            m_HaloImg.sprite = placuta ? Pergament.Forme.pata : Pergament.Forme.halo;
            Ui.Pune(m_Halo, Vector2.up, new Vector2(0.5f, 0.5f), placuta ? new Vector2(t.EtichetaLatime + 90f, 110f) : new Vector2(d, d), new Vector2(mij.x, -mij.y));
            if (!m_Placa.gameObject.activeSelf) return;
            var s = m_Placa.sizeDelta;
            var ocupate = new List<Rect>();
            void Ocupa(RectTransform r, float gol = 0f)
            {
                if (r == null || !r.gameObject.activeInHierarchy) return;
                r.GetWorldCorners(m_Colturi);
                Vector2 a = m_Strat.InverseTransformPoint(m_Colturi[1]), b = m_Strat.InverseTransformPoint(m_Colturi[3]);
                ocupate.Add(Rect.MinMaxRect(a.x - gol, -a.y - gol, b.x + gol, -b.y + gol));
            }
            foreach (var p in m_Ui.Piesele()) Ocupa(p);
            Ocupa(m_Banda);
            if (m_Panza.Find("Numele drumurilor") is { } drumuri) foreach (Transform x in drumuri) Ocupa((RectTransform)x);
            if (m_Panza.Find("Semnele misiunilor") is { } semne) foreach (Transform x in semne) Ocupa((RectTransform)x, 12f);   // (they rise and fall)
            if (m_Panza.Find("Harta sectorului") is { } h) foreach (Transform x in h) if (x.name.StartsWith("Nume ")) Ocupa((RectTransform)x);
            if (!placuta && !m_Loc.poz.HasValue) ocupate.Add(new Rect(mij.x - marime.x * 0.45f, mij.y - marime.y * 0.45f, marime.x * 0.9f, marime.y * 0.9f));   // nor on the building itself
            var loc = PrivireAnsamblu.Liber(new Vector2(mij.x, placuta ? mij.y + 32f : mij.y - marime.y / 2f - s.y - 10f), s, ocupate);
            Ui.Pune(m_Placa, Vector2.up, new Vector2(0.5f, 1f), s, new Vector2(loc.center.x, -loc.yMin));
        }

        void LateUpdate()
        {
            var nav = SatNavigare.Instanta;
            // gone somewhere from here, a talk or a place's panel too: only the glow goes
            if (m_Loc != null && (nav == null || nav.Curenta != m_Loc.harta || nav.Trece || PovesteaSat.Deschisa || PanouEveniment.Deschis
                                  || m_Loc.poz.HasValue && nav.Curenta.GetComponent<HartaSectorului>() is { } h && (h.FoaieDeschisa || h.Merge)))
                Stinge();
            // a small panel over the map (the day's page, a piece of news): the map was only looked at (the windows do it before
            // they open: InterfataSat.Arata)
            else if (m_Loc != null && InterfataSat.FereastraDeschisa) LaLoc();
            bool arata = m_Loc != null && !m_Ui.SePriveste;   // (under the plates of the whole village it waits)
            m_Grup.alpha = m_Loc != null && m_DeAsezat == 3 ? 0f : Mathf.MoveTowards(m_Grup.alpha, arata ? 1f : 0f, Time.unscaledDeltaTime / 0.15f);
            // the clicks are the map's, but not the second one of a double click on the book's link: it would go somewhere. Nor does
            // what happens to lie under a mouse left where the link was answer: another place's card and outline, beside the one lit
            m_Miscat |= (InterfataSat.Mouse - m_Mouse).sqrMagnitude > 64f;
            m_Grup.blocksRaycasts = m_Loc != null && (!m_Miscat || Time.unscaledTime < m_De + 0.35f);
            if (m_Loc == null) return;
            SemneMisiuni.PesteImagine(m_Strat, m_Panza, nav.cam);
            if (m_DeAsezat > 0 && --m_DeAsezat < 2) Aseaza();
            m_PlacaGrup.alpha = m_Ui.FisaPe(m_Loc.tinta) ? 0f : 1f;   // (its card says the same, over it)
            if (m_Loc.tinta != null) m_Loc.tinta.Sub = true;   // its own outline, as under the mouse
            // the glow breathes; round a large building it is fainter, its ring is thicker
            float p = 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime * 2f * Mathf.PI / 1.6f), mare = Mathf.InverseLerp(200f, 520f, m_Halo.sizeDelta.y);
            m_Halo.localScale = Vector3.one * Mathf.Lerp(0.95f, 1.06f, p);
            m_HaloImg.color = new Color(1f, 0.7f, 0.27f, Mathf.Lerp(0.35f, 0.75f, p) * Mathf.Lerp(1f, 0.5f, mare) * (m_HaloImg.sprite == Pergament.Forme.pata ? 0.7f : 1f));   // (along a plate, only a warm edge: over dark firs it was an orange stain)
        }
    }
}
