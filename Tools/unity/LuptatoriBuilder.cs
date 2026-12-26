// The fighters' sheets (FangsHonor.Lupta.FisaLuptator), their abilities (Abilitate) and the group's fight items
// (ObiecteGrup), from a spec such as Surse/luptatori.txt. An ability's strike image is imported as a sprite and its cut
// edges found (as LovituraBuilder does), so the strike keeps them off the screen.
// Outside Assets/; run in the open Editor, not in Play mode:
//   unity command script run --file Tools/unity/LuptatoriBuilder.cs --entry LuptatoriBuilder.Build --args '["Surse/luptatori.txt"]'
// Spec lines (# starts a comment; fields apart by |):
//   abilitate=<asset>|<name>|<icon png>|<strike png or ->|<from places>|<on places>|<target: inamic, aliat or sine>|
//             <all at once 0/1>|<damage share>|<precision>|<critical>|<effect>|<rounds>|<strength>|<provisional 0/1>|
//             <description>|<where it is learned>[|<damage times this if the user was struck this round>[|<weapon trail>]]
//       weapon trail: 0 = none; "i <tip x> <tip y> <guard x>" = a thrust, "t ..." = a cut; the blade's tip and guard in the
//       strike image (from the left and from the top, 0..1)
//       places as the 2x3 grid, front to back: "<high line>/<low line>", e.g. 110/110 = front and middle, both lines
//       effect: Niciunul, Sangerare, Ametire, Garda, Marcat, Incurajare, Aparat, Riposta, Atac, Orbit, ScutLumina, Zid,
//       Ingrozit, Vanat, Otrava, Umbra (also gives CriticSigur), Ceata
//       target: inamic, aliat, sine, langa (a comrade next to him); "inamic strapunge" also strikes the one behind the target,
//       "inamic linie" all on the target's line, "inamic coloana" all in the target's column (high and low),
//       "inamic primii" the first one standing on each line, wherever he stands (Zdrobirea),
//       "aliat ridica" can also be aimed at a fallen comrade and raises him
//       [|<image height>[|<from afar: 1, or 0 for close by; missing = from afar if it reaches the back places>
//       [|<words: vindeca=<min>-<max> (health back), mortivii=<times> (against the undead), vizual=<EfectVizual>,
//       palme=<x>,<y>;<x>,<y> (where the light leaves his palms in the strike image, 0..1), armura=<min>-<max> (armour
//       beaten straight again), arc=<degrees> (how much of a circle a cut's arc sweeps), inainte=<steps> (after it he
//       steps forward on his line, swapping places with the one in front), lafata=1 (after it he leaps to the front of
//       his line, the one there taking his place), ricoseu=<more foes>,<damage less at each bounce> (it bounces on to
//       the nearest foe not struck yet), sigur=1 (it does not miss), inapoi=<steps> (after it he steps back on his
//       line, swapping places with the one behind), camp=<png>,<its height against him standing>[,<how far to the right of
//       him its middle stands, in his widths>] (him on the field while he gets it ready, or, for one that does not strike,
//       after it, till his next turn)>]]]
//       target "langa sine": him or a comrade next to him; trail "u ..." like "t ...", but the arc rises from below.
//   luptator=<asset>|<name>|<face png>|<portrait png>|<weapon png>|<set png or ->|<set name>|<health>|<armour>|<speed>|
//            <precision>|<dodge>|<damage min>|<damage max>|<critical>|<strike images asset>|<description>
//            [|<prefab on the field or ->[|<person, when one character has several sheets>[|mortviu (undead)]]]
//   abilitati=<fighter asset>|<ability asset>,<ability asset>,...   all, in the book's order (also: stiute=, active=)
//   armura=<fighter asset>|<the armour's name>|<armour more for each level above 1>   (the group's armour, levels 1-3)
//   articulat=<fighter asset>|<his name with its article, as it goes into a sentence: "Mistrețul">   (missing: the name)
//   regula=<fighter asset>|<the rule he chooses by, in a sentence or two, for his card>   (a foe; the code: RegulaInamic.cs)
//   lista=<asset under Resources>   the list the test panel (F2) picks from, with:
//   aliati=<fighter asset>,...   inamici=<fighter asset>,...   (in the panel's order; a sheet without a prefab stays out)
//   obiecte=<asset>
//   obiect=<name>|<icon png>|<count>|<effect: Vindecare, Pansament, Vigoare>|<strength>|<description>
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using FangsHonor.Lupta;
using UnityEditor;
using UnityEngine;

