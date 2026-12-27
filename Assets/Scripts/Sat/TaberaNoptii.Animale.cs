using System.Collections.Generic;
using System.Globalization;
using FangsHonor.Interfata;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The zimbrac and the horse at the camp, once they are with the group (<see cref="Animale"/>): one lies by the fire, the
    /// other is tied at the edge of its light. Which picture stands where, how large, and when it is seen are rows of
    /// Resources/Tabara/animale.txt, written by the script that made the drawings (Surse/Tabara/animale); without the file, or
    /// a picture, the camp is the one of before. They are laid under all of the people, and nobody chooses them.
    /// </summary>
    public partial class TaberaNoptii
    {
        class Animal
        {
            public Image im;
            public bool damb;      // the zimbrac's, else the horse's
            public string stare;   // when it is seen: treaz, doarme, picioare; * = always (what lies on the ground)
            public float laFoc;    // how much of the fire's light reaches it while it burns (1: as much as the people beside it)
            public bool uscat;     // the dry one, which has a wet twin
            public bool zorii;     // the wet twin, laid over the dry one when the rain comes only with the dawn
        }
        readonly List<Animal> m_Animale = new List<Animal>();

        // at dawn, over the light the others get: a coat as red as theirs stays too warm beside people whose morning is painted cold
        static readonly Color k_ZoriRece = new Color(0.86f, 0.97f, 1f);

        void Animalele(RectTransform scena, string teren) => PuneAnimalele(scena, teren, m_Ploua, false);

        // the rain has come with the dawn over a camp that was dry: the wet ones, over the dry, in the same places
        void AnimaleleUde()
        {
            if (m_Animale.Count > 0) PuneAnimalele((RectTransform)m_Animale[0].im.transform.parent, m_Teren == "padure" ? "padure" : "camp", true, true);
        }

        void PuneAnimalele(RectTransform scena, string teren, bool ploua, bool zorii)
        {
            if (!Animale.AreZimbrac && !Animale.AreCal) return;
            int sub = zorii ? m_Animale[^1].im.transform.GetSiblingIndex() : 0;
            var f = Resources.Load<TextAsset>("Tabara/animale");
            if (f == null) return;
            foreach (var rand in f.text.Split('\n'))
            {
                // <the land>|<the picture>|<its middle>|<its bottom>|<its width>|<whose: damb, cal>|<when>|<uscat, ploaie, *>|<the fire's light>|<a sign of the story>
                var p = rand.Trim().Split('|');
                if (rand.StartsWith("#") || p.Length < 10 || p[0] != teren) continue;
                bool damb = p[5] == "damb";
                if (!(damb ? Animale.AreZimbrac : Animale.AreCal) || (p[7] == "*" ? zorii : p[7] == "ploaie" != ploua) || p[9] != "" && !Povestea.Are(p[9])) continue;
                var s = Tava.Piesa("Tabara/animale/" + p[1]);
                if (s == null) continue;
                float N(int i) => float.Parse(p[i], CultureInfo.InvariantCulture);
                var im = Ui.Imagine((damb ? Animale.Zimbrac : Animale.Cal) + " " + p[1], scena, s, Color.clear);
                im.raycastTarget = false;
                PuneJos(im.rectTransform, N(2), N(3), N(4), N(4) * s.rect.height / s.rect.width);
                if (zorii) im.transform.SetSiblingIndex(++sub);
                m_Animale.Add(new Animal { im = im, damb = damb, stare = p[6], laFoc = N(8), uscat = p[7] == "uscat", zorii = zorii });
            }
        }

        // each frame, by the people's own light: the zimbrac sleeps by the fire, but without one he stays on his feet all night,
        // and so he does when the wolves are near; the horse dozes standing. What changes, changes with the people, in the dark or
        // in the dawn's mist (over which, though, the horse's head would be seen jumping up: he dozes on until they leave)
        void ArataAnimalele(float foc, Color ton, bool culcat)
        {
            if (m_Animale.Count == 0) return;
            var c = ton * Mathf.Lerp(1f, m_Dormit ? k_TonNoaptea : 0.80f, foc);   // (as those nobody has chosen: Ton)
            if (!m_Ploua) c *= Color.Lerp(Color.white, k_ZoriRece, m_Zori);
            string damb = !m_Dormit ? "treaz" : culcat ? (m_ArdeAzi ? "doarme" : "picioare") : m_Lupi != null || m_SpreZori && !m_ArdeAzi ? "picioare" : "treaz";
            string cal = m_Dormit && (culcat || m_SpreZori) ? "doarme" : "treaz";
            // rain that came with the dawn: where the mist is at its thickest the wet one comes over the dry one, which then goes
            float uzi = m_AuDimineata && m_DimineataUda && !m_Ploua ? Mathf.Clamp01((k_LaIntuneric - m_Culcat) / k_SchimbaDimineata) : 0f;
            var ud = Color.Lerp(c, new Color(0.88f, 0.94f, 1f), m_Zori);
            foreach (var a in m_Animale)
            {
                float k = Mathf.Lerp(1f, a.laFoc, foc);
                bool mereu = a.stare == "*";
                float vazut = !mereu && a.stare != (a.damb ? damb : cal) ? 0f : a.zorii ? uzi : a.uscat && uzi >= 1f ? 0f : 1f;
                var t = a.zorii ? ud : c;
                a.im.color = new Color(t.r * k, t.g * k, t.b * k, vazut);
                if (mereu) continue;
                // they breathe: a little taller, and a very little wider, from the ground up
                var (cat, secunde) = !a.damb ? (0.005f, 4.6f) : a.stare == "doarme" ? (0.014f, 5.4f) : a.stare == "treaz" ? (0.009f, 4f) : (0.006f, 3.2f);
                float r = cat * (0.5f - 0.5f * Mathf.Cos(Time.time / secunde * 2f * Mathf.PI));
                a.im.rectTransform.localScale = new Vector3(1f + 0.25f * r, 1f + r, 1f);
            }
        }
    }
}
