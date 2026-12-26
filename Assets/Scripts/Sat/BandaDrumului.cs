using System;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road's band (accepted by the author, 23 December 2026; the study's A1 and A6): while the group walks, at the
    /// bottom of the screen, the same on the sector's map and on the road seen up close. How far it is to the camp and to
    /// the end, the way by its days with the group on it (<see cref="BandaZilelor"/>), the other view of the road, the
    /// pause (Space), the pace (2) and the stop (<see cref="Oprirea"/>). It gives its place to an event, to the camp and to
    /// a place's sheet. The title at the top is written here too: where to, which day, through what land.
    /// </summary>
    public class BandaDrumului : MonoBehaviour
    {
        /// <summary>Its size and how far it stands from the screen's edges (in the canvas's units).</summary>
        public const float Lat = 1560f, Inalt = 92f, Margine = 24f, Jos = 22f;
        const float k_XZile = 574f, k_LatZile = 548f, k_InaltZile = 26f;

        InterfataSat m_Ui;
        CanvasGroup m_Grup;
        TextMeshProUGUI m_Popas, m_Capat;
        BandaZilelor m_Zile;
        Image m_SemnPauza, m_Lumina2, m_LuminaPauza;
        Func<bool> m_Ascunsa;
        bool m_PeHarta;
        HartaSectorului.Plan m_Plan;
        float m_Suma;
        int m_Ocupat = -1;   // the last frame in which something else had the keys

        /// <summary>It is on the screen now.</summary>
        public bool Arata { get; private set; }

        /// <param name="peHarta">On the sector's map (else on the road seen up close).</param>
        /// <param name="vedere">The button at its left: the other view.</param>
        /// <param name="ascunsa">Something of the same view has its place (a sheet, an event, the camp).</param>
        public static BandaDrumului Creeaza(InterfataSat ui, RectTransform parinte, bool peHarta, Action vedere, Action opreste, Func<bool> ascunsa)
        {
            var f = Pergament.Foaie("Banda drumului", parinte, 2f);
            var rt = f.rectTransform;
            Ui.Pune(rt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(Lat, Inalt), new Vector2(0f, Jos));   // in the middle, as the title over it
            var b = rt.gameObject.AddComponent<BandaDrumului>();
            b.m_Ui = ui;
            b.m_PeHarta = peHarta;
            b.m_Ascunsa = ascunsa;
            b.m_Grup = rt.gameObject.AddComponent<CanvasGroup>();
            b.m_Grup.alpha = 0f;
            b.m_Grup.blocksRaycasts = false;
            LaMouse.Pe(rt.gameObject);   // a click on it is not one on the map
            b.Construieste(rt, ui.tema, vedere, opreste);
            return b;
        }

        void Construieste(RectTransform rt, TemaInterfata tema, Action vedere, Action opreste)
        {
            // the other view of the road, on the wooden plaque of the ways back
            var v = Benzi.Buton(Benzi.Fel.Inchide, rt, tema, m_PeHarta ? "De aproape" : "Pe hartă", vedere, litera: 20f, literaMin: 15f, margine: 22f, nume: "Vederea drumului");
            Ui.Pune(v.rt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(196f, 52f), new Vector2(22f, 0f));
            Fisa(v.mouse, m_PeHarta ? "Drumul de aproape" : "Harta sectorului", m_PeHarta ? "Vezi grupul mergând. Drumul nu se oprește." : "Înapoi pe hartă. Drumul nu se oprește.");

            m_Popas = Pergament.Scrie(rt, tema, "Pana la popas", "", 18f, Pergament.Maro, Pergament.Litera.Dreapta, 238f, 19f, k_XZile - 238f - 22f, 26f, TextAlignmentOptions.MidlineLeft);
            m_Capat = Pergament.Scrie(rt, tema, "Pana acolo", "", 18f, Pergament.Maro, Pergament.Litera.Dreapta, 238f, 46f, k_XZile - 238f - 22f, 26f, TextAlignmentOptions.MidlineLeft);
            Pergament.Incape(m_Popas, 14f, true);
            Pergament.Incape(m_Capat, 14f, true);

            m_Zile = BandaZilelor.Creeaza(rt, tema);
            Ui.Pune(m_Zile.Rt, Vector2.up, Vector2.up, new Vector2(k_LatZile, k_InaltZile), new Vector2(k_XZile, -44f));

            // the pause and the pace on Act 1's square buttons, each with its key under it; the stop on the leather
            var p = Patrat(rt, "Pauza", 1166f, "Spațiu", () => Pasul.Pauza = !Pasul.Pauza, out m_LuminaPauza);
            m_SemnPauza = Ui.Imagine("Semn", p, Pictograme.Pauza, FonturiActul1.Crem);
            m_SemnPauza.raycastTarget = false;
            Ui.Pune(m_SemnPauza.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(20f, 20f), Vector2.zero);
            Fisa(LaMouse.Pe(p.gameObject), "Pauză", m_PeHarta ? "Grupul stă pe loc. Cât stă, poți alege pe hartă altă țintă." : "Grupul stă pe loc, iar ceasul la fel.");
            var r = Patrat(rt, "Repede", 1236f, "2", () => Pasul.Repede = !Pasul.Repede, out m_Lumina2);
            var x2 = Ui.Text("Semn", r, "×2", 21f, FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font));
            x2.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(x2.rectTransform);
            Fisa(LaMouse.Pe(r.gameObject), "De două ori mai repede", "Orele drumului trec de două ori mai repede.");
            var o = Benzi.Buton(Benzi.Fel.Fapta, rt, tema, "Oprește", opreste, litera: 21f, literaMin: 15f, nume: "Opreste");
            Ui.Pune(o.rt, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(214f, 52f), new Vector2(-24f, 0f));
            Fisa(o.mouse, "Oprește", "Tabără aici, înapoi de unde ai plecat sau alt drum.");
        }

        // Act 1's square button of the screen (ui_hud_buton), with the key that does the same written under it
        static RectTransform Patrat(RectTransform rt, string nume, float x, string tasta, Action clic, out Image lumina)
        {
            const float lat = 46f;
            var im = Ui.Imagine(nume, rt, FonturiActul1.Piesa("ui_hud_buton"));
            Ui.Pune(im.rectTransform, Vector2.up, Vector2.up, new Vector2(lat, lat), new Vector2(x, -8f));
            var sub = Ui.Imagine("Sub mouse", im.rectTransform, FonturiActul1.Piesa("ui_hud_buton_hover"));
            sub.raycastTarget = false;
            Ui.Umple(sub.rectTransform, -4f, -4f);   // (the glowing picture has a margin round the button)
            sub.enabled = false;
            lumina = Ui.Imagine("Aprins", im.rectTransform, Pergament.Forme.chenar, new Color(1f, 0.82f, 0.36f));
            lumina.type = Image.Type.Sliced;
            lumina.pixelsPerUnitMultiplier = 1.7f;   // a square's round corners, not a circle's
            lumina.raycastTarget = false;
            Ui.Umple(lumina.rectTransform, -1f, -1f);
            lumina.enabled = false;
            var lm = LaMouse.Buton(im.gameObject, 1.04f);
            lm.intra += () => sub.enabled = true;
            lm.iese += () => sub.enabled = false;
            lm.clic += clic;
            // (between the button and the sheet's gold line)
            var t = Ui.Cerneala(Ui.Text("Tasta", rt, tasta, 14f, Pergament.MaroStins, TextAlignmentOptions.Center, FonturiActul1.GeorgiaItalic(null)));
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Pune(t.rectTransform, Vector2.up, new Vector2(0.5f, 1f), new Vector2(70f, 18f), new Vector2(x + lat / 2f, -54f));
            return im.rectTransform;
        }

        void Fisa(LaMouse lm, string titlu, string text)
        {
            if (lm == null) return;
            lm.intra += () => m_Ui.Fisa(titlu, text, (RectTransform)transform);   // (over the band, not on its words)
            lm.iese += () => m_Ui.Fisa(null, null);
        }

        void Update()
        {
            bool peDrum = Calatoria.Activa && !Calatoria.Ajuns && !m_Ui.HudAscuns && !TaberaNoptii.Deschisa;
            Arata = peDrum && !Calatoria.LaTabara && !m_Ascunsa() && !PanouEveniment.Deschis;
            m_Grup.alpha = Mathf.MoveTowards(m_Grup.alpha, Arata ? 1f : 0f, Time.unscaledDeltaTime / 0.2f);
            m_Grup.blocksRaycasts = Arata;
            if (!Arata || InterfataSat.FereastraDeschisa) m_Ocupat = Time.frameCount;
            if (peDrum) Titlul();   // (under an event too, one may come at the day's first step; and while a camp asked for waits for the dusk)
            if (!Arata) return;
            Scrie();
            // (a key that has just closed something else is not one of these too)
            var k = Keyboard.current;
            if (k == null || Time.frameCount <= m_Ocupat + 1) return;
            if (k.spaceKey.wasPressedThisFrame) Pasul.Pauza = !Pasul.Pauza;
            if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) Pasul.Repede = !Pasul.Repede;
        }

        void Scrie()
        {
            var p = Calatoria.Plan;
            float suma = p.oreMers + p.popasuri.Count * 1000f;
            foreach (var o in p.popasuri) suma += o;
            if (p != m_Plan || !Mathf.Approximately(suma, m_Suma))   // another way, or its camps moved
            {
                m_Plan = p;
                m_Suma = suma;
                m_Zile.Arata(p, k_LatZile / p.oreMers, k_InaltZile, 28f, p.fel == "pod" ? p.oreMers : -1f);
            }
            m_Zile.Mers(Calatoria.Mers);
            m_Zile.Vazute(HartaSectorului.CeSeStie(m_Ui.tema), m_Ui);

            var mz = TimpSat.Momentul;
            float acum = mz != null ? mz.OraTotala : p.pornire;
            bool popas = Calatoria.Popas < p.popasuri.Count;
            string sosire = $"Ajungi: <b>{Oprirea.Cand(p.sosire, acum)}</b>";
            Pune(m_Popas, Pasul.Pauza ? (m_PeHarta ? "Grupul stă. Un clic pe un loc: alt drum." : "Grupul stă pe loc.")
                : popas ? $"Până la popas: <b>{Sferturi(p.popasuri[Calatoria.Popas] - Calatoria.Mers)}</b>" : $"Până acolo: <b>{Sferturi(p.oreMers - Calatoria.Mers)}</b>");
            Pune(m_Capat, popas ? $"Până acolo: <b>{HartaSectorului.Durata(Mathf.Max(0.1f, p.sosire - acum))}</b>" : sosire);

            m_SemnPauza.sprite = Pasul.Pauza ? Pictograme.Mers : Pictograme.Pauza;
            m_LuminaPauza.enabled = Pasul.Pauza;
            m_Lumina2.enabled = Pasul.Repede;
        }

        // the title: where to, which day of how many, through what land
        void Titlul()
        {
            var p = Calatoria.Plan;
            string ziua = p.popasuri.Count == 0 ? BandaZilelor.Numele(Calatoria.Teren) : $"ziua {Calatoria.Popas + 1} din {p.popasuri.Count + 1} · {BandaZilelor.Numele(Calatoria.Teren)}";
            TitluDrum.Arata(m_Ui, $"Spre {p.spre.FaraArticol}", (Pasul.Pauza ? "pauză · " : Calatoria.Mars ? "pe întuneric · " : "") + ziua);
        }

        static void Pune(TextMeshProUGUI t, string s)
        {
            if (t.text != s) t.text = s;
        }

        /// <summary>Hours of walking in quarters, as one says them: "4 ore și un sfert", "o oră și jumătate", "trei sferturi
        /// de oră".</summary>
        public static string Sferturi(float ore)
        {
            int s = Mathf.Max(1, Mathf.RoundToInt(ore * 4f)), h = s / 4;
            s %= 4;
            string rest = s == 1 ? "un sfert" : s == 2 ? "jumătate" : "trei sferturi";
            if (h == 0) return s == 2 ? "o jumătate de oră" : rest + " de oră";
            string intregi = h == 1 ? "o oră" : HartaSectorului.Cate(h, "oră", "ore");
            return s == 0 ? intregi : $"{intregi} și {rest}";
        }
    }
}
