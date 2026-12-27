using System;
using System.Collections.Generic;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The group's panel outside the fight (interfata_actul2.md, layout A chosen by the author): the faces of the group
    /// in a row, each in the fight's medallion with its health ring (red) and armour (grey) and its states under it. A click
    /// on a face opens that one in the book; no card under the mouse, and no rations, coins or wood under the faces (decided
    /// by the author, 27 December 2026: they are in the backpack). From <see cref="Grupul"/>. Built in code, so any
    /// interface can have it: the village's, the road's, the camp's.
    /// The faces follow the group: when someone comes or leaves they are made anew at once, a gold glow fading round
    /// the newcomer's (the author agreed, 23 December 2026: Roderick joined and the row still showed three faces).
    /// After them, small, one over the other, the faces of the animals (Animale), without health: a click opens their sheet.
    /// </summary>
    public class BaraGrupului : MonoBehaviour
    {
        TemaInterfata m_Tema;
        Forme m_Forme;
        RectTransform m_LocFete;
        float m_D;
        Medalion[] m_Fete = new Medalion[0];
        // whose faces those are, in order: once the group is no longer this, they are made anew
        readonly List<Grupul.Membru> m_Membri = new List<Grupul.Membru>();
        bool m_Zimbrac, m_Cal;   // and which of the animals are there
        // the glows round the faces of those who have just come, and how many seconds each has left
        readonly List<(UnityEngine.UI.Image stralucire, float ramas)> m_Noi = new List<(UnityEngine.UI.Image, float)>();
        Action<Grupul.Membru> m_Clic;
        Action<bool> m_Animal;
        float m_Pana;

        /// <summary>How long a newcomer's face glows, in seconds (counted only while the row is in sight: someone who
        /// joins in a talk is seen glowing when the talk closes). PROVIZORIU.</summary>
        const float k_Stralucire = 1.5f;

        // from one face to the next: room between the rings (asked by the author); with five or six faces the step
        // tightens, so the sixth ends before the band of the place's name. PROVIZORIU (110 px at a face 70 across).
        static float Pas(float d, int cati = 0) => Medalion.Latime(d, true) + (cati >= 5 ? d * 0.05f : 18f);

        /// <summary>
        /// Builds it under <paramref name="parinte"/>, its top left at <paramref name="poz"/> (from the top left corner),
        /// the faces <paramref name="d"/> across. <paramref name="clic"/> is a click on a face, <paramref name="animal"/> on an
        /// animal's (true: the zimbrac's).
        /// </summary>
        public static BaraGrupului Creeaza(RectTransform parinte, TemaInterfata tema, Vector2 poz, float d,
                                           Action<Grupul.Membru> clic, Action<bool> animal = null)
        {
            var root = Ui.Nou("Grupul", parinte);
            Ui.Pune(root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(700f, 200f), poz);
            var b = root.gameObject.AddComponent<BaraGrupului>();
            b.m_Tema = tema;
            b.m_Clic = clic;
            b.m_Animal = animal;
            b.m_Forme = new Forme();
            b.m_D = d;
            b.m_LocFete = Ui.Nou("Fetele", root);
            Ui.Umple(b.m_LocFete);
            b.FaFetele(false);

            b.Actualizeaza();
            return b;
        }

        /// <summary>Where what stands under the faces begins (from the bar's top left corner).</summary>
        public Vector2 SubFete => new Vector2(0f, -Pas(m_D) - m_D * 0.42f);

        // The faces of the group as it is now, in its order. The click of a face keeps the one it shows,
        // not his place in the list (after two had left, the mouse over a face asked for someone no longer there).
        // With "stralucesc", the faces of those who weren't in the row before glow for a moment.
        void FaFetele(bool stralucesc)
        {
            var inainte = new HashSet<Grupul.Membru>(m_Membri);
            foreach (var f in m_Fete)
                if (f != null) Destroy(f.gameObject);
            foreach (var (stralucire, _) in m_Noi)
                if (stralucire != null) Destroy(stralucire.gameObject);
            m_Noi.Clear();
            m_Membri.Clear();
            m_Membri.AddRange(Grupul.Membri);
            m_Fete = new Medalion[m_Membri.Count];
            float pas = Pas(m_D, m_Membri.Count), sus = Pas(m_D) * 0.5f;
            for (int i = 0; i < m_Membri.Count; i++)
            {
                var mb = m_Membri[i];
                var m = Medalion.Creeaza(m_LocFete, m_Tema, m_Forme, m_D, true);
                m.StariPeDisc(m_Forme);
                var rt = (RectTransform)m.transform;
                Ui.Pune(rt, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(m_D, m_D), new Vector2(pas * 0.5f + i * pas, -sus));
                m.Cer(CerulDeAcum());
                m.ArataMembru(mb);
                var lm = LaMouse.Pe(rt.Find("Fond").gameObject);
                lm.intra = () => rt.localScale = Vector3.one * 1.06f;
                lm.iese = () => rt.localScale = Vector3.one;
                lm.clic = () => m_Clic?.Invoke(mb);
                m_Fete[i] = m;
                if (stralucesc && !inainte.Contains(mb)) Lumineaza(rt.anchoredPosition, m_D * 2.22f);
            }
            FaAnimalele(new Vector2(m_Membri.Count * pas, -sus), stralucesc);
        }

        // a soft gold ring round a face, brightest just outside its frame, behind all the faces
        void Lumineaza(Vector2 unde, float d)
        {
            var s = Ui.Imagine("Stralucire", m_LocFete, m_Forme.halo, Aur);
            s.raycastTarget = false;
            s.transform.SetAsFirstSibling();
            Ui.Pune(s.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), Vector2.one * d, unde);
            m_Noi.Add((s, k_Stralucire));
        }

        // the animals' faces, after the group's: as high, together, as one of those; a single one in the middle
        readonly List<GameObject> m_Animale = new List<GameObject>();

        void FaAnimalele(Vector2 de, bool stralucesc)
        {
            foreach (var g in m_Animale)
                if (g != null) Destroy(g);
            m_Animale.Clear();
            bool zimbrac = m_Zimbrac, cal = m_Cal;
            m_Zimbrac = Sat.Animale.AreZimbrac;
            m_Cal = Sat.Animale.AreCal;
            float d = m_D * 0.6f, afara = d * Medalion.Rama, pas = d + 2f * afara + 4f;
            foreach (var s in Sat.Seile.Toate)
            {
                if (!s.Are) continue;
                bool z = s.semn == "zimbrac";
                var rt = Sat.Animale.Fata(m_LocFete, m_Tema, z, d);
                var unde = de + new Vector2(d * 0.5f + afara, m_Zimbrac && m_Cal ? (z ? pas : -pas) * 0.5f : 0f);
                Ui.Pune(rt, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(d, d), unde);
                m_Animale.Add(rt.gameObject);
                var fond = rt.Find("Fond").gameObject;
                fond.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
                var lm = LaMouse.Pe(fond);
                lm.intra = () => rt.localScale = Vector3.one * 1.06f;
                lm.iese = () => rt.localScale = Vector3.one;
                lm.clic = () => m_Animal?.Invoke(z);
                if (stralucesc && !(z ? zimbrac : cal)) Lumineaza(unde, d * 1.85f);
            }
        }

        static Color Aur => new Color(1f, 0.82f, 0.4f, 0.95f);

        Sprite CerulDeAcum() => Medalion.CerulDeAfara(m_Tema);

        // someone came or left: the group is no longer the one whose faces are in the row
        bool Schimbat()
        {
            if (m_Zimbrac != Sat.Animale.AreZimbrac || m_Cal != Sat.Animale.AreCal) return true;
            var membri = Grupul.Membri;
            if (membri.Count != m_Membri.Count) return true;
            for (int i = 0; i < membri.Count; i++)
                if (membri[i] != m_Membri[i]) return true;
            return false;
        }

        void Update()
        {
            if (Schimbat())
            {
                FaFetele(true);
                Actualizeaza();
            }
            if (m_Noi.Count > 0)
            {
                // the glow of a newcomer's face lasts a moment of the time the row is in sight (hidden while one talks)
                var g = GetComponent<CanvasGroup>();
                if (g == null || g.alpha > 0.01f)
                    for (int i = m_Noi.Count - 1; i >= 0; i--)
                    {
                        var (stralucire, ramas) = m_Noi[i];
                        ramas -= Time.unscaledDeltaTime;
                        if (ramas > 0f && stralucire != null)
                        {
                            // bright at first, then fading as it spreads a little
                            float t = ramas / k_Stralucire;
                            stralucire.color = new Color(Aur.r, Aur.g, Aur.b, Aur.a * Mathf.SmoothStep(0f, 1f, t));
                            stralucire.rectTransform.localScale = Vector3.one * (1f + 0.12f * (1f - t));
                            m_Noi[i] = (stralucire, ramas);
                        }
                        else
                        {
                            if (stralucire != null) Destroy(stralucire.gameObject);
                            m_Noi.RemoveAt(i);
                        }
                    }
            }
            m_Pana -= Time.unscaledDeltaTime;
            if (m_Pana <= 0f)
            {
                m_Pana = 0.5f;
                Actualizeaza();
            }
        }

        void Actualizeaza()
        {
            var cer = CerulDeAcum();
            for (int i = 0; i < m_Fete.Length && i < m_Membri.Count; i++)
            {
                m_Fete[i].ArataMembru(m_Membri[i]);
                m_Fete[i].Cer(cer);
            }
        }
    }
}
