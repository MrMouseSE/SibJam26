using System;
using UnityEngine;

namespace ShopScripts
{
    /// <summary>What a shop lot refills.</summary>
    public enum ShopLotKind
    {
        CoffeeJar,
        MilkCarton,
        Cookie,
        Chocolate
    }

    /// <summary>One item of the shop catalog: a pack of portions of one jar / carton / compliment.</summary>
    [Serializable]
    public class ShopLot
    {
        public string Name;
        public ShopLotKind Kind;

        /// <summary>Index in PantrySettings.Jars / Milks (ignored for compliments).</summary>
        public int Index;

        public int Portions;
        public int Price;

        /// <summary>Chance weight in the evening offer.</summary>
        public float Weight = 1f;

        public Sprite Sprite;
    }
}
