using System;
using System.Collections.Generic;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The group's panel outside the fight (interfata_actul2.md, layout A chosen by the author): the faces of the group
    /// in a row, each in the fight's medallion with its health ring (red) and armour (grey) and its states under it, and
    /// under them the provisions: the rations (one a day for each; how many days they last, lit red when few) and the
    /// coins. A face under the mouse shows who it is and how they are; a click opens them in the book (later). From
    /// <see cref="Grupul"/>. Built in code, so any interface can have it: the village's, the road's, the camp's.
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
        TextMeshProUGUI m_Ratii, m_Monede, m_Lemne;
        Action<string, string> m_Fisa;
        Action<Grupul.Membru> m_Clic;
        Action<bool> m_Animal;
        Action m_Inventar;
        float m_Pana;

        /// <summary>How long a newcomer's face glows, in seconds (counted only while the row is in sight: someone who
        /// joins in a talk is seen glowing when the talk closes). PROVIZORIU.</summary>
        const float k_Stralucire = 1.5f;

        // from one face to the next: room between the rings (asked by the author); with five or six faces the step
        // tightens, so the sixth ends before the band of the place's name. PROVIZORIU (110 px at a face 70 across).
        static float Pas(float d, int cati = 0) => Medalion.Latime(d, true) + (cati >= 5 ? d * 0.05f : 18f);

        /// <summary>The coins' plate, the lowest of the bar (the big map's card goes under it).</summary>
        public RectTransform PlacaMonede => m_Monede != null ? (RectTransform)m_Monede.transform.parent : null;

        /// <summary>The rations' plate (an event's option shows on it how many it takes).</summary>
        public RectTransform PlacaRatii => m_Ratii != null ? (RectTransform)m_Ratii.transform.parent : null;

        static Color Rosu => new Color(1f, 0.45f, 0.36f);

        /// <summary>
        /// Builds it under <paramref name="parinte"/>, its top left at <paramref name="poz"/> (from the top left corner),
        /// the faces <paramref name="d"/> across. <paramref name="fisa"/> shows a card (title, text; null hides it),
        /// <paramref name="clic"/> is a click on a face, <paramref name="animal"/> on an animal's (true: the zimbrac's).
        /// </summary>
        public static BaraGrupului Creeaza(RectTransform parinte, TemaInterfata tema, Vector2 poz, float d,
                                           Action<string, string> fisa, Action<Grupul.Membru> clic, Action inventar = null, Action<bool> animal = null)
        {
            var root = Ui.Nou("Grupul", parinte);
            Ui.Pune(root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(700f, 200f), poz);
            var b = root.gameObject.AddComponent<BaraGrupului>();
            b.m_Tema = tema;
            b.m_Fisa = fisa;
            b.m_Clic = clic;
            b.m_Animal = animal;
            b.m_Inventar = inventar;
            b.m_Forme = new Forme();
            b.m_D = d;
            b.m_LocFete = Ui.Nou("Fetele", root);
            Ui.Umple(b.m_LocFete);
            b.FaFetele(false);

            // the provisions, under the faces (where they stand with the usual step, however many the faces)
            float pas = Pas(d);
            float y = -pas - d * 0.42f;
            b.m_Ratii = Placa(root, tema, tema.iconRatii, new Vector2(0f, y), new Vector2(262f, 50f), "Rații",
                              () => "O rație de om pe zi. Aici vezi câte sunt și pentru câte zile ajung."
                                    + (Sat.Ratia.CateSePot > 0 ? $"\nDin merindele din rucsac mai poți face {Sat.HartaSectorului.Cate(Sat.Ratia.CateSePot, "rație", "rații")}." : "")
                                    + b.LaClic, b);
            // the coins under the rations (asked by the author)
            b.m_Monede = Placa(root, tema, tema.iconMonede, new Vector2(0f, y - 56f), new Vector2(150f, 50f), "Monede",
                               () => "Cu ele cumperi și plătești în sate, în sătuc și la Altaris." + b.LaClic, b);
            // the wood beside the coins (its place follows their plate's width): a night without a fire is a bad one
            b.m_Lemne = Placa(root, tema, tema.iconLemne, new Vector2(156f, y - 56f), new Vector2(130f, 50f), "Lemne",
                              () => (Grupul.Lemne == 0 ? "N-ai niciun braț de lemne." : $"{(Grupul.Lemne == 1 ? "Un braț" : Sat.HartaSectorului.Cate(Grupul.Lemne, "braț", "brațe"))} de lemne.")
                                    + " Un braț ține focul o noapte, în tabără." + b.LaClic, b);
            b.m_SubPlacute = y - 56f - 50f - 18f;
            b.Actualizeaza();
            return b;
        }

        float m_SubPlacute;

        /// <summary>Where what stands under the plates begins (from the bar's top left corner).</summary>
        public Vector2 SubPlacute => new Vector2(0f, m_SubPlacute);

        // what a click on a plate does, on its card
        string LaClic => m_Inventar != null ? "\n<i>Un clic: Inventarul.</i>" : "";

        /// <summary>The provisions matter now: the group is on the road, or stopped at a place of the sector where there is
        /// nothing to buy. In Baum and in the hamlet the counters stay calm.</summary>
        static bool PeDrum
        {
            get
            {
                string loc = Sat.HartaSectorului.LoculGrupului;
                return Sat.Calatoria.Activa || (loc != null && loc != "baum" && loc != "satuc");
            }
        }

        // where the text starts on a plate (after the icon) and the room the pointed end at the right takes
        const float k_TextDe = 78f, k_Capat = 46f;

        // the plate as long as its text, no longer (asked by the author: no room left empty at the right)
        static void Potriveste(TextMeshProUGUI t)
        {
            var rt = (RectTransform)t.transform.parent;
            float w = k_TextDe + t.GetPreferredValues(t.text, 1000f, 50f).x + k_Capat + 6f;
            rt.sizeDelta = new Vector2(Mathf.Max(130f, w), rt.sizeDelta.y);
        }

        static TextMeshProUGUI Placa(RectTransform root, TemaInterfata tema, Sprite icon, Vector2 poz, Vector2 marime, string titlu, Func<string> text, BaraGrupului b)
        {
            var im = Pergament.Placuta("Placa", root, marime.y);   // Act 1's parchment: what is read stands on it
            Ui.Pune(im.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), marime, poz);
            if (icon != null)
            {
                var ic = Ui.Imagine("Iconita", im.rectTransform, icon);
                ic.preserveAspect = true;
                ic.raycastTarget = false;
                // a little smaller, clear of the band's pointed end (asked by the author)
                Ui.Pune(ic.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(31f, 29f), new Vector2(39f, 0f));
            }
            var t = Ui.Cerneala(Ui.Text("Text", im.rectTransform, "", 22f, Pergament.Maro, TextAlignmentOptions.Left, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            Ui.Umple(t.rectTransform, 0f, 4f);
            t.rectTransform.offsetMin = new Vector2(k_TextDe, t.rectTransform.offsetMin.y);
            t.rectTransform.offsetMax = new Vector2(-k_Capat, t.rectTransform.offsetMax.y);
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.richText = true;
            var lm = LaMouse.Pe(im.gameObject);
            lm.intra = () => b.m_Fisa?.Invoke(titlu, text());
            lm.iese = () => b.m_Fisa?.Invoke(null, null);
            lm.clic = () => b.m_Inventar?.Invoke();
            return t;
        }

        // The faces of the group as it is now, in its order. The card and the click of a face keep the one it shows,
        // not his place in the list (after two had left, the mouse over a face asked for someone no longer there).
        // With "stralucesc", the faces of those who weren't in the row before glow for a moment.
        void FaFetele(bool stralucesc)
        {
            var inainte = new HashSet<Grupul.Membru>(m_Membri);
            foreach (var f in m_Fete)
                if (f != null) Destroy(f.gameObject);   // (a face under the mouse takes its card with it: LaMouse.OnDisable)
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
                lm.intra = () => { Arata(mb); rt.localScale = Vector3.one * 1.06f; };
                lm.iese = () => { m_Fisa?.Invoke(null, null); rt.localScale = Vector3.one; };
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
                lm.intra = () => { m_Fisa?.Invoke(s.nume, s.scurt); rt.localScale = Vector3.one * 1.06f; };
                lm.iese = () => { m_Fisa?.Invoke(null, null); rt.localScale = Vector3.one; };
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

        // what the small icons under a face say, in words
        static string Stari(Grupul.Membru mb)
        {
            var s = new List<string>();
            bool doi = mb.fisa.nume.Contains(" și ");   // Kaia și Ember
            if (mb.noptiFlamand == 1) s.Add(doi ? "Flămânzi: s-au culcat nemâncați" : "Flămând: s-a culcat nemâncat");
            else if (mb.noptiFlamand > 1) s.Add($"{(doi ? "Flămânzi" : "Flămând")} de {mb.noptiFlamand} nopți");
            if (mb.noptiRanaGrea > 0)
                s.Add($"Rană grea: −{Socoteala.RanaGreaPrecizie} precizie și nu {(doi ? "stau" : "stă")} de strajă. Trece "
                      + (mb.noptiRanaGrea > 1 ? $"cu Oblojirea, cu o noapte în pat sau după {mb.noptiRanaGrea} nopți." : "după încă o noapte."));
            if (mb.noptiSangerare > 0) s.Add("Sângerează");
            if (mb.noptiOtrava > 0) s.Add(doi ? "Otrăviți" : "Otrăvit");
            if (mb.obosit) s.Add($"{(doi ? "Obosiți" : "Obosit")}, {Sat.TreburiTabara.DeCeObosit(mb)}: −{Sat.TreburiTabara.ObositPrecizie} precizie");
            return s.Count == 0 ? "" : $"\n<color=#{ColorUtility.ToHtmlStringRGB(Rosu)}>{string.Join("\n", s)}</color>";
        }

        void Arata(Grupul.Membru mb)
        {
            if (mb == null || mb.fisa == null) return;
            string text = $"Viață {mb.viata}/{mb.ViataMax}" + (mb.ArmuraMax > 0 ? $" · Armură {mb.armura}/{mb.ArmuraMax}" : "") +
                          Stari(mb) + "\n<i>Un clic: în carte.</i>";
            m_Fisa?.Invoke(mb.fisa.nume, text);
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
            // few rations on the road: the count breathes in red (not in a village, before it matters); no wood for the
            // night there: red
            if (m_Ratii != null)
                m_Ratii.color = PeDrum && Grupul.ZileRatii <= 2 ? Color.Lerp(Pergament.Rosu, Pergament.Maro, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3f)) : Pergament.Maro;
            if (m_Lemne != null) m_Lemne.color = PeDrum && Grupul.Lemne < 1 ? Pergament.Rosu : Pergament.Maro;
        }

        void Actualizeaza()
        {
            var cer = CerulDeAcum();
            for (int i = 0; i < m_Fete.Length && i < m_Membri.Count; i++)
            {
                m_Fete[i].ArataMembru(m_Membri[i]);
                m_Fete[i].Cer(cer);
            }
            int zile = Grupul.ZileRatii;
            // (with none, in words: Georgia's old 0 reads as an "o", „o rații”)
            string cate = Grupul.Ratii == 0 ? "<size=86%>Nicio rație</size>" : Grupul.Ratii.ToString(), zileText = Grupul.Ratii == 0 ? "" : Sat.HartaSectorului.Unitatea(Grupul.Ratii, "rație", "rații") + (zile > 0 ? $" · {Sat.HartaSectorului.Cate(zile, "zi", "zile")}" : "");
            m_Ratii.text = $"{cate} <size=74%><color=#{Pergament.Hex(Pergament.MaroStins)}>{zileText}{(Sat.Ratia.CateSePot > 0 ? $" (+{Sat.Ratia.CateSePot} de făcut)" : "")}</color></size>".Replace("  ", " ").Replace("> (", ">(");
            m_Monede.text = $"{Grupul.Monede}";
            m_Lemne.text = $"{Grupul.Lemne}";
            Potriveste(m_Ratii);
            Potriveste(m_Monede);
            Potriveste(m_Lemne);
            // the wood, right after the coins
            var pm = (RectTransform)m_Monede.transform.parent;
            ((RectTransform)m_Lemne.transform.parent).anchoredPosition = pm.anchoredPosition + new Vector2(pm.sizeDelta.x + 6f, 0f);
        }
    }
}
