// The village of Baum (Act 2): one scene with its views (the map, the zones, the places), from text specs, as in Act 1.
// Outside Assets/; run in the open Editor (the scene is made beside the open one, saved and closed: the open one stays):
//   unity command script run --file Tools/unity/SatBuilder.cs --entry SatBuilder.Build --args '["Surse/Baum/sat.txt"]'
// First the pictures of each view, with Tools/img/sat_imagini.py (they bring asezare.txt, where each one goes).
//
// sat.txt (one "key=value" per line; "#" starts a comment):
//   scene=Assets/Scenes/X.unity          the scene, made anew each time (and put in the Build Settings)
//   moments=<file>                        the times of day (MomentulZilei): moment=<name>|<light>|<strength>||<fires 0..1>|<night 0..1>
//                                         (the night is how much the night pictures cover the day ones), start=, fade=,
//                                         amurg=<light>|<strength> (what the day's darken towards until the night's come)
//   theme=<TemaInterfata asset>           the interface's theme (the fight's)
//   items=<ObiecteGrup asset>             the group's fight items (the inventory shows them)
//   program=<file>                        who is where by the hour: <place>|<from hour>|<to hour>|<line on the card>; and
//                                         who each one is, and what there is to do at a thing, for the cards (cine=, lucru=)
//   start=<view id>                       the view at start
//   steps=<audio>   door=<audio>          the sounds of going between views (map ↔ zone; zone ↔ room)
//   at_hour=<audio>|<hour>|<volume>       a sound once a day, outside (the cock at dawn, the church bell at noon)
//   view=<id>|<name>|<parent view or empty>|<view spec>|<pictures folder>|<inside 0/1>[|<weather shows 0/1>]
//         (the weather shows outside by default; not inside, nor under the kitchen's lean-to)
//         the view spec is the one Tools/img/sat_imagini.py read (Surse/Baum/harta.txt): its fundal=, piesa=, varianta=,
//         loc=, contur= make the view; and, here only:
//         repaus=<day>|<night>   repaus_loc=<place>|<day>|<night>   how much the outlines glow without the mouse
//         blocat=<place>|<place in the program>|<line of the program>|<what Vale says>   locked while that line holds
//         fundal_dupa=<sign of the story>|...    the background once the sign is set (FundalDupaSemn): sat_imagini.py
//         makes its pictures from the patches in the rest of the line (the sector's map with the bridge free)
//         the sector's map (Surse/Sector7/sector.txt): sector_ore=, sector_zi=, sector_start=, sector_loc=, sector_nod=,
//         sector_drum=, sector_popas= (described there) make its HartaSectorului: the places, the ways between them, the hours of
//         walking, the named stops of the nights
//   sound=<view>|<day>|<night or empty>|<volume>|<night volume>|<muffled 0..2>|<at night>|<layer or empty>|<layer volume>
//         (a view with no sound line hears its zone's, a zone the map's)
//   sound_hour=<view>|<audio>|<from>|<to>|<volume>|<muffled 0..2>   another sound between two hours (the first that holds)
//   sound_layer=<view>|<from>|<to>         the layer of its sound= plays only between these hours (the inn's music)
//   file_volume=<audio>|<factor>           how loud a file is against the others (Act 1: volume_sunete.json)
//   locked=<audio>                         a locked door
//   weather=<file>                         rain and fog (MomentulZilei's weather, key V), from a file of lines:
//         vreme=<name>|<light left 0..1>|<greyer 0..1>|<fog 0..1>|<rain 0..1>|<torch light left>[|<sky covered 0..1>]   start=<1-based>
//         nori_noaptea=<colour of the clouds over a night picture>   (a place whose folder has cer_ploaie.png gets the bad
//         weather's sky, cer_ploaie_noapte.png its night's, cer_ploaie_vz1.png the one of its varianta_fundal= by day:
//         Tools/img/nori_pe_cer.py, NoriPloaie)
//         ceata_desime=<the veil over everything at full fog>   ceata_plutire=<the drifting fog at full fog>
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using FangsHonor.Lumina;
using FangsHonor.Sat;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class SatBuilder
{
    static readonly CultureInfo CI = CultureInfo.InvariantCulture;
    const float Jumatate = 5.4f, LatimeJumatate = 9.6f;

    static Dictionary<string, List<string>> Read(string path)
    {
        var d = new Dictionary<string, List<string>>();
        foreach (var raw in File.ReadAllLines(path, Encoding.UTF8))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            var key = line.Substring(0, eq).Trim();
            if (!d.TryGetValue(key, out var l)) d[key] = l = new List<string>();
            l.Add(line.Substring(eq + 1).Trim());
        }
        return d;
    }

    static List<string> All(Dictionary<string, List<string>> d, string k) => d.TryGetValue(k, out var l) ? l : new List<string>();

    /// <summary>A picture for the interface (the dialogue's frame, the portraits): one sprite, centred, with the border it
    /// is sliced by (left, bottom, right, top, in its pixels).</summary>
    static Sprite SpriteUi(string png, Vector4 margine)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(png) ?? throw new Exception("no image " + png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Center;
        s.spritePixelsPerUnit = 100f;
        s.spriteMeshType = SpriteMeshType.FullRect;
        s.spriteBorder = margine;
        s.mipmapEnabled = true;
        s.filterMode = FilterMode.Trilinear;
        s.wrapMode = TextureWrapMode.Clamp;
        s.alphaIsTransparency = true;
        imp.SetTextureSettings(s);
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        imp.maxTextureSize = Mathf.Max(w, h) > 2048 ? 4096 : 2048;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(png) ?? throw new Exception("no sprite " + png);
    }

    /// <summary>
    /// The dialogues as in Act 1 (Surse/Baum/dialoguri.txt; the format is at its top): the people (om=), how a talk
    /// with each starts (start=), the answers to "Ce mai faci?" (vorba=), their menus (meniu=), and the branches: after
    /// "=== id", the lines ("cine emoție: text", "vale (gând): text"), the effects ("! ..."), the choices
    /// ("> text | cere | efecte -> ramura") and what follows ("-> ramura", "-> sfarsit").
    /// </summary>
    static void Dialoguri(string path, PovesteaSat p)
    {
        PovesteaSat.Ramura r = null;
        string asteapta = null;   // effects written before the branch's first line
        int nr = 0;
        foreach (var raw in File.ReadAllLines(path, Encoding.UTF8))
        {
            nr++;
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            string Unde() => $"{path}:{nr}";
            if (line.StartsWith("==="))
            {
                var cap = line.Substring(3).Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (cap.Length == 0) throw new Exception("a branch without a name at " + Unde());
                if (p.RamuraCu(cap[0]) != null) throw new Exception($"branch {cap[0]} twice, at {Unde()}");
                r = new PovesteaSat.Ramura { id = cap[0], sfarsit = cap.Contains("sfarsit") };
                p.ramuri.Add(r);
                asteapta = null;
                continue;
            }
            int eq = line.IndexOf('=');
            string cheie = eq > 0 ? line.Substring(0, eq).Trim() : "";
            if (cheie is "om" or "start" or "vorba" or "meniu" or "marfa" || r == null)
            {
                if (eq <= 0 || !(cheie is "om" or "start" or "vorba" or "meniu" or "marfa")) throw new Exception("not understood: " + Unde());
                var f = F(line.Substring(eq + 1));
                string C(int i) => i < f.Length ? f[i] : "";
                switch (cheie)
                {
                    case "om": p.oameni.Add(new PovesteaSat.Om { id = C(0), nume = C(1), intrebare = C(2), portret = C(3), iesire = C(4) }); break;
                    case "start": p.starturi.Add(new PovesteaSat.Start { cine = C(0), cere = C(1), ramuri = C(2).Split(',').Select(x => x.Trim()).Where(x => x != "").ToList() }); break;
                    case "vorba": p.vorbe.Add(new PovesteaSat.Vorba { cine = C(0), cere = C(1), ramura = C(2) }); break;
                    case "meniu": p.meniuri.Add(new PovesteaSat.Meniu { cine = C(0), text = C(1), cere = C(2), efecte = C(3), ramura = C(4), semn = C(5) }); break;
                    case "marfa": Marfa(f, p, Unde()); break;
                    default: throw new Exception("not understood: " + Unde());
                }
                continue;
            }
            if (line.StartsWith("->"))
            {
                var spre = line.Substring(2).Trim();
                if (spre == "sfarsit") r.sfarsit = true;
                else if (spre != "meniu") r.apoi = spre;
                continue;
            }
            if (line.StartsWith(">"))
            {
                var corp = line.Substring(1);
                string spre = "";
                int sag = corp.LastIndexOf("->", StringComparison.Ordinal);
                if (sag >= 0)
                {
                    spre = corp.Substring(sag + 2).Trim();
                    corp = corp.Substring(0, sag);
                }
                var f = corp.Split('|').Select(x => x.Trim()).ToArray();
                var a = new PovesteaSat.Alegere { text = f[0], cere = f.Length > 1 ? f[1] : "", efecte = f.Length > 2 ? f[2] : "" };
                if (spre is "închide" or "inchide" or "sfarsit") a.inchide = true;
                else if (spre != "meniu") a.spre = spre;
                r.alegeri.Add(a);
                continue;
            }
            if (line.StartsWith("!"))
            {
                var ef = line.Substring(1).Trim();
                if (r.replici.Count > 0)
                {
                    var ult = r.replici[r.replici.Count - 1];
                    ult.efecte = string.IsNullOrEmpty(ult.efecte) ? ef : ult.efecte + ";" + ef;
                }
                else asteapta = string.IsNullOrEmpty(asteapta) ? ef : asteapta + ";" + ef;
                continue;
            }
            int dp = line.IndexOf(':');
            if (dp <= 0) throw new Exception("not understood (a line needs „cine: text”): " + Unde());
            var cine = line.Substring(0, dp).Trim();
            bool gand = cine.Contains("(gând)") || cine.Contains("(gand)");
            cine = cine.Replace("(gând)", "").Replace("(gand)", "").Trim();
            var cuv = cine.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var rep = new PovesteaSat.Replica
            {
                cine = cuv.Length > 0 && cuv[0] != "-" ? cuv[0] : "",
                emotie = cuv.Length > 1 ? cuv[1] : "",
                text = line.Substring(dp + 1).Trim(),
                gand = gand,
                efecte = asteapta ?? "",
            };
            asteapta = null;
            r.replici.Add(rep);
        }
        // every branch named somewhere must be there
        foreach (var x in p.ramuri)
        {
            if (!string.IsNullOrEmpty(x.apoi) && p.RamuraCu(x.apoi) == null) throw new Exception($"branch {x.id} goes on to {x.apoi}, which is not there");
            foreach (var a in x.alegeri)
                if (!string.IsNullOrEmpty(a.spre) && p.RamuraCu(a.spre) == null) throw new Exception($"branch {x.id}: a choice leads to {a.spre}, which is not there");
        }
        foreach (var s in p.starturi)
            foreach (var id in s.ramuri)
                if (p.RamuraCu(id) == null) throw new Exception($"start of {s.cine}: no branch {id}");
        foreach (var v in p.vorbe) if (p.RamuraCu(v.ramura) == null) throw new Exception($"vorba of {v.cine}: no branch {v.ramura}");
        foreach (var m in p.meniuri) if (!string.IsNullOrEmpty(m.ramura) && p.RamuraCu(m.ramura) == null) throw new Exception($"menu of {m.cine}: no branch {m.ramura}");
    }

    /// <summary>What someone sells or buys, a row for each thing (marfa=, in both files of talks; the format is at their
    /// top): who, what (ratii, lemne, a food or a drink of Ratia, or a fight item by its name), his price, what he gives
    /// for one, when, and what he says afterwards.</summary>
    static void Marfa(string[] f, PovesteaSat p, string unde)
    {
        string C(int i) => i < f.Length ? f[i] : "";
        int Bani(string s) => s == "" ? 0 : int.TryParse(s, NumberStyles.Integer, CI, out int n) && n > 0 ? n : throw new Exception($"„{s}” is not a price, at {unde}");
        string id = C(1);
        if (id == "") throw new Exception("goods without a name at " + unde);
        if (id != "ratii" && id != "lemne" && Ratia.Al(id) == null) id = "obiect:" + id;
        var m = new PovesteaSat.Marfa { cine = C(0), id = id, pret = Bani(C(2)), da = Bani(C(3)), cere = C(4), vorba = C(5) };
        if (m.pret == 0 && m.da == 0) throw new Exception($"{m.cine} neither sells nor buys {C(1)}, at {unde}");
        p.marfa.Add(m);
    }

    /// <summary>With which face somebody says what a talk opens with, or what follows a choice (chip=, in the hamlet's talks;
    /// the format is at their top). The face must be among the portraits.</summary>
    static void Chip(string[] f, PovesteaSat p, string unde)
    {
        var d = p.discutii.Find(x => x.id == f[0]) ?? throw new Exception("no such talk: " + unde);
        if (f.Length < 2 || !p.portrete.Any(x => x.cine == d.cine && x.emotie == f[1])) throw new Exception("no such portrait: " + unde);
        if (f.Length < 3 || f[2] == "") d.emotie = f[1];
        else (d.optiuni.Find(o => o.text == f[2]) ?? throw new Exception("no such choice: " + unde)).emotie = f[1];
    }

    /// <summary>The goods and the talks hold together: each thing exists, whoever has goods has a choice that opens them
    /// (the effect „magazin”) and the other way round, and the branch he goes on with is there.</summary>
    static void VerificaMarfa(PovesteaSat p, FangsHonor.Lupta.ObiecteGrup obiecte)
    {
        bool Deschide(string efecte) => (efecte ?? "").Split(';').Any(x => x.Trim() == "magazin");
        var cuMagazin = p.meniuri.Where(m => Deschide(m.efecte)).Select(m => m.cine)
            .Concat(p.discutii.Where(d => d.optiuni.Any(o => Deschide(o.efecte))).Select(d => d.cine)).ToList();
        foreach (var cine in cuMagazin)
            if (p.marfa.All(m => m.cine != cine)) throw new Exception($"{cine} opens his goods, but has no marfa= row");
        foreach (var m in p.marfa)
        {
            if (!cuMagazin.Contains(m.cine)) throw new Exception($"{m.cine} has goods, but none of his choices opens them (the effect magazin)");
            if (m.id.StartsWith("obiect:") && (obiecte == null || !obiecte.obiecte.Any(o => o != null && "obiect:" + o.nume == m.id))) throw new Exception($"{m.cine} sells or buys something that is not there: {m.id.Substring(7)}");
            if (m.vorba != "" && !m.vorba.Contains(' ') && p.RamuraCu(m.vorba) == null) throw new Exception($"{m.cine}, {m.id}: no branch {m.vorba}");
        }
    }

    /// <summary>The missions (Surse/Baum/misiuni_baum.txt has the format at its top), kept in Assets/Resources/Misiuni.asset,
    /// where every scene finds them.</summary>
    static List<ListaMisiuni.Misiune> Misiuni(List<string> fisiere)
    {
        const string cale = "Assets/Resources/Misiuni.asset";
        var l = new List<ListaMisiuni.Misiune>();
        foreach (var fis in fisiere)
        {
            int nr = 0;
            foreach (var raw in File.ReadAllLines(fis, Encoding.UTF8))
            {
                nr++;
                var line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) throw new Exception($"not understood: {fis}:{nr}");
                string cheie = line.Substring(0, eq).Trim();
                var f = F(line.Substring(eq + 1));
                string C(int i) => i < f.Length ? f[i] : "";
                if (cheie == "misiune")
                {
                    if (l.Any(x => x.id == C(0))) throw new Exception($"mission {C(0)} twice, at {fis}:{nr}");
                    l.Add(new ListaMisiuni.Misiune { id = C(0), titlu = C(1), text = C(2), principala = C(3) == "1", dela = C(4) });
                    continue;
                }
                var cui = C(0).Split('/');
                var m = l.Find(x => x.id == cui[0]) ?? throw new Exception($"no mission {cui[0]}, at {fis}:{nr}");
                if (cheie == "pas")
                {
                    string id = C(3) != "" ? C(3) : (m.pasi.Count + 1).ToString();
                    if (m.pasi.Any(x => x.id == id)) throw new Exception($"step {m.id}/{id} twice, at {fis}:{nr}");
                    m.pasi.Add(new ListaMisiuni.Pas { text = C(1), semne = C(2), id = id, doar = C(4) });
                    continue;
                }
                var v = new ListaMisiuni.Varianta { cere = C(1), text = C(2) };
                if (v.text == "") throw new Exception($"a text is missing at {fis}:{nr}");
                if (cui.Length == 1)
                {
                    (cheie switch
                    {
                        "despre" => m.despre, "ramas" => m.ramas, "ales" => m.ales, "incheiere" => m.incheiere,
                        _ => throw new Exception($"not understood: {fis}:{nr}"),
                    }).Add(v);
                    continue;
                }
                var p = m.pasi.Find(x => x.id == cui[1]) ?? throw new Exception($"no step {C(0)}, at {fis}:{nr}");
                (cheie switch
                {
                    "acum" => p.acum, "facut" => p.facut, "sfat" => p.sfat, "ajutor" => p.ajutor, "unde" => p.unde, "cine" => p.cine,
                    _ => throw new Exception($"not understood: {fis}:{nr}"),
                }).Add(v);
            }
        }
        var a = AssetDatabase.LoadAssetAtPath<ListaMisiuni>(cale);
        if (a == null)
        {
            a = ScriptableObject.CreateInstance<ListaMisiuni>();
            AssetDatabase.CreateAsset(a, cale);
        }
        a.misiuni = l;
        EditorUtility.SetDirty(a);
        AssetDatabase.SaveAssetIfDirty(a);
        return l;
    }

    /// <summary>Only the missions' words, without making the scene again (a text changed in a misiuni= file):
    ///   --entry SatBuilder.DoarMisiunile --args '["Surse/Baum/sat.txt"]'</summary>
    public static string DoarMisiunile(string spec) => $"{Misiuni(All(Read(spec), "misiuni")).Count} missions written";

    static string[] F(string line) => line.Split('|').Select(x => x.Trim()).ToArray();

    /// <summary>A line's story condition: its field starting with "?" ("?fara=kaia_plecata"), and the fields without it.</summary>
    static string Cond(ref string[] f)
    {
        var c = f.FirstOrDefault(x => x.StartsWith("?"));
        if (c == null) return "";
        f = f.Where(x => !x.StartsWith("?")).ToArray();
        return c.Substring(1).Trim();
    }
    static float P(string s) => float.Parse(s, CI);
    static Color Hex(string s) => ColorUtility.TryParseHtmlString(s.Trim(), out var c) ? c : throw new Exception("not a colour: " + s);

    /// <summary>A picture made by sat_imagini.py: one sprite, its top left corner as pivot, as many pixels per unit as
    /// its scale says (100 at 1080) and, for the pieces you can click, a physics shape from its outline. Smaller copies of
    /// it (mipmaps) only when it is drawn much smaller than painted: with them Unity compresses a picture only if its
    /// sides are powers of two, and none is, so it would stay whole in memory, five times as large.</summary>
    static Sprite Import(string png, float scara, bool forma)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(png) ?? throw new Exception("no image " + png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = new Vector2(0f, 1f);
        s.spritePixelsPerUnit = 100f * scara;
        s.spriteMeshType = forma ? SpriteMeshType.Tight : SpriteMeshType.FullRect;
        s.spriteGenerateFallbackPhysicsOutline = forma;
        // one drawn at about half comes in as large as a 2560 × 1440 screen shows it, if that spares its smaller copies
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        int lung = Mathf.Max(w, h), mic = Mathf.NextPowerOfTwo(Mathf.CeilToInt(lung / scara * 4f / 3f));
        bool mica = mic < lung && lung / scara >= 0.6f * mic;
        s.mipmapEnabled = !mica && scara > 1.7f;
        s.filterMode = FilterMode.Trilinear;
        s.wrapMode = TextureWrapMode.Clamp;
        s.alphaIsTransparency = true;
        imp.SetTextureSettings(s);
        imp.maxTextureSize = mica ? mic : lung > 4096 ? 8192 : lung > 2048 ? 4096 : 2048;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(png) ?? throw new Exception("no sprite " + png);
    }

    /// <summary>A screen point of the 1920×1080 picture (0..1 each way, 0,0 at the top left) in the scene.</summary>
    public static Vector2 Lume(float x, float y) => new Vector2(x * 2f * LatimeJumatate - LatimeJumatate, Jumatate - y * 2f * Jumatate);

    class Asezare { public float stanga, sus, scara; }

    static Dictionary<string, Asezare> CitesteAsezare(string dosar)
    {
        var d = new Dictionary<string, Asezare>();
        foreach (var raw in File.ReadAllLines(Path.Combine(dosar, "asezare.txt"), Encoding.UTF8))
        {
            if (raw.StartsWith("#") || raw.Trim().Length == 0) continue;
            var f = F(raw);
            d[f[0]] = new Asezare { stanga = P(f[1]), sus = P(f[2]), scara = P(f[3]) };
        }
        return d;
    }

    static SpriteRenderer Pune(string dosar, Dictionary<string, Asezare> az, string nume, Transform parinte, int ordine, bool forma, Material mat = null)
    {
        if (!az.TryGetValue(nume, out var a)) throw new Exception($"{nume} is not in {dosar}/asezare.txt (run Tools/img/sat_imagini.py)");
        var go = new GameObject(nume);
        go.transform.SetParent(parinte, false);
        go.transform.position = new Vector3(a.stanga / 100f - LatimeJumatate, Jumatate - a.sus / 100f, 0f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Import($"{dosar}/{nume}.png", a.scara, forma);
        sr.sortingOrder = ordine;
        if (mat != null) sr.sharedMaterial = mat;
        return sr;
    }

    /// <summary>Leaves out the holes of someone's shape (between an arm and the body): a click there is still on him.</summary>
    static void FaraGauri(PolygonCollider2D c)
    {
        var cai = Enumerable.Range(0, c.pathCount).Select(i => c.GetPath(i)).ToList();
        bool In(Vector2 p, Vector2[] cale)
        {
            bool da = false;
            for (int i = 0, j = cale.Length - 1; i < cale.Length; j = i++)
                if (cale[i].y > p.y != cale[j].y > p.y && p.x < (cale[j].x - cale[i].x) * (p.y - cale[i].y) / (cale[j].y - cale[i].y) + cale[i].x) da = !da;
            return da;
        }
        var bune = cai.Where(a => a.Length > 2 && !cai.Any(b => b != a && b.Length > 2 && In(a[0], b))).ToList();
        if (bune.Count == 0 || bune.Count == cai.Count) return;
        c.pathCount = bune.Count;
        for (int i = 0; i < bune.Count; i++) c.SetPath(i, bune[i]);
    }

    const string VantPath = "Assets/Art/Baum/Efecte/Vant.mat";

    /// <summary>A wind material of its own (the awnings move less and in more waves than the washing).</summary>
    static Material VantMat(string id, float departe, float unde, float viteza)
    {
        string path = $"Assets/Art/Baum/Efecte/Vant_{id}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(VantMat()) { name = "Vant_" + id };
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetVector("_Unde", new Vector4(departe, unde, viteza, 0.25f));
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Material VantMat()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(VantPath);
        if (mat != null) return mat;
        var sh = Shader.Find("FangsHonor/Vant") ?? throw new Exception("no shader FangsHonor/Vant (Assets/Shaders/Vant.shader)");
        mat = new Material(sh) { name = "Vant" };
        mat.SetVector("_Unde", new Vector4(0.012f, 3f, 1.3f, 0.25f));
        Directory.CreateDirectory(Path.GetDirectoryName(VantPath));
        AssetDatabase.CreateAsset(mat, VantPath);
        return mat;
    }

    static Material Neluminat => AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Unlit-Default.mat");

    const string StralucirePath = "Assets/Art/Baum/Efecte/Stralucire.mat";

    // the glow of what can be clicked: unlit, its alpha brought near Act 1's look (Assets/Shaders/Stralucire.shader)
    static Material Stralucire()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(StralucirePath);
        if (mat != null) return mat;
        var sh = Shader.Find("FangsHonor/Stralucire") ?? throw new Exception("no shader FangsHonor/Stralucire (Assets/Shaders/Stralucire.shader)");
        mat = new Material(sh) { name = "Stralucire" };
        mat.SetFloat("_Gama", 1.4f);
        Directory.CreateDirectory(Path.GetDirectoryName(StralucirePath));
        AssetDatabase.CreateAsset(mat, StralucirePath);
        return mat;
    }

    public static string Build(string specPath)
    {
        var spec = Read(specPath);
        var log = new StringBuilder();
        string scenePath = spec["scene"][0];

        // made beside the open scene, which stays open and active; if the open scene is this one (and saved), it is
        // made anew in its place, so it stays open with what is new
        var inainte = SceneManager.GetActiveScene();
        var deschisa = SceneManager.GetSceneByPath(scenePath);
        if (deschisa.IsValid() && deschisa.isLoaded)
        {
            if (deschisa.isDirty) throw new Exception(scenePath + " is open with unsaved changes: nothing was done");
            if (SceneManager.sceneCount > 1) throw new Exception(scenePath + " is open with other scenes: nothing was done");
            var noua = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Construieste(spec, log);
            EditorSceneManager.SaveScene(noua, scenePath);
            log.Append("made anew in place of the open one; ");
        }
        else
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                Construieste(spec, log);
                EditorSceneManager.SaveScene(scene, scenePath);
            }
            finally
            {
                if (inainte.IsValid()) SceneManager.SetActiveScene(inainte);
                EditorSceneManager.CloseScene(scene, true);
            }
        }
        var inBuild = EditorBuildSettings.scenes.ToList();
        if (!inBuild.Any(s => s.path == scenePath))
        {
            inBuild.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = inBuild.ToArray();
            log.Append("added to the Build Settings; ");
        }
        return $"{scenePath}: {log}";
    }

    static void Construieste(Dictionary<string, List<string>> spec, StringBuilder log)
    {
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = Jumatate;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.AddComponent<UniversalAdditionalCameraData>();
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 0f, -10f);

        var global = new GameObject("Global Light 2D").AddComponent<Light2D>();
        global.lightType = Light2D.LightType.Global;
        global.targetSortingLayers = SortingLayer.layers.Select(l => l.id).ToArray();

        // the times of day
        var mz = new GameObject("Momentul zilei").AddComponent<MomentulZilei>();
        mz.luminaGenerala = global;
        var m = Read(spec["moments"][0]);
        foreach (var line in m["moment"])
        {
            var f = F(line);
            mz.momente.Add(new MomentulZilei.Moment
            {
                nume = f[0], lumina = Hex(f[1]), intensitate = P(f[2]), straturi = new Color[0], torte = P(f[4]), stele = P(f[5]),
            });
        }
        mz.laPornire = m.TryGetValue("start", out var st) ? int.Parse(st[0], CI) - 1 : 0;
        if (m.TryGetValue("fade", out var fd)) mz.durata = P(fd[0]);
        // the night is made of pictures here: until they come, the day's darken towards this light (amurg=<light>|<strength>)
        mz.noaptePictata = true;
        var am = F(m["amurg"][0]);
        mz.amurg = new MomentulZilei.Moment { nume = "Amurg", lumina = Hex(am[0]), intensitate = P(am[1]), straturi = new Color[0], torte = 1f };
        log.Append($"times of day: {string.Join(", ", mz.momente.Select(x => x.nume))}; ");

        var nav = new GameObject("Satul").AddComponent<SatNavigare>();
        nav.cam = cam;
        nav.start = spec.TryGetValue("start", out var sv) ? sv[0] : "harta";
        var ui = nav.gameObject.AddComponent<InterfataSat>();
        ui.tema = AssetDatabase.LoadAssetAtPath<FangsHonor.Interfata.TemaInterfata>(spec["theme"][0]) ?? throw new Exception("no theme " + spec["theme"][0]);
        if (spec.TryGetValue("items", out var itv))
            ui.obiecte = AssetDatabase.LoadAssetAtPath<FangsHonor.Lupta.ObiecteGrup>(itv[0]) ?? throw new Exception("no group items " + itv[0]);
        nav.interfata = ui;
        var amb = nav.gameObject.AddComponent<AmbiantaSat>();
        nav.ambianta = amb;
        amb.pasi = Sunet(All(spec, "steps").FirstOrDefault());
        amb.usa = Sunet(All(spec, "door").FirstOrDefault());
        amb.usaIncuiata = Sunet(All(spec, "locked").FirstOrDefault());
        foreach (var line in All(spec, "file_volume"))
        {
            var f = F(line);
            amb.volumeFisiere.Add(new AmbiantaSat.VolumFisier { sunet = Sunet(f[0]), cat = P(f[1]) });
        }
        foreach (var line in All(spec, "at_hour"))
        {
            var f = F(line);
            amb.laOre.Add(new AmbiantaSat.LaOra { sunet = Sunet(f[0]), ora = P(f[1]), volum = P(f[2]) });
        }
        var prog = nav.gameObject.AddComponent<ProgramSat>();
        if (spec.TryGetValue("program", out var pv))
            foreach (var line in Read(pv[0]).TryGetValue("p", out var pl) ? pl : new List<string>())
            {
                var f = F(line);
                prog.intrari.Add(new ProgramSat.Intrare { loc = f[0], de = Ora(f[1]), pana = Ora(f[2]), text = f[3], cere = f.Length > 4 ? f[4] : "" });
            }
        // who they are and where their faces are in their pictures; what there is to do at a thing and what a click does
        if (spec.TryGetValue("program", out var pc))
        {
            var fp = Read(pc[0]);
            Vector3 Cerc(string[] f, int i)
            {
                if (f.Length <= i || f[i] == "") return Vector3.zero;
                var n = f[i].Split(',').Select(P).ToArray();
                return new Vector3(n[0], n[1], n[2]);
            }
            foreach (var f in All(fp, "cine").Select(F))
                prog.cine.Add(new ProgramSat.Cine { id = f[0], ce = f[1], portret = Cerc(f, 2), imagine = Cerc(f, 3) });
            foreach (var f in All(fp, "lucru").Select(F))
                prog.cine.Add(new ProgramSat.Cine { id = f[0], ce = f[1], fapta = f.Length > 2 ? f[2] : "" });
            foreach (var f in All(fp, "azi").Select(F))
                prog.azi.Add(new ProgramSat.Azi { cine = f[0], ramura = f[1], text = f.Length > 2 ? f[2] : "", semn = f.Length > 3 ? f[3] : "" });
        }

        if (spec.TryGetValue("weather", out var wv)) Vreme(wv[0], mz, nav, log);

        // the talks with the people and the missions they give (PovesteaSat): discutii=<file>, misiuni=<file>
        var poveste = nav.gameObject.AddComponent<PovesteaSat>();
        foreach (var fis in All(spec, "discutii"))
        {
            var povFis = Read(fis);
            foreach (var povL in All(povFis, "discutie"))
            {
                var povF = F(povL);
                poveste.discutii.Add(new PovesteaSat.Discutie { id = povF[0], cine = povF[1], cere = povF[2], titlu = povF[3], text = povF[4] });
            }
            foreach (var povL in All(povFis, "optiune"))
            {
                var povF = F(povL);
                var povD = poveste.discutii.Find(x => x.id == povF[0]) ?? throw new Exception("option for no talk " + povF[0]);
                povD.optiuni.Add(new Calatoria.Optiune
                {
                    text = povF[1], cine = povF[2], cere = povF[3], efecte = povF[4],
                    urmare = povF.Length > 5 ? povF[5] : "", apoi = povF.Length > 6 ? povF[6] : "",
                });
            }
            foreach (var povL in All(povFis, "marfa")) Marfa(F(povL), poveste, $"{fis}, marfa={povL}");
        }
        // the dialogues as in Act 1 (decided by the author, 19 December 2026): dialoguri=<file>, the portraits and the
        // frame (dialog_portrete=, dialog_chenar=), and how the act begins (inceput=<view>|<branch>)
        foreach (var fis in All(spec, "dialoguri")) Dialoguri(fis, poveste);
        if (spec.TryGetValue("dialog_portrete", out var dpv))
            foreach (var png in Directory.GetFiles(dpv[0], "*.png").Select(x => x.Replace('\\', '/')).OrderBy(x => x))
            {
                var nume = Path.GetFileNameWithoutExtension(png);
                int sub = nume.LastIndexOf('_');
                if (sub <= 0) continue;
                poveste.portrete.Add(new PovesteaSat.Portret { cine = nume.Substring(0, sub), emotie = nume.Substring(sub + 1), imagine = SpriteUi(png, Vector4.zero) });
            }
        foreach (var fis in All(spec, "discutii"))
            foreach (var c in All(Read(fis), "chip")) Chip(F(c), poveste, $"{fis}, chip={c}");
        if (spec.TryGetValue("dialog_chenar", out var dcv))
        {
            string d = dcv[0];
            poveste.dialogChenar = SpriteUi(d + "/ui_dialog.png", new Vector4(40, 40, 40, 40));
            poveste.dialogNume = SpriteUi(d + "/ui_nume.png", new Vector4(16, 16, 16, 16));
            poveste.dialogAlegere = SpriteUi(d + "/ui_alegere.png", new Vector4(16, 16, 16, 16));
            poveste.dialogAlegereSub = SpriteUi(d + "/ui_alegere_hover.png", Vector4.zero);
            poveste.dialogOrnament = SpriteUi(d + "/ui_dialog_ornament.png", Vector4.zero);
            poveste.dialogSageata = SpriteUi(d + "/ui_dialog_sageata.png", Vector4.zero);
        }
        if (spec.TryGetValue("inceput", out var incv)) poveste.laInceput = incv[0];
        log.Append($"{poveste.oameni.Count} people to talk with, {poveste.ramuri.Count} dialogue branches, {poveste.portrete.Count} portraits; ");
        var misiuni = Misiuni(All(spec, "misiuni"));
        foreach (var povD2 in poveste.discutii)
            foreach (var povO in povD2.optiuni)
            {
                if (!string.IsNullOrEmpty(povO.apoi) && poveste.discutii.All(x => x.id != povO.apoi))
                    throw new Exception($"talk {povD2.id}: option „{povO.text}” goes on with no talk {povO.apoi}");
                var seara = (povO.efecte ?? "").Split(';').Select(x => x.Trim()).FirstOrDefault(x => x.StartsWith("seara="));
                if (seara != null && poveste.RamuraCu(seara.Substring(6)) == null)
                    throw new Exception($"talk {povD2.id}: option „{povO.text}” begins an evening that is no branch: {seara}");
            }
        VerificaMarfa(poveste, ui.obiecte);
        if (poveste.discutii.Count > 0) log.Append($"{poveste.discutii.Count} talks, {misiuni.Count} missions, {poveste.marfa.Count} goods; ");

        var sunete = All(spec, "sound").Select(F).ToDictionary(f => f[0]);
        foreach (var line in All(spec, "view"))
        {
            var f = F(line);
            var v = Vedere(f[0], f[1], f[2], f[3], f[4], f[5] == "1", log);
            v.transform.SetParent(nav.transform, false);
            v.cuVreme = f.Length > 6 && f[6] != "" ? f[6] == "1" : !v.interior;
            if (sunete.TryGetValue(v.id, out var s))
            {
                v.ambiantaZi = Sunet(s[1]);
                v.ambiantaNoapte = Sunet(s[2]);
                v.volum = P(s[3]);
                v.volumNoapte = P(s[4]);
                v.infundat = int.Parse(s[5], CI);
                v.infundatNoapte = int.Parse(s[6], CI);
                v.strat = Sunet(s[7]);
                v.volumStrat = s.Length > 8 && s[8] != "" ? P(s[8]) : 1f;
            }
            foreach (var sl in All(spec, "sound_layer").Select(F).Where(x => x[0] == v.id)) v.stratOre = new Vector2(Ora(sl[1]), Ora(sl[2]));
            foreach (var so in All(spec, "sound_hour").Select(F).Where(x => x[0] == v.id))
                v.laOre.Add(new VedereSat.SunetLaOra { sunet = Sunet(so[1]), de = Ora(so[2]), pana = Ora(so[3]), volum = P(so[4]), infundat = int.Parse(so[5], CI) });
            nav.vederi.Add(v);
        }
        // how long the way there takes (as in Act 1, config.timp): 15 minutes to a zone or a map, 2 to a place
        bool EsteHarta(VedereSat x) => x != null && x.GetComponentsInChildren<ZiNoapte>(true).Any(z => z.name.StartsWith("Piesa "));
        foreach (var v in nav.vederi)
            v.minute = v.GetComponentInChildren<HartaSectorului>(true) != null ? 0f   // (the sector's map, from Aldenor's: only looked at)
                : EsteHarta(v) || EsteHarta(nav.vederi.Find(x => x.id == v.parinte)) ? 15f : 2f;
        // a place without a sound of its own has its zone's, a zone without one the map's (as in Act 1)
        foreach (var v in nav.vederi)
        {
            if (v.ambiantaZi != null) continue;
            for (var p = nav.vederi.Find(x => x.id == v.parinte); p != null; p = nav.vederi.Find(x => x.id == p.parinte))
                if (p.ambiantaZi != null)
                {
                    v.ambiantaZi = p.ambiantaZi;
                    v.ambiantaNoapte = p.ambiantaNoapte;
                    v.volum = p.volum;
                    v.volumNoapte = p.volumNoapte;
                    v.infundat = p.infundat;
                    v.infundatNoapte = p.infundatNoapte;
                    if (v.laOre.Count == 0) v.laOre.AddRange(p.laOre);
                    log.Append($"{v.id} hears {p.id}; ");
                    break;
                }
        }
    }

    static Color s_NoriNoaptea = Color.white;   // the bad weather's clouds over the night pictures (nori_noaptea=; read before the views)

    // Rain and fog over the village (the views outside): MomentulZilei mixes them in, over the moment's light.
    static void Vreme(string path, MomentulZilei mz, SatNavigare nav, StringBuilder log)
    {
        var w = Read(path);
        foreach (var line in w["vreme"])
        {
            var f = F(line);
            mz.vremi.Add(new MomentulZilei.Vreme { nume = f[0], lumina = P(f[1]), gri = P(f[2]), ceata = P(f[3]), ploaie = P(f[4]), torte = P(f[5]), nori = f.Length > 6 ? P(f[6]) : 0f });
        }
        mz.vremeLaPornire = w.TryGetValue("start", out var st) ? int.Parse(st[0], CI) - 1 : 0;
        s_NoriNoaptea = w.TryGetValue("nori_noaptea", out var nn) ? Hex(nn[0]) : Color.white;
        var root = new GameObject("Vreme");
        root.transform.SetParent(nav.transform, false);
        nav.vreme = root;
        var fog = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Efecte/Ceata.mat") ?? throw new Exception("no Assets/Art/Efecte/Ceata.mat (FundalBuilder makes it)");
        float lat = LatimeJumatate * 2f + 2f, inalt = Jumatate * 2f + 2f;

        // a veil over everything (a plain sheet: MomentulZilei gives it its white square), and fog drifting over the village
        var sheet = new GameObject("Ceata peste tot");
        sheet.transform.SetParent(root.transform, false);
        sheet.transform.localScale = new Vector3(lat, inalt, 1f);
        var sr = sheet.AddComponent<SpriteRenderer>();
        sr.sharedMaterial = Neluminat;
        sr.sortingOrder = 30600;
        sr.color = Color.clear;
        sr.enabled = false;
        mz.panzeCeata = new[] { sr };
        mz.desimePanze = new[] { P(w["ceata_desime"][0]) };

        var plutind = Particule(root.transform, "Ceata plutind", Vector2.zero, fog, 30550);
        var pm = plutind.main;
        pm.prewarm = true;
        pm.startLifetime = new ParticleSystem.MinMaxCurve(14f, 22f);
        pm.startSpeed = 0f;
        pm.startSize = new ParticleSystem.MinMaxCurve(3.5f, 7f);
        pm.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        pm.maxParticles = 80;
        var pe = plutind.emission;
        pe.rateOverTime = 3.5f;
        var psh = plutind.shape;
        psh.shapeType = ParticleSystemShapeType.Box;
        psh.scale = new Vector3(lat + 6f, inalt, 0.01f);
        var pv = plutind.velocityOverLifetime;
        pv.enabled = true;
        pv.space = ParticleSystemSimulationSpace.World;
        pv.x = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
        pv.y = new ParticleSystem.MinMaxCurve(-0.03f, 0.03f);
        pv.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        var pc = plutind.colorOverLifetime;
        pc.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.6f, 0.3f), new GradientAlphaKey(0.6f, 0.7f), new GradientAlphaKey(0f, 1f) });
        pc.color = g;
        mz.ceataPlutind = new[] { plutind };
        mz.desimePlutire = new[] { P(w["ceata_plutire"][0]) };

        // the rain: streaks over the whole picture, a little slanted (MomentulZilei sets how many and how fast)
        var rain = Particule(root.transform, "Ploaie", new Vector2(1.5f, Jumatate + 1.2f), fog, 30800);
        var rm = rain.main;
        rm.startLifetime = 1f;
        rm.startSpeed = 0f;
        rm.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.09f);
        rm.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.45f), new Color(1f, 1f, 1f, 0.85f));
        rm.maxParticles = 6000;
        var re = rain.emission;
        re.rateOverTime = 0f;
        var rsh = rain.shape;
        rsh.shapeType = ParticleSystemShapeType.Box;
        rsh.scale = new Vector3(lat + 6f, 0.5f, 0.01f);
        var rv = rain.velocityOverLifetime;
        rv.enabled = true;
        rv.space = ParticleSystemSimulationSpace.World;
        rv.x = new ParticleSystem.MinMaxCurve(-3f);
        rv.y = new ParticleSystem.MinMaxCurve(-18f);
        rv.z = new ParticleSystem.MinMaxCurve(0f);
        var rr = rain.GetComponent<ParticleSystemRenderer>();
        rr.renderMode = ParticleSystemRenderMode.Stretch;
        rr.velocityScale = 0.045f;
        rr.lengthScale = 1f;
        mz.ploaie = rain;
        mz.cadere = inalt + 2.5f;
        mz.picaturi = 2600f;

        // splashes on the ground when it pours
        var sp = Particule(root.transform, "Stropi", new Vector2(0f, -0.6f), fog, 30700);
        var sm = sp.main;
        sm.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.25f);
        sm.startSpeed = 0f;
        sm.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.08f);
        sm.maxParticles = 400;
        var se = sp.emission;
        se.rateOverTime = 0f;
        var ssh = sp.shape;
        ssh.shapeType = ParticleSystemShapeType.Box;
        ssh.scale = new Vector3(lat - 2f, inalt - 3f, 0.01f);
        var ssz = sp.sizeOverLifetime;
        ssz.enabled = true;
        ssz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.4f, 1f, 1.3f));
        var sc = sp.colorOverLifetime;
        sc.enabled = true;
        var sg = new Gradient();
        sg.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                   new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0f, 1f) });
        sc.color = sg;
        mz.stropi = sp;
        mz.stropiPeSecunda = 260f;
        log.Append($"weather: {string.Join(", ", mz.vremi.Select(x => x.nume))}; ");
    }

    static float Ora(string s)
    {
        var p = s.Split(':');
        return P(p[0]) + (p.Length > 1 ? P(p[1]) / 60f : 0f);
    }

    static AudioClip Sunet(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path) ?? throw new Exception("no sound " + path);
    }

    /// <summary>A view's spec, with what the author placed in the village editor (Tools/img/sat_editor.py) over it,
    /// from <view>.aranjare.txt beside it: the people's places and sizes, the outline the hens keep to.</summary>
    static Dictionary<string, List<string>> CuAranjare(string specPath)
    {
        var spec = Read(specPath);
        var cale = Path.ChangeExtension(specPath, null) + ".aranjare.txt";
        if (!File.Exists(cale)) return spec;
        var a = Read(cale);
        var locuri = All(a, "personaj_loc").Select(F).ToDictionary(f => f[0]);
        if (spec.TryGetValue("personaj", out var pl))
            for (int i = 0; i < pl.Count; i++)
            {
                var f = F(pl[i]);
                if (!locuri.TryGetValue(f[0], out var l)) continue;
                f[2] = l[1];
                f[3] = l[2];
                f[4] = l[3];
                pl[i] = string.Join("|", f);
            }
        if (a.TryGetValue("gaini_zona", out var gz)) spec["gaini_zona"] = gz;
        // drawn by the author in the village editor: the yards of the hens and pigeons, the walkers' paths and sizes
        foreach (var k in new[] { "curte", "drum", "trecatori_aproape", "trecatori_departe" })
            if (a.TryGetValue(k, out var v)) spec[k] = v;
        // the places' outlines he drew again (the sectors on Aldenor's map), in place of the spec's; a new one only if
        // its place is in the spec
        if (a.TryGetValue("contur", out var ct))
        {
            var aleLui = ct.ToDictionary(l => F(l)[0]);
            var locuriSpec = All(spec, "loc").Select(l => F(l)[0]).ToHashSet();
            var vechi = All(spec, "contur").ToList();
            var ids = vechi.Select(l => F(l)[0]).ToList();
            spec["contur"] = vechi.Select((l, i) => aleLui.TryGetValue(ids[i], out var n) ? n : l)
                .Concat(aleLui.Where(p => !ids.Contains(p.Key) && locuriSpec.Contains(p.Key)).Select(p => p.Value)).ToList();
        }
        return spec;
    }

    static VedereSat Vedere(string id, string nume, string parinte, string specPath, string dosar, bool interior, StringBuilder log)
    {
        var spec = CuAranjare(specPath);
        var az = CitesteAsezare(dosar);
        var root = new GameObject("Vedere " + id);
        var spate = new GameObject("Spate").transform;   // all but the front layer (it moves less with the mouse)
        spate.SetParent(root.transform, false);
        var v = root.AddComponent<VedereSat>();
        v.id = id;
        v.nume = nume;
        v.parinte = parinte;
        v.interior = interior;

        // the background, day under night
        var fundal = new GameObject("Fundal");
        fundal.transform.SetParent(spate, false);
        var zn = fundal.AddComponent<ZiNoapte>();
        var matFundal = spec.TryGetValue("fara_lumina", out var fl) && fl[0] == "1" ? Neluminat : null;
        zn.zi = Pune(dosar, az, "fundal", fundal.transform, 0, false, matFundal);
        if (az.ContainsKey("fundal_noapte")) zn.noapte = Pune(dosar, az, "fundal_noapte", fundal.transform, 5, false, matFundal);
        int vz = 0, vn = 0;
        foreach (var line in All(spec, "varianta_fundal"))
        {
            var f = F(line);
            if (f[3] == "noapte")
            {
                vn++;
                zn.variante.Add(new ZiNoapte.Varianta { imagine = Pune(dosar, az, $"fundal_vn{vn}", fundal.transform, 5 + vn, false, matFundal), de = P(f[1]), pana = P(f[2]) });
            }
            else
            {
                vz++;
                zn.peste.Add(new ZiNoapte.Varianta { imagine = Pune(dosar, az, $"fundal_vz{vz}", fundal.transform, vz, false, matFundal), de = P(f[1]), pana = P(f[2]) });
            }
        }
        // the bad weather's sky, cut out along the roofs and the trees: right over all the pictures of the background
        SpriteRenderer Nori(string nume)
        {
            az[nume] = new Asezare { stanga = 0f, sus = 0f, scara = 1f };
            var nori = Pune(dosar, az, nume, fundal.transform, 9, false, matFundal);
            nori.color = Color.clear;
            nori.enabled = false;
            return nori;
        }
        if (File.Exists($"{dosar}/cer_ploaie.png"))
        {
            var np = Nori("cer_ploaie").gameObject.AddComponent<NoriPloaie>();
            np.noaptea = s_NoriNoaptea;
            if (File.Exists($"{dosar}/cer_ploaie_noapte.png")) np.deNoapte = Nori("cer_ploaie_noapte");
            if (File.Exists($"{dosar}/cer_ploaie_vz1.png"))
            {
                np.deVarianta = Nori("cer_ploaie_vz1");
                np.variante = zn.peste.Select(x => x.imagine).ToArray();
            }
        }
        // the background once a sign of the story is set (fundal_dupa=): the sector's map with the bridge free
        foreach (var f in All(spec, "fundal_dupa").Select(F))
        {
            var fd = fundal.AddComponent<FundalDupaSemn>();
            fd.semn = f[0];
            fd.zi = Import($"{dosar}/fundal_{f[0]}.png", 1f, false);
            if (zn.noapte != null) fd.noapte = Import($"{dosar}/fundal_{f[0]}_noapte.png", 1f, false);
            log.Append($"{id}: another background after {f[0]}; ");
        }

        // the places you can click
        var locuri = new Dictionary<string, TintaSat>();
        foreach (var line in All(spec, "loc"))
        {
            var f = F(line);
            var go = new GameObject("Loc " + f[0]);
            go.transform.SetParent(spate, false);
            var t = go.AddComponent<TintaSat>();
            t.nume = f[1];
            t.loc = f[0];
            t.vedere = f.Length > 2 && f[2] != "-" ? f[2] : "";
            locuri[f[0]] = t;
        }
        foreach (var line in All(spec, "blocat"))
        {
            var f = F(line);
            var t = locuri[f[0]];
            t.blocaje.Add(new TintaSat.Blocaj { loc = f[1], cand = f[2], mesaj = f[3] });
        }

        // the pieces: lower on the picture = in front; "deasupra" over all
        var variante = All(spec, "varianta").Select(F).ToList();
        // who walks in front of a piece and who behind it: its foundation line (temelie=<piece>|<x,y ...>)
        var temelii = All(spec, "temelie").Select(F).ToDictionary(x => x[0], x => x[1]);
        AdancimeHarta adancime = null;
        foreach (var line in All(spec, "piesa"))
        {
            var f = F(line);
            string pid = f[0];
            var t = locuri.TryGetValue(f[1], out var tt) ? tt : throw new Exception($"piece {pid}: no place {f[1]}");
            int ordine = 100 + Mathf.RoundToInt(P(f[3]) * 1000f) * 10 + (f.Length > 7 && f[7] == "deasupra" ? 20000 : 0);
            var piesa = new GameObject("Piesa " + pid);
            piesa.transform.SetParent(t.transform, false);
            var zp = piesa.AddComponent<ZiNoapte>();
            zp.zi = Pune(dosar, az, pid, piesa.transform, ordine, true);
            zp.zi.gameObject.AddComponent<PolygonCollider2D>();
            zp.stingeZiua = true;
            zp.noapte = Pune(dosar, az, pid + "_noapte", piesa.transform, ordine + 1, false);
            int j = 0;
            foreach (var vf in variante.Where(x => x[0] == pid))
            {
                j++;
                zp.variante.Add(new ZiNoapte.Varianta { imagine = Pune(dosar, az, $"{pid}_v{j}", piesa.transform, ordine + 1 + j, false), de = P(vf[2]), pana = P(vf[3]) });
            }
            var gl = Pune(dosar, az, pid + "_contur", piesa.transform, ordine - 1, false, Stralucire());
            gl.color = new Color(1f, 1f, 1f, 0f);
            gl.enabled = false;
            t.straluciri.Add(gl);
            // the night's piece is another picture, a little smaller: round it the day's glow stood out, white
            if (az.ContainsKey(pid + "_noapte_contur"))
            {
                var gn = Pune(dosar, az, pid + "_noapte_contur", piesa.transform, ordine - 1, false, Stralucire());
                gn.color = new Color(1f, 1f, 1f, 0f);
                gn.enabled = false;
                t.straluciriNoapte.Add(gn);
            }

            if (adancime == null) adancime = root.AddComponent<AdancimeHarta>();
            var b = zp.zi.bounds;
            var ap = new AdancimeHarta.Piesa
            {
                nume = pid,
                ordine = ordine,
                cutie = new Vector4((b.min.x + 9.6f) * 100f, (5.4f - b.max.y) * 100f, (b.max.x + 9.6f) * 100f, (5.4f - b.min.y) * 100f),
            };
            if (temelii.TryGetValue(pid, out var tl))
                ap.temelie = tl.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(q => q.Split(',')).Select(q => new Vector2(P(q[0]), P(q[1]))).OrderBy(q => q.x).ToList();
            adancime.piese.Add(ap);
        }

        // the places without a piece: a polygon that glows a little
        foreach (var line in All(spec, "contur"))
        {
            var f = F(line);
            var t = locuri.TryGetValue(f[0], out var tt) ? tt : throw new Exception($"outline: no place {f[0]}");
            var gl = Pune(dosar, az, "contur_" + f[0], t.transform, 30000, false, Stralucire());
            gl.color = new Color(1f, 1f, 1f, 0f);
            var pts = f[1].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(q => q.Split(',')).Select(q => Lume(P(q[0]), P(q[1]))).ToArray();
            var pc = gl.gameObject.AddComponent<PolygonCollider2D>();
            pc.points = pts.Select(p => (Vector2)gl.transform.InverseTransformPoint(p)).ToArray();
            t.straluciri.Add(gl);
            t.vizibila = true;
            t.aprinsa = 0.6f;
        }
        // the ways with their name on a plate, always in sight
        foreach (var line in All(spec, "eticheta"))
        {
            var f = F(line);
            var t = locuri.TryGetValue(f[0], out var tt) ? tt : throw new Exception($"eticheta: no place {f[0]}");
            t.eticheta = f[1];
            t.etichetaLa = new Vector2(P(f[2]), P(f[3]));
        }
        // how much the outlined places glow at rest, by day and by night (repaus=<day>|<night>; Aldenor's map: little)
        if (spec.TryGetValue("repaus", out var rp))
        {
            var f = F(rp[0]);
            foreach (var t in locuri.Values) t.repaus = new Vector2(P(f[0]), P(f[1]));
        }
        // one place apart from the others (repaus_loc=<place>|<day>|<night>): on Aldenor's map, the sector one can go into
        foreach (var f in All(spec, "repaus_loc").Select(F))
            (locuri.TryGetValue(f[0], out var rt) ? rt : throw new Exception("repaus_loc: no place " + f[0])).repaus = new Vector2(P(f[1]), P(f[2]));
        Viata(spec, spate, log, dosar, az);

        // the front layer (the fence, the road), a little depth with the mouse
        if (spec.ContainsKey("paralaxa"))
        {
            var fata = new GameObject("Fata").transform;
            fata.SetParent(root.transform, false);
            var zf = fata.gameObject.AddComponent<ZiNoapte>();
            zf.zi = Pune(dosar, az, "fata", fata, 20000, false);
            if (az.ContainsKey("fata_noapte")) zf.noapte = Pune(dosar, az, "fata_noapte", fata, 20001, false);
            var px = root.AddComponent<ParalaxaSat>();
            px.spate = spate;
            px.fata = fata;
            log.Append("parallax; ");
        }

        // a piece cut out of the background that moves in the wind (the washing on the line)
        foreach (var line in All(spec, "decupaj"))
        {
            var did = F(line)[0];
            var go = new GameObject("Decupaj " + did);
            go.transform.SetParent(spate, false);
            // swinging on a hinge (the tavern's sign), or moving in the wind (the washing, the awnings)
            var leagana = All(spec, "leagana").Select(F).FirstOrDefault(x => x[0] == did);
            Transform tinta = go.transform;
            Material mat = null;
            if (leagana != null)
            {
                go.transform.position = Px(leagana[1], leagana[2]);
                var lg = go.AddComponent<LeganareSat>();
                lg.grade = P(leagana[3]);
                lg.perioada = P(leagana[4]);
                var z0 = new GameObject("Imagini");
                z0.transform.SetParent(go.transform, false);
                tinta = z0.transform;
            }
            else
            {
                var vf = All(spec, "vant").Select(F).FirstOrDefault(x => x[0] == did);
                mat = vf != null ? VantMat(did, P(vf[1]), P(vf[2]), P(vf[3])) : VantMat();
            }
            var zd = tinta.gameObject.AddComponent<ZiNoapte>();
            zd.zi = Pune(dosar, az, did, tinta, 12, false, mat);
            if (mat != null) zd.zi.gameObject.AddComponent<CuLuminaSat>();
            if (az.ContainsKey(did + "_noapte"))
            {
                zd.noapte = Pune(dosar, az, did + "_noapte", tinta, 13, false, mat);
                zd.stingeZiua = true;   // or the day's soft edge shows round it at night, a pale line in the dark
                if (mat != null) zd.noapte.gameObject.AddComponent<CuLuminaSat>();
            }
            var asc = All(spec, "decupaj_ascuns").Select(F).FirstOrDefault(x => x[0] == did);
            if (asc != null) zd.ascuns = new Vector2(P(asc[1]), P(asc[2]));
        }

        // the foreground: pieces of each background over the people (over a map's pieces), changing with it
        if (az.ContainsKey("primplan"))
        {
            var go = new GameObject("Prim-plan");
            go.transform.SetParent(spate, false);
            int o = All(spec, "piesa").Count > 0 ? 20050 : 40;
            var zp = go.AddComponent<ZiNoapte>();
            zp.zi = Pune(dosar, az, "primplan", go.transform, o, false, matFundal);
            if (az.ContainsKey("primplan_noapte")) zp.noapte = Pune(dosar, az, "primplan_noapte", go.transform, o + 5, false, matFundal);
            int pz = 0, pn = 0;
            foreach (var line in All(spec, "varianta_fundal"))
            {
                var f = F(line);
                bool nopt = f[3] == "noapte";
                string pp = nopt ? $"primplan_vn{++pn}" : $"primplan_vz{++pz}";
                (nopt ? zp.variante : zp.peste).Add(new ZiNoapte.Varianta { imagine = Pune(dosar, az, pp, go.transform, nopt ? o + 5 + pn : o + pz, false, matFundal), de = P(f[1]), pana = P(f[2]) });
            }
        }

        // the people of the place, by the hours of their day
        foreach (var line in All(spec, "personaj"))
        {
            var f = F(line);
            string cere = Cond(ref f);
            var picioare = new GameObject("Personaj " + f[0]);
            picioare.transform.SetParent(spate, false);
            picioare.transform.position = Lume(P(f[2]), P(f[3]));
            var vb = All(spec, "vorbeste").Select(F).FirstOrDefault(x => x[0] == f[0]);
            var s = Pune(dosar, az, f[0], picioare.transform, 20, vb != null);
            s.transform.SetParent(picioare.transform, true);
            var ps = picioare.AddComponent<PersonajSat>();
            ps.de = P(f[5]);
            ps.pana = P(f[6]);
            ps.cere = cere;
            var ub = All(spec, "umbra_om").Select(F).FirstOrDefault(x => x[0] == f[0]);
            if (ub != null && P(ub[3]) > 0f)
            {
                var um = new GameObject("Umbra");
                um.transform.SetParent(picioare.transform, false);
                um.transform.position = Lume(P(ub[1]), P(ub[2]));
                var us = um.AddComponent<SpriteRenderer>();
                us.sprite = Efect("umbra", new Vector2(0.5f, 0.5f));
                us.sortingOrder = 19;   // under all the people (20)
                float latUmbra = P(ub[3]) * 2f * LatimeJumatate;
                var mu = us.sprite.bounds.size;
                um.transform.localScale = new Vector3(latUmbra / Mathf.Max(0.001f, mu.x), latUmbra * 0.2f / Mathf.Max(0.001f, mu.y), 1f);
                ps.umbra = us;
                ps.umbraTarie = P(ub[4]);
            }
            // a room with no night picture stays as lit as it is painted (the taproom, the shop): so do its people
            if (zn.noapte == null && vn == 0) ps.noaptea = Color.white;
            // someone to talk to (vorbeste=<id>|<name>): a click on them opens their talk (PovesteaSat)
            if (vb != null)
            {
                var tv = picioare.AddComponent<TintaSat>();
                tv.nume = vb.Length > 1 ? vb[1] : f[0];
                tv.loc = f[0];
                tv.discutie = vb.Length > 2 && vb[2] != "" ? vb[2] : f[0];
                // clicked on his own shape (not on the rectangle round him), and outlined on it, as in Act 1: a soft line at
                // rest, so one sees who can be spoken with (Tools/img/contur_oameni.py)
                FaraGauri(s.gameObject.AddComponent<PolygonCollider2D>());
                if (az.ContainsKey(f[0] + "_contur"))
                {
                    var gl = Pune(dosar, az, f[0] + "_contur", picioare.transform, 19, false, Stralucire());
                    gl.transform.position += Vector3.back * 0.01f;   // (over the shadow under his feet, which has the same order)
                    gl.color = new Color(1f, 1f, 1f, 0f);
                    gl.enabled = false;
                    tv.straluciri.Add(gl);
                    tv.vizibila = true;
                    tv.aprinsa = 0.6f;
                    tv.repaus = new Vector2(0.3f, zn.noapte == null && vn == 0 ? 0.3f : 0.2f);
                }
                else log.Append($"NO OUTLINE for {id}/{f[0]} (Tools/img/contur_oameni.py); ");
            }
        }
        // a place that talks (vorbeste= with a loc= id): its outline opens the talk
        foreach (var vb in All(spec, "vorbeste").Select(F))
            if (locuri.TryGetValue(vb[0], out var tl))
                tl.discutie = vb.Length > 2 && vb[2] != "" ? vb[2] : vb[0];
        // the sector's map: its places' marker points, the ways between them and the hours of walking
        if (spec.ContainsKey("sector_loc"))
        {
            var hs = root.AddComponent<HartaSectorului>();
            if (spec.TryGetValue("sector_ore", out var so)) hs.orePe100 = P(so[0]);
            if (spec.TryGetValue("sector_zi", out var sz))
            {
                var f = F(sz[0]);
                hs.plecare = P(f[0]);
                hs.popas = P(f[1]);
            }
            if (spec.TryGetValue("sector_start", out var ss)) hs.start = ss[0];
            foreach (var line in All(spec, "sector_loc"))
            {
                var f = F(line);
                hs.locuri.Add(new HartaSectorului.Loc
                {
                    id = f[0],
                    poz = new Vector2(P(f[1]), P(f[2])),
                    nod = f[3],
                    descriere = f.Length > 4 ? f[4] : "",
                    eticheta = f.Length > 5 && f[5] != "" ? new Vector2(P(f[5].Split(',')[0]), P(f[5].Split(',')[1])) : Vector2.zero,
                    nume = locuri.TryGetValue(f[0], out var lt) ? lt.nume : f[0],
                    vedere = locuri.TryGetValue(f[0], out var lv) ? lv.vedere : "",
                    mic = f.Length > 6 && f[6].Trim() == "mic",
                });
            }
            // where a name stands, apart from the place's own row (sector_nume=<place>|<x,y>)
            foreach (var f in All(spec, "sector_nume").Select(F))
                (hs.locuri.Find(x => x.id == f[0]) ?? throw new Exception("sector_nume: no place " + f[0])).eticheta = new Vector2(P(f[1].Split(',')[0]), P(f[1].Split(',')[1]));
            foreach (var line in All(spec, "sector_nod"))
            {
                var f = F(line);
                hs.noduri.Add(new HartaSectorului.Nod { id = f[0], poz = new Vector2(P(f[1]), P(f[2])) });
            }
            foreach (var line in All(spec, "sector_drum"))
            {
                var f = F(line);
                hs.drumuri.Add(new HartaSectorului.Drum
                {
                    de = f[0],
                    spre = f[1],
                    puncte = f[2].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(q => q.Split(',')).Select(q => new Vector2(P(q[0]), P(q[1]))).ToList(),
                    teren = f.Length > 3 ? f[3] : "",
                    ore = f.Length > 4 && f[4].Trim() != "" ? P(f[4]) : 0f,
                });
            }
            foreach (var line in All(spec, "sector_teren"))
            {
                var f = F(line);
                hs.deAproape.Add(new HartaSectorului.DrumDeAproape { teren = f[0], scena = f[1] });
            }
            foreach (var line in All(spec, "sector_lupta"))
            {
                var f = F(line);
                hs.lupte.Add(new HartaSectorului.DrumDeAproape { teren = f[0], scena = f[1] });
            }
            // what is written about a place once a sign of the story is set (sector_loc_dupa=), and its painting then: the
            // bridge, once the barrier has fallen and once it is free
            foreach (var line in All(spec, "sector_loc_dupa"))
            {
                var f = F(line);
                var loc = hs.locuri.Find(x => x.id == f[0]) ?? throw new Exception("sector_loc_dupa: no place " + f[0]);
                loc.dupa.Add(new HartaSectorului.Dupa { semn = f[1], descriere = f[2], imagine = f.Length > 3 ? f[3] : "" });
            }
            // the orcs' garrison at the bridge: no way crosses the piece of road it holds, from either side, until it
            // is beaten (sector_bariera=); the piece must be a road of the map, or the bridge would stand open
            foreach (var line in All(spec, "sector_bariera"))
            {
                var f = F(line);
                if (f.Length < 9) throw new Exception("sector_bariera needs 9 fields: " + line);
                if (!hs.drumuri.Any(d => (d.de == f[0] && d.spre == f[5]) || (d.de == f[5] && d.spre == f[0])))
                    throw new Exception($"sector_bariera: no road between {f[0]} and {f[5]} (the piece of road the garrison holds)");
                if (hs.locuri.All(x => x.id != f[1])) throw new Exception("sector_bariera: no place " + f[1]);
                if (hs.locuri.All(x => x.id != f[6])) throw new Exception("sector_bariera: no place " + f[6]);
                // who defends it: the waves, the places, what each of ours beyond three brings; every one a foe of the game
                string veterani = f.Length > 9 ? f[9] : "", greseala = Inamicii.Verifica(f[3], veterani);
                if (greseala != null) throw new Exception("sector_bariera: " + greseala);
                var stiuti = FangsHonor.Lupta.ListaLuptatori.Incarca();
                if (stiuti != null)
                    foreach (var cel in Inamicii.Citeste(Inamicii.CuVeterani(f[3], veterani, 6)).SelectMany(val => val))
                        if (stiuti.inamici.All(x => x == null || x.nume != cel.nume)) throw new Exception($"sector_bariera: no foe called \"{cel.nume}\"");
                hs.bariere.Add(new HartaSectorului.Bariera
                {
                    nod = f[0], loc = f[1], liber = f[2], lupta = f[3], teren = f[4],
                    dincolo = f[5], ocolis = f[6], titlu = f[7], text = f[8], veterani = veterani,
                });
            }
            // the tutorial's events, on the way through the bridge and on the detour (sector_ghid=)
            foreach (var line in All(spec, "sector_ghid"))
            {
                var f = F(line);
                var g = new HartaSectorului.Ghid { fel = f[0] };
                foreach (var z in f[1].Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    var zz = z.Split(':');
                    g.zile.Add(int.Parse(zz[0].Trim()));
                    g.evenimente.Add(zz[1].Trim());
                }
                hs.ghid.Add(g);
            }
            if (hs.bariere.Count > 0) log.Append($"{hs.bariere.Count} garrison(s) on the ways; ");
            // the named stops (sector_popas=): each with a rule of the night the game knows (TreburiTabara.Popasul.cs)
            foreach (var line in All(spec, "sector_popas"))
            {
                string[] reguli = { "lemne_foc", "straja", "straja_odihnita", "atac", "oblojire", "odihna", "adunat", "ratii", "apa", "lemne", "cald", "vede" }, terenuri = { "padure", "podis", "campie", "lanuri" };
                var f = F(line);
                if (f.Length < 6) throw new Exception("sector_popas needs 6 fields: " + line);
                var p = new Calatoria.LocDePopas { id = f[0], nume = f[2], regula = f[3], rand = f[4], text = f[5] };
                if (f[1].StartsWith("nod:"))
                {
                    var u = f[1].Split(':');
                    if (!hs.drumuri.Any(d => d.de == u[1] || d.spre == u[1])) throw new Exception($"sector_popas {p.id}: no way of the map goes through {u[1]}");
                    p.nod = u[1];
                    p.inainte = P(u[2]);
                    p.dupa = P(u[3]);
                }
                else p.teren = terenuri.Contains(f[1]) ? f[1] : throw new Exception($"sector_popas {p.id}: no such land {f[1]}");
                foreach (var r in p.regula.Split(';'))
                    if (!reguli.Contains(r.Split('=')[0].Trim()) || !r.Contains("=")) throw new Exception($"sector_popas {p.id}: no such rule {r}");
                if (hs.popasuriCuNume.Any(x => x.id == p.id)) throw new Exception("sector_popas: twice " + p.id);
                hs.popasuriCuNume.Add(p);
            }
            if (hs.popasuriCuNume.Count > 0) log.Append($"{hs.popasuriCuNume.Count} named stops; ");
            // the night's camp: the pictures (forest, open land; the fire burning and out) and its sound
            if (spec.TryGetValue("sector_tabara", out var tb))
            {
                var f = F(tb[0]);
                Sprite Img(string png, bool mic = false)
                {
                    var imp = (TextureImporter)AssetImporter.GetAtPath(png) ?? throw new Exception("no image " + png);
                    imp.textureType = TextureImporterType.Sprite;
                    imp.spriteImportMode = SpriteImportMode.Single;
                    // mic: shown a few times smaller than painted, so it needs its smaller copies, or its edges come out jagged
                    imp.mipmapEnabled = mic;
                    imp.filterMode = mic ? FilterMode.Trilinear : FilterMode.Bilinear;
                    imp.mipMapBias = mic ? -0.5f : 0f;
                    imp.maxTextureSize = 2048;
                    imp.SaveAndReimport();
                    return AssetDatabase.LoadAssetAtPath<Sprite>(png);
                }
                hs.taberaPadure = Img(f[0]);
                hs.taberaPadureStinsa = Img(f[1]);
                hs.taberaCamp = Img(f[2]);
                hs.taberaCampStinsa = Img(f[3]);
                hs.taberaSunet = f.Length > 4 ? Sunet(f[4]) : null;
                // the rain: its sound and the camp ready for it (each may be left empty)
                hs.taberaPloaie = f.Length > 5 ? Sunet(f[5]) : null;
                hs.taberaPadurePloaie = f.Length > 6 && f[6].Length > 0 ? Img(f[6]) : null;
                hs.taberaCampPloaie = f.Length > 7 && f[7].Length > 0 ? Img(f[7]) : null;
                hs.taberaCampFlacara = f.Length > 8 && f[8].Length > 0 ? Img(f[8]) : null;   // the flames over those behind the fire
                hs.taberaCampTrepied = f.Length > 9 && f[9].Length > 0 ? Img(f[9]) : null;   // the tripod over the flames
                hs.taberaUmbra = f.Length > 10 && f[10].Length > 0 ? Img(f[10]) : null;      // the shadow under a bedroll
                // each of the group at the camp: <prefix>_sta.png, _sta_ploaie, _adoarme, _doarme, _doarme_ploaie; on his own
                // bedroll (the fourth field, another prefix): _sta, _sta_ploaie, _doarme, _doarme_ploaie, and, for whoever
                // has them, _dimineata, _dimineata_ploaie
                hs.taberaOameni.Clear();
                foreach (var line in All(spec, "sector_tabara_om"))
                {
                    var o = F(line);
                    bool nou = o.Length > 3 && o[3].Length > 0;   // on his own bedroll: his older pictures are not shown any more
                    Sprite Om(string stare)
                    {
                        string png = o[1] + "_" + stare + ".png";
                        return !nou && File.Exists(png) ? Img(png, true) : null;
                    }
                    Sprite Saltea(string stare) => nou ? Img(o[3] + "_" + stare + ".png", true) : null;
                    Sprite Zori(string stare)
                    {
                        string png = nou ? o[3] + "_" + stare + ".png" : "";
                        return File.Exists(png) ? Img(png, true) : null;   // (not everybody has one)
                    }
                    hs.taberaOameni.Add(new Calatoria.OmLaTabara { nume = o[0], sta = Om("sta"), staPloaie = Om("sta_ploaie"), adoarme = Om("adoarme"), doarme = Om("doarme"), doarmePloaie = Om("doarme_ploaie"), sac = Om("sac"), sacDoarme = Om("sac_doarme"), loc = o.Length > 2 ? o[2] : null,
                        salteaSta = Saltea("sta"), salteaStaPloaie = Saltea("sta_ploaie"), salteaDoarme = Saltea("doarme"), salteaDoarmePloaie = Saltea("doarme_ploaie"),
                        salteaDimineata = Zori("dimineata"), salteaDimineataPloaie = Zori("dimineata_ploaie") });
                }
                // the places at the fire, in the drawing order; the row "foc" parts those behind it from those before it
                var dupaFoc = new HashSet<string>();
                int rand = 0;
                foreach (var line in All(spec, "sector_tabara_loc"))
                {
                    var l = F(line);
                    if (l[0] != "padure" && l[0] != "camp") throw new Exception("sector_tabara_loc: padure or camp, not " + l[0]);
                    if (l[1] == "foc") { dupaFoc.Add(l[0]); continue; }
                    var cine = hs.taberaOameni.Find(x => x.nume == l[1]) ?? throw new Exception("sector_tabara_loc: nobody called " + l[1] + " in sector_tabara_om");
                    cine.locuri.Add(new Calatoria.LocLaFoc { teren = l[0], x = P(l[2]), y = P(l[3]), latime = P(l[4]), spate = !dupaFoc.Contains(l[0]), rand = rand++ });
                }
                // the camp's icons: every picture in the folder, by its name (Lemne, Straja, VorbaBuna, ...)
                hs.taberaIconite.Clear();
                if (spec.TryGetValue("sector_tabara_iconite", out var ti) && Directory.Exists(ti[0]))
                    foreach (var png in Directory.GetFiles(ti[0], "*.png").OrderBy(x => x))
                        hs.taberaIconite.Add(Img(png.Replace('\\', '/'), true));
                int zori = hs.taberaOameni.Count(x => x.salteaDimineata != null), zoriUzi = hs.taberaOameni.Count(x => x.salteaDimineataPloaie != null);
                log.Append($"night camp, {hs.taberaOameni.Count} people at it{(zori + zoriUzi > 0 ? $" ({zori} with a picture of the morning, {zoriUzi} in the rain)" : "")}, {hs.taberaIconite.Count} icons; ");
            }
            // what happens on the road (Surse/Drum/evenimente.txt)
            if (spec.TryGetValue("evenimente", out var ev))
            {
                var e = Read(ev[0]);
                if (e.TryGetValue("sansa", out var sa)) hs.sansa = P(sa[0]);
                foreach (var line in All(e, "eveniment"))
                {
                    var f = F(line);
                    // a place's own moment (nod:castel_poarta) stands at a node of the map's ways
                    if (f[1].StartsWith("nod:") && !hs.drumuri.Any(d => "nod:" + d.de == f[1] || "nod:" + d.spre == f[1])) throw new Exception($"event {f[0]}: no way of the map goes through {f[1]}");
                    // when it may come (Calatoria.PoateVeni; the story's own keys: Povestea.Indeplinite)
                    foreach (var c in (f.Length > 4 ? f[4] : "").Split(';').Select(x => x.Trim()).Where(x => x != ""))
                    {
                        var kv = c.Split('=');
                        if (kv.Length != 2 || !new[] { "vreme", "sigur", "ratii", "mers", "drum", "grup", "fara_grup", "semn", "fara", "vazut", "imagine" }.Contains(kv[0])) throw new Exception($"event {f[0]}: not understood: {c}");
                        if (kv[0] == "vreme" && kv[1].Split(',').Any(v => !int.TryParse(v, out int n) || n < 0 || n > 3)) throw new Exception($"event {f[0]}: a weather is 0, 1, 2 or 3: {c}");
                    }
                    var nou = new Calatoria.Eveniment { id = f[0], unde = f[1], titlu = f[2], text = f[3], cand = f.Length > 4 ? f[4] : "" };
                    // the picture of another one (the same place, met another way)
                    if (nou.Cand.TryGetValue("imagine", out var ca)) nou.imagine = ca;
                    hs.evenimente.Add(nou);
                }
                foreach (var g in hs.ghid.SelectMany(g => g.evenimente))
                    if (!hs.evenimente.Any(x => x.id == g)) throw new Exception("sector_ghid: no event " + g);
                foreach (var line in All(e, "optiune"))
                {
                    var f = F(line);
                    var evm = hs.evenimente.Find(x => x.id == f[0]) ?? throw new Exception("option for no event " + f[0]);
                    // to stay the night at a place: at one of the named stops
                    foreach (var ef in f[4].Split(';'))
                        if (ef.Trim().StartsWith("popas=") && !hs.popasuriCuNume.Any(x => x.id == ef.Trim().Substring(6))) throw new Exception($"option of {f[0]}: no named stop {ef}");
                    // what one man pays, or gets: one of those who can be at the camp's fire
                    foreach (var ef in f[4].Split(';').Select(x => x.Trim()).Where(x => x.StartsWith("obosit=") || x.StartsWith("viata_lui=")))
                        foreach (var om in ef.Substring(ef.IndexOf('=') + 1).Split(','))
                            if (hs.taberaOameni.Count > 0 && !hs.taberaOameni.Any(x => x.nume == om.Split(':')[0].Trim())) throw new Exception($"option of {f[0]}: nobody called {om}");
                    evm.optiuni.Add(new Calatoria.Optiune { text = f[1], cine = f[2], cere = f[3], efecte = f[4], urmare = f.Length > 5 ? f[5] : "", jurnal = f.Length > 6 ? f[6] : "" });
                }
                foreach (var line in All(e, "sfat"))
                {
                    var f = F(line);
                    var evs = hs.evenimente.Find(x => x.id == f[0]);
                    if (evs != null && (int.Parse(f[1]) < 1 || int.Parse(f[1]) > evs.optiuni.Count)) throw new Exception("a word about no option: " + line);
                    hs.sfaturi.Add(new Calatoria.Sfat { eveniment = f[0], optiune = int.Parse(f[1]), cine = f[2], text = f[3] });
                }
                log.Append($"{hs.evenimente.Count} road events, {hs.sfaturi.Count} words about them; ");
            }
            log.Append($"sector: {hs.locuri.Count} places, {hs.drumuri.Count} ways; ");
        }
        log.Append($"view {id}: {locuri.Count} places; ");
        return v;
    }

    // ---- what makes a view alive (Claude): smoke, lit windows, birds, bats, fireflies, clouds, people on the paths ----
    // In the view spec, in pixels on the 1920×1080 picture:
    //   fum=<x>|<y>|<vatra or fierarie>|<from hour>|<to hour>[|<size, 1 = as on Baum's map>]   smoke from a chimney (the
    //                                                               forge's: darker, with sparks)
    //   lumina=<x>|<y>|<size px>|<from>|<to>|<strength>|<only with the hearths 1/0>|<by day 0..1>   a warm light (window, fire)
    //   pasari=<y top>|<y bottom>|<from>|<to>[|<size px>]          flocks crossing the sky (only over the sky, behind the
    //                                                               house and the trees, where the view has cer=)
    //   lilieci=<x>|<y>|<from>|<to>                               bats from that point (the forest)
    //   licurici=<x>|<y>|<width>|<height>|<per second>            fireflies over that patch at night
    //   nori=<strength 0..1>|<wind px/s>                           cloud shadows by day
    //   ceata=<strength 0..1>|<from>|<to>|<y top>|<y bottom>        the morning mist, low over the fields, lifting
    //   moara=<sails file (Tools/img/moara.py)>|<piece>              the mill's sails, turning (in a zone, piece „-”:
    //                                                               Tools/img/moara_zona.py)
    //   fereastra=<x>|<y>|<w>|<h>|<from>|<to>|<strength>             a window lit from inside, the shape of its panes
    //   lumina=<x>|<y>|<size px>|<from>|<to>|<strength>|<hearths 1/0>|<by day>|<#colour>   a round warm light (a lantern);
    //                                                               the size may be <width>x<height> (the moon in a window)
    //   foc=<x>|<y>|<size px>|<from>|<to>                           a fire in the hearth: flames and their light
    //   abur=<x>|<y>|<from>|<to>                                    steam from a pot
    //   praf=<x>|<y>|<w>|<h>|<angle>|<from>|<to>|<per second>       dust shining in a sunbeam (only while the sun is in)
    //   frunze=<x>|<y>|<w>|<h>|<per second>                         leaves falling from a tree
    //   gaini=<x>|<y>|<w>|<h>|<how many>                            hens in a yard by day
    // Also in a view spec (the pictures from sat_imagini.py):
    //   personaj=<id>|<picture>|<x>|<y>|<scale>|<from>|<to>         someone there by the hours of their day (PersonajSat)
    //   umbra_om=<personaj id>|<x>|<y>|<width>|<opacity>            the shadow under their feet: its middle and its width, parts of
    //                                                               the screen, and how dark (as in Photoshop); width 0 = none
    //   decupaj=<id>|<outlines>                                     a piece of the background moving in the wind
    //   paralaxa=<line>                                              the front layer under that line, deeper with the mouse
    //   noapte_din_zi=1                                              a night made from the day (Act 1's night tint)
    //   varianta_fundal=<picture>|<from>|<to>|<zi or noapte>          another background between two hours: over the day
    //                                                               one, or in place of the night one
    //   fara_lumina=1                                                not lit by the moment (a cellar)
    //   primplan=<x,y x,y ...>  (0..1)                               a piece of the background drawn again over the people
    //                                                               (Act 1's „primPlan”: they stand behind the table)
    //   decupaj_ascuns=<cut-out id>|<from>|<to>                      the cut-out is not there between two hours (its
    //                                                               background variant of the same hours is kept whole)
    //   eticheta=<place>|<name>|<x>|<y>                              a wooden plate with a way's name, always in sight
    //                                                               (its middle, in pixels); its outline glows only under the mouse
    //   leagana=<cut-out id>|<hinge x>|<hinge y>|<degrees>|<period>  a cut-out swinging on its hinge (the tavern's sign)
    //   vant=<cut-out id>|<how far>|<waves>|<speed>                  how a cut-out moves in the wind (the awnings)
    //   fantana=<x>|<y>|<speed x px/s>                                water running from a spout
    //   scantei=<x>|<y>|<from>|<to>                                   the hammer's sparks at an anvil, in bursts
    //   gaini=<x>|<y>|<w>|<h>|<how many>[|<gaina or porumbel>|<height px>]   the birds of a yard or a square
    // From the author's arrangement (<view>.aranjare.txt, the village editor, Tools/img/sat_editor.py):
    //   curte=<gaina or porumbel>|<how many>|<height px>|<x,y ...>   a yard drawn by the author (in place of gaini=)
    // In a map's spec:
    //   temelie=<piece>|<x,y x,y ...>   where the building meets the ground: whoever's feet are under it walks in front
    //                                   of the piece, above it behind (AdancimeHarta); without it, the picture's bottom
    //   drum=<name>|<how many at once>|<x,y x,y ...>               a path the villagers walk, end to end
    //   trecatori_aproape=<x>|<y>|<height px>, trecatori_departe=…   how tall a villager is low and high on the picture
    const string Efecte = "Assets/Art/Baum/Efecte";

    static Vector2 Px(string x, string y) => new Vector2(P(x) / 100f - LatimeJumatate, Jumatate - P(y) / 100f);

    /// <summary>M = [[a, b], [c, d]] as R(alfa) · scale(sx, sy) · R(beta), in degrees (sy may be negative).</summary>
    static void Descompune(float a, float b, float c, float d, out float alfa, out float sx, out float sy, out float beta)
    {
        float e = (a + d) / 2f, f = (a - d) / 2f, g = (c + b) / 2f, h = (c - b) / 2f;
        float q = Mathf.Sqrt(e * e + h * h), r = Mathf.Sqrt(f * f + g * g);
        sx = q + r;
        sy = q - r;
        float a1 = Mathf.Atan2(g, f), a2 = Mathf.Atan2(h, e);
        beta = (a2 - a1) / 2f * Mathf.Rad2Deg;
        alfa = (a2 + a1) / 2f * Mathf.Rad2Deg;
    }

    static Sprite Efect(string nume, Vector2 pivot) => Sprite_($"{Efecte}/{nume}.png", pivot);

    static Sprite Sprite_(string png, Vector2 pivot)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(png) ?? throw new Exception("no image " + png + " (Tools/img/sat_efecte.py)");
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        var s = new TextureImporterSettings();
        imp.ReadTextureSettings(s);
        s.spriteAlignment = (int)SpriteAlignment.Custom;
        s.spritePivot = pivot;
        s.spritePixelsPerUnit = 100f;
        s.spriteMeshType = SpriteMeshType.FullRect;
        // the large ones (the mill's sails) are drawn as painted and compressed; on the small soft ones it would show
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        bool mare = Mathf.Max(w, h) > 800;
        s.mipmapEnabled = !mare;
        s.filterMode = FilterMode.Trilinear;
        s.wrapMode = TextureWrapMode.Clamp;
        s.alphaIsTransparency = true;
        imp.SetTextureSettings(s);
        imp.textureCompression = mare ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(png);
    }

    /// <summary>A particles material (URP Particles/Unlit): blended over, or added (light).</summary>
    // the walkers' material (FangsHonor/Mers): the stride closing and opening at each step
    static Material Mers
    {
        get
        {
            string path = $"{Efecte}/Mers.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("FangsHonor/Mers") ?? throw new Exception("no shader FangsHonor/Mers")) { name = "Mers" };
                AssetDatabase.CreateAsset(mat, path);
            }
            return mat;
        }
    }

    // how many of the leaves written in the views fall (asked by the author, 18 December 2026: fewer leaves)
    const float FrunzeMaiPutine = 0.35f;

    static Material Particule(string nume, string png, bool adauga)
    {
        string path = $"{Efecte}/{nume}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var src = AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/ParticlesUnlit.mat")
                      ?? throw new Exception("no URP ParticlesUnlit material");
            mat = new Material(src) { name = nume };
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.SetFloat("_Surface", 1);
        mat.SetFloat("_Blend", adauga ? 2 : 0);
        mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetFloat("_DstBlend", (float)(adauga ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
        mat.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        mat.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetFloat("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;
        var imp = (TextureImporter)AssetImporter.GetAtPath(png);
        if (imp != null && imp.textureType != TextureImporterType.Default)
        {
            imp.textureType = TextureImporterType.Default;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
        mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(png));
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static ParticleSystem Particule(Transform parinte, string nume, Vector2 poz, Material mat, int ordine)
    {
        var go = new GameObject(nume);
        go.transform.SetParent(parinte, false);
        go.transform.position = poz;
        var ps = go.AddComponent<ParticleSystem>();
        var pr = go.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = mat;
        pr.sortingOrder = ordine;
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        return ps;
    }

    static void Viata(Dictionary<string, List<string>> spec, Transform root, StringBuilder log, string dosar, Dictionary<string, Asezare> az)
    {
        var viata = new GameObject("Viata").transform;
        viata.SetParent(root, false);
        int n = 0;

        foreach (var line in All(spec, "fum"))
        {
            var f = F(line);
            string cere = Cond(ref f);
            bool fierarie = f[2] == "fierarie";
            float m = f.Length > 5 ? P(f[5]) : 1f;
            var ps = Particule(viata, "Fum " + f[2], Px(f[0], f[1]), Particule("Fum", $"{Efecte}/fum.png", false), 28000);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 7.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.16f * m, 0.26f * m);
            main.startSize = new ParticleSystem.MinMaxCurve(0.16f * m, 0.24f * m);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.maxParticles = 120;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Cone;
            sh.angle = 7f;
            sh.radius = 0.03f * m;
            sh.rotation = new Vector3(-90f, 0f, 0f);
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0.08f * m, 0.15f * m);   // the wind
            vel.y = new ParticleSystem.MinMaxCurve(0f, 0f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 3.4f)));
            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.85f, 0.1f), new GradientAlphaKey(0.45f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.06f * m;
            noise.frequency = 0.5f;
            var fs = ps.gameObject.AddComponent<FumSat>();
            fs.cere = cere;
            fs.de = P(f[3]);
            fs.pana = P(f[4]);
            fs.culoare = fierarie ? new Color(0.56f, 0.54f, 0.53f, 0.6f) : new Color(0.88f, 0.86f, 0.83f, 0.42f);
            fs.rata = fierarie ? 10f : 8f;
            if (fierarie)
            {
                var sc = Particule(viata, "Scantei", Px(f[0], f[1]), AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Efecte/Flacara.mat"), 28001);
                var sm = sc.main;
                sm.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
                sm.startSpeed = new ParticleSystem.MinMaxCurve(0.35f * m, 0.7f * m);
                sm.startSize = new ParticleSystem.MinMaxCurve(0.025f * m, 0.045f * m);
                sm.gravityModifier = 0.06f * m;
                sm.maxParticles = 40;
                var ss = sc.shape;
                ss.shapeType = ParticleSystemShapeType.Cone;
                ss.angle = 22f;
                ss.radius = 0.03f;
                ss.rotation = new Vector3(-90f, 0f, 0f);
                var scol = sc.colorOverLifetime;
                scol.enabled = true;
                var sg = new Gradient();
                sg.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.85f, 0.5f), 0f), new GradientColorKey(new Color(1f, 0.35f, 0.1f), 1f) },
                           new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.5f), new GradientAlphaKey(0f, 1f) });
                scol.color = sg;
                var sf = sc.gameObject.AddComponent<FumSat>();
                sf.aprins = true;
                sf.noaptea = 1f;
                sf.culoare = Color.white;
                sf.de = fs.de;
                sf.pana = fs.pana;
                sf.rata = 3f;
            }
            n++;
        }

        var glow = Efect("stralucire", new Vector2(0.5f, 0.5f));
        var lumMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Efecte/Lumina/Lumina.mat") ?? throw new Exception("no Assets/Art/Efecte/Lumina/Lumina.mat");
        foreach (var line in All(spec, "lumina"))
        {
            var f = F(line);
            string cere = Cond(ref f);
            var go = new GameObject("Lumina");
            go.transform.SetParent(viata, false);
            go.transform.position = Px(f[0], f[1]);
            var mar = f[2].Split('x').Select(P).ToArray();
            go.transform.localScale = new Vector3(mar[0], mar[mar.Length - 1], 128f) / 128f;
            var s = go.AddComponent<SpriteRenderer>();
            s.sprite = glow;
            s.sharedMaterial = lumMat;
            s.color = new Color(1f, 0.62f, 0.28f, 0f);
            s.sortingOrder = 30500;
            var l = go.AddComponent<LuminaSat>();
            l.cere = cere;
            l.de = P(f[3]);
            l.pana = P(f[4]);
            l.tarie = P(f[5]);
            l.dupaFoc = f[6] == "1";
            l.ziua = f.Length > 7 ? P(f[7]) : 0f;
            if (f.Length > 8) s.color = Hex(f[8]) * new Color(1f, 1f, 1f, 0f);
            n++;
        }

        // a fire in the hearth: flames and its warm light, between two hours (the day pictures have it painted, the
        // night ones not); steam from the pot while someone cooks
        foreach (var line in All(spec, "foc"))
        {
            var f = F(line);
            string cere = Cond(ref f);
            var c = Px(f[0], f[1]);
            float px = P(f[2]);
            var ps = Particule(viata, "Foc", c, AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Efecte/Flacara.mat"), 14);   // behind the people (20)
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
            main.startSize = new ParticleSystem.MinMaxCurve(px * 0.0035f, px * 0.0065f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.maxParticles = 120;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(px / 100f * 0.7f, 0.05f, 0.01f);
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0f, 0f);
            vel.y = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.95f, 0.7f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.18f), 0.45f), new GradientColorKey(new Color(0.7f, 0.15f, 0.05f), 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.85f, 0.15f), new GradientAlphaKey(0.4f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.3f));
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.12f;
            noise.frequency = 3f;
            var fs = ps.gameObject.AddComponent<FumSat>();
            fs.cere = cere;
            fs.aprins = true;
            fs.noaptea = 1f;
            fs.culoare = Color.white;
            fs.rata = px * 0.45f;
            fs.de = P(f[3]);
            fs.pana = P(f[4]);
            // its light on the hearth and around
            var go = new GameObject("Lumina focului");
            go.transform.SetParent(viata, false);
            go.transform.position = c + new Vector2(0f, px * 0.002f);
            go.transform.localScale = Vector3.one * px * 2.8f / 128f;
            var s = go.AddComponent<SpriteRenderer>();
            s.sprite = glow;
            s.sharedMaterial = lumMat;
            s.color = new Color(1f, 0.55f, 0.22f, 0f);
            s.sortingOrder = 30500;
            var l = go.AddComponent<LuminaSat>();
            l.cere = cere;
            l.de = fs.de;
            l.pana = fs.pana;
            l.tarie = 0.42f;
            l.palpaire = 0.45f;
            l.deodata = true;   // with the flames
            l.dupaFoc = false;
            l.ziua = 0.35f;
            n++;
        }
        foreach (var line in All(spec, "abur"))
        {
            var f = F(line);
            var ps = Particule(viata, "Abur", Px(f[0], f[1]), Particule("Fum", $"{Efecte}/fum.png", false), 15);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 3.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.12f, 0.22f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.3f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.maxParticles = 50;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Cone;
            sh.angle = 12f;
            sh.radius = 0.12f;
            sh.rotation = new Vector3(-90f, 0f, 0f);
            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 2.6f)));
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.5f, 0.2f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.08f;
            noise.frequency = 0.8f;
            var fs = ps.gameObject.AddComponent<FumSat>();
            fs.culoare = new Color(1f, 1f, 1f, 0.38f);
            fs.rata = 5f;
            fs.noaptea = 0.7f;
            fs.de = P(f[2]);
            fs.pana = P(f[3]);
            n++;
        }

        // water running from a spout into a trough (the market's fountain)
        foreach (var line in All(spec, "fantana"))
        {
            var f = F(line);
            var ps = Particule(viata, "Fantana", Px(f[0], f[1]), Particule("Fum", $"{Efecte}/fum.png", false), 16);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.32f, 0.4f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.06f);
            main.startColor = new Color(0.85f, 0.92f, 1f, 0.8f);
            main.gravityModifier = 0.55f;
            main.maxParticles = 300;
            var em = ps.emission;
            em.rateOverTime = 160f;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Circle;
            sh.radius = 0.01f;
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(P(f[2]) / 100f * 0.9f, P(f[2]) / 100f * 1.1f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.15f, -0.05f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.7f, 0.8f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var fs = ps.gameObject.AddComponent<FumSat>();   // coloured by the light, always running
            fs.culoare = new Color(0.85f, 0.92f, 1f, 0.75f);
            fs.rata = 160f;
            fs.noaptea = 0.6f;
            fs.de = 0f;
            fs.pana = 24f;
            n++;
        }

        // the hammer's sparks at the anvil, in bursts, while the smith works (scantei=<x>|<y>|<from>|<to>): small glowing
        // streaks flying up and out from the blow and falling back (their own additive material: Flacara.mat draws nothing
        // without the flames' texture sheet)
        foreach (var line in All(spec, "scantei"))
        {
            var f = F(line);
            var ps = Particule(viata, "Scantei ciocan", Px(f[0], f[1]), Particule("Scanteie", $"{Efecte}/stralucire.png", true), 22);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.09f);
            main.startColor = new Color(1f, 0.8f, 0.4f, 1f);
            main.gravityModifier = 0.9f;
            main.maxParticles = 80;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, 10, 20, 0, 1.15f) });   // a blow every 1.15 s, for ever
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(0.12f, 0.02f, 0f);
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(-1.8f, 1.8f);
            vel.y = new ParticleSystem.MinMaxCurve(0.5f, 2.4f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.05f;
            r.lengthScale = 1.5f;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.95f, 0.75f), 0f), new GradientColorKey(new Color(1f, 0.45f, 0.1f), 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var pa = ps.gameObject.AddComponent<ParticuleSat>();
            pa.fel = ParticuleSat.Fel.IntreOre;
            pa.rafale = true;
            pa.de = P(f[2]);
            pa.pana = P(f[3]);
            n++;
        }

        // dust shining in the sunbeams through a window
        foreach (var line in All(spec, "praf"))
        {
            var f = F(line);
            var ps = Particule(viata, "Praf", Px(f[0], f[1]), AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Efecte/Flacara.mat"), 26800);
            ps.transform.rotation = Quaternion.Euler(0f, 0f, P(f[4]));
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.02f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.05f);
            main.startColor = new Color(1f, 0.92f, 0.75f, 0.9f);
            main.maxParticles = 120;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(P(f[2]) / 100f, P(f[3]) / 100f, 0.01f);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.2f), new GradientAlphaKey(0.3f, 0.5f), new GradientAlphaKey(0.8f, 0.75f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.05f;
            noise.frequency = 0.3f;
            var pa = ps.gameObject.AddComponent<ParticuleSat>();
            pa.fel = f.Length > 8 && f[8] == "mereu" ? ParticuleSat.Fel.IntreOre : ParticuleSat.Fel.Praf;   // a cellar's dust: always
            pa.de = P(f[5]);
            pa.pana = P(f[6]);
            pa.rata = P(f[7]);
            n++;
        }

        // leaves falling from the autumn trees, turning and swaying as they fall
        foreach (var line in All(spec, "frunze"))
        {
            var f = F(line);
            var ps = Particule(viata, "Frunze", Px(f[0], f[1]), Particule("Frunza", $"{Efecte}/frunza.png", false), 28200);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(5f, 8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.05f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.09f, 0.15f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 0.012f;
            main.maxParticles = 60;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(P(f[2]) / 100f, P(f[3]) / 100f, 0.01f);
            var vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0.05f, 0.25f);
            vel.y = new ParticleSystem.MinMaxCurve(-0.2f, -0.1f);
            vel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-2.5f, 2.5f);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(1f, 0.85f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.25f;
            noise.frequency = 0.5f;
            var pa = ps.gameObject.AddComponent<ParticuleSat>();
            pa.fel = ParticuleSat.Fel.Frunze;
            pa.rata = P(f[4]) * FrunzeMaiPutine;
            pa.culoare = new Color(0.95f, 0.62f, 0.2f, 1f);
            n++;
        }

        // hens in the yard by day
        // the yards the author drew (curte=<gaina|porumbel>|<how many>|<height px>|<x,y ...>) take the place of gaini=
        bool peHarta = root.GetComponentsInChildren<ZiNoapte>(true).Any(z => z.name.StartsWith("Piesa "));
        foreach (var line in All(spec, "curte"))
        {
            var f = F(line);
            var zona = f[3].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(q => q.Split(',')).Select(q => new Vector2(P(q[0]), P(q[1]))).ToList();
            if (zona.Count < 3) continue;
            var gs = new GameObject("Curte " + f[0]).AddComponent<GainiSat>();
            gs.transform.SetParent(viata, false);
            gs.zona = zona;
            Vector2 min = zona[0], max = zona[0];
            foreach (var q in zona) { min = Vector2.Min(min, q); max = Vector2.Max(max, q); }
            gs.mijloc = (min + max) / 2f;
            gs.marime = max - min;
            gs.cate = int.Parse(f[1], CI);
            gs.inaltime = P(f[2]);
            gs.peHarta = peHarta;
            for (int i = 1; File.Exists($"{Efecte}/{f[0]}_{i}.png"); i++)
                gs.feluri.Add(new GainiSat.Fel { sta = Efect($"{f[0]}_{i}", new Vector2(0.5f, 0.04f)), ciuguleste = Efect($"{f[0]}_{i}c", new Vector2(0.5f, 0.04f)) });
            n++;
        }
        foreach (var line in spec.ContainsKey("curte") ? new List<string>() : All(spec, "gaini"))
        {
            var f = F(line);
            var gs = new GameObject("Gaini").AddComponent<GainiSat>();
            gs.transform.SetParent(viata, false);
            gs.mijloc = new Vector2(P(f[0]), P(f[1]));
            gs.marime = new Vector2(P(f[2]), P(f[3]));
            gs.cate = int.Parse(f[4], CI);
            if (spec.TryGetValue("gaini_zona", out var gz))
                gs.zona = gz[0].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(q => q.Split(',')).Select(q => new Vector2(P(q[0]), P(q[1]))).ToList();
            string fel = f.Length > 5 ? f[5] : "gaina";
            gs.inaltime = f.Length > 6 ? P(f[6]) : 46f;
            for (int i = 1; File.Exists($"{Efecte}/{fel}_{i}.png"); i++)
                gs.feluri.Add(new GainiSat.Fel { sta = Efect($"{fel}_{i}", new Vector2(0.5f, 0.04f)), ciuguleste = Efect($"{fel}_{i}c", new Vector2(0.5f, 0.04f)) });
            n++;
        }

        // the windows: the shape of the panes (sat_imagini.py), lit from inside
        int fi = 0;
        foreach (var line in All(spec, "fereastra"))
        {
            var f = F(line);
            fi++;
            var s = Pune(dosar, az, $"fereastra_{fi}", viata, 30500, false, lumMat);
            s.color = new Color(1f, 0.7f, 0.34f, 0f);
            var l = s.gameObject.AddComponent<LuminaSat>();
            l.de = P(f[4]);
            l.pana = P(f[5]);
            l.tarie = P(f[6]);
            l.palpaire = 0.18f;
            l.dupaFoc = true;
            n++;
        }

        foreach (var line in All(spec, "pasari"))
        {
            var f = F(line);
            var z = new GameObject("Pasari").AddComponent<ZburatoareSat>();
            z.transform.SetParent(viata, false);
            z.fel = ZburatoareSat.Fel.Pasari;
            z.cadre = new[] { Efect("pasare_0", new Vector2(0.5f, 0.5f)), Efect("pasare_1", new Vector2(0.5f, 0.5f)), Efect("pasare_2", new Vector2(0.5f, 0.5f)) };
            z.zona = new Vector2(P(f[0]), P(f[1]));
            z.de = P(f[2]);
            z.pana = P(f[3]);
            z.marime = f.Length > 4 ? P(f[4]) : 16f;
            if (az.ContainsKey("cer"))
            {
                // the sky as a mask: the birds show only over it
                var cer = new GameObject("Cerul (masca)");
                cer.transform.SetParent(viata, false);
                var a = az["cer"];
                cer.transform.position = new Vector3(a.stanga / 100f - LatimeJumatate, Jumatate - a.sus / 100f, 0f);
                var sm = cer.AddComponent<SpriteMask>();
                sm.sprite = Import($"{dosar}/cer.png", a.scara, false);
                sm.alphaCutoff = 0.5f;
                z.doarPeCer = true;
            }
            n++;
        }
        foreach (var line in All(spec, "lilieci"))
        {
            var f = F(line);
            var z = new GameObject("Lilieci").AddComponent<ZburatoareSat>();
            z.transform.SetParent(viata, false);
            z.fel = ZburatoareSat.Fel.Lilieci;
            z.cadre = new[] { Efect("liliac_0", new Vector2(0.5f, 0.5f)), Efect("liliac_1", new Vector2(0.5f, 0.5f)) };
            z.iesire = new Vector2(P(f[0]), P(f[1]));
            z.de = P(f[2]);
            z.pana = P(f[3]);
            z.pauza = new Vector2(6f, 16f);
            z.marime = 13f;
            n++;
        }

        foreach (var line in All(spec, "licurici"))
        {
            var f = F(line);
            var c = Px(f[0], f[1]);
            var ps = Particule(viata, "Licurici", c, AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Efecte/Flacara.mat"), 28500);
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3f, 6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.01f, 0.05f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.08f);
            main.startColor = new Color(0.85f, 1f, 0.45f, 1f);
            main.maxParticles = 60;
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = new Vector3(P(f[2]) / 100f, P(f[3]) / 100f, 0.01f);
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.15f, 0.4f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0.2f, 0.8f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.18f;
            noise.frequency = 0.4f;
            ps.gameObject.AddComponent<LicuriciSat>().rata = P(f[4]);
            n++;
        }

        // the mill's sails (Tools/img/moara.py): a cross seen through the plane's matrix A, turning in its plane
        foreach (var line in All(spec, "moara"))
        {
            var f = F(line);
            var m = Read(f[0]);
            var b = F(m["butuc"][0]);
            var a = F(m["A"][0]).Select(P).ToArray();
            // the picture's y goes down, the scene's up
            Descompune(a[0], -a[1], -a[2], a[3], out float alfa, out float sx, out float sy, out float beta);
            // on the map the sails hang on the mill's piece (just under it); in a zone (no piece, „-”), over the background
            // and its variants, under the cut-outs and the people
            bool pePiesa = f.Length > 1 && f[1] != "" && f[1] != "-";
            var piesa = pePiesa ? root.GetComponentsInChildren<ZiNoapte>(true).First(z => z.name == "Piesa " + f[1]) : null;
            int ordine = pePiesa ? piesa.zi.sortingOrder - 4 : 10;
            var plan = new GameObject("Aripile morii");
            plan.transform.SetParent(pePiesa ? piesa.transform : viata, false);
            plan.transform.position = Px(b[0], b[1]);
            plan.transform.localRotation = Quaternion.Euler(0f, 0f, alfa);
            plan.transform.localScale = new Vector3(sx, sy, 1f);
            var rotor = new GameObject("Rotor");
            rotor.transform.SetParent(plan.transform, false);
            var rot = rotor.AddComponent<RotireSat>();
            rot.baza = beta;
            rot.viteza = P(m["viteza"][0]);
            var zn = rotor.AddComponent<ZiNoapte>();
            zn.stingeZiua = true;
            foreach (var (nume, o) in new[] { ("moara_aripi", 0), ("moara_aripi_noapte", 1) })
            {
                var go = new GameObject(nume);
                go.transform.SetParent(rotor.transform, false);
                var s = go.AddComponent<SpriteRenderer>();
                s.sprite = Sprite_(dosar + "/" + nume + ".png", new Vector2(0.5f, 0.5f));
                s.sortingOrder = ordine + o;
                if (o == 0) zn.zi = s; else zn.noapte = s;
            }
            n++;
        }

        foreach (var line in All(spec, "nori"))
        {
            var f = F(line);
            var nr = new GameObject("Nori").AddComponent<NoriSat>();
            nr.transform.SetParent(viata, false);
            nr.nor = Efect("nor", new Vector2(0.5f, 0.5f));
            nr.tarie = P(f[0]);
            nr.vant = P(f[1]);
            nr.ordine = 30300;   // over all the pieces (the mill is drawn over the others)
            n++;
        }
        foreach (var line in All(spec, "ceata"))
        {
            var f = F(line);
            var nr = new GameObject("Ceata").AddComponent<NoriSat>();
            nr.transform.SetParent(viata, false);
            nr.fel = NoriSat.Fel.Ceata;
            nr.nor = Efect("ceata", new Vector2(0.5f, 0.5f));
            nr.tarie = P(f[0]);
            nr.de = P(f[1]);
            nr.pana = P(f[2]);
            nr.zonaY = new Vector2(P(f[3]), P(f[4]));
            nr.vant = 6f;
            nr.cati = 9;
            nr.ordine = 30400;
            n++;
        }

        // villagers on the paths the author drew (drum=<name>|<how many>|<x,y ...>), as tall as the two sizes he set
        // (trecatori_aproape / trecatori_departe=<x>|<y of the feet>|<height>, in pixels), walking with FangsHonor/Mers
        var drumuri = All(spec, "drum").Select(F).Where(d => d.Length > 2).ToList();
        if (drumuri.Count > 0)
        {
            var tr = new GameObject("Trecatori").AddComponent<TrecatoriSat>();
            tr.transform.SetParent(viata, false);
            foreach (var df in drumuri)
                tr.drumuri.Add(new TrecatoriSat.Drum
                {
                    nume = df[0],
                    cati = int.Parse(df[1], CI),
                    puncte = df[2].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(q => q.Split(',')).Select(q => new Vector2(P(q[0]), P(q[1]))).ToList(),
                });
            if (spec.TryGetValue("trecatori_aproape", out var ap)) { var q = F(ap[0]); tr.aproape = new Vector2(P(q[1]), P(q[2])); }
            if (spec.TryGetValue("trecatori_departe", out var dp)) { var q = F(dp[0]); tr.departe = new Vector2(P(q[1]), P(q[2])); }
            tr.peHarta = peHarta;
            foreach (var l in File.ReadAllLines($"{Efecte}/trecatori.txt"))
            {
                if (l.StartsWith("#") || !l.Contains("|")) continue;
                var q = F(l);
                tr.oameni.Add(new TrecatoriSat.Om
                {
                    sprite = Efect(q[0], new Vector2(0.5f, 0.02f)),
                    mijloc = P(q[1]), pas = P(q[2]), sold = P(q[3]), banda = P(q[4]),
                    picioare = q.Length <= 5 || q[5] == "1",
                });
            }
            tr.umbra = Efect("umbra", new Vector2(0.5f, 0.5f));
            tr.mers = Mers;
            log.Append($"{tr.oameni.Count} villagers on {tr.drumuri.Count} paths; ");
        }
        log.Append($"{n} living things; ");
    }
}
