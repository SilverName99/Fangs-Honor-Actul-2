using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The camp's people round the fire, each on his own bedroll in his own place (asked by the author, 24 December 2026):
    /// one picture sitting and one asleep, framed alike, so that at "Dormi" he falls asleep where he sat, unless he keeps
    /// the watch: he sits on; in the rain, their pair in waxed cloaks. The morning finds each of them at something else (asked by the
    /// author, 25 December 2026). The places, the sizes and the drawing order are in Surse/Sector7/sector.txt
    /// (sector_tabara_loc=); they and the numbers below are PROVISIONAL. Surse/Tabara/v3/unelte/tabara_noua.py draws the
    /// same camp outside Unity from the same rows and the same numbers as here: change them in both.
    /// </summary>
    public partial class TaberaNoptii
    {
        // the morning's pictures are painted in the dawn's own light: shown nearly as they are, dry and in the rain (TON_ZORI,
        // TON_ZORI_PLOAIE in tabara_noua.py)
        static readonly Color k_TonZori = new Color(0.95f, 0.97f, 1f), k_TonZoriPloaie = new Color(0.93f, 0.97f, 1f);
        // a bedroll picture: 2:1, the mat's front edge a little above its bottom (874 of 887)
        const float k_Inalt = 0.5f, k_SubSaltea = 13f / 1774f;
        // the shadow under a mat, in widths of the picture: how wide, how high, where its middle is under the mat's edge
        const float k_UmbraLat = 1.14f, k_UmbraInalt = 0.20f, k_UmbraJos = 0.010f - 0.12f * k_UmbraInalt, k_UmbraTare = 0.88f;
        // how long they take to lie down, and when in it the night is darkest over them
        const float k_SecundeCulcat = 1.6f, k_LaIntuneric = 0.42f;
        // how much of the dawn's mist stays over the camp when the day begins with fog
        const float k_CeataRamane = 0.5f;

        class LaSaltea
        {
            public Grupul.Membru m;
            public Calatoria.LocLaFoc loc;
            public Calatoria.OmLaTabara om;
            public Image sta, doarme, dimineata;   // (the last one put when the dawn comes, for whoever has it)
            public bool vechi;   // one of the older pictures (framed as they are drawn, with no mat while sitting)
        }
        readonly List<LaSaltea> m_LaFoc = new List<LaSaltea>();
        Image m_Trepied, m_Cerc, m_Bezna, m_Ceata;
        float m_Culcat;   // 0 sitting, 1 asleep

        // everyone at the fire in his own place; false when the data gives no places (then the older camp is drawn)
        bool LaFoc(RectTransform scena, bool padure)
        {
            string teren = padure ? "padure" : "camp";
            var cine = Grupul.Membri.Where(m => m.fisa != null)
                .Select(m => (m, o: Calatoria.OameniTabara.FirstOrDefault(o => o.nume == m.fisa.nume)))
                .Where(x => x.o != null)
                .Select(x => (x.m, x.o, loc: x.o.locuri.FirstOrDefault(l => l.teren == teren)))
                .Where(x => x.loc != null).OrderBy(x => x.loc.rand).ToList();
            if (cine.Count == 0) return false;

            Animalele(scena, teren);   // (under all of the people: TaberaNoptii.Animale.cs)
            bool foc = false;
            foreach (var (m, o, loc) in cine)
            {
                // the flames and the tripod over those behind the fire, under those before it
                if (!foc && !loc.spate) { Flacari(scena, padure); Trepied(scena, padure); foc = true; }
                bool nou = o.salteaSta != null && o.salteaDoarme != null;
                var sta = nou ? (m_Ploua && o.salteaStaPloaie != null ? o.salteaStaPloaie : o.salteaSta)
                              : (m_Ploua && o.staPloaie != null ? o.staPloaie : o.sta);
                var doarme = nou ? (m_Ploua && o.salteaDoarmePloaie != null ? o.salteaDoarmePloaie : o.salteaDoarme)
                                 : (m_Ploua && o.doarmePloaie != null ? o.doarmePloaie : o.doarme);
                if (sta == null) continue;

                float w = loc.latime;
                // a bedroll's shadow has its shape; under the older pictures, with no mat while sitting, a soft blot
                bool saltea = nou && Calatoria.TaberaUmbra != null;
                var umbra = Ui.Imagine("Umbra", scena, saltea ? Calatoria.TaberaUmbra : m_Forme.pata, new Color(0f, 0f, 0f, saltea ? k_UmbraTare : 0.6f));
                umbra.raycastTarget = false;
                Pune(umbra.rectTransform, loc.x, loc.y + w * (saltea ? k_UmbraJos : -0.06f), w * (saltea ? k_UmbraLat : 1f), w * k_UmbraInalt);

                Image Om(string ce, Sprite s)
                {
                    var im = Ui.Imagine(o.nume + ce, scena, s);
                    im.raycastTarget = false;
                    PuneJos(im.rectTransform, loc.x, loc.y + (nou ? w * k_SubSaltea : 0f), w, nou ? w * k_Inalt : w * s.rect.height / s.rect.width);
                    return im;
                }
                var om = new LaSaltea { m = m, loc = loc, om = o, vechi = !nou, sta = Om(" stă", sta) };
                if (doarme != null) om.doarme = Om(" doarme", doarme);
                m_LaFoc.Add(om);
            }
            if (!foc) { Flacari(scena, padure); Trepied(scena, padure); }

            // the firelight falls off towards the edges; under the people (the evening's own lights are on them)
            m_Cerc = Ui.Imagine("Marginea luminii", scena, Departe(), Color.clear);
            m_Cerc.raycastTarget = false;
            Pune(m_Cerc.rectTransform, m_Focul.x * 1920f, m_Focul.y * 1080f, 2200f, 1400f);
            m_Cerc.transform.SetSiblingIndex(m_Miez.transform.GetSiblingIndex() + 1);
            // the dark in which they lie down
            m_Bezna = Ui.Imagine("Bezna", scena, null, Color.clear);
            m_Bezna.raycastTarget = false;
            Ui.Umple(m_Bezna.rectTransform);
            // the morning's mist, low over the ground, in which they get up
            m_Ceata = Ui.Imagine("Ceata", scena, Tava.Piesa("Tabara/ceata"), Color.clear);
            m_Ceata.raycastTarget = false;
            m_Ceata.enabled = m_Ceata.sprite != null;
            Pune(m_Ceata.rectTransform, 960f, 540f, 2100f, 720f);
            ArataLaFoc(1f);
            return true;
        }

        // the field's tripod over the flames; painted in firelight, so only while the fire burns (the pictures with the
        // fire out and with rain have their own)
        void Trepied(RectTransform scena, bool padure)
        {
            if (padure || Calatoria.TaberaCampTrepied == null || (m_Ploua && Calatoria.TaberaCampPloaie != null)) return;
            m_Trepied = Ui.Imagine("Trepiedul", scena, Calatoria.TaberaCampTrepied);
            m_Trepied.raycastTarget = false;
            Pune(m_Trepied.rectTransform, 960f, 540f, 1920f, 1080f);
        }

        // the morning's pictures are in their places; they are the ones for the rain
        bool m_AuDimineata, m_DimineataUda;
        // how long the one before takes to go in the thick of the mist, and as long again the morning's to come, in parts of
        // k_SecundeCulcat: softly, since the mist is thin over the heads, and somebody stretches higher than that
        const float k_SchimbaDimineata = 0.12f;

        // The dawn comes: everybody's picture of the morning, on the same mat, as high as it is painted, not seen yet. It goes
        // with the dawn's ground: on the soaked one they are in their cloaks. Whoever has none for it keeps the evening's
        void PuneDimineata()
        {
            m_AuDimineata = true;
            m_DimineataUda = m_Zorii != null ? m_Zorii.sprite.name.Contains("_ploaie") : m_Ploua;
            if (m_DimineataUda && !m_Ploua) AnimaleleUde();
            foreach (var o in m_LaFoc)
            {
                var s = m_DimineataUda ? o.om.salteaDimineataPloaie : o.om.salteaDimineata;
                if (s == null) continue;
                var sub = (o.doarme != null ? o.doarme : o.sta).transform;
                float w = o.loc.latime;
                o.dimineata = Ui.Imagine(o.om.nume + " dimineața", sub.parent, s, Color.clear);
                o.dimineata.raycastTarget = false;
                PuneJos(o.dimineata.rectTransform, o.loc.x, o.loc.y + w * k_SubSaltea, w, w * s.rect.height / s.rect.width);
                o.dimineata.transform.SetSiblingIndex(sub.GetSiblingIndex() + 1);   // over his others, under whoever is before him
            }
        }

        // he keeps the watch tonight (any chore that watches over the camp): he stays awake, where he sits
        bool DeStraja(Grupul.Membru m) => m_Treburi.TryGetValue(m, out var t) && TreburiTabara.Toate[t].paza > 0;

        // each frame: sitting or asleep, by the fire's light (foc: 1 burning, 0 out)
        void ArataLaFoc(float foc)
        {
            if (m_LaFoc.Count == 0) return;
            if (m_SpreZori && !m_AuDimineata) PuneDimineata();
            m_Culcat = Mathf.MoveTowards(m_Culcat, m_Culcati ? 1f : 0f, Time.deltaTime / k_SecundeCulcat);
            // the night closes over the camp and opens again, and in its darkest moment the picture asleep takes the place of
            // the one sitting: melted one into the other, each would be seen twice on his mat for half a second
            bool culcat = m_Culcat >= k_LaIntuneric;
            float bezna = Mathf.SmoothStep(0f, 1f, 1.15f * (culcat ? (1f - m_Culcat) / (1f - k_LaIntuneric) : m_Culcat / k_LaIntuneric));
            m_Bezna.color = new Color(0.01f, 0.012f, 0.03f, m_SpreZori ? 0f : FonturiActul1.Voal(0.95f * bezna));
            // (at dawn the mist does it: it rises over them, and when it goes they are awake; a foggy day keeps some of it)
            var ceata = m_Ploua ? new Color(0.42f, 0.44f, 0.48f) : new Color(0.50f, 0.48f, 0.50f);
            m_Ceata.color = new Color(ceata.r, ceata.g, ceata.b, m_SpreZori ? Mathf.Clamp01(Mathf.Max(bezna, k_CeataRamane * TimpSat.Ceata)) : 0f);
            // painted already in the fire's light (and in the rain's dark; Kaia's older pictures were given it afterwards:
            // Surse/Tabara/v3/unelte/kaia_tabara.py): hardly changed by it, cold without it
            // (under the rain's clouds the night is grey, not blue: their own colours are seen a little more, and they sit into the
            // soaked ground. In the author's drawing they are as blue in the rain as without it: 0.36, 0.48, 0.70)
            var ton = Color.Lerp(m_Ploua ? new Color(0.40f, 0.51f, 0.63f) : new Color(0.36f, 0.48f, 0.70f), new Color(0.95f, 0.92f, 0.89f), foc);
            var zori = Color.Lerp(ton, m_DimineataUda ? k_TonZoriPloaie : k_TonZori, m_Zori);
            ton = Color.Lerp(ton, m_Ploua ? new Color(0.88f, 0.94f, 1f) : new Color(0.72f, 0.84f, 1f), m_Zori);
            Luminile(foc);
            foreach (var o in m_LaFoc)
            {
                var c = Ton(o, ton, foc);
                bool doarme = culcat && o.doarme != null && !DeStraja(o.m);
                // where the dawn's mist is at its thickest the morning's picture takes the place of the one asleep, or of the one who
                // watched: all of them at the same moment, never two pictures of the same one
                float schimb = o.dimineata != null ? (k_LaIntuneric - m_Culcat) / k_SchimbaDimineata : -1f, inca = Mathf.Clamp01(-schimb);
                o.sta.color = new Color(c.r, c.g, c.b, doarme ? 0f : inca);
                if (o.doarme != null) o.doarme.color = new Color(c.r, c.g, c.b, doarme ? inca : 0f);
                if (o.dimineata != null) o.dimineata.color = new Color(zori.r, zori.g, zori.b, Mathf.Clamp01(schimb));
            }
            ArataAnimalele(foc, ton, culcat);
            if (m_Trepied != null) m_Trepied.color = new Color(1f, 1f, 1f, foc);
            m_Cerc.color = new Color(0.02f, 0.02f, 0.05f, 0.42f * foc * (m_Ploua ? 0.6f : 1f));
        }
    }
}
