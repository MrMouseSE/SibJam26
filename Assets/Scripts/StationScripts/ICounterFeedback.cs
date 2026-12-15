using System.Collections.Generic;
using PointerScripts;

namespace StationScripts
{
    /// <summary>What the counter input tells the screen while the player acts (Audit 2026-12-15 §§ 4–5, plan task 08).</summary>
    public interface ICounterFeedback
    {
        /// <summary>
        /// The stations that accept the carried item now (nothing in hand: any action) — the same rule the drop and the
        /// click use (CarryRules.Check).
        /// </summary>
        void ShowTargets(DrinkInProgress drink, IReadOnlyCollection<StationId> accepted, DragItemKind? carried);

        /// <summary>Why the last drop or click did nothing; null clears it.</summary>
        void ShowRefusal(string reason);
    }
}
