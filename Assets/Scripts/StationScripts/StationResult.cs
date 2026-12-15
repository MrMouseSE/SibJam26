using System.Collections.Generic;

namespace StationScripts
{
    /// <summary>What one station use produced: ticks spent, receipt lines, tags.</summary>
    public class StationResult
    {
        public int Ticks = 1;
        public readonly List<ReceiptLine> Lines = new();
        public readonly List<string> Tags = new();
        public readonly Dictionary<string, float> Values = new();

        /// <summary>An explicit defect of this step (a burnt or empty shot, curdled milk); None — fine.</summary>
        public DrinkDefect Defect;

        /// <summary>Another drink is made instead of the order: the cup is poured out, finished steps are lost.</summary>
        public DrinkRecipe SwitchTo;

        /// <summary>Steps thrown away (the trash bin): they are undone with their receipt lines, tags and values.</summary>
        public readonly List<StationId> Discard = new();
    }
}
