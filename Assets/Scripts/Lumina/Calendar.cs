namespace FangsHonor.Lumina
{
    /// <summary>
    /// The calendar of the game (the months' names are the author's, 27 December 2026; the year is PROVISIONAL,
    /// jocul_nou.md): twelve months of 30 days with the old Romanian folk names, the game starting on 15 Brumărel
    /// (autumn, the leaves falling) of the year 1112, and day 1 of the game a Monday, as in Act 1 (src/timp.js).
    /// The days come from the hours of <see cref="MomentulZilei"/>: each time the clock passes midnight, a day goes by.
    /// </summary>
    public static class Calendar
    {
        public static readonly string[] Luni =
        {
            "Gerar", "Făurar", "Marț", "Prier", "Florar", "Cireșar",
            "Cuptor", "Gustar", "Răpciune", "Brumărel", "Brumar", "Undrea",
        };

        public static readonly string[] ZileSaptamana = { "Luni", "Marți", "Miercuri", "Joi", "Vineri", "Sâmbătă", "Duminică" };

        public const int ZilePeLuna = 30;
        public const int LunaStart = 9;     // Brumărel
        public const int ZiuaStart = 15;
        public const int AnulStart = 1112;

        /// <summary>The date on day <paramref name="ziJoc"/> of the game (1 = the first).</summary>
        public static (string ziSaptamana, int zi, string luna, int an) Data(int ziJoc)
        {
            int n = (LunaStart * ZilePeLuna + ZiuaStart - 1) + (ziJoc - 1);
            int an = AnulStart + n / (12 * ZilePeLuna);
            n %= 12 * ZilePeLuna;
            int saptamana = ((ziJoc - 1) % 7 + 7) % 7;
            return (ZileSaptamana[saptamana], n % ZilePeLuna + 1, Luni[n / ZilePeLuna], an);
        }

        /// <summary>The same day as (year, month 1..12, day).</summary>
        public static (int an, int luna, int zi) Ziua(int ziJoc)
        {
            int n = AnulStart * 12 * ZilePeLuna + LunaStart * ZilePeLuna + ZiuaStart - 1 + ziJoc - 1;
            return (n / (12 * ZilePeLuna), n / ZilePeLuna % 12 + 1, n % ZilePeLuna + 1);
        }

        /// <summary>The day of the week (0 = Monday) of any day, however old (month 1..12).</summary>
        public static int ZiDinSaptamana(int an, int luna, int zi)
        {
            int n = ((an - AnulStart) * 12 + luna - 1 - LunaStart) * ZilePeLuna + zi - ZiuaStart;
            return (n % 7 + 7) % 7;
        }

        /// <summary>Weekend (Saturday, Sunday): some people's days differ (the characters' schedule).</summary>
        public static bool Weekend(int ziJoc) => ((ziJoc - 1) % 7 + 7) % 7 >= 5;
    }
}