public static class LuptatoriBuilder
{
    static readonly CultureInfo CI = CultureInfo.InvariantCulture;
    const float k_Cut = 0.03f;

    public static string Build(string specPath)
    {
        var log = new StringBuilder();
        var lines = File.ReadAllLines(specPath).Select(l => l.Split('#')[0].Trim()).Where(l => l.Contains('=')).ToList();
        string[] F(string l) => l.Substring(l.IndexOf('=') + 1).Split('|').Select(x => x.Trim()).ToArray();

        int n = 0;
        foreach (var l in lines.Where(l => l.StartsWith("abilitate=")))
        {
            var f = F(l);
            if (f.Length < 17) throw new Exception("abilitate needs 17 fields: " + l);
            var a = Load<Abilitate>(f[0]);
            a.nume = f[1];
            a.iconita = Sprite(f[2]);
            a.imagine = f[3] == "-" ? new ImaginiLovitura.Imagine() : Strike(f[3]);
            a.dinLocuri = Places(f[4]);
            a.peLocuri = Places(f[5]);
            var tinta = f[6].Split(' ');
            a.peAliati = tinta[0] == "aliat" || tinta[0] == "langa";
            a.langa = tinta[0] == "langa";   // a comrade next to him (Garda)
            a.siPeSine = a.langa && tinta.Contains("sine");   // "langa sine": him, or a comrade next to him (Mâna de fierar)
            a.peSine = tinta[0] == "sine";
            a.strapunge = tinta.Contains("strapunge");   // and the one behind the target (Străpungerea)
            a.peLinie = tinta.Contains("linie");         // all on the target's line (Razele arzătoare)
            a.peColoana = tinta.Contains("coloana");     // all in the target's column (Cuțitele gemene)
            a.primii = tinta.Contains("primii");         // the first one standing on each line (Zdrobirea)
            a.ridica = tinta.Contains("ridica");         // can raise a fallen comrade (Vindecarea)
            a.toateDeodata = f[7] == "1";
            a.daune = float.Parse(f[8], CI);
            a.precizie = int.Parse(f[9], CI);
            a.critic = int.Parse(f[10], CI);
            a.efect = (Efect)Enum.Parse(typeof(Efect), f[11]);
            a.efectRunde = int.Parse(f[12], CI);
            a.efectTarie = int.Parse(f[13], CI);
            a.deHotarat = f[14] == "1";
            a.descriere = f[15];
            a.seInvata = f[16];
            a.dacaLovit = f.Length > 17 && f[17].Length > 0 ? float.Parse(f[17], CI) : 1f;
            // the weapon's trail: "0" none, "i <tip x> <tip y> <guard x>" a thrust, "t <tip x> <tip y> <guard x>" a cut
            a.urma = TipUrma.Impunsatura;
            if (f.Length > 18 && f[18].Length > 0)
            {
                var u = f[18].Split(' ').Where(x => x.Length > 0).ToArray();
                a.urma = u[0] == "0" ? TipUrma.Niciuna : u[0] == "t" ? TipUrma.Taietura : u[0] == "u" ? TipUrma.TaieturaSus : TipUrma.Impunsatura;
                if (u.Length >= 4)
                {
                    a.varf = new Vector2(float.Parse(u[1], CI), float.Parse(u[2], CI));
                    a.maner = float.Parse(u[3], CI);
                }
                a.manerY = u.Length >= 5 ? float.Parse(u[4], CI) : -1f;
            }
            // how tall the ability's own (whole) image is against him on the field
            if (f.Length > 19 && f[19].Length > 0 && a.imagine != null) a.imagine.parte = float.Parse(f[19], CI);
            // from afar (thrown, a ray): Riposta does not answer it; missing, from afar when it reaches the back places
            a.deDeparte = f.Length > 20 && f[20].Length > 0 ? f[20] == "1" : a.peLocuri.Length > 5 && (a.peLocuri[4] || a.peLocuri[5]);
            // the rest, as words: vindeca=<min>-<max>, mortivii=<times>, vizual=<EfectVizual>
            a.vindecareMin = a.vindecareMax = 0;
            a.armuraMin = a.armuraMax = 0;
            a.arc = 170f;
            a.inainte = 0;
            a.laFata = false;
            a.inapoi = 0;
            a.ricoseuri = 0;
            a.scadeRicoseu = 0f;
            a.sigur = false;
            a.contraMortiVii = 1f;
            a.vizual = EfectVizual.Niciunul;
            a.palme = new Vector2[0];
            a.peCamp = new ImaginiLovitura.Imagine();
            a.peCampMuta = 0f;
            if (f.Length > 21)
                foreach (var w in f[21].Split(' ').Where(x => x.Length > 0))
                {
                    var kv = w.Split('=');
                    if (kv[0] == "vindeca")
                    {
                        var mm = kv[1].Split('-');
                        a.vindecareMin = int.Parse(mm[0], CI);
                        a.vindecareMax = mm.Length > 1 ? int.Parse(mm[1], CI) : a.vindecareMin;
                    }
                    else if (kv[0] == "armura")   // armura=<min>-<max>: armour beaten straight again (Mâna de fierar)
                    {
                        var mm = kv[1].Split('-');
                        a.armuraMin = int.Parse(mm[0], CI);
                        a.armuraMax = mm.Length > 1 ? int.Parse(mm[1], CI) : a.armuraMin;
                    }
                    else if (kv[0] == "arc") a.arc = float.Parse(kv[1], CI);   // how much of a circle the cut's arc sweeps
                    else if (kv[0] == "inainte") a.inainte = int.Parse(kv[1], CI);   // steps forward after it (Străpungerea)
                    else if (kv[0] == "lafata") a.laFata = kv[1] == "1";              // leaps to the front of his line after it (Saltul)
                    else if (kv[0] == "inapoi") a.inapoi = int.Parse(kv[1], CI);      // steps back after it (Pas în umbră)
                    else if (kv[0] == "ricoseu")   // ricoseu=<more foes>,<damage less at each bounce> (the glaive)
                    {
                        var rr = kv[1].Split(',');
                        a.ricoseuri = int.Parse(rr[0], CI);
                        a.scadeRicoseu = rr.Length > 1 ? float.Parse(rr[1], CI) : 0f;
                    }
                    else if (kv[0] == "sigur") a.sigur = kv[1] == "1";   // it does not miss (a roar, a sign)
                    else if (kv[0] == "mortivii") a.contraMortiVii = float.Parse(kv[1], CI);
                    else if (kv[0] == "vizual") a.vizual = (EfectVizual)Enum.Parse(typeof(EfectVizual), kv[1]);
                    else if (kv[0] == "camp")   // camp=<png>,<height against him standing>[,<to the right>]: him on the field while he gets it ready (the hammer lifted), or after it (the stump)
                    {
                        var cc = kv[1].Split(',');
                        a.peCamp = Strike(cc[0]);
                        a.peCamp.parte = float.Parse(cc[1], CI);
                        a.peCampMuta = cc.Length > 2 ? float.Parse(cc[2], CI) : 0f;
                    }
                    else if (kv[0] == "palme")   // palme=x,y;x,y: where the light leaves his palms in the strike image
                        a.palme = kv[1].Split(';').Select(p => p.Split(',')).Select(p => new Vector2(float.Parse(p[0], CI), float.Parse(p[1], CI))).ToArray();
                    else throw new Exception("unknown word " + w + " in " + f[0]);
                }
            EditorUtility.SetDirty(a);
            n++;
        }
        log.Append($"{n} abilities; ");

        foreach (var l in lines.Where(l => l.StartsWith("luptator=")))
        {
            var f = F(l);
            if (f.Length < 17) throw new Exception("luptator needs 17 fields: " + l);
            var s = Load<FisaLuptator>(f[0]);
            s.nume = f[1];
            s.fata = Sprite(f[2]);
            s.portret = Sprite(f[3]);
            s.arma = Sprite(f[4]);
            s.set = f[5] == "-" ? null : Sprite(f[5]);
            s.numeSet = f[6];
            s.viata = int.Parse(f[7], CI);
            s.armura = int.Parse(f[8], CI);
            s.viteza = int.Parse(f[9], CI);
            s.precizie = int.Parse(f[10], CI);
            s.eschiva = int.Parse(f[11], CI);
            s.dauneMin = int.Parse(f[12], CI);
            s.dauneMax = int.Parse(f[13], CI);
            s.critic = int.Parse(f[14], CI);
            s.imagini = AssetDatabase.LoadAssetAtPath<ImaginiLovitura>(f[15]) ?? throw new Exception("no strike images " + f[15] + " (LovituraBuilder)");
            s.descriere = f[16];
            s.prefab = f.Length > 17 && f[17].Length > 0 && f[17] != "-"
                ? AssetDatabase.LoadAssetAtPath<GameObject>(f[17]) ?? throw new Exception("no prefab " + f[17])
                : null;
            s.persoana = f.Length > 18 ? f[18] : "";
            s.mortViu = f.Length > 19 && f[19] == "mortviu";   // undead: the burning rays strike harder
            foreach (var (key, list) in new[] { ("abilitati=", s.abilitati), ("stiute=", s.stiute), ("active=", s.active) })
            {
                var al = lines.FirstOrDefault(x => x.StartsWith(key) && F(x)[0] == f[0]);
                list.Clear();
                if (al == null) continue;
                foreach (var path in F(al)[1].Split(',').Select(x => x.Trim()).Where(x => x.Length > 0))
                    list.Add(AssetDatabase.LoadAssetAtPath<Abilitate>(path) ?? throw new Exception("no ability " + path));
            }
            if (s.active.Count > 4) throw new Exception(s.nume + ": more than 4 active abilities");
            var arm = lines.FirstOrDefault(x => x.StartsWith("armura=") && F(x)[0] == f[0]);   // the armour's levels
            s.numeArmura = arm != null ? F(arm)[1] : "";
            var art = lines.FirstOrDefault(x => x.StartsWith("articulat=") && F(x)[0] == f[0]);   // his name inside a sentence
            s.numeInFraza = art != null ? F(art)[1] : "";
            var reg = lines.FirstOrDefault(x => x.StartsWith("regula=") && F(x)[0] == f[0]);   // the rule he chooses by
            s.regula = reg != null ? F(reg)[1] : "";
            s.armuraPeNivel = arm != null ? int.Parse(F(arm)[2], CI) : 0;
            EditorUtility.SetDirty(s);
            log.Append($"{s.nume}: {s.abilitati.Count} abilities, {s.stiute.Count} known, {s.active.Count} active; ");
        }

        var ll = lines.FirstOrDefault(l => l.StartsWith("lista="));
        if (ll != null)
        {
            var lista = Load<ListaLuptatori>(F(ll)[0]);
            foreach (var (key, list) in new[] { ("aliati=", lista.aliati), ("inamici=", lista.inamici) })
            {
                list.Clear();
                var al = lines.FirstOrDefault(x => x.StartsWith(key));
                if (al == null) continue;
                foreach (var path in al.Substring(key.Length).Split(',').Select(x => x.Trim()).Where(x => x.Length > 0))
                    list.Add(AssetDatabase.LoadAssetAtPath<FisaLuptator>(path) ?? throw new Exception("no fighter " + path));
            }
            EditorUtility.SetDirty(lista);
            log.Append($"list: {lista.aliati.Count(x => x.prefab != null)}/{lista.aliati.Count} allies and {lista.inamici.Count(x => x.prefab != null)}/{lista.inamici.Count} enemies ready; ");
        }

        var ol = lines.FirstOrDefault(l => l.StartsWith("obiecte="));
        if (ol != null)
        {
            var o = Load<ObiecteGrup>(F(ol)[0]);
            o.obiecte.Clear();
            foreach (var l in lines.Where(l => l.StartsWith("obiect=")))
            {
                var f = F(l);
                o.obiecte.Add(new ObiecteGrup.Obiect
                {
                    nume = f[0], iconita = Sprite(f[1]), cate = int.Parse(f[2], CI),
                    efect = (EfectObiect)Enum.Parse(typeof(EfectObiect), f[3]), tarie = int.Parse(f[4], CI), descriere = f[5],
                });
            }
            EditorUtility.SetDirty(o);
            log.Append($"{o.obiecte.Count} items; ");
        }
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    static T Load<T>(string path) where T : ScriptableObject
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(path);
        if (a != null) return a;
        a = ScriptableObject.CreateInstance<T>();
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        AssetDatabase.CreateAsset(a, path);
        return a;
    }

