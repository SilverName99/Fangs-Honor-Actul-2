using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using FangsHonor.Interfata;
using FangsHonor.Lumina;
using FangsHonor.Sat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FangsHonor
{
    /// <summary>
    /// The journeys on the disk, each saved by itself, with no slots and no "save" button. Each save is a new file of plain
    /// JSON, where and when above the whole state (<see cref="StareaJocului"/>); the last three of each journey are kept, and
    /// "Joc nou" begins another journey beside the former ones (asked by the author, 27 December 2026). The start menu's
    /// "Încarcă joc" shows each journey once, by its latest save (<see cref="Calatorii"/>); "Continuă" takes the last one
    /// saved of all. A file is written beside, then moved to its name, so a crash never leaves half of one under a good name.
    /// When the newest can't be read (broken, or made by a newer game), the one before it is taken.
    /// <para>It is saved at quiet moments only, each time by whoever ends them: Vale has thought over his waking (the first
    /// one of a journey), after a talk that changed something, after any sleep or wait, at home, at an inn or on a bench,
    /// when the group sets out and when it arrives, in the morning of a camp or of a night's fight, after a defeat, when the
    /// bridge falls; and on leaving, through the menu or by closing the window, where the group stands still
    /// (<see cref="SePoate"/>). Never in a fight, a talk, a walk, or with a question of the road open.</para>
    /// </summary>
    public static class Salvare
    {
        /// <summary>How many files of a journey are kept, the newest included.</summary>
        public const int Pastrate = 3;

        const string k_Nume = "calatorie_", k_Fel = ".json";

        /// <summary>
        /// What makes a file of one version into one of the next, in order (the first: 1 into 2). A step is needed only
        /// when something already saved changes its meaning: a new field starts as in a new game, a renamed one keeps
        /// its old name in the file ([Salvat("...")]). It gets the whole file, the state under "stare".
        /// </summary>
        static readonly Action<Dictionary<string, object>>[] k_Pasi = { };

        public static int Versiune => k_Pasi.Length + 1;

        /// <summary>What a file says above the state: enough for the start menu, and to open the scene again.</summary>
        public class Antet
        {
            /// <summary>The place, in words ("Baum"; "pe drum, spre Rast"), and the view open there.</summary>
            public string loc, vedere;

            /// <summary>What had just happened, in English, for whoever reads the file.</summary>
            public string motiv;

            /// <summary>Hours since the first day's midnight, and the weather.</summary>
            public float ora;
            public int vreme;

            /// <summary>When it was written, by the player's own clock.</summary>
            public DateTime scrisa;

            /// <summary>Which journey it is of (<see cref="Calatorii"/>), and the file it was read from.</summary>
            public string calatorie, fisier;

            /// <summary>Who was in the group (the sheets' names) and the story's signs, when it was read from a file.</summary>
            public List<string> grup, semne;

            /// <summary>Where and when, for the player: "Baum · ziua 3, 07:00"; inside a sentence, "Baum, ziua 3, 07:00".</summary>
            public string UndeSiCand(bool inFraza = false)
            {
                string unde = string.IsNullOrEmpty(loc) ? "" : inFraza ? loc + ", " : char.ToUpper(loc[0]) + loc.Substring(1) + " · ";
                int minute = Mathf.FloorToInt(ora * 60f + 0.5f), minut = minute % (24 * 60);   // the nearest minute, and its day: as the dial (CeasZiNoapte) and the journal show it
                return $"{unde}ziua {1 + minute / (24 * 60)}, {minut / 60:00}:{minut % 60:00}";
            }
        }

        /// <summary>The last save of the journey under way, written or read (null = a new one, not saved yet).</summary>
        [field: Uitat("about the file, not in it")] public static Antet Ultima { get; private set; }

        [Uitat("about the file, not in it")] static string s_CeE;   // what Ultima says about the journey (Textul)
        [Uitat("a save still to be written")] static string s_Ceruta;
        [Uitat("above the state, in the file")] static string s_Calatoria;   // which journey is under way (null = a new one, without a file yet)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            Ultima = null;
            s_CeE = s_Ceruta = s_Calatoria = null;
        }

        // ---------------------------------------------------------------- when

        /// <summary>The group stands somewhere, with no way under way, no talk, no camp and no question of the road open: the
        /// journey can be left here and taken up again just as it is. (The book, the chest, the small panels are only
        /// windows over it, and hours still passing are saved as passed.)</summary>
        public static bool SePoate => SatNavigare.Instanta != null && SatNavigare.Instanta.StaPeLoc && !Calatoria.Activa
                                      && !PovesteaSat.Deschisa && !PanouEveniment.Deschis && !TaberaNoptii.Deschisa;

        /// <summary>Whether leaving now would lose something: it can't be saved, and the last save says something else (at the
        /// garrison's panel it says the same: the arrival that opened it was saved). A page only read since then is no loss.</summary>
        public static bool SePierde
        {
            get
            {
                if (SePoate) return false;
                var a = s_CeE != null ? Aici(null) : null;
                if (a == null) return true;
                var stare = StareaJocului.Aduna(new List<string>());
                var salvata = (Json.Citeste(s_CeE) as Dictionary<string, object>)?["stare"] as Dictionary<string, object>;
                if (salvata != null && salvata.TryGetValue(Noutati.InSalvare, out var citite)) stare[Noutati.InSalvare] = citite;
                return Textul(a, stare, false) != s_CeE;
            }
        }

        /// <summary>Asks for a save, for once what goes on now is over (the talk in which the beds were paid, the page of a
        /// night's fight): whoever ends it calls <see cref="DacaSACerut"/>. It stands over a change of scene.</summary>
        public static void Cere(string motiv) => s_Ceruta = motiv;

        /// <summary>A save was asked for and is not written yet.</summary>
        public static bool SACerut => s_Ceruta != null;

        /// <summary>Writes the save asked for, if there is one; without one, saves for the reason <paramref name="altfel"/> (null:
        /// not at all).</summary>
        public static void DacaSACerut(string altfel = null)
        {
            string motiv = s_Ceruta ?? altfel;
            if (motiv != null) Acum(motiv);
        }

        // ---------------------------------------------------------------- the folder

        // the built game's own (the player's journey), that of a Play in the Editor, the tests'
        const string k_Joc = "salvari", k_Editor = "salvari_editor", k_Probe = "salvari_proba";

        [Uitat("the folder of this Play")] static string s_Dosar;

        /// <summary>Where the files are. The player's journey, in the built game, stands apart: both live in the same folder of
        /// Windows, and nothing that happens in the Editor may come over it; a built game that checks itself
        /// (<see cref="Joc.DeProba"/>) has the tests' folder. Tests may put it elsewhere (<see cref="DeProba"/>), until the
        /// next Play.</summary>
        public static string Dosar
        {
            get => s_Dosar ??= Path.Combine(Application.persistentDataPath, Joc.DeProba ? k_Probe : Application.isEditor ? k_Editor : k_Joc);
            set
            {
                s_Dosar = value;
                s_CeE = null;
                s_Capete.Clear();
            }
        }

        /// <summary>The tests' own folder: what they save never comes over a journey.</summary>
        public static void DeProba() => Dosar = Path.Combine(Application.persistentDataPath, k_Probe);

        /// <summary>Which journey this is, for the menus, when it is not the player's own: "de probă", "din Editor" (null = his).</summary>
        public static string AltaCalatorie
        {
            get
            {
                string d = Path.GetFileName(Dosar);
                return d == k_Probe ? "de probă" : d == k_Editor ? "din Editor" : null;
            }
        }

#if UNITY_EDITOR
        const string k_DeProba = "FangsHonor.salvari_proba";

        /// <summary>The next Play is a test, begun in the start menu too (asked by the tests' helpers just before it; it
        /// holds for ten minutes at most, so that it can't catch another Play).</summary>
        public static void DeProbaLaPlay() => UnityEditor.SessionState.SetFloat(k_DeProba, (float)UnityEditor.EditorApplication.timeSinceStartup);

        // A Play begun in the start menu keeps a journey of its own in the Editor; one begun straight in a scene is a try: its
        // saves stay in the tests' folder. (At each Play, not at a new game: the same Play keeps its folder.)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AlegeDosarul()
        {
            Dosar = null;
            float acum = (float)UnityEditor.EditorApplication.timeSinceStartup, ceruta = UnityEditor.SessionState.GetFloat(k_DeProba, -1e6f);
            UnityEditor.SessionState.EraseFloat(k_DeProba);
            if (SceneManager.GetActiveScene().name != Joc.ScenaMeniului || acum - ceruta < 600f) DeProba();
            Debug.Log($"The saves of this Play: {Dosar}");
            // what someone forgot to mark would be forgotten by the saves too
            var nemarcate = StareaJocului.Nemarcate();
            if (nemarcate.Count > 0) Debug.LogWarning($"The saves: {nemarcate.Count} static fields to look at (Assets/Scripts/Salvare/Salvat.cs says how):\n" + string.Join("\n", nemarcate));
        }
#endif

        static int Numarul(string fisier)
        {
            string n = Path.GetFileNameWithoutExtension(fisier);
            return n.StartsWith(k_Nume, StringComparison.Ordinal) && int.TryParse(n.Substring(k_Nume.Length), NumberStyles.None, CultureInfo.InvariantCulture, out int nr) ? nr : 0;
        }

        /// <summary>The files, the newest first (none, too, when the folder can't be read).</summary>
        public static List<string> Fisiere()
        {
            try
            {
                if (Directory.Exists(Dosar))
                    return Directory.GetFiles(Dosar, k_Nume + "*" + k_Fel).Where(f => Numarul(f) > 0).OrderByDescending(Numarul).ToList();
            }
            catch (Exception e) { Debug.LogWarning($"The saves' folder can't be read: {e.Message}"); }
            return new List<string>();
        }

        // ---------------------------------------------------------------- the journeys

        // of a file, which journey it says it is of (null: written before the game kept more than one) and its hour
        [Uitat("about the files, read once")] static readonly Dictionary<string, (string calatorie, float ora)> s_Capete = new Dictionary<string, (string, float)>();

        // only what stands above the state is read
        static (string calatorie, float ora) Capul(string fisier)
        {
            string nume = Path.GetFileName(fisier);
            if (s_Capete.TryGetValue(nume, out var c)) return c;
            try
            {
                using var f = new StreamReader(fisier, Encoding.UTF8);
                var b = new char[2048];
                string t = new string(b, 0, f.ReadBlock(b, 0, b.Length));
                int stare = t.IndexOf("\"stare\"", StringComparison.Ordinal);
                if (stare > 0) t = t.Substring(0, stare);
                var id = System.Text.RegularExpressions.Regex.Match(t, "\"calatorie\"\\s*:\\s*\"([^\"]+)\"");
                var ora = System.Text.RegularExpressions.Regex.Match(t, "\"ora\"\\s*:\\s*([-0-9.eE+]+)");
                c = (id.Success ? id.Groups[1].Value : null, ora.Success && float.TryParse(ora.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float o) ? o : 0f);
            }
            catch (Exception) { return (null, 0f); }   // (held open by someone: asked again next time)
            return s_Capete[nume] = c;
        }

        /// <summary>
        /// Which journey each file is of. Those written before the game kept more than one do not say: there a new game was one
        /// whose hours go back, so the files between two such places are one journey. One of those taken up again since says
        /// "v" and the number of the file it went on from.
        /// </summary>
        static Dictionary<string, string> AleCui(List<string> fisiere)
        {
            var ale = new Dictionary<string, string>();
            var vechi = new Dictionary<int, string>();
            string acum = null;
            float ora = 0f;
            foreach (var f in Enumerable.Reverse(fisiere))
            {
                var c = Capul(f);
                if (c.calatorie != null)
                {
                    ale[f] = c.calatorie[0] == 'v' && int.TryParse(c.calatorie.Substring(1), out int dela) && vechi.TryGetValue(dela, out var a) ? a : c.calatorie;
                    continue;
                }
                if (acum == null || c.ora < ora) acum = "v" + Numarul(f);
                ora = c.ora;
                ale[f] = vechi[Numarul(f)] = acum;
            }
            return ale;
        }

        /// <summary>The journeys that can be read, each by its latest good save, the last played first.</summary>
        public static List<Antet> Calatorii()
        {
            var fisiere = Fisiere();
            var ale = AleCui(fisiere);
            var gasite = new HashSet<string>();
            var lista = new List<Antet>();
            foreach (var f in fisiere)
                if (!gasite.Contains(ale[f]))
                    try
                    {
                        lista.Add(Citeste(f).antet);
                        gasite.Add(ale[f]);
                    }
                    catch (Exception) { }   // (the one before it, if there is one)
            return lista;
        }

        /// <summary>Deletes the journey this save is of, with all its files. False = something could not be deleted.</summary>
        public static bool Sterge(Antet a)
        {
            var fisiere = Fisiere();
            var ale = AleCui(fisiere);
            if (a.fisier == null || !ale.TryGetValue(a.fisier, out var care)) return false;
            bool bine = true;
            foreach (var f in fisiere.Where(f => ale[f] == care))
                try { File.Delete(f); }
                catch (Exception e)
                {
                    Debug.LogWarning($"{Path.GetFileName(f)} can't be deleted: {e.Message}");
                    bine = false;
                }
            return bine;
        }

        // ---------------------------------------------------------------- writing

        /// <summary>
        /// Saves the journey as it is now, in the place, the view and the hour of the open scene; on a way half walked, on
        /// the sector's map, where the walk goes on by itself. The caller answers for the moment: no fight, no talk, no
        /// question open. False = it couldn't be written (a full disk): the older files are as they were.
        /// </summary>
        public static bool Acum(string motiv)
        {
            var a = Aici(motiv);
            return a != null && Scrie(a);
        }

        // where and when the open scene is (null = it has no hour, or no view: a scene of tests)
        static Antet Aici(string motiv)
        {
            var mz = TimpSat.Momentul;
            var sat = SatNavigare.Instanta;
            bool peDrum = Calatoria.Activa;
            if (mz == null || (!peDrum && (sat == null || sat.Curenta == null))) return null;
            Misiunile.LaZi();   // the missions' steps this moment ticks are in it too
            return new Antet
            {
                loc = peDrum ? "pe drum, spre " + Calatoria.Plan.spre.FaraArticol : sat.UndeEGrupul,
                vedere = peDrum ? "sector" : sat.Curenta.id,
                ora = mz.OraTotalaTinta,   // (hours still passing, a sleep: their end)
                vreme = mz.VremeaCurenta,
                motiv = motiv,
                calatorie = s_Calatoria ??= DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture),
            };
        }

        /// <summary>Writes a file: what is above the state, given; the state, gathered now. When nothing has changed since
        /// the last one (the game left right after a save), that one stands: three files are three moments.</summary>
        public static bool Scrie(Antet a)
        {
            try
            {
                a.scrisa = DateTime.Now;
                var necazuri = new List<string>();
                var stare = StareaJocului.Aduna(necazuri);
                string ceE = Textul(a, stare, false);
                if (ceE != s_CeE || Fisiere().Count == 0)
                {
                    Pe(Textul(a, stare, true));
                    Spune("Left out of the save", necazuri);
                    Ultima = a;
                    s_CeE = ceE;
                }
                s_Ceruta = null;
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"The journey couldn't be saved: {e.Message}");
                return false;
            }
        }

        const string k_Data = "yyyy-MM-dd HH:mm:ss";

        // the file; without why and when it was written, only what it says about the journey
        static string Textul(Antet a, Dictionary<string, object> stare, bool totul) => Json.Scrie(new Dictionary<string, object>
        {
            ["versiune"] = Versiune,
            ["loc"] = a.loc,
            ["vedere"] = a.vedere,
            ["ora"] = a.ora,
            ["vreme"] = a.vreme,
            ["motiv"] = totul ? a.motiv : null,
            ["scrisa"] = totul ? a.scrisa.ToString(k_Data, CultureInfo.InvariantCulture) : null,
            ["calatorie"] = a.calatorie,
            ["stare"] = stare,
        });

        static void Pe(string text)
        {
            Directory.CreateDirectory(Dosar);
            var vechi = Fisiere();
            string bun = Path.Combine(Dosar, $"{k_Nume}{(vechi.Count > 0 ? Numarul(vechi[0]) : 0) + 1:0000}{k_Fel}"), ciorna = bun + ".tmp";
            using (var f = new FileStream(ciorna, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var octeti = new UTF8Encoding(false).GetBytes(text);
                f.Write(octeti, 0, octeti.Length);
                f.Flush(true);   // on the disk itself, before it takes its name
            }
            File.Move(ciorna, bun);
            s_Capete.Remove(Path.GetFileName(bun));   // (a number used before, by a file deleted since)
            // only this journey's older ones go
            vechi.Insert(0, bun);
            var ale = AleCui(vechi);
            foreach (var f in vechi.Where(f => ale[f] == ale[bun]).Skip(Pastrate))
                try { File.Delete(f); }
                catch (Exception) { }   // (held open by someone: it goes at the next save)
        }

        // ---------------------------------------------------------------- reading

        /// <summary>The newest save that can be read, without loading it; null = none. <paramref name="sarite"/>: why the
        /// newer ones were passed over, in words for the player (null = the newest is good, or there are no files).</summary>
        public static Antet CeaMaiNoua(out string sarite)
        {
            sarite = null;
            foreach (var f in Fisiere())
                try { return Citeste(f).antet; }
                catch (Exception e) { sarite ??= e is PreaNoua ? "e dintr-o versiune mai nouă a jocului" : "nu s-a putut citi"; }
            return null;
        }

        /// <summary>The journey read from the disk: a new game, then its state put back, then what the scene has to open
        /// with. The caller loads the scene (<see cref="Joc.Continua"/>). <paramref name="care"/>: that journey (null = the last one
        /// saved). False = no file can be read; nothing changed.</summary>
        public static bool Incarca(Antet care = null)
        {
            foreach (var f in care != null ? new List<string> { care.fisier } : Fisiere())
            {
                Antet a;
                Dictionary<string, object> stare;
                try { (a, stare) = Citeste(f); }
                catch (Exception e)
                {
                    Debug.LogWarning($"{Path.GetFileName(f)} can't be read: {e.Message}");
                    continue;
                }
                Joc.DeLaInceput();
                var necazuri = new List<string>();
                StareaJocului.Pune(stare, necazuri);
                Spune($"Left out of {Path.GetFileName(f)}", necazuri);
                SatNavigare.Cerut = a.vedere;
                MomentulZilei.OraCeruta = a.ora;
                MomentulZilei.CerutaVreme = a.vreme;
                Ultima = a;
                s_Calatoria = a.calatorie;
                s_CeE = Textul(a, StareaJocului.Aduna(new List<string>()), false);
                return true;
            }
            return false;
        }

        class PreaNoua : Exception
        {
            public PreaNoua(int versiune) : base($"it has version {versiune}, this game knows up to {Versiune}") { }
        }

        // a file, brought to this version
        static (Antet antet, Dictionary<string, object> stare) Citeste(string fisier)
        {
            var tot = Json.Citeste(File.ReadAllText(fisier)) as Dictionary<string, object> ?? throw new FormatException("it is no save");
            Adu(tot, k_Pasi);
            DateTime.TryParseExact(tot["scrisa"] as string, k_Data, CultureInfo.InvariantCulture, DateTimeStyles.None, out var scrisa);
            var a = new Antet
            {
                loc = tot["loc"] as string,
                vedere = tot["vedere"] as string,
                ora = Convert.ToSingle(tot["ora"], CultureInfo.InvariantCulture),
                vreme = Convert.ToInt32(tot["vreme"], CultureInfo.InvariantCulture),
                motiv = tot["motiv"] as string,
                scrisa = scrisa,
                calatorie = tot.TryGetValue("calatorie", out var c) && c is string id ? id : "v" + Numarul(fisier),
                fisier = fisier,
            };
            var stare = tot["stare"] as Dictionary<string, object> ?? throw new FormatException("it has no state");
            a.grup = stare.TryGetValue("Grupul.s_Membri", out var m) && m is List<object> membri
                ? membri.OfType<Dictionary<string, object>>().Select(x => x.TryGetValue("fisa", out var n) ? n as string : null).Where(n => n != null).ToList()
                : new List<string>();
            a.semne = stare.TryGetValue("Povestea.s_Semne", out var s) && s is List<object> semne ? semne.OfType<string>().ToList() : new List<string>();
            return (a, stare);
        }

        // an older file, a version at a time, up to the last one the steps lead to
        static void Adu(Dictionary<string, object> tot, Action<Dictionary<string, object>>[] pasi)
        {
            int v = Convert.ToInt32(tot["versiune"], CultureInfo.InvariantCulture);
            if (v > pasi.Length + 1) throw new PreaNoua(v);
            if (v < 1) throw new FormatException($"there is no version {v}");
            for (; v <= pasi.Length; v++) pasi[v - 1](tot);
        }

        static void Spune(string ce, List<string> necazuri)
        {
            if (necazuri.Count > 0) Debug.LogWarning($"{ce}:\n{string.Join("\n", necazuri)}");
        }
    }
}
