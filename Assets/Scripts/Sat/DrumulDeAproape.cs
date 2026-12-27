using System.Collections;
using System.Collections.Generic;
using FangsHonor.Camere;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using FangsHonor.Test;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road seen up close (jocul_nou.md, decided by the author): a click on the marker while the group walks on the
    /// sector's map opens the group seen from the side, walking, with the background of the land it goes through. The
    /// road's scene (Test_PadureDrum, …) gets this on loading, while a walk is under way (Calatoria): the interface of
    /// layout A (the group, the provisions, the dial, the buttons, the convoy), the way's name at the top and "Înapoi" to
    /// the map, and in the corner under the buttons the small map, with the time flowing and the marker walking on it
    /// (decided by the author); the group talks as it goes. The walk goes on here, slower than on the map: at dusk
    /// the group stops and camps, the night passes, and at dawn it walks again. When the land changes, the road
    /// changes with it, through the painted passage between the two; when the group gets there, back to the map.
    /// </summary>
    public partial class DrumulDeAproape : MonoBehaviour
    {
        [Tooltip("Câte secunde ține aici o oră de mers.")]
        public float secundePeOra = 4f;

        [Tooltip("Câte secunde ține aici o noapte în tabără.")]
        public float secundeNoapte = 5f;

        TemaInterfata m_Tema;
        InterfataSat m_Ui;
        ReplicileGrupului m_Replici;
        readonly List<TestMers> m_Grup = new List<TestMers>();
        string m_Teren;
        Image m_Negru;
        bool m_Pleaca;

        // the small map
        RectTransform m_Mica, m_Fereastra, m_Marcaj, m_TintaMica;
        RawImage m_Zi, m_Noapte;
        readonly List<Image> m_Puncte = new List<Image>();
        readonly List<RectTransform> m_Corturi = new List<RectTransform>();
        const float k_Latime = 276f, k_Inaltime = 155f, k_Vede = 600f;   // the window, and how many of the map's pixels it shows across

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Leaga()
        {
            SceneManager.sceneLoaded -= LaIncarcare;
            SceneManager.sceneLoaded += LaIncarcare;
        }

        // a road's scene, loaded while the group walks: this takes it over (before its own Start)
        static void LaIncarcare(Scene s, LoadSceneMode m)
        {
            if (!Calatoria.Activa || FindAnyObjectByType<SatNavigare>() != null || FindAnyObjectByType<DrumulDeAproape>() != null) return;
            var mers = FindObjectsByType<TestMers>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (mers.Length == 0) return;
            var go = new GameObject("Drumul de aproape");
            go.SetActive(false);
            var d = go.AddComponent<DrumulDeAproape>();
            d.Aseaza(mers);
            d.Inainteaza(s.name);
            // the road's own dial at the top middle gives way to the interface of layout A
            var ceas = FindAnyObjectByType<CeasPeEcran>();
            if (ceas != null)
            {
                d.m_Tema = ceas.tema;
                ceas.enabled = false;
            }
            d.m_Teren = Calatoria.Teren;
            go.SetActive(true);
        }

        // The road's scene has everyone who can walk on it (under "Grup", in FundalBuilder's order: Vale, Elian, Finn,
        // Roderick, Bram). Those not in the group are switched off; the others take the scene's places in the group's
        // order, so nobody leaves a gap, and the group's middle stays at the same place on the screen, however many
        // they are. The camera starts where the scene has it, so the land's layers stay as they are.
        void Aseaza(TestMers[] toti)
        {
            System.Array.Sort(toti, (a, b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
            toti = Incaleca(toti);   // (with both animals: in the saddle, DrumulDeAproape.Calare.cs)
            foreach (var mb in Grupul.Membri)
            {
                var t = System.Array.Find(toti, x => AlLui(x, mb));
                if (t != null) m_Grup.Add(t);
            }
            if (m_Grup.Count == 0) m_Grup.AddRange(toti);
            var locuri = System.Array.ConvertAll(toti, x => x.transform.position);
            var ordine = System.Array.ConvertAll(toti, x => x.GetComponent<SortingGroup>().sortingOrder);
            float muta = Mijloc(locuri, toti.Length) - Mijloc(locuri, m_Grup.Count);
            foreach (var t in toti)
                if (!m_Grup.Contains(t)) t.gameObject.SetActive(false);
            for (int i = 0; i < m_Grup.Count; i++)
            {
                m_Grup[i].transform.position = locuri[i] + new Vector3(muta, 0f, 0f);
                m_Grup[i].transform.localScale *= 1f - 0.025f * locuri[i].y;   // further back on the road, a little smaller
                m_Grup[i].GetComponent<SortingGroup>().sortingOrder = ordine[i];
            }
            var cam = FindAnyObjectByType<CameraUrmarire>();
            if (cam != null)
            {
                cam.tinta = m_Grup[0].transform;
                cam.decalaj.x = cam.transform.position.x - m_Grup[0].transform.position.x;
            }
            gameObject.AddComponent<UmbreleGrupului>().Pune(m_Grup);
        }

        // the middle of the first n places, from the one in front to the last
        static float Mijloc(Vector3[] locuri, int n)
        {
            float a = locuri[0].x, b = a;
            for (int i = 1; i < n; i++)
            {
                a = Mathf.Min(a, locuri[i].x);
                b = Mathf.Max(b, locuri[i].x);
            }
            return (a + b) / 2f;
        }

        // is this walker (Vale 1, Elian_Drum 2, ...) that member: by his name's first word that isn't "Fratele"
        static bool AlLui(TestMers t, Grupul.Membru mb)
        {
            if (t == null || mb?.fisa == null) return false;
            foreach (var cuv in mb.fisa.nume.Split(' '))
                if (cuv != "Fratele" && cuv.Length > 2) return t.name.StartsWith(cuv);
            return false;
        }

        void Awake()
        {
            if (m_Tema == null) return;
            // the group walks on as long as the way lasts
            foreach (var t in m_Grup)
            {
                t.durataMers = 1e7f;
                t.pauzaInainte = 0f;
            }
            var ui = new GameObject("Interfata drumului");
            ui.SetActive(false);
            ui.transform.SetParent(transform, false);
            m_Ui = ui.AddComponent<InterfataSat>();
            m_Ui.tema = m_Tema;
            ui.SetActive(true);
            var p = Calatoria.Plan;
            m_Ui.Titlu(p != null ? $"Spre {p.spre.FaraArticol}" : "Pe drum", false);   // (the way back to the map is on the band)
            m_Ui.inapoi = Inapoi;
            var forme = new Forme();
            m_Replici = ReplicileGrupului.Creeaza(m_Ui.Panza, m_Tema, forme, new Vector2(36f, BandaDrumului.Jos + BandaDrumului.Inalt + 10f));
            m_Replici.undeCapul = UndeCapul;   // a comic bubble over the one who speaks (asked by the author)
            HartaMica(forme);
            BandaDrumului.Creeaza(m_Ui, m_Ui.Panza, false, Inapoi, () => StartCoroutine(CeFacem()), () => m_Ocupat || m_Pleaca);
            m_Forme = forme;
            // the black that fades in and out at the changes of scene
            m_Negru = Ui.Imagine("Negru", m_Ui.Panza, null, Color.black);
            Ui.Umple(m_Negru.rectTransform, -10f, -10f);
            m_Negru.raycastTarget = false;
            StartCoroutine(Intra());
            StartCoroutine(Mergi());
        }

        IEnumerator Intra()
        {
            for (float a = 1f; a > 0f; a -= Time.deltaTime / 0.5f)
            {
                m_Negru.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }
            m_Negru.color = Color.clear;
        }

        IEnumerator Pleaca(System.Action apoi)
        {
            if (m_Pleaca) yield break;
            m_Pleaca = true;
            for (float a = 0f; a < 1f; a += Time.deltaTime / 0.4f)
            {
                m_Negru.transform.SetAsLastSibling();   // (what somebody was just saying, in his bubble, goes dark with the rest)
                m_Negru.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }
            m_Negru.color = Color.black;
            yield return Joc.DupaNegru(apoi, RamaneAici);
        }

        // the other scene did not come: the road is seen again, and can be left
        void RamaneAici()
        {
            m_Negru.color = Color.clear;
            m_Pleaca = false;
        }

        // Back to the map ("Înapoi", the small map, Esc, the right button), the walk going on there. Not while an event
        // or the camp has the screen: leaving then skipped the event with nothing chosen (the wolves and the tutorial's
        // sure events too) or, after "Dormiți", camped a second time on the map the same evening.
        void Inapoi()
        {
            if (m_Pleaca || m_Ocupat || PanouEveniment.Deschis) return;
            StartCoroutine(Pleaca(Calatoria.InapoiPeHarta));
        }

        bool m_Ocupat;

        // an event's panel or the night's camp takes the screen, until what it does is done (the hours it cost have
        // passed, the dawn has come): the road can't be left meanwhile, and the band and the small map hide
        void Ocupat(bool da)
        {
            m_Ocupat = da;
            m_Mica.gameObject.SetActive(!da);
        }

        // "Oprește", on the band (Oprirea): the camp here, or the walk again; turning back and going elsewhere are done on
        // the map, where the ways are
        IEnumerator CeFacem()
        {
            if (m_Ocupat || m_Pleaca || !Calatoria.Activa || Calatoria.LaTabara || Calatoria.Ajuns || PanouEveniment.Deschis || InterfataSat.FereastraDeschisa) yield break;
            Pasul.Pauza = true;
            m_Replici.Taci();
            var mz = TimpSat.Momentul;
            var p = Calatoria.Plan;
            float acum = mz != null ? mz.OraTotala : p.pornire;
            // (back the way they came: as many hours as were walked, when it began at a place)
            bool inapoi = !string.IsNullOrEmpty(p.deUnde) && p.deUnde != p.spre.nume;
            var pan = PanouEveniment.Arata(m_Ui.Panza, m_Tema, Oprirea.Panoul(acum, inapoi ? p.deUnde : null, p.dinDrum ? -1f : Calatoria.Mers), false, true);
            while (!pan.Gata) yield return null;
            string ales = pan.Aleasa?.efecte;
            pan.gameObject.SetActive(false);   // (closed from this very moment, not from the frame's end)
            Destroy(pan.gameObject);
            if (ales == Oprirea.Inapoi || ales == Oprirea.Altundeva)
            {
                Pasul.DeFacut = ales;
                Inapoi();
                yield break;
            }
            if (ales == Oprirea.Tabara) Calatoria.TabaraAici(acum);
            Pasul.Pauza = false;
        }

        void Opriti(bool opriti)
        {
            foreach (var t in m_Grup)
                if (opriti) t.Opreste();
                else t.MergiIar();
        }

        IEnumerator Mergi()
        {
            yield return null;   // the scene's time takes the hour handed over first
            var mz = TimpSat.Momentul;
            if (mz != null) Calatoria.Reprogrameaza(mz.OraTotala);
            Salvare.DacaSACerut();   // the dawn after a night's fight
            if (Calatoria.Rezultat != null)
            {
                m_Ui.Veste("După luptă", Calatoria.Rezultat);   // it stays until it is read, and the walk waits for it (as on the map)
                Calatoria.Rezultat = null;
            }
            Opriti(false);
            float oreDeVorba = 0f;   // walked while two of them talk
            while (Calatoria.Activa && (!Calatoria.Ajuns || m_Replici.InSchimb) && !m_Pleaca)   // (the last word of a talk, then the arrival)
            {
                // held by the player, or the book or the inventory open: the group waits
                if (Calatoria.LaTabara) Pasul.Pauza = false;   // (the evening is not held: the camp comes)
                if (InterfataSat.FereastraDeschisa || Pasul.Pauza)
                {
                    Opriti(true);
                    while ((InterfataSat.FereastraDeschisa || Pasul.Pauza) && !m_Pleaca) yield return null;
                    if (m_Pleaca) yield break;
                    Opriti(false);
                }
                if (Calatoria.LaTabara && !m_Replici.InSchimb)   // (the last word, then the camp)
                {
                    // dusk: they stop and camp (the fire, the supper, the wounds, the stories); the night passes, and at
                    // dawn they walk again. Until then the road is not left (the night, once slept, is counted only here)
                    Opriti(true);
                    Ocupat(true);
                    yield return new WaitForSeconds(0.8f);
                    // little left to go: the camp, or on through the dark (the same question as on the map)
                    yield return HartaSectorului.SeLasaSeara(m_Ui);
                    if (!Calatoria.LaTabara)
                    {
                        Ocupat(false);
                        Opriti(false);
                        continue;
                    }
                    m_Replici.Taci();
                    yield return Oprirea.PanaSeara();
                    var tab = TaberaNoptii.Arata(m_Ui, 0);
                    while (!tab.Gata) yield return null;
                    if (mz != null && !tab.EDimineata)
                    {
                        mz.AvanseazaOra(Calatoria.Zori(mz.OraTotala) - mz.OraTotala, secundeNoapte);
                        while (mz.OraSeMisca) yield return null;
                    }
                    string alt = AltDrumDimineata();
                    if (alt != null)
                    {
                        // the camp's picture, the lowest thing on this canvas, goes out into black, not into yesterday's road
                        m_Negru.transform.SetAsFirstSibling();
                        m_Negru.color = Color.black;
                    }
                    yield return tab.Iesi();
                    if (alt != null) m_Negru.transform.SetAsLastSibling();   // (over the interface too, which has just come back)
                    Salvare.Acum("a camp's morning");
                    Ocupat(false);
                    if (alt != null)
                    {
                        m_Pleaca = true;
                        if (mz != null) mz.PuneOraTotala(mz.OraTotala + 0.01f);   // (surely past dawn: before it, the first camp would come again)
                        yield return Joc.DupaNegru(() => Calatoria.Incarca(alt), RamaneAici);
                        yield break;
                    }
                    Opriti(false);
                    continue;
                }
                float d = Calatoria.Mergi(Time.deltaTime * (m_Replici.InSchimb ? 1f : Pasul.Viteza) / Mathf.Max(0.05f, secundePeOra));
                if (mz != null) mz.PuneOraTotala(mz.OraTotala + d);
                m_Replici.Merge(Time.deltaTime);
                Margine(d);   // something to pick up by the road (DrumulDeAproape.Margine.cs)
                oreDeVorba += d;
                if (m_Replici.InSchimb)
                {
                    yield return null;   // nothing comes over a talk, nor does the land change; its hours count when it is over
                    continue;
                }
                // something happens on the road: the group stops and the walk waits for it; until its choice is made and
                // the hours it cost have passed, the road is not left
                var ev = mz != null ? Calatoria.Poate(oreDeVorba, mz.Ziua) : null;
                oreDeVorba = 0f;
                if (ev != null)
                {
                    Opriti(true);
                    Ocupat(true);
                    m_Replici.Taci();   // (a line just said showed through the panel, behind its title)
                    var pan = PanouEveniment.Arata(m_Ui.Panza, m_Tema, ev);
                    while (!pan.Gata) yield return null;
                    Destroy(pan.gameObject);
                    if (pan.Lupta != null)
                    {
                        string aici = gameObject.scene.name, lupta = pan.Lupta;
                        StartCoroutine(Pleaca(() => { if (!Calatoria.Lupta(lupta, aici)) Calatoria.Incarca(aici); }));
                        yield break;
                    }
                    if (pan.Ore > 0f && mz != null)
                    {
                        mz.AvanseazaOra(pan.Ore, 1.2f);
                        while (mz.OraSeMisca) yield return null;
                        Calatoria.Reprogrameaza(mz.OraTotala);
                    }
                    Ocupat(false);
                    Opriti(false);
                }
                // another land ahead: the passage to it, if it has not opened already (at dawn, or with the road)
                var scena = m_Treceri?.Scena(Calatoria.Mers, gameObject.scene.name);
                if (scena != null && scena != gameObject.scene.name)
                {
                    StartCoroutine(Pleaca(() => Calatoria.Incarca(scena)));
                    yield break;
                }
                m_Teren = Calatoria.Teren;
                yield return null;
            }
            if (Calatoria.Activa && Calatoria.Ajuns && !m_Pleaca)
            {
                // there: they stop, and back to the map with the walk still under way. The map ends it
                // (HartaSectorului.Sosire, the one place that knows what an arrival does: the book's step, who goes
                // home, the garrison's panel at the bridge, the news that stays). Ended here, it was only "Am ajuns."
                Opriti(true);
                yield return new WaitForSeconds(1.2f);
                while (InterfataSat.FereastraDeschisa) yield return null;
                StartCoroutine(Pleaca(Calatoria.InapoiPeHarta));
            }
        }

        // the drawings of each of the group walking here: those of the walk and those of standing (both, for a line said just
        // as they set out again), without a torch's flame and glow, which rise over the head
        readonly Dictionary<Grupul.Membru, SpriteRenderer[]> m_Desene = new Dictionary<Grupul.Membru, SpriteRenderer[]>();

        Vector2? UndeCapul(Grupul.Membru mb)
        {
            if (mb?.fisa == null) return null;
            if (CapulInSa(mb) is Vector3 cap) return PeEcran(cap);
            if (!m_Desene.TryGetValue(mb, out var r))
            {
                var t = m_Grup.Find(g => AlLui(g, mb));
                r = t != null ? t.GetComponentsInChildren<SpriteRenderer>(true) : null;
                m_Desene[mb] = r;
            }
            if (r == null) return null;
            var acum = System.Array.FindAll(r, x => x.enabled && x.gameObject.activeInHierarchy);
            if (acum.Length == 0) return null;
            var b = acum[0].bounds;
            foreach (var x in acum) b.Encapsulate(x.bounds);
            return PeEcran(new Vector3(b.center.x, b.max.y, b.center.z));
        }

        // where a point of the scene is on the screen (null: beside it)
        static Vector2? PeEcran(Vector3 loc)
        {
            if (Camera.main == null) return null;
            var p = Camera.main.WorldToScreenPoint(loc);
            if (p.z < 0f || p.x < 0f || p.x > Screen.width) return null;
            return new Vector2(p.x, p.y);
        }

        void Update()
        {
            var k = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || (mouse != null && mouse.rightButton.wasPressedThisFrame))
            {
                // something open over the road (the book, the inventory, the backpack's sheet, "N-ai loc pentru…"):
                // Esc and the right button close at most that, and never leave the road with it (as in the village)
                if (InterfataSat.FereastraDeschisa)
                {
                    m_Ui.InchideFereastra();
                    return;
                }
                Inapoi();   // (not while an event or the camp has the screen)
            }
        }

        // ---------------------------------------------------------------- the small map

        void HartaMica(Forme forme)
        {
            // under the convoy's plate, at the top right; a click: back to the sector's map
            var rama = Ui.Imagine("Harta mica", m_Ui.Panza, m_Tema.fereastra);
            rama.type = Image.Type.Sliced;
            rama.pixelsPerUnitMultiplier = 1.6f;
            m_Mica = rama.rectTransform;
            Ui.Pune(m_Mica, Vector2.one, Vector2.one, new Vector2(k_Latime + 24f, k_Inaltime + 24f), new Vector2(-22f, -204f));
            // (the convoy's card opens there: over the map, not behind it)
            var semne = m_Ui.Panza.GetComponentInChildren<SemneleZilei>(true);
            if (semne != null) m_Mica.SetSiblingIndex(semne.transform.GetSiblingIndex());
            var lm = LaMouse.Buton(rama.gameObject, 1.03f);
            lm.intra += () => { rama.color = new Color(1.15f, 1.12f, 1.05f); m_Ui.Fisa("Harta sectorului", "Un clic: înapoi pe hartă (drumul merge mai departe)."); };
            lm.iese += () => { rama.color = Color.white; m_Ui.Fisa(null, null); };
            lm.clic += Inapoi;

            m_Fereastra = Ui.Nou("Fereastra", m_Mica);
            Ui.Umple(m_Fereastra, 12f, 12f);
            m_Fereastra.gameObject.AddComponent<RectMask2D>();
            m_Zi = Ui.Nou("Zi", m_Fereastra).gameObject.AddComponent<RawImage>();
            Ui.Umple(m_Zi.rectTransform);
            m_Zi.raycastTarget = false;
            m_Zi.texture = Calatoria.HartaZi != null ? Calatoria.HartaZi.texture : null;
            m_Noapte = Ui.Nou("Noapte", m_Fereastra).gameObject.AddComponent<RawImage>();
            Ui.Umple(m_Noapte.rectTransform);
            m_Noapte.raycastTarget = false;
            m_Noapte.texture = Calatoria.HartaNoapte != null ? Calatoria.HartaNoapte.texture : null;
            m_Noapte.enabled = m_Noapte.texture != null;

            var p = Calatoria.Plan;
            if (p != null)
            {
                const float pas = 17f;
                float lung = 0f;
                for (int i = 1; i < p.puncte.Count; i++) lung += Vector2.Distance(p.puncte[i - 1], p.puncte[i]);
                int cate = Mathf.Max(2, Mathf.FloorToInt(lung / pas));
                for (int i = 1; i < cate; i++)
                {
                    var d = Ui.Imagine("Punct", m_Fereastra, forme.disc, new Color(0.1f, 0.06f, 0.03f, 0.85f));
                    d.raycastTarget = false;
                    var mij = Ui.Imagine("Mijloc", d.rectTransform, forme.disc, new Color(1f, 0.9f, 0.62f));
                    mij.raycastTarget = false;
                    Ui.Umple(mij.rectTransform, 1.6f, 1.6f);
                    d.rectTransform.sizeDelta = new Vector2(6f, 6f);
                    m_Puncte.Add(d);
                }
                for (int k = 0; k < p.popasuri.Count + 2; k++)   // a couple more, for stops that move later
                {
                    var c = Ui.Imagine("Cort", m_Fereastra, forme.disc, new Color(0.09f, 0.1f, 0.16f, 0.95f));
                    c.raycastTarget = false;
                    var ic = Ui.Imagine("Iconita", c.rectTransform, m_Tema.iconCort);
                    ic.preserveAspect = true;
                    ic.raycastTarget = false;
                    Ui.Umple(ic.rectTransform, 3f, 3f);
                    c.rectTransform.sizeDelta = new Vector2(22f, 22f);
                    m_Corturi.Add(c.rectTransform);
                }
                var tinta = Ui.Imagine("Tinta", m_Fereastra, m_Tema.diamant != null ? m_Tema.diamant : m_Tema.ornament);
                tinta.preserveAspect = true;
                tinta.raycastTarget = false;
                m_TintaMica = tinta.rectTransform;
                m_TintaMica.sizeDelta = new Vector2(22f, 22f);
            }
            // the marker: Vale's face, small
            var m = Medalion.Creeaza(m_Fereastra, m_Tema, forme, 34f, false, false);
            m_Marcaj = (RectTransform)m.transform;
            var vale = FangsHonor.Lupta.Grupul.Membri.Count > 0 ? FangsHonor.Lupta.Grupul.Membri[0] : null;
            m.ArataMembru(vale);
            m.CuCerulDeAfara();
            foreach (var g in m.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
        }

        // the map's pixels inside the window, centred on the group (kept inside the map)
        Vector2 m_Colt;
        float Scara => k_Latime / k_Vede;

        Vector2 InFereastra(Vector2 px) => new Vector2((px.x - m_Colt.x) * Scara, -(px.y - m_Colt.y) * Scara);

        void LateUpdate()
        {
            UrmaresteCules();
            if (m_Mica == null || !Calatoria.Activa) return;
            var poz = Calatoria.Poz;
            float vede = k_Vede, vedeY = k_Vede * k_Inaltime / k_Latime;
            m_Colt = new Vector2(Mathf.Clamp(poz.x - vede / 2f, 0f, 1920f - vede), Mathf.Clamp(poz.y - vedeY / 2f, 0f, 1080f - vedeY));
            var uv = new Rect(m_Colt.x / 1920f, 1f - (m_Colt.y + vedeY) / 1080f, vede / 1920f, vedeY / 1080f);
            m_Zi.uvRect = uv;
            m_Noapte.uvRect = uv;
            LuminaHartii();

            var p = Calatoria.Plan;
            for (int i = 0; i < m_Puncte.Count; i++)
            {
                var d = m_Puncte[i];
                float parte = (i + 1f) / (m_Puncte.Count + 1);
                Pune(d.rectTransform, HartaSectorului.PeCale(p.puncte, parte));
                float a = p.OreLaLungime(parte) <= Calatoria.Mers ? 0.3f : 1f;   // (by its hour: the way's pieces have their own pace)
                d.color = new Color(0.1f, 0.06f, 0.03f, 0.85f * a);
            }
            for (int i = 0; i < m_Corturi.Count; i++)
            {
                bool are = i < p.popasuri.Count;
                m_Corturi[i].gameObject.SetActive(are);
                if (are) Pune(m_Corturi[i], p.La(p.popasuri[i] / p.oreMers));
            }
            if (m_TintaMica != null)
            {
                Pune(m_TintaMica, p.spre.poz);
                m_TintaMica.anchoredPosition += new Vector2(0f, 16f + 2f * Mathf.Sin(Time.time * 3f));
                m_TintaMica.SetAsLastSibling();
            }
            Pune(m_Marcaj, poz);
            m_Marcaj.anchoredPosition += new Vector2(0f, 14f);
            m_Marcaj.SetAsLastSibling();
        }

        void Pune(RectTransform rt, Vector2 px)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = InFereastra(px);
        }
    }
}
