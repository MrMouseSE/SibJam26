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

        /// <summary>Compliment stock left this shift.</summary>
        public int Cookies;
        public int Chocolates;

        public DayState(int ticks)
        {
            TicksLeft = ticks;
        }
    }
}
