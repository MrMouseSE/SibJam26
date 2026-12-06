namespace RunScripts
{
    /// <summary>
    /// Every player action at the counter costs ticks; the shift ends when they run out
    /// (the current drink is finished).
    /// </summary>
    public class ActionClock
    {
        public DayState Day { get; private set; }

        public void StartShift(int ticks) => Day = new DayState(ticks);

        public void Spend(int ticks) => Day.TicksLeft -= ticks;

        public bool IsShiftOver => Day.TicksLeft <= 0;
    }
}
