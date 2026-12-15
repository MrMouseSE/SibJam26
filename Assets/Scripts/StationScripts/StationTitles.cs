using System;

namespace StationScripts
{
    /// <summary>Player-facing station names.</summary>
    public static class StationTitles
    {
        public static string Title(StationId id) => id switch
        {
            StationId.Order => "Заказ",
            StationId.TakeCoffee => "Взять кофе",
            StationId.Grind => "Смолоть",
            StationId.Tamp => "Спрессовать",
            StationId.Extract => "Пролить",
            StationId.TakeMilk => "Взять молоко",
            StationId.Steam => "Молоко паром",
            StationId.LatteArt => "Латте-арт",
            StationId.Serve => "Подача",
            StationId.Water => "Вода",
            StationId.PourMilk => "Влить молоко",
            StationId.Trash => "Мусорка",
            StationId.TrashGrounds => "Выбросить кофе",
            StationId.TrashCup => "Вылить чашку",
            StationId.TrashMilk => "Вылить молоко",
            StationId.Refuse => "Отказать",
            StationId.AddToCup => "Добавить в чашку",
            StationId.AddHotWater => "Долить воду",
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
        };

        /// <summary>The step as an instruction, for «Сначала …» (CarryRules.Check).</summary>
        public static string Imperative(StationId id) => id switch
        {
            StationId.TakeCoffee => "засыпьте кофе в кофемолку",
            StationId.Grind => "смелите кофе в рожок",
            StationId.Tamp => "спрессуйте кофе",
            StationId.Extract => "пролейте эспрессо",
            StationId.TakeMilk => "налейте молоко в питчер",
            StationId.Steam => "взбейте молоко паром",
            StationId.LatteArt => "нарисуйте латте-арт",
            StationId.PourMilk => "влейте молоко в чашку",
            StationId.AddToCup => "добавьте ингредиент в чашку",
            StationId.AddHotWater => "долейте горячую воду к шоту",
            _ => Title(id).ToLowerInvariant()
        };
    }
}
