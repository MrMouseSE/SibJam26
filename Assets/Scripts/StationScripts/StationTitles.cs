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
            _ => throw new ArgumentOutOfRangeException(nameof(id), id, null)
        };
    }
}
