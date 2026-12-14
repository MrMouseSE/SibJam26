using System;
using EquipmentScripts;
using RunScripts;
using StationScripts;

namespace ShopScripts
{
    /// <summary>What a shop lot gives: the text of the tooltip over the hovered lot (ShopViewMechanic).</summary>
    public static class ShopTooltip
    {
        public static string Text(RunDescription d, RunState run, PlaceState place, ShopLot lot)
        {
            var stock = place.Stock;
            switch (lot.Kind)
            {
                case ShopLotKind.CoffeeJar:
                {
                    var jar = d.Pantry.Jars[lot.Index];
                    return $"<b>{Capital(jar.Name)}</b>: {lot.Portions} порций\n" +
                           $"+{jar.Plus:0.#} к чеку за «{StationTitles.Title(StationId.TakeCoffee)}», свой помол\n" +
                           $"В запасе: {stock.Jars[lot.Index]}";
                }
                case ShopLotKind.MilkCarton:
                {
                    var milk = d.Pantry.Milks[lot.Index];
                    return $"<b>{Capital(milk.Name)}</b>: {lot.Portions} порций\n" +
                           $"+{milk.Plus:0.#} к чеку за «{StationTitles.Title(StationId.TakeMilk)}»\n" +
                           $"В запасе: {stock.Milks[lot.Index]}";
                }
                case ShopLotKind.Cookie:
                    return $"<b>Печенье</b>: {lot.Portions} шт.\n" +
                           $"Комплимент на блюдце: +{d.Serve.CookiePlus:0.#} к качеству, если гостю не хватает\n" +
                           $"В запасе: {stock.Cookies}";
                case ShopLotKind.Chocolate:
                    return $"<b>Шоколадки</b>: {lot.Portions} шт.\n" +
                           $"Комплимент на блюдце: +{d.Serve.ChocolatePlus:0.#} к качеству, если гостю не хватает\n" +
                           $"В запасе: {stock.Chocolates}";
                case ShopLotKind.Additive:
                {
                    var item = d.Additives.Items[lot.Index];
                    return $"<b>{lot.Name}</b>: {lot.Portions} порций\n" +
                           $"Гость просил — +{item.Plus:0.#}; забыли — −{d.Additives.MissingPenalty:0.#}\n" +
                           $"В запасе: {stock.Additives[lot.Index]}";
                }
                case ShopLotKind.CupIngredient:
                {
                    var item = d.AddToCup.Items[lot.Index];
                    return $"<b>{lot.Name}</b>: {lot.Portions} порций\n" +
                           $"+{item.Plus:0.#} к чеку за «{StationTitles.Title(StationId.AddToCup)}» — порция в зелёной зоне\n" +
                           $"В запасе: {stock.CupIngredients[lot.Index]}";
                }
                case ShopLotKind.GuestCard:
                    return "<b>Бланк карты гостя</b>\n" +
                           "Выдаётся довольному незнакомцу после подачи: он станет постоянным\n" +
                           $"Картотека: {run.Cards.Count + run.BlankCards}/{run.RegularsCap}";
                case ShopLotKind.CardFileSlot:
                    return "<b>Место в картотеке</b>\n" +
                           "Ещё один постоянный гость одновременно\n" +
                           $"Картотека: {run.Cards.Count + run.BlankCards}/{run.RegularsCap}, предел {d.Regulars.MaxCap}";
                case ShopLotKind.Equipment:
                    return Equipment(d.Equipment, place, lot.Index);
                default:
                    throw new ArgumentOutOfRangeException(nameof(lot.Kind), lot.Kind, null);
            }
        }

        private static string Capital(string name) => char.ToUpper(name[0]) + name.Substring(1);

        private static string Equipment(EquipmentSettings s, PlaceState place, int index)
        {
            var item = s.Items[index];
            var step = StationTitles.Title(EquipmentMechanic.StepOf(item.Piece));
            var installed = EquipmentMechanic.Installed(place, item.Piece);
            return $"<b>{item.Name}</b>\n" +
                   $"+{item.Plus:0.#} к «{step}»" + (item.Multiplier != 1f ? $" и ×{item.Multiplier:0.##} к чеку" : "") + "\n" +
                   $"Мини-игра легче на {item.Ease * 100f:0}%: {EquipmentMechanic.EaseText(item.Piece)}\n" +
                   "До конца недели, только в этой кофейне" +
                   (installed == EquipmentMechanic.None ? "" : $"\nСейчас: {s.Items[installed].Name}");
        }
    }
}
