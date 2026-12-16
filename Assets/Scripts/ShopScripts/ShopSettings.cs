using System;
using System.Collections.Generic;

namespace ShopScripts
{
    /// <summary>Balance of the evening shop: the catalog and how many lots an evening offers.</summary>
    [Serializable]
    public class ShopSettings
    {
        public List<ShopLot> Catalog = new()
        {
            new() { Name = "светлая обжарка", Kind = ShopLotKind.CoffeeJar, Index = 0, Portions = 6, Price = 40, Shelf = true },
            new() { Name = "средняя обжарка", Kind = ShopLotKind.CoffeeJar, Index = 1, Portions = 6, Price = 40, Shelf = true },
            new() { Name = "тёмная обжарка", Kind = ShopLotKind.CoffeeJar, Index = 2, Portions = 6, Price = 40, Shelf = true },
            new() { Name = "коровье молоко", Kind = ShopLotKind.MilkCarton, Index = 0, Portions = 4, Price = 24, Shelf = true },
            new() { Name = "овсяное молоко", Kind = ShopLotKind.MilkCarton, Index = 1, Portions = 4, Price = 30, Shelf = true },
            new() { Name = "миндальное молоко", Kind = ShopLotKind.MilkCarton, Index = 2, Portions = 4, Price = 36, Shelf = true },
            new() { Name = "безлактозное молоко", Kind = ShopLotKind.MilkCarton, Index = 3, Portions = 4, Price = 30, Shelf = true },
            new() { Name = "печенье", Kind = ShopLotKind.Cookie, Portions = 6, Price = 15, Weight = 0.7f },
            new() { Name = "шоколадки", Kind = ShopLotKind.Chocolate, Portions = 3, Price = 20, Weight = 0.7f },
            new() { Name = "карта гостя", Kind = ShopLotKind.GuestCard, Price = 80, PriceStep = 40, Weight = 1.5f },
            new() { Name = "место в картотеке", Kind = ShopLotKind.CardFileSlot, Price = 120, PriceStep = 60, Weight = 0.8f },
        };

        /// <summary>Lots drawn tonight from the catalog by weight, besides the base shelf (at most ShopMechanic.MaxLots).</summary>
        public int LotsPerEvening = 4;
    }
}
