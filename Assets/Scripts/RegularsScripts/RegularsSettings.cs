using System;
using System.Collections.Generic;

namespace RegularsScripts
{
    /// <summary>A name for a person (customer sprite) who becomes a regular.</summary>
    [Serializable]
    public class RegularName
    {
        public string Sprite;
        public string Name;
    }

    /// <summary>Balance of the regulars: visits, orders on the card per level, the card file.</summary>
    [Serializable]
    public class RegularsSettings
    {
        /// <summary>Every regular decides each morning whether to come today (plus perks).</summary>
        public float VisitChance = 0.8f;

        /// <summary>Regulars come within this share of the shift from its start.</summary>
        public float ArriveWithin = 0.75f;

        /// <summary>Orders (stamps) on the card at level 1, 2, ...; the last level (count + 1) has no stamps.</summary>
        public List<int> OrdersPerLevel = new() { 2, 6 };

        /// <summary>The card file cannot grow beyond this.</summary>
        public int MaxCap = 8;

        /// <summary>Handing a card to a guest costs ticks.</summary>
        public int GiveCardTicks = 1;

        /// <summary>Invitations for tomorrow a shift allows (only to a satisfied regular, one each).</summary>
        public int InvitesPerShift = 2;

        /// <summary>An invited regular comes tomorrow with this much more chance ...</summary>
        public float InviteBonus = 0.15f;

        /// <summary>... but never above this: an invitation is never a sure visit.</summary>
        public float InviteMaxChance = 0.97f;

        /// <summary>An invited regular who comes may come a second time that day (after the first visit is over).</summary>
        public float InviteSecondVisitChance = 0.5f;

        /// <summary>Inviting costs ticks.</summary>
        public int InviteTicks = 1;

        public List<RegularName> Names = new();

        public int MaxLevel => OrdersPerLevel.Count + 1;
    }
}
