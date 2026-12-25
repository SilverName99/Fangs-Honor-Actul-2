namespace FangsHonor.Lupta
{
    /// <summary>
    /// What the weather does in a fight (proposed by Claude, to be decided): fog and rain spoil the blows from afar, ours and
    /// theirs (<see cref="Abilitate.deDeparte"/>); a downpour a little those from close by too, and it slows everyone. While
    /// it spoiled them all alike, bad weather helped whoever played badly: the orcs missed too. The index is the weather's in
    /// <c>MomentulZilei</c>: clear, fog, rain, downpour.
    /// </summary>
    public static class EfectVreme
    {
        public static string Nume(int vreme) => vreme switch { 1 => "Ceață", 2 => "Ploaie ușoară", 3 => "Ploaie torențială", _ => "Senin" };

        static FangsHonor.Lumina.MomentulZilei s_Timp;

        /// <summary>The weather of the scene now (clear without one).</summary>
        public static int Acum
        {
            get
            {
                if (s_Timp == null) s_Timp = UnityEngine.Object.FindAnyObjectByType<FangsHonor.Lumina.MomentulZilei>();
                return s_Timp != null ? s_Timp.VremeaCurenta : 0;
            }
        }

        /// <summary>Precision the weather takes from a blow from afar, and what little of it from one from close by
        /// (<paramref name="deDeparte"/> false). PROVISIONAL.</summary>
        public static int Precizie(int vreme, bool deDeparte = true) => vreme switch { 1 => deDeparte ? 10 : 0, 2 => deDeparte ? 5 : 0, 3 => deDeparte ? 15 : 5, _ => 0 };

        /// <summary>Speed everyone loses.</summary>
        public static int Viteza(int vreme) => vreme == 3 ? 1 : 0;

        public static string Text(int vreme) => vreme switch
        {
            1 => "Nu se vede departe: −10 precizie la loviturile de la distanță.",
            2 => "Ploaia bate în ochi: −5 precizie la loviturile de la distanță.",
            3 => "Toarnă: −15 precizie la loviturile de la distanță, −5 la cele de aproape și −1 viteză la toți.",
            _ => "Vreme bună: nicio schimbare în luptă.",
        };
    }
}
