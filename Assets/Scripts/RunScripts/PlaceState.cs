using System.Collections.Generic;

namespace RunScripts
{
    /// <summary>One cafe week. Not saved.</summary>
    public class PlaceState
    {
        public readonly int PlaceIndex;
        public readonly int WeekSeed;
        public readonly int BuyoutPrice;
        public readonly IRandom Random;
        public float GrinderSetting; // 0 = finest; the grinder keeps it for the week

        public int Day; // 0-based
        public int Wallet;
        public float Hype = 50f;
        public float LastReceiptTotal;
        public readonly Dictionary<string, int> Stamps = new();
        public readonly List<string> Equipment = new();

        public PlaceState(int placeIndex, int weekSeed, int buyoutPrice)
        {
            PlaceIndex = placeIndex;
            WeekSeed = weekSeed;
            BuyoutPrice = buyoutPrice;
            Random = new SeededRandom(weekSeed);
            GrinderSetting = Random.Value();
        }
    }
}
