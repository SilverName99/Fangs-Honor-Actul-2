using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Goes through the village as in Act 1: map → zone → place. Under the mouse, the thing in front glows and its card
    /// shows; a click on it goes in at once, with the sound of steps or of a door, and the way there takes time (15
    /// minutes to a zone, 2 to a place, as in Act 1). "Înapoi" (or Esc, or the right button) goes back out, at no
    /// cost. The camera always shows the whole 1920×1080 picture, with dark bands beside it on screens of another shape.
    /// </summary>
    public class SatNavigare : MonoBehaviour
    {
        public Camera cam;
        public List<VedereSat> vederi = new List<VedereSat>();
        public string start = "harta";
        public InterfataSat interfata;
        public AmbiantaSat ambianta;

        [Tooltip("Jumătatea înălțimii scenei de 1920×1080, în unități (100 de pixeli pe unitate).")]
        public float jumatate = 5.4f;


        /// <summary>The view the scene opens with: back from a road or a fight, the journey read from a save, tests
        /// (null = the game's beginning); and a branch of the talks that opens in it (Roderick's words after the
        /// lesson).</summary>
        [Uitat("asked of the next scene; a save keeps the view above the state")] public static string Cerut, RamuraCeruta;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaCererea() => Cerut = RamuraCeruta = null;

        [Tooltip("Vremea (ploaia, ceața): se vede doar în vederile de afară.")]
        public GameObject vreme;

        public static SatNavigare Instanta { get; private set; }
        public VedereSat Curenta { get; private set; }
        public bool Trece { get; private set; }

        /// <summary>The group stands in the view open now: on no way from one to another, nor on the sector's map.</summary>
        public bool StaPeLoc => Curenta != null && !Trece && !m_SeTrezeste && !(m_Sector != null && m_Sector.Merge);

        TintaSat m_Sub;
        HartaSectorului m_Sector;   // the current view is the sector's map: its places open their way's card
        bool m_SeTrezeste;          // the act's first moment, the cards included, until Vale begins to think it over

        void Awake() => Instanta = this;

        void Start()
        {
            if (cam == null) cam = Camera.main;
            Benzi();
            foreach (var v in vederi) v.gameObject.SetActive(false);
            // the act's beginning (decided by the author): Vale wakes up after the dream, in his room, and thinks it over
            string prima = Cerut ?? start, ramuraInceput = null, motiv = "back, with a word about it";
            var poveste = GetComponent<PovesteaSat>();
            if (Cerut == null && poveste != null && !string.IsNullOrEmpty(poveste.laInceput) && !Povestea.Are("inceput"))
            {
                var f = poveste.laInceput.Split('|');
                if (Gaseste(f[0]) != null) prima = f[0];
                ramuraInceput = f.Length > 1 ? f[1] : null;
                motiv = "the journey begins";
                Povestea.Pune("inceput");
            }
            Arata(Gaseste(prima) ?? Gaseste(start));   // (a save may ask for a view the game no longer has)
            ramuraInceput ??= RamuraCeruta;
            Cerut = RamuraCeruta = null;
            if (ramuraInceput != null) StartCoroutine(Incepe(ramuraInceput, motiv));
            Incadreaza(Vector2.zero, 1f);
            if (interfata != null)
            {
                interfata.inapoi = Inapoi;
                interfata.mergi = SpreHarta;
            }
        }

        System.Collections.IEnumerator Incepe(string ramura, string motiv)
        {
            // nothing is clicked until his thoughts come (a door taken in this second, they came in another place)
            m_SeTrezeste = true;
            // "Joc nou": first the cards on black, the lines of the branch "cartoane" (this runs up to the first wait
            // before anything is drawn, so the room isn't seen before them)
            var cartoane = CartoaneInceput.Cerute ? GetComponent<PovesteaSat>().RamuraCu("cartoane") : null;
            CartoaneInceput.Cerute = false;
            if (cartoane != null && interfata != null && interfata.Panza != null)
                yield return CartoaneInceput.Creeaza(interfata.Panza, interfata.tema != null ? interfata.tema.font : null)
                                            .Arata(cartoane.replici.ConvertAll(r => r.text));
            // (the dream, as a film or as pictures, goes here when it is made)
            yield return new WaitForSeconds(0.9f);
            while (InterfataSat.FereastraDeschisa) yield return null;
            m_SeTrezeste = false;
            Salvare.Cere(motiv);   // written when he has thought it over
            PovesteaSat.DeschideRamura(ramura);
        }

        // the window closed with the group standing somewhere: kept, as when it is left through the menu
        void OnApplicationQuit()
        {
            if (Salvare.SePoate) Salvare.Acum("the window closed");
        }

        /// <summary>The map's icon (asked by the author: instead of "Înapoi"): up to the map above, or down to the sector.</summary>
        public void SpreHarta(string id)
        {
            if (Trece || m_SeTrezeste || Curenta == null || PanouEveniment.Deschis) return;   // an event waits for its choice: the view stays
            if (m_Sector != null && m_Sector.Merge)
            {
                interfata?.Mesaj("Ești pe drum", "Harta mare se deschide când ajungi undeva.");
                return;
            }
            if (Curenta.parinte == id) Inapoi();
            else Mergi(id);
        }

        public VedereSat Gaseste(string id) => vederi.Find(v => v.id == id);

        /// <summary>The name of the place where the group is ("Baum", "Podul de piatră"), from the sector's map.</summary>
        public string UndeEGrupul
        {
            get
            {
                var sector = Gaseste("sector");
                var harta = sector != null ? sector.GetComponent<HartaSectorului>() : null;
                return harta != null ? harta.UndeEGrupul : null;
            }
        }

        /// <summary>Opens a view at once, with no animation (tests, start).</summary>
        public void Arata(VedereSat v)
        {
            if (v == null) return;
            if (Curenta != null) Curenta.gameObject.SetActive(false);
            Curenta = v;
            m_Sector = v.GetComponent<HartaSectorului>();
            v.gameObject.SetActive(true);
            // (no rain and no fog drawn over the kingdom's map: the weather is of the place they are in, and there it washed the painted names out)
            if (vreme != null) vreme.SetActive(v.cuVreme && v.id != "aldenor");
            if (TimpSat.Momentul != null) TimpSat.Momentul.Loc(v.cuVreme, v.CuNoapte);
            if (interfata != null) interfata.Vedere(v);
            if (ambianta != null) ambianta.Pune(v);
            Sub(null);
        }

        public void Arata(string id) => Arata(Gaseste(id));

        // the whole picture, always (asked by the author: the church was cut at the top on a wide window); on a screen
        // of another shape, dark bands beside it or above and below it
        float Plin => Mathf.Max(jumatate, jumatate * 16f / 9f / Mathf.Max(0.1f, cam.aspect));

        void Benzi()
        {
            var alb = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width, Texture2D.whiteTexture.height),
                                    new Vector2(0.5f, 0.5f), Texture2D.whiteTexture.width);
            float w = jumatate * 16f / 9f, h = jumatate, d = 60f;
            var benzi = new GameObject("Benzi");
            benzi.transform.SetParent(transform, false);
            foreach (var (poz, marime) in new[]
            {
                (new Vector2(-w - d / 2f, 0f), new Vector2(d, 2f * (h + d))), (new Vector2(w + d / 2f, 0f), new Vector2(d, 2f * (h + d))),
                (new Vector2(0f, h + d / 2f), new Vector2(2f * (w + d), d)), (new Vector2(0f, -h - d / 2f), new Vector2(2f * (w + d), d)),
            })
            {
                var go = new GameObject("Banda");
                go.transform.SetParent(benzi.transform, false);
                go.transform.position = poz;
                go.transform.localScale = new Vector3(marime.x, marime.y, 1f);
                var s = go.AddComponent<SpriteRenderer>();
                s.sprite = alb;
                s.color = new Color(0.02f, 0.02f, 0.025f);
                s.sortingOrder = 32700;
            }
        }

        /// <summary>Puts the camera over a point, at a part of the full size, kept inside the picture.</summary>
        void Incadreaza(Vector2 c, float parte)
        {
            float s = Plin * parte;
            float hx = jumatate * 16f / 9f - s * cam.aspect, hy = jumatate - s;
            c.x = Mathf.Clamp(c.x, -Mathf.Max(0f, hx), Mathf.Max(0f, hx));
            c.y = Mathf.Clamp(c.y, -Mathf.Max(0f, hy), Mathf.Max(0f, hy));
            cam.orthographicSize = s;
            cam.transform.position = new Vector3(c.x, c.y, cam.transform.position.z);
        }

        void Update()
        {
            if (cam == null || Curenta == null) return;
            if (!Trece) Incadreaza(cam.transform.position, cam.orthographicSize / Plin);
            var mouse = Mouse.current;
            if (Trece || mouse == null) return;
            // the book or the inventory open: Esc or the right button close it, the village waits (a talk is not
            // closed by them, nor a panel that waits for its answer: InterfataSat.InchideFereastra)
            if (InterfataSat.FereastraDeschisa)
            {
                Sub(null);
                var kb = Keyboard.current;
                if ((kb != null && kb.escapeKey.wasPressedThisFrame) || mouse.rightButton.wasPressedThisFrame) interfata?.InchideFereastra();
                return;
            }
            // walking on the sector's map, or an event's panel waiting for its choice (the garrison at the bridge): the
            // view stays as it is, and Esc or the right button don't leave it
            // (held on a way by the player, the map takes clicks: another way may be chosen)
            if (m_SeTrezeste || (m_Sector != null && m_Sector.Merge && !m_Sector.Oprit) || PanouEveniment.Deschis)
            {
                Sub(null);
                return;
            }

            bool peUi = InterfataSat.MouseTest == null && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            Vector2 p = cam.ScreenToWorldPoint(InterfataSat.Mouse);
            var placuta = interfata != null ? interfata.SubPlacuta : null;   // (Tab: the plates are pressed as their places)
            Sub(peUi ? null : placuta != null ? placuta : CeEsteLa(p));
            if (m_Sub != null) Interfata.CursorJoc.Aprinde();

            if (mouse.leftButton.wasPressedThisFrame && m_Sub != null && !peUi)
                Clic(m_Sub);
            var k = Keyboard.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || mouse.rightButton.wasPressedThisFrame)
            {
                if (m_Sector != null && m_Sector.InchideCardul()) return;
                if (interfata != null && interfata.InchidePrivirea()) return;
                Inapoi();
            }
        }

        void Sub(TintaSat t)
        {
            if (t == m_Sub) return;
            string lasat = m_Sub != null ? m_Sub.nume : null;
            if (m_Sub != null) m_Sub.Sub = false;
            m_Sub = t;
            if (t != null) t.Sub = true;
            if (interfata != null) interfata.OreSub = m_Sector != null ? 0f : CineEUnde.Drumul(t);
            if (m_Sector != null)
            {
                m_Sector.Sub(t);
                if (interfata != null && interfata.LiberaPentru(t == null, lasat)) interfata.Fisa(t != null ? t.nume : null, m_Sector.FisaScurta(t));
                return;
            }
            if (interfata != null && interfata.LiberaPentru(t == null, lasat)) interfata.Fisa(t);
        }

        /// <summary>What is under the mouse is looked at again (its card comes or goes).</summary>
        public void SubDinNou() => Sub(null);

        /// <summary>What can be clicked at a point: of all the pieces there, the one drawn in front.</summary>
        public TintaSat CeEsteLa(Vector2 p)
        {
            TintaSat ales = null;
            int ordine = int.MinValue;
            foreach (var c in Physics2D.OverlapPointAll(p))
            {
                var t = c.GetComponentInParent<TintaSat>();
                if (t == null || !t.isActiveAndEnabled) continue;
                // someone not there at this hour can't be clicked
                var ps = t.GetComponent<PersonajSat>();
                if (ps != null && !ps.Aici) continue;
                var sr = c.GetComponent<SpriteRenderer>();
                int o = sr != null ? sr.sortingOrder : 0;
                if (ps != null) o += 31000;   // someone stands in front of the door or the way behind him, whose outline is drawn over all
                if (o > ordine)
                {
                    ordine = o;
                    ales = t;
                }
            }
            return ales;
        }

        void Clic(TintaSat t)
        {
            if (m_Sector != null)
            {
                m_Sector.Clic(t);
                return;
            }
            // a place's action (the bed, the chest), else someone to talk to (PovesteaSat)
            if (!string.IsNullOrEmpty(t.discutie) && t.discutie.StartsWith("@") && interfata != null && interfata.Actiune(t.discutie)) return;
            if (!string.IsNullOrEmpty(t.discutie) && string.IsNullOrEmpty(t.vedere))
            {
                if (!PovesteaSat.Deschide(t.discutie)) interfata?.Mesaj(t.nume, "Acum nu are nimic de spus.");
                else if (t.GetComponent<PersonajSat>() != null) Povestea.Pune(CineEUnde.SemnVazut + t.discutie);
                return;
            }
            string blocat = t.blocat?.Invoke();
            if (blocat != null)
            {
                if (ambianta != null) ambianta.Incuiat();
                interfata?.Mesaj(t.nume, blocat);
                return;
            }
            var v = string.IsNullOrEmpty(t.vedere) ? null : Gaseste(t.vedere);
            if (v == null)
            {
                // the great road, once the lord has given them the animals: for now the game stops here
                if (SpreAltaris(t) && interfata != null) StartCoroutine(AiciSeOpreste(t));
                else interfata?.Mesaj(t.nume, Departe(t));
                return;
            }
            Schimba(v, t, !CineEUnde.EInapoi(t));   // (the way back to the village takes no time, as "Înapoi")
        }

        /// <summary>The great road at Rast, once they have what to ride on: a click sets out (the card says so, and no longer that it
        /// is a long way off: whoever read that never clicked).</summary>
        public static bool SpreAltaris(TintaSat t) => t != null && t.loc == "apus" && Povestea.Are("animale");

        /// <summary>What a way that leads nowhere yet says; the great road, whose plate is in sight from the first day, also what is
        /// wanted before one sets out on it.</summary>
        public static string Departe(TintaSat t) => t != null && t.loc == "apus" ? "Pe jos e cale lungă. Întâi vorbim cu boierul despre cai." : "Până acolo e cale lungă.";

        // For now the game stops here (its true end is the author's to choose): told over the painting of the group riding away
        // (Resources/Evenimente/mari), in the interface's own words. On the painting are Vale and Finn on the zimbrac and Brother
        // Elian on the horse: with anybody else in the group, or once the archer has given her word to come, the words stand
        // alone. The red lock is in the zimbrac's mane if the player left it there (a sign of the scene at the pen)
        IEnumerator AiciSeOpreste(TintaSat t)
        {
            bool ceiTrei = Lupta.Grupul.Membri.Count == 3 && Lupta.Grupul.InGrup("Finn") && Lupta.Grupul.InGrup("Fratele Elian") && !Povestea.Are("arcasa_vine");
            var e = new Calatoria.Eveniment
            {
                id = !ceiTrei ? "-" : Povestea.Are("suvita_lasata") ? "plecarea_din_rast_suvita" : "plecarea_din_rast",
                titlu = t.nume,
                text = "Plecăm spre Altaris, înaintea convoiului. Deocamdată, jocul se oprește aici; călătoria rămâne salvată.",
                // (the staying last: Esc and the right button choose the last one)
                optiuni = { new Calatoria.Optiune { text = "Mergi la meniu" }, new Calatoria.Optiune { text = "(Mai rămânem la Rast.)" } }
            };
            if (Salvare.SePoate) Salvare.Acum("where the game stops for now");   // (what the panel says is so)
            var p = PanouEveniment.Arata(interfata.Panza, interfata.tema, e, false, true);
            while (p != null && !p.Gata) yield return null;
            bool laMeniu = p != null && p.Aleasa == e.optiuni[0];
            if (p != null) Destroy(p.gameObject);
            if (laMeniu) Interfata.Joc.PrinNegru(interfata.Panza, Interfata.Joc.LaMeniu);
        }

        public void Inapoi()
        {
            if (Trece || Curenta == null || string.IsNullOrEmpty(Curenta.parinte)) return;
            if (m_Sector != null && m_Sector.Merge) return;   // walking on the sector's map: it stays
            if (PanouEveniment.Deschis) return;               // an event waits for its choice: the view stays
            var v = Gaseste(Curenta.parinte);
            if (v != null) Schimba(v, null, false);
        }

        /// <summary>Goes into a view as if its door on the current one were clicked (tests). <paramref name="cuDrum"/> false: they are
        /// there already and only looked at a map, so no time passes, as by "Înapoi".</summary>
        public void Mergi(string id, bool cuDrum = true)
        {
            var v = Gaseste(id);
            if (v == null || Trece) return;
            TintaSat usa = null;
            foreach (var t in Curenta.GetComponentsInChildren<TintaSat>())
                if (t.vedere == id) usa = t;
            Schimba(v, usa, cuDrum && v.parinte == Curenta.id);
        }

        // Every way the player has from one view to another passes here: a door clicked, "Înapoi", Esc and the right
        // button, the map's icon, the sector on Aldenor's map. The sector's map is Kaia's (decided by the author):
        // until she gives it there is none, whichever way one tries to open it. (Not here: the view shown at once at
        // the start or by a test, and the way back from a road or a fight, which had the map to set out.)
        void Schimba(VedereSat spre, TintaSat prin, bool intra)
        {
            if (spre.id == "sector" && !Povestea.Are(InterfataSat.SemnHartaSectorului))
            {
                interfata?.Mesaj("Harta sectorului", "N-ai încă harta împrejurimilor. Kaia le-a cercetat cu Ember zilele astea: caut-o la locul de campare din pădure.");
                return;
            }
            StartCoroutine(Treci(spre, prin, intra));
        }

        // At once, with the sound of the steps or the door (asked by the author, 18 December 2026: the camera going
        // down and settling in was not liked).
        IEnumerator Treci(VedereSat spre, TintaSat prin, bool intra)
        {
            PovesteaSat.Inchide();   // a talk stays where it was had
            Trece = true;
            Sub(null);
            var din = Curenta;
            if (ambianta != null) ambianta.Pasi(intra ? spre.interior : din.interior);
            // the way there takes time, as in Act 1 (going back out does not): the hour moves on quickly
            if (intra && spre.minute > 0f && TimpSat.Momentul != null)
            {
                TimpSat.Momentul.AvanseazaOra(spre.minute / 60f, 0.6f);
                interfata?.Trecut(spre.minute / 60f);
            }
            Arata(spre);
            Incadreaza(Vector2.zero, 1f);
            yield return null;
            Trece = false;
        }
    }
}
