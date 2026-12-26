using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// The screen „Pregătirea”, on the battlefield itself, before the first round of a fight that does not take the group by
    /// surprise (decided by the author; its look, proposed by Claude, after Act 1's „Formația”). In place of the round's row,
    /// a board says what is to be done. On the ground the six places show, and beside each one how many of the chosen one's
    /// abilities work from there; in the panel, his abilities are lit by the place he stands on, or by the one under the
    /// mouse, and under them stand the group's book, where the active ones are chosen (<see cref="AbilitatiActive"/>), and
    /// „Începe lupta”; over the items, which wait too, who the foes are and what is known of each kind. A click on one of
    /// ours chooses him, a click on a place sends him there, or he is dragged; whoever stands there takes his place. Whoever
    /// only presses the button (or Enter) fights from the places proposed. The moves themselves: LuptaPeRunde.Asezarea.cs.
    /// </summary>
    public partial class InterfataLupta
    {
        /// <summary>The player wants him on that place; the player begins the fight (LuptaPeRunde listens).</summary>
        public Action<InLupta, int> laAsezare;
        public Action laIncepe;

        /// <summary>The small plate beside a place: how many of the chosen one's abilities work from there.</summary>
        class PlacaLoc
        {
            public RectTransform rt;
            public UnityEngine.UI.Image semn, chenar;
            public TextMeshProUGUI text;
        }

        const float k_PlacaL = 86f, k_PlacaH = 26f;
        static readonly string[] k_Coloane = { "FAȚĂ", "MIJLOC", "SPATE" };

        bool m_Aseaza;
        float m_AseazaDe;   // since when: not the Enter that was meant for what stood before it
        RectTransform m_Asezare, m_Asteapta;   // what it puts over the field; who waits for us, over the items
        readonly PlacaLoc[] m_Placi = new PlacaLoc[AsezareLupta.Locuri];
        readonly RectTransform[] m_NumeColoane = new RectTransform[3];
        readonly List<GameObject> m_ButoaneTura = new List<GameObject>(), m_ButoaneAsezare = new List<GameObject>();
        Abilitate m_AbilSubMouse;   // the ability whose card shows: the places it works from light up on the ground
        InLupta m_Tinut;            // pressed on, and dragged if the mouse goes far enough
        Vector2 m_TinutDe;
        int m_TinutLa;              // the last frame the mouse was listened to
        Medalion m_Tras;            // his face, at the mouse while he is dragged

        // ---------------------------------------------------------------- what the fight tells it

        /// <summary>The screen opens, with this one chosen.</summary>
        public void IncepeAsezarea(InLupta ales)
        {
            ConstruiesteAsezarea();
            m_Aseaza = true;
            m_AseazaDe = Time.unscaledTime;
            Runda = 0;
            CelLaRand(ales, false);
        }

        /// <summary>The places are chosen: the panel is the turn's again.</summary>
        public void GataAsezarea()
        {
            if (GrupulDeschis) DeschideGrupul(false);
            Lasa();
            m_Aseaza = false;
            m_LocSubMouse = -1;
            m_Goale.Clear();
            AscundeExplicatia();
            MouseLa(null);
        }

        // ---------------------------------------------------------------- building

        void ConstruiesteAsezarea()
        {
            m_Asezare = Ui.Nou("Pregatirea", m_Sus.transform);
            Ui.Umple(m_Asezare);
            m_Asezare.SetSiblingIndex(m_Bare.GetSiblingIndex() + 1);

            const float w = 672f, margine = 38f;
            var tabla = Pergament.Foaie("Tabla", m_Asezare, 2.2f);
            Ui.Pune(tabla.rectTransform, Vector2.up, Vector2.up, new Vector2(w, 118f), new Vector2(18f, -11f));
            Pergament.Scrie(tabla.transform, tema, "Titlu", "Pregătirea", 27f, Pergament.Maro, Pergament.Litera.Groasa, margine, 14f, w - 2f * margine, 36f, TextAlignmentOptions.MidlineLeft);
            string ceFaci = asezare.aliatiPusi.Count > 1 ? "Un clic pe un aliat, apoi pe locul nou, sau trage-l acolo." : "Un clic pe locul de unde vrei să lupți.";
            Pergament.Incape(Pergament.Scrie(tabla.transform, tema, "Ce faci", ceFaci, 18f, Pergament.Maro, Pergament.Litera.Dreapta, margine, 47f, w - 2f * margine, 28f, TextAlignmentOptions.MidlineLeft), 14f, true);
            Pergament.Incape(Pergament.Scrie(tabla.transform, tema, "Ce arata", "Lângă fiecare loc: câte dintre abilitățile lui merg de acolo.", 18f, Pergament.Maro, Pergament.Litera.Dreapta, margine, 73f, w - 2f * margine, 28f, TextAlignmentOptions.MidlineLeft), 14f, true);

            for (int col = 0; col < 3; col++)
            {
                var t = Ui.Umbra(Ui.Text(k_Coloane[col], m_Asezare, k_Coloane[col], 15f, Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 1f);
                t.textWrappingMode = TextWrappingModes.NoWrap;
                m_NumeColoane[col] = t.rectTransform;
            }
            for (int loc = 0; loc < AsezareLupta.Locuri; loc++) m_Placi[loc] = Placa(loc);

            ButonAsezare("Abilități", "C", 18f, 196f, () => DeschideGrupul(!GrupulDeschis));
            ButonAsezare("Începe lupta", "Enter", 226f, 214f, () => laIncepe?.Invoke());
            CineAsteapta();
        }

        PlacaLoc Placa(int loc)
        {
            var p = new PlacaLoc { rt = Hartie("Locul " + (loc + 1), m_Asezare, new Rect(0.12f, 0.45f, 0.3f, 0.07f)) };
            p.rt.sizeDelta = new Vector2(k_PlacaL, k_PlacaH);
            p.semn = Ui.Imagine("Semn", p.rt, null);
            p.semn.raycastTarget = false;
            Ui.Pune(p.semn.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(17f, 17f), new Vector2(6f, 0f));
            p.text = Ui.Cerneala(Ui.Text("Text", p.rt, "", 15f, Pergament.Maro, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema.font)), 0.06f);
            p.text.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(p.text.rectTransform, 5f, 1f);
            p.chenar = Pergament.Chenar(p.rt, Auriu, 2f);
            p.rt.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            var m = LaMouse.Pe(p.rt.gameObject);   // (that the mouse is over it: MouseulAsezarii)
            m.clic = () => laAsezare?.Invoke(m_Curent, loc);
            m.poate = () => loc != m_Curent.loc;
            return p;
        }

        /// <summary>One of its two buttons, where the turn's three stand in the fight, with the key that does the same.</summary>
        void ButonAsezare(string text, string tasta, float x, float latime, Action clic)
        {
            var b = Benzi.Buton(Benzi.Fel.Fapta, m_Abilitati.transform, tema, text, clic, litera: 18f, literaMin: 13f, multiplicator: Benzi.MultiplicatorMic * 1.1f, margine: 24f, nume: text);
            Ui.Pune(b.rt, Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(latime, 48f), new Vector2(x + latime * 0.5f, 53f));
            var t = Ui.Imagine("Tasta", b.rt, m_Forme.rotunjit, new Color(0.08f, 0.06f, 0.05f, 0.95f));
            t.type = UnityEngine.UI.Image.Type.Sliced;
            t.pixelsPerUnitMultiplier = 3.4f;
            t.raycastTarget = false;
            var tx = Ui.Text("Text", t.rectTransform, tasta, 14f, Crem, TextAlignmentOptions.Center, FonturiActul1.Georgia(tema.font));
            tx.textWrappingMode = TextWrappingModes.NoWrap;
            Ui.Umple(tx.rectTransform);
            Ui.Pune(t.rectTransform, Vector2.one, new Vector2(1f, 0.5f), new Vector2(tx.GetPreferredValues(tasta).x + 14f, 20f), new Vector2(-14f, -2f));
            m_ButoaneAsezare.Add(b.gameObject);
        }

        /// <summary>Who waits for us: a row for each kind of foe on the field, with how many they are and the rule they fight by
        /// (the one on their cards: <see cref="FisaLuptator.regula"/>); with too many kinds for it, its first sentence, or the
        /// name alone: never smaller letters.</summary>
        void CineAsteapta()
        {
            const float w = 440f, h = 226f, sus = 30f, jos = 6f;
            m_Asteapta = Hartie("Cine te asteapta", m_Panou, new Rect(0.12f, 0.2f, 0.76f, 0.5f));
            m_Asteapta.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;   // the items are under it
            Ui.Pune(m_Asteapta, Vector2.zero, Vector2.zero, new Vector2(w, h), new Vector2(1305f, 27f));
            Pergament.Scrie(m_Asteapta, tema, "Titlu", "Cine te așteaptă" + (LuptaPeRunde.Valuri != null && LuptaPeRunde.Valuri.urmeaza.Count > 0 ? $": valul 1 din {1 + LuptaPeRunde.Valuri.urmeaza.Count}" : ""), 17f, Pergament.MaroStins, Pergament.Litera.Inclinata, 12f, 6f, w - 24f, 24f, TextAlignmentOptions.Center);
            var feluri = asezare.inamiciPusi.Where(l => l.fisa != null).OrderBy(l => l.loc).GroupBy(l => l.fisa.nume).ToList();
            float rand = Mathf.Min(120f, (h - sus - jos) / Mathf.Max(1, feluri.Count)), d = Mathf.Min(46f, rand - 10f);
            float litera = feluri.Count < 4 ? 18f : 16f;
            for (int i = 0; i < feluri.Count; i++)
            {
                var l = feluri[i].First();
                float y = (sus + h - jos + (2 * i + 1 - feluri.Count) * rand) * 0.5f;   // the rows, in the middle of what is left under the title
                var m = Medalion.Creeaza(m_Asteapta, tema, m_Forme, k_DFata, false, false);
                SetRaycast(m.gameObject, false);
                m.Arata(l);
                var numarul = m.transform.Find("Disc");
                if (numarul != null) numarul.gameObject.SetActive(false);   // the kind, not that one of them
                CerPe(m);
                m.PuneRama(tema.inelRosu, 0.84f);
                Ui.Pune((RectTransform)m.transform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(k_DFata, k_DFata), new Vector2(40f, -y));
                m.transform.localScale = Vector3.one * (d / k_DFata);
                int cati = feluri[i].Count();
                string cine = $"<b>{l.fisa.nume}{(cati > 1 ? " ×" + cati : "")}.</b> ", ce = !string.IsNullOrEmpty(l.fisa.regula) ? l.fisa.regula : l.fisa.descriere ?? "";
                const float lat = w - 74f - 14f, minim = 14f;
                var t = Pergament.Scrie(m_Asteapta, tema, "Fel", cine, minim, Pergament.Maro, Pergament.Litera.Dreapta, 74f, y - rand * 0.5f + 2f, lat, rand - 4f, TextAlignmentOptions.MidlineLeft);
                string prima = ce.Substring(0, ce.IndexOf('.') + 1);
                foreach (var s in feluri.Count > 1 ? new[] { prima, "" } : new[] { ce, prima, "" })   // (the whole rule is on his own card, under the mouse)
                {
                    t.text = cine + Ui.Legat(s);
                    if (t.GetPreferredValues(t.text, lat, 0f).y <= rand - 4f) break;
                }
                t.fontSize = litera;
                Pergament.Incape(t, minim);
            }
        }

        static Sprite s_Bifa, s_Cruce;

        /// <summary>How near a point is to a stroke from a to b, as a sharp edge (1 on it, 0 past its width).</summary>
        static float PeTrasatura(float x, float y, float ax, float ay, float bx, float by, float gros)
        {
            float dx = bx - ax, dy = by - ay, u = Mathf.Clamp01(((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy));
            float px = x - ax - u * dx, py = y - ay - u * dy;
            return Mathf.Clamp01((gros - Mathf.Sqrt(px * px + py * py)) * 14f);
        }

        /// <summary>A tick and a cross, white (tinted by the image).</summary>
        static Sprite Bifa => s_Bifa != null ? s_Bifa : s_Bifa = Desen("Bifa", 48, (x, y) =>
            new Color(1f, 1f, 1f, Mathf.Max(PeTrasatura(x, y, -0.72f, -0.02f, -0.22f, -0.58f, 0.2f), PeTrasatura(x, y, -0.22f, -0.58f, 0.7f, 0.62f, 0.2f))));

        static Sprite Cruce => s_Cruce != null ? s_Cruce : s_Cruce = Desen("Cruce", 48, (x, y) =>
            new Color(1f, 1f, 1f, Mathf.Max(PeTrasatura(x, y, -0.55f, -0.55f, 0.55f, 0.55f, 0.19f), PeTrasatura(x, y, -0.55f, 0.55f, 0.55f, -0.55f, 0.19f))));

        // ---------------------------------------------------------------- from the fighters as they are now

        /// <summary>Whether an ability can be used: in the fight, now; while the places are chosen, from the place under the
        /// mouse, or else from his own.</summary>
        bool Merge(InLupta c, Abilitate a) => m_Aseaza ? a.dinLocuri[LoculVazut] : poateFolosi == null || poateFolosi(c, a);

        int LoculVazut => m_LocSubMouse >= 0 ? m_LocSubMouse : m_Curent.loc;

        /// <summary>What the line over the buttons says: how many of his abilities work from there ("De aici merg toate.").</summary>
        string CateMerg()
        {
            int n = ReguliLupta.Cate(m_Curent.active, LoculVazut), din = m_Curent.active.Count;
            var (linie, col) = AsezareLupta.Loc(LoculVazut);
            string de = LoculVazut == m_Curent.loc ? "De aici"
                      : $"{(col == 0 ? "Din față" : col == 1 ? "De la mijloc" : "Din spate")}, {(linie == 0 ? "jos" : "sus")},";
            return n == 0 ? $"{de} nu merge niciuna." : n == din ? $"{de} {(n == 1 ? "merge" : "merg toate")}." : n == 1 ? $"{de} merge una din {din}." : $"{de} merg {n} din {din}.";
        }

        void ActualizeazaAsezarea()
        {
            // (only what is otherwise: when the panel goes away with the mouse on one of its buttons, as at the end of a fight, the
            // button asks for this while it is itself being switched off, and Unity takes that for an error)
            static void Arata(GameObject g, bool da) { if (g.activeSelf != da) g.SetActive(da); }
            Arata(m_Rand.gameObject, !m_Aseaza);
            foreach (var b in m_ButoaneTura) Arata(b, !m_Aseaza);
            foreach (var b in m_ButoaneAsezare) Arata(b, m_Aseaza);
            if (m_Asezare == null) return;
            Arata(m_Asezare.gameObject, m_Aseaza);
            Arata(m_GrupIco.gameObject, !m_Aseaza);   // its button is beside „Începe lupta”
            Arata(m_Asteapta.gameObject, m_Aseaza);
            if (!m_Aseaza) return;
            m_Goale.Clear();
            for (int loc = 0; loc < AsezareLupta.Locuri; loc++)
            {
                if (!asezare.aliatiPusi.Exists(l => l.loc == loc)) m_Goale.Add(loc);
                int n = ReguliLupta.Cate(m_Curent.active, loc), din = m_Curent.active.Count;
                var p = m_Placi[loc];
                p.text.text = $"{n} din {din}";
                p.text.color = n == 0 ? Pergament.Rosu : n == din ? Pergament.Verde : Pergament.Maro;
                p.semn.enabled = n == 0 || n == din;
                p.semn.sprite = n == 0 ? Cruce : Bifa;
                p.semn.color = p.text.color;
                p.text.rectTransform.offsetMin = new Vector2(p.semn.enabled ? 24f : 5f, 1f);
                p.chenar.enabled = loc == m_Curent.loc || loc == m_LocSubMouse;
            }
        }

        /// <summary>How strongly the ring of a place shows: the one under the mouse whole, a free one well, one where somebody
        /// stands faintly; with the mouse on an ability, those it works from.</summary>
        float TariaLocului(int loc) =>
            m_AbilSubMouse != null ? m_AbilSubMouse.dinLocuri[loc] ? 1f : 0.12f
            : loc == m_LocSubMouse ? 1f : m_Goale.Contains(loc) ? 0.75f : 0.3f;

        /// <summary>In the fight, with the mouse on an ability that does not work from where he stands: whether it works from
        /// there (that place lights up on the ground).</summary>
        bool MergeDinLocul(int loc) => m_AbilSubMouse != null && m_Curent != null && m_Curent.loc >= 0
                                        && m_AbilSubMouse.dinLocuri[loc] && !m_AbilSubMouse.dinLocuri[m_Curent.loc];

        /// <summary>The plates and the columns' names beside the places, as the camera turns.</summary>
        void PuneAsezarea()
        {
            if (m_TinutLa != Time.frameCount) Lasa();   // the mouse was not listened to in this frame: something covers the screen
            var cam = Camera.main;
            if (cam == null) return;
            var mijloc = new Vector2(0.5f, 0.5f);
            for (int loc = 0; loc < AsezareLupta.Locuri; loc++)
            {
                var c = asezare.Locul(true, loc);
                var p = EcranLaCanvas(cam.WorldToScreenPoint(Vazut(new Vector3(c.x + k_InelGol * 0.5f, c.y + 0.05f, 0f)))) + new Vector2(k_PlacaL * 0.5f + 3f, 14f);
                Ui.Pune(m_Placi[loc].rt, mijloc, mijloc, m_Placi[loc].rt.sizeDelta, p);
            }
            for (int col = 0; col < 3; col++)
                Ui.Pune(m_NumeColoane[col], mijloc, mijloc, new Vector2(90f, 22f), (m_Placi[col * 2].rt.anchoredPosition + m_Placi[col * 2 + 1].rt.anchoredPosition) * 0.5f);
        }

        // ---------------------------------------------------------------- the mouse

        void PesteLoc(int loc)
        {
            if (loc >= 0 && loc == m_Curent.loc) loc = -1;   // his own place: nothing to be done there
            if (loc == m_LocSubMouse) return;
            m_LocSubMouse = loc;
            Actualizeaza();
        }

        void AlegeOmul(InLupta l)
        {
            if (l == null || !l.aliat || l == m_Curent) return;
            m_Curent = l;
            m_Selectat = null;
            m_LocSubMouse = -1;
            Actualizeaza();
        }

        /// <summary>The place whose plate is at a point of the screen, or -1.</summary>
        int PlacaLa(Vector2 ecran) => Array.FindIndex(m_Placi, p => RectTransformUtility.RectangleContainsScreenPoint(p.rt, ecran, m_CamUi));

        /// <summary>The place meant by a point of the screen while somebody is dragged: the one whose plate is there, that of
        /// the one who stands there, or the free one; -1 over a foe. Over himself, once he was carried some way, the free place
        /// behind him: his own legs hide its ring (from the high line, the ring of the low one is in full sight).</summary>
        int LocLa(Vector2 ecran)
        {
            int placa = PlacaLa(ecran);
            if (placa >= 0) return placa;
            var l = LuptatorLa(ecran);
            if (l != null && l == m_Tinut && AsezareLupta.Loc(l.loc).linie == 0 && m_Goale.Contains(l.loc + 1)
                && (ecran - m_TinutDe).magnitude > Screen.height * 0.04f) return l.loc + 1;
            return l == null ? LocGolLa(ecran) : l.aliat ? l.loc : -1;
        }

        /// <summary>Whoever is held is let go, where he was.</summary>
        void Lasa()
        {
            m_Tinut = null;
            if (m_Tras != null) m_Tras.gameObject.SetActive(false);
        }

        void MouseulAsezarii(Mouse mouse, bool pesteUi)
        {
            m_TinutLa = Time.frameCount;
            var tast = Keyboard.current;
            if (tast != null && (tast.enterKey.wasPressedThisFrame || tast.numpadEnterKey.wasPressedThisFrame) && Time.unscaledTime > m_AseazaDe + 0.3f)
            {
                laIncepe?.Invoke();
                return;
            }
            Vector2 ecran = mouse.position.ReadValue();
            bool tras = m_Tras != null && m_Tras.gameObject.activeSelf;
            if (m_Tinut != null && !tras && mouse.leftButton.isPressed && (ecran - m_TinutDe).magnitude > Screen.height * 0.015f)
            {
                if (m_Tras == null)
                {
                    m_Tras = Medalion.Creeaza(m_Canvas, tema, m_Forme, k_DFata, false, false);
                    m_Tras.name = "Tras";
                    SetRaycast(m_Tras.gameObject, false);
                }
                m_Tras.Arata(m_Tinut);
                CerPe(m_Tras);
                m_Tras.gameObject.SetActive(true);
                m_Tras.transform.SetAsLastSibling();
                tras = true;
            }
            if (tras)
            {
                CursorJoc.Aprinde();
                Ui.Pune((RectTransform)m_Tras.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_DFata, k_DFata), EcranLaCanvas(ecran) + new Vector2(0f, 26f));
                int spre = LocLa(ecran);
                PesteLoc(spre);
                var cel = asezare.aliatiPusi.Find(x => x.loc == spre);   // who would change places with him
                if (cel != m_SubMouse) MouseLa(cel);
                if (mouse.leftButton.isPressed) return;
                if (spre >= 0 && spre != m_Tinut.loc) laAsezare?.Invoke(m_Tinut, spre);
                Lasa();
                PesteLoc(-1);
                return;
            }
            if (!mouse.leftButton.isPressed) m_Tinut = null;
            if (pesteUi)
            {
                PesteLoc(PlacaLa(ecran));   // over the panel, the place the mouse was on a moment ago goes out
                if (m_SubMouse != null && !m_MouseDinUi) MouseLa(null);
                return;
            }
            var l = LuptatorLa(ecran);
            PesteLoc(l == null ? LocGolLa(ecran) : -1);
            if (l != m_SubMouse) MouseLa(l);
            if (m_SubMouse != null) PuneCarteaLuptatorului(m_SubMouse);
            if (m_LocSubMouse >= 0 || l != null && l.aliat) CursorJoc.Aprinde();   // chosen, or dragged from there
            if (!mouse.leftButton.wasPressedThisFrame) return;
            if (l != null && l.aliat)
            {
                AlegeOmul(l);
                m_Tinut = l;
                m_TinutDe = ecran;
            }
            else if (m_LocSubMouse >= 0) laAsezare?.Invoke(m_Curent, m_LocSubMouse);
        }
    }
}
