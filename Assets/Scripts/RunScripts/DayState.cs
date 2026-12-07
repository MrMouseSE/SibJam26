using System.Collections.Generic;
using QueueScripts;

namespace RunScripts
{
    /// <summary>One shift at the counter.</summary>
    public class DayState
    {
        public int TicksLeft;
        public int CustomersServed;
        public readonly List<Guest> Queue = new();
        public int GuestsLeft;
        public int Satisfied;

        /// <summary>Guests served water instead of their order.</summary>
        public int WaterServed;

        public DayState(int ticks)
        {
            TicksLeft = ticks;
        }
    }
}
