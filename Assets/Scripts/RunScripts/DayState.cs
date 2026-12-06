namespace RunScripts
{
    /// <summary>One shift at the counter.</summary>
    public class DayState
    {
        public int TicksLeft;
        public int CustomersServed;

        public DayState(int ticks)
        {
            TicksLeft = ticks;
        }
    }
}
