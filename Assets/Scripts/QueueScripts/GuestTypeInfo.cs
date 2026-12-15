using System;
using System.Collections.Generic;
using RegularsScripts;

namespace QueueScripts
{
    /// <summary>A kind of guest: how often it comes, patience, expectation, sprites.</summary>
    [Serializable]
    public class GuestTypeInfo
    {
        public string Name;
        public float Weight = 1f;
        public int Patience = 14;
        public float ExpectationBonus;

        /// <summary>Chance that a guest of this type asks for an additive (AdditiveSettings.Items) with the drink.</summary>
        public float AdditiveChance;

        /// <summary>Chance that a guest of this type asks for a certain milk (PantrySettings.Milks) with a milk drink; 0 draws nothing.</summary>
        public float MilkChance;
        public List<string> Sprites = new();

        /// <summary>A regular of this type at level 2 (a trait) and on top of it at level 3 (the strongest trait).</summary>
        public RegularPerk Level2 = new();
        public RegularPerk Level3 = new();
    }
}
