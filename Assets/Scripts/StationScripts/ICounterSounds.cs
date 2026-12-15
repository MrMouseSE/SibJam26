namespace StationScripts
{
    /// <summary>Action sounds of the counter: one per accepted gesture (audit 2026-12-15 § 4).</summary>
    public enum CounterSound
    {
        PortafilterLock, // the portafilter locks into the machine group
        GrindDone,       // the grinder stops: the dose is in the basket
        MilkPour,        // a carton pours into the pitcher
        WaterPour        // the carafe tops up the americano
    }

    /// <summary>
    /// Plays a counter sound. Draws nothing from the week random: the clip of a sound is fixed, so sound never shifts
    /// the game's random sequence (and the balance simulator, which plays none, stays in step).
    /// </summary>
    public interface ICounterSounds
    {
        void Play(CounterSound sound);
    }
}