    static Sprite Sprite(string png) => AssetDatabase.LoadAssetAtPath<Sprite>(png) ?? throw new Exception("no sprite " + png + " (imported as a sprite?)");

    /// <summary>"110/110": the high line then the low line, each front to back.</summary>
    static bool[] Places(string s)
    {
        var rows = s.Split('/');
        if (rows.Length != 2 || rows[0].Length != 3 || rows[1].Length != 3) throw new Exception("places must look like 110/110: " + s);
        var r = new bool[AsezareLupta.Locuri];
        for (int row = 0; row < 2; row++)
            for (int col = 0; col < 3; col++)
                r[Abilitate.LocDinGrila(row, col)] = rows[row][col] == '1';
        return r;
    }

    static ImaginiLovitura.Imagine Strike(string png)
    {
        var imp = AssetImporter.GetAtPath(png) as TextureImporter ?? throw new Exception("no image " + png);
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 100f;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = true;
        imp.filterMode = FilterMode.Trilinear;
        imp.maxTextureSize = 2048;
        imp.textureCompression = TextureImporterCompression.CompressedHQ;
        var st = new TextureImporterSettings();
        imp.ReadTextureSettings(st);
        st.spriteMeshType = SpriteMeshType.FullRect;
        st.spriteAlignment = (int)SpriteAlignment.Center;
        imp.SetTextureSettings(st);
        imp.SaveAndReimport();
        var t = new Texture2D(2, 2);
        t.LoadImage(File.ReadAllBytes(png));
        var px = t.GetPixels32();
        int w = t.width, h = t.height;
        float Share(Func<int, int> index, int count) => Enumerable.Range(0, count).Count(i => px[index(i)].a > 128) / (float)count;
        var im = new ImaginiLovitura.Imagine
        {
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>(png),
            taiatJos = Share(i => i, w) > k_Cut,
            taiatSus = Share(i => (h - 1) * w + i, w) > k_Cut,
            taiatStanga = Share(i => i * w, h) > k_Cut,
            taiatDreapta = Share(i => i * w + w - 1, h) > k_Cut,
        };
        UnityEngine.Object.DestroyImmediate(t);
        return im;
    }
}
