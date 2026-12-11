using System.Collections.Generic;
using DifficultyScripts;
using EquipmentScripts;
using StationScripts.PantryScripts;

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
        /// <summary>Equipment bought for this cafe: piece → index in EquipmentSettings.Items (EquipmentMechanic).</summary>
        public readonly Dictionary<EquipmentPiece, int> Equipment = new();

        /// <summary>Coffee, milk and compliments left this week (RunMechanic.StartWeek fills the start stock).</summary>
        public readonly PantryStock Stock = new();

        /// <summary>The difficulty levers of this cafe (DifficultyMechanic.For at the week start); the default changes nothing.</summary>
        public PlaceDifficulty Difficulty = new();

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
