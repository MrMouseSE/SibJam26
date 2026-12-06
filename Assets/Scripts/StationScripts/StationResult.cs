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
    }
}
