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

        /// <summary>Guests still in line at closing time, sent home without a penalty (QueueMechanic.Close).</summary>
        public int SentHome;
        public int Satisfied;

        /// <summary>Guests served water instead of their order.</summary>
        public int WaterServed;

        /// <summary>Guests refused at the counter (they leave without a drink).</summary>
        public int Refused;

        /// <summary>Regulars who decided to come today and are not in the line yet: they join when TicksLeft falls to ArriveAt.</summary>
        public readonly List<(GuestCardState Card, int ArriveAt)> RegularsComing = new();

        /// <summary>The guest last taken to the counter (until the next one is taken).</summary>
        public Guest AtCounter;

        /// <summary>The tutorial guests still to come today (TutorialScripts); empty on a normal day.</summary>
        public readonly List<TutorialScripts.TutorialLesson> Lessons = new();

        /// <summary>Lessons tried again this shift (TutorialMechanic.Repeat).</summary>
        public int LessonRepeats;

        /// <summary>Invitations for tomorrow given this shift (RegularsSettings.InvitesPerShift).</summary>
        public int InvitesUsed;

        public DayState(int ticks)
        {
            TicksLeft = ticks;
        }
    }
}
