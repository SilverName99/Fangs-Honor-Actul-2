using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace FangsHonor.Interfata
{
    /// <summary>
    /// Act 1's look, asked by the author for Act 2 (20 December 2026): its fonts and its interface pieces.
    /// <list type="bullet">
    /// <item>Georgia: Act 1's text (the dialogue, the buttons, the panels). It is Microsoft's and may not be shared, so it
    /// is not in the project: it is taken from the system while the game runs, as Act 1 took it in the browser; where the
    /// system has no Georgia, the theme's font is used.</item>
    /// <item>Caveat and Dancing Script: the handwriting of Act 1's book (OFL, Assets/Fonts; Tools/unity/FonturiBuilder.cs).</item>
    /// <item>The pieces: Act 1's images in Resources/Actul1 (Tools/img/interfata_actul1.py).</item>
    /// </list>
    /// </summary>
    public static class FonturiActul1
    {
        static readonly Dictionary<string, TMP_FontAsset> s_Sistem = new Dictionary<string, TMP_FontAsset>();
        static readonly Dictionary<string, Sprite> s_Piese = new Dictionary<string, Sprite>();
        static TMP_FontAsset s_Caveat, s_Dancing;

        static TMP_FontAsset Sistem(string familie, string stil, TMP_FontAsset altfel)
        {
            string cheie = familie + "/" + stil;
            // made while playing, so gone when Play stops, while the dictionary outlives it: one that is gone is made
            // again (the second Play lost Georgia everywhere); one the system hasn't (a real null) is not asked for twice
            if (!s_Sistem.TryGetValue(cheie, out var f) || (f is not null && f == null))
            {
                try { f = TMP_FontAsset.CreateFontAsset(familie, stil, 90); }
                catch { f = null; }
                if (f != null)
                {
                    f.name = $"{familie} {stil} (sistem)";
                    f.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                }
                s_Sistem[cheie] = f;
            }
            if (f != null && altfel != null && (f.fallbackFontAssetTable == null || !f.fallbackFontAssetTable.Contains(altfel)))
            {
                f.fallbackFontAssetTable ??= new List<TMP_FontAsset>();
                f.fallbackFontAssetTable.Add(altfel);
            }
            return f != null ? f : altfel;
        }

        /// <summary>Georgia, from the system (else <paramref name="altfel"/>).</summary>
        public static TMP_FontAsset Georgia(TMP_FontAsset altfel) => Sistem("Georgia", "Regular", altfel);

        public static TMP_FontAsset GeorgiaBold(TMP_FontAsset altfel) => Sistem("Georgia", "Bold", altfel);

        public static TMP_FontAsset GeorgiaItalic(TMP_FontAsset altfel) => Sistem("Georgia", "Italic", altfel);

        /// <summary>Caveat: the book's handwriting (the lists, the texts).</summary>
        public static TMP_FontAsset Caveat => Scris(ref s_Caveat, "Fonturi/Caveat SDF");

        /// <summary>Dancing Script: the book's titles.</summary>
        public static TMP_FontAsset Dancing => Scris(ref s_Dancing, "Fonturi/DancingScript SDF");

        static TMP_FontAsset s_Cinzel;

        /// <summary>Cinzel Bold, made while playing from the font's file, as the book's handwriting is (without it, <paramref name="altfel"/>).</summary>
        public static TMP_FontAsset CinzelGros(TMP_FontAsset altfel)
        {
            if (s_Cinzel != null) return s_Cinzel;
            var ttf = Resources.Load<Font>("Fonturi/CinzelBold");
            try { s_Cinzel = ttf != null ? TMP_FontAsset.CreateFontAsset(ttf) : null; }
            catch { s_Cinzel = null; }
            if (s_Cinzel == null) return altfel;
            s_Cinzel.name = "Cinzel Bold (din joc)";
            s_Cinzel.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            s_Cinzel.fallbackFontAssetTable = new List<TMP_FontAsset> { altfel };
            return s_Cinzel;
        }

        /// <summary>Segoe UI Symbol, from the system: the signs the handwriting hasn't (✓, ▸), as the browser finds them.</summary>
        public static TMP_FontAsset Semne => Sistem("Segoe UI Symbol", "Regular", null);

        // a copy made while playing, from the font of the asset, so that the signs' font can stand behind it without
        // touching the asset on disk
        static TMP_FontAsset Scris(ref TMP_FontAsset tinut, string cale)
        {
            if (tinut != null) return tinut;
            var a = Resources.Load<TMP_FontAsset>(cale);
            TMP_FontAsset f = null;
            if (a != null && a.sourceFontFile != null)
                try { f = TMP_FontAsset.CreateFontAsset(a.sourceFontFile); }
                catch { f = null; }
            if (f == null) return tinut = a;
            f.name = a.name + " (cu semne)";
            f.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            // bold as the browser's heavier weight: thicker letters, without TMP's spacing them out (Act 1's step of now)
            f.boldStyle = 0.5f;
            f.boldSpacing = 0f;
            f.fallbackFontAssetTable = new List<TMP_FontAsset>();
            var s = Semne;
            if (s != null) f.fallbackFontAssetTable.Add(s);
            return tinut = f;
        }

        /// <summary>One of Act 1's interface pieces (Resources/Actul1/&lt;name&gt;.png).</summary>
        public static Sprite Piesa(string nume)
        {
            if (!s_Piese.TryGetValue(nume, out var s) || s == null) s_Piese[nume] = s = Resources.Load<Sprite>("Actul1/" + nume);
            return s;
        }

        /// <summary>Act 1's dark brown of the text on parchment (#2a1a0e).</summary>
        public static Color Maro => new Color(42f / 255f, 26f / 255f, 14f / 255f);

        /// <summary>Act 1's cream of the text on dark (#f3e6c8).</summary>
        public static Color Crem => new Color(243f / 255f, 230f / 255f, 200f / 255f);

        /// <summary>The alpha of a dark veil that darkens as Act 1's of alpha <paramref name="a"/> does. The browser blends
        /// in sRGB, this project in linear space, where the same veil comes out much weaker (rgba(0,0,0,.45) left the
        /// scene at 77% of its light instead of 55%): over black the two agree when 1 − a' = (1 − a)^2.2.</summary>
        public static float Voal(float a) => 1f - Mathf.Pow(1f - Mathf.Clamp01(a), 2.2f);
    }
}
