using System;
using PointerScripts;
using StationScripts.AddToCupScripts;
using StationScripts.PantryScripts;

namespace StationScripts
{
    /// <summary>Which carried item starts which step when dropped on a counter station.</summary>
    public static class CarryRules
    {
        /// <summary>The step that an item dropped on a counter station starts, or null.</summary>
        public static StationId? StepFor(DragItemKind item, StationId target)
        {
            if (item == DragItemKind.CoffeeJar && target == StationId.Grind) return StationId.TakeCoffee;
            if (item == DragItemKind.MilkCarton && target == StationId.Steam) return StationId.TakeMilk;
            if (item == DragItemKind.Pitcher && target == StationId.Steam) return StationId.Steam;
            if (item == DragItemKind.Portafilter && target == StationId.Grind) return StationId.Grind;
            if (item == DragItemKind.Portafilter && target == StationId.Tamp) return StationId.Tamp;
            if (item == DragItemKind.Portafilter && target == StationId.Extract) return StationId.Extract;
            if (item == DragItemKind.Cup && target == StationId.LatteArt) return StationId.LatteArt;
            if (item == DragItemKind.Cup && target == StationId.Serve) return StationId.Serve;
            if (item == DragItemKind.Cup && target == StationId.Water) return StationId.AddHotWater; // a click is the emergency water
            if (target == StationId.Trash) return TrashScripts.TrashMechanic.StepFor(item);
            return null;
        }

        /// <summary>Like the 2-arg one, but a cup on the latte art spot does the step of that spot for the recipe (LatteSpotStep).</summary>
        public static StationId? StepFor(DragItemKind item, StationId target, DrinkInProgress drink)
        {
            var step = StepFor(item, target);
            return step == StationId.LatteArt ? LatteSpotStep(drink) : step;
        }

        /// <summary>
        /// What the cup on the latte art spot does: first the ingredient into the cup (AddToCup) if the recipe has it,
        /// then the milk — the plain pour (PourMilk) or the latte art.
        /// </summary>
        public static StationId LatteSpotStep(DrinkInProgress drink)
        {
            var steps = drink.Recipe.Steps;
            var milk = steps.Contains(StationId.PourMilk) ? StationId.PourMilk : StationId.LatteArt;
            if (steps.Contains(StationId.AddToCup) && (!drink.Done.Contains(StationId.AddToCup) || !steps.Contains(milk)))
                return StationId.AddToCup;
            return milk;
        }

        /// <summary>The items carried onto counter stations (the tamper goes on the portafilter inside the close-up).</summary>
        public static readonly DragItemKind[] CounterItems =
            { DragItemKind.CoffeeJar, DragItemKind.MilkCarton, DragItemKind.Portafilter, DragItemKind.Cup, DragItemKind.Pitcher };

        /// <summary>
        /// The counter station a drop lands on: the station under the pointer, or the steam station for a milk carton
        /// released over the pitcher — the pitcher is where the milk goes; the one item-on-item drop. Null: nowhere.
        /// </summary>
        public static StationId? TargetOf(ItemDrop drop)
        {
            if (drop.Item.Kind == DragItemKind.MilkCarton && drop.OnItem != null && drop.OnItem.Kind == DragItemKind.Pitcher)
                return StationId.Steam;
            return drop.Target != null && drop.Target.Kind == ClickTargetKind.Station ? drop.Target.Station : null;
        }

        /// <summary>
        /// What carrying item onto the target (item null: a click on it) would do now: the step, or why not. One rule for
        /// the drop, the click and the highlight; canUse is the station's own CanUse (the last word), the rest only
        /// explains a refusal. No side effects.
        /// </summary>
        public static CarryCheck Check(DragItemKind? item, StationId target, DrinkInProgress drink, Func<StationId, bool> canUse,
            PantryStock stock, AddToCupSettings cup)
        {
            StationId? step = item is { } carried ? StepFor(carried, target, drink) : StartsByDrop(target, drink) ? null : target;
            if (step == null)
                return CarryCheck.No(null, item is { } k ? $"{ItemName(k)} сюда не ставят" : $"Перенесите сюда {Needs(target)}");
            var s = step.Value;
            return canUse(s) ? CarryCheck.Yes(s) : CarryCheck.No(s, Reason(s, drink, stock, cup));
        }

        /// <summary>Why a step cannot start now (the station said no).</summary>
        public static string Reason(StationId step, DrinkInProgress drink, PantryStock stock, AddToCupSettings cup)
        {
            if (drink.IsFinished) return "Заказ уже закончен";
            switch (step)
            {
                case StationId.Water: return "Вода уже налита";
                case StationId.TrashGrounds: return "В рожке нечего выбрасывать";
                case StationId.TrashCup: return drink.IsAsOrdered ? "Чашка пуста" : "Вместо заказа — вода: её подают";
                case StationId.TrashMilk: return "В питчере нечего выливать";
            }

            if (!drink.Recipe.Steps.Contains(step)) return $"В заказе «{drink.Recipe.Name}» нет шага «{StationTitles.Title(step)}»";
            if (drink.Done.Contains(step)) return $"Уже сделано: «{StationTitles.Title(step)}»";
            foreach (var need in step == StationId.Serve ? drink.Recipe.Steps : StationRules.Prerequisites(step))
                if (need != StationId.Serve && drink.Recipe.Steps.Contains(need) && !drink.Done.Contains(need))
                    return $"Сначала {StationTitles.Imperative(need)}";
            if (step == StationId.AddToCup && !PantryMechanic.HasCupIngredient(stock, drink))
                return $"Закончилось: {cup.Items[drink.Recipe.Ingredient].Name} — налейте воду или откажите";
            return $"Сейчас нельзя: «{StationTitles.Title(step)}»";
        }

        public static string ItemName(DragItemKind kind) => kind switch
        {
            DragItemKind.CoffeeJar => "Банку кофе",
            DragItemKind.MilkCarton => "Пакет молока",
            DragItemKind.Portafilter => "Рожок",
            DragItemKind.Cup => "Чашку",
            DragItemKind.Pitcher => "Питчер",
            DragItemKind.Tamper => "Темпер",
            _ => kind.ToString()
        };

        /// <summary>What a drop station takes, for a click on it.</summary>
        private static string Needs(StationId target) => target switch
        {
            StationId.Grind => "банку кофе или рожок",
            StationId.Tamp or StationId.Extract => "рожок",
            StationId.Steam => "пакет молока или питчер",
            StationId.LatteArt or StationId.Serve => "чашку",
            StationId.Trash => "рожок, чашку или питчер",
            _ => "предмет"
        };

        /// <summary>Steps that start only when their item is dropped on the station; a click does nothing (serving a water drink still starts by a click).</summary>
        public static bool StartsByDrop(StationId id, DrinkInProgress drink)
        {
            if (id is StationId.Grind or StationId.Tamp or StationId.Extract or StationId.LatteArt or StationId.Steam
                or StationId.Trash or StationId.AddToCup) return true;
            return id == StationId.Serve && !drink.Recipe.Steps.Contains(StationId.Water);
        }
    }

    /// <summary>The answer of CarryRules.Check: the step the action starts, or the reason it does nothing.</summary>
    public readonly struct CarryCheck
    {
        public readonly StationId? Step;
        public readonly string Refusal;

        private CarryCheck(StationId? step, string refusal)
        {
            Step = step;
            Refusal = refusal;
        }

        public bool Accepted => Refusal == null;

        public static CarryCheck Yes(StationId step) => new(step, null);
        public static CarryCheck No(StationId? step, string reason) => new(step, reason);
    }
}
