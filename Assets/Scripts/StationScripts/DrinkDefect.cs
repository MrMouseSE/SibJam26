namespace StationScripts
{
    /// <summary>
    /// An explicit defect of a step (audit 2026-12-15 § 3, plan task 13): kept as the step's result, not read from the
    /// receipt text; the bin undoes it with its step, water pours it out; a served defect never satisfies the guest.
    /// </summary>
    public enum DrinkDefect
    {
        None,
        BurntShot,   // the extraction ran to the end of the gauge
        EmptyShot,   // too little coffee in the basket (ExtractSettings.EmptyShotDose)
        CurdledMilk  // the milk boiled past SteamSettings.CurdleTemp
    }

    public static class DrinkDefects
    {
        /// <summary>For the ticket and the receipt: «пролив сгорел».</summary>
        public static string Text(DrinkDefect defect) => defect switch
        {
            DrinkDefect.BurntShot => "пролив сгорел",
            DrinkDefect.EmptyShot => "пустой шот",
            DrinkDefect.CurdledMilk => "молоко свернулось",
            _ => ""
        };
    }
}
