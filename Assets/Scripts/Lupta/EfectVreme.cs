namespace FangsHonor.Lupta
{
    /// <summary>
    /// What the weather does in a fight (proposed by Claude, to be decided): fog and rain make everyone miss more, a
    /// downpour also slows them. The index is the weather's in <c>MomentulZilei</c>: clear, fog, rain, downpour.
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

        /// <summary>Precision everyone loses.</summary>
        public static int Precizie(int vreme) => vreme switch { 1 => 10, 2 => 5, 3 => 15, _ => 0 };

        /// <summary>Speed everyone loses.</summary>
        public static int Viteza(int vreme) => vreme == 3 ? 1 : 0;

        public static string Text(int vreme) => vreme switch
        {
            1 => "Nu se vede departe: −10 precizie la toți.",
            2 => "Ploaia bate în ochi: −5 precizie la toți.",
            3 => "Toarnă: −15 precizie și −1 viteză la toți.",
            _ => "Vreme bună: nicio schimbare în luptă.",
        };
    }
}
