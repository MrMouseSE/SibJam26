using System;
using System.Collections.Generic;
using System.Linq;
using PointerScripts;
using RunScripts;
using StationScripts.AddToCupScripts;
using StationScripts.AdditiveScripts;
using StationScripts.ServeScripts;

namespace StationScripts.PantryScripts
{
    /// <summary>Pure results of taking coffee and milk; the stock of the cafe and its spending.</summary>
    public static class PantryMechanic
    {
        public static bool IsPantry(DragItemKind kind) => kind is DragItemKind.CoffeeJar or DragItemKind.MilkCarton;

        public static StationResult TakeCoffee(CoffeeJarDescription jar)
        {
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"Взять кофе: {jar.Name}", jar.Plus));
            result.Tags.Add(jar.Tag);
            result.Values[DrinkValues.GrindTarget] = jar.GrindTarget;
            return result;
        }

        public static StationResult TakeMilk(MilkDescription milk, int index)
        {
            var result = new StationResult();
            result.Lines.Add(ReceiptLine.Add($"Взять молоко: {milk.Name}", milk.Plus));
            result.Tags.Add(milk.Tag);
            result.Values[DrinkValues.Milk] = index; // which carton: the serving compares it with the guest's request
            return result;
        }

        /// <summary>No milk asked for.</summary>
        public const int AnyMilk = -1;

        /// <summary>
        /// The milk a new guest asks for (audit 2026-12-15, plan task 15): only with a drink that takes milk, with the
        /// chance of the type, any carton of the list; else AnyMilk. Draws nothing when it cannot ask.
        /// </summary>
        public static int OrderMilk(PantrySettings s, float chance, DrinkRecipe order, IRandom random)
        {
            if (chance <= 0f || !order.Steps.Contains(StationId.TakeMilk) || random.Value() >= chance) return AnyMilk;
            return random.Range(0, s.Milks.Count);
        }

        /// <summary>The carton the hand should take: the one asked for, else the first one (index 0 — the cow's milk).</summary>
        public static int PreferredMilk(DrinkInProgress drink) => drink.OrderedMilk == AnyMilk ? 0 : drink.OrderedMilk;

        /// <summary>«Капучино на овсяном молоке» — the order with its milk; the plain name without a request.</summary>
        public static string MilkRequest(PantrySettings s, DrinkInProgress drink) =>
            drink.OrderedMilk == AnyMilk ? null : $"молоко: {s.Milks[drink.OrderedMilk].Name}";

        /// <summary>
        /// The ticket line of the milk request: which carton and how much is left; once poured — whether it is the right
        /// one and how to fix it (the pitcher into the bin before mixing, the cup after). Null: no request.
        /// </summary>
        public static string MilkTicket(PantrySettings s, DrinkInProgress drink, PantryStock stock)
        {
            if (drink.OrderedMilk == AnyMilk || !drink.IsAsOrdered) return null;
            var asked = s.Milks[drink.OrderedMilk].Name;
            if (!drink.Values.TryGetValue(DrinkValues.Milk, out var poured))
            {
                var left = stock.Milks[drink.OrderedMilk];
                return left > 0
                    ? $"Молоко: {asked} (в холодильнике {left})"
                    : $"Молоко: {asked} — закончилось: налейте другое (гость заметит), воду или откажите";
            }

            if ((int)poured == drink.OrderedMilk) return $"Молоко: {asked} ✓";
            var mixed = drink.Done.Contains(StationId.LatteArt) || drink.Done.Contains(StationId.PourMilk);
            return $"Молоко: просили {asked}, в {(mixed ? "чашке" : "питчере")} {s.Milks[(int)poured].Name} — " +
                   (mixed ? "вылейте чашку и переделайте" : "вылейте питчер в мусорку");
        }

        /// <summary>
        /// The receipt line of the guest's milk request at the serve: «как просили» or the minus with the reason. A drink
        /// that is not the order (water) or with no request gets none.
        /// </summary>
        public static ReceiptLine? MilkLine(PantrySettings s, DrinkInProgress drink)
        {
            if (drink.OrderedMilk == AnyMilk || !drink.IsAsOrdered || !drink.Values.TryGetValue(DrinkValues.Milk, out var poured))
                return null;
            var asked = s.Milks[drink.OrderedMilk].Name;
            return (int)poured == drink.OrderedMilk
                ? ReceiptLine.Add($"Молоко {asked}, как просили", 0f)
                : ReceiptLine.Add($"Просили {asked} молоко, налили {s.Milks[(int)poured].Name}", -s.WrongMilkPenalty);
        }

        /// <summary>The recipe step a dropped item performs.</summary>
        public static StationId StepFor(DragItemKind kind) =>
            kind == DragItemKind.CoffeeJar ? StationId.TakeCoffee : StationId.TakeMilk;

        /// <summary>The counter station the item must be dropped on.</summary>
        public static StationId TargetFor(DragItemKind kind) =>
            kind == DragItemKind.CoffeeJar ? StationId.Grind : StationId.Steam;

        /// <summary>
        /// The start stock of a week: every jar, carton, additive and cup ingredient at its StartPortions, compliments from
        /// ServeSettings.
        /// </summary>
        public static void FillStart(PantryStock stock, PantrySettings pantry, ServeSettings serve, AdditiveSettings additives,
            AddToCupSettings cupIngredients)
        {
            stock.CupIngredients.Clear();
            foreach (var ingredient in cupIngredients.Items) stock.CupIngredients.Add(ingredient.StartPortions);
            stock.Additives.Clear();
            foreach (var additive in additives.Items) stock.Additives.Add(additive.StartPortions);
            stock.Jars.Clear();
            foreach (var jar in pantry.Jars) stock.Jars.Add(jar.StartPortions);
            stock.Milks.Clear();
            foreach (var milk in pantry.Milks) stock.Milks.Add(milk.StartPortions);
            stock.Cookies = serve.StartCookies;
            stock.Chocolates = serve.StartChocolates;
        }

        /// <summary>Portions of one item: a jar / carton / additive by index, a compliment kind.</summary>
        public static int Portions(PantryStock stock, DragItemKind kind, int index) => kind switch
        {
            DragItemKind.CoffeeJar => stock.Jars[index],
            DragItemKind.MilkCarton => stock.Milks[index],
            DragItemKind.Cookie => stock.Cookies,
            DragItemKind.Chocolate => stock.Chocolates,
            DragItemKind.Additive => stock.Additives[index],
            DragItemKind.CupIngredient => stock.CupIngredients[index],
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not a stock item")
        };

        /// <summary>One portion is spent. An empty item cannot be grabbed, so spending from zero is a logic error.</summary>
        public static void Consume(PantryStock stock, DragItemKind kind, int index)
        {
            if (Portions(stock, kind, index) <= 0)
                throw new InvalidOperationException($"No portions left: {kind} #{index}");
            switch (kind)
            {
                case DragItemKind.CoffeeJar: stock.Jars[index]--; break;
                case DragItemKind.MilkCarton: stock.Milks[index]--; break;
                case DragItemKind.Cookie: stock.Cookies--; break;
                case DragItemKind.Chocolate: stock.Chocolates--; break;
                case DragItemKind.Additive: stock.Additives[index]--; break;
                case DragItemKind.CupIngredient: stock.CupIngredients[index]--; break;
            }
        }

        /// <summary>Index of the preferred jar / carton if it has portions, else the first one that has, else -1.</summary>
        public static int PickAvailable(IReadOnlyList<int> portions, int preferred)
        {
            if (portions[preferred] > 0) return preferred;
            for (var i = 0; i < portions.Count; i++)
                if (portions[i] > 0) return i;
            return -1;
        }

        /// <summary>
        /// Every ingredient step of the drink not done yet still has some jar / carton with portions, and the cup
        /// ingredient of the recipe (AddToCup) has a portion.
        /// </summary>
        public static bool CanFinish(PantryStock stock, DrinkInProgress drink) =>
            HasCoffee(stock, drink) && HasMilk(stock, drink) && HasCupIngredient(stock, drink);

        /// <summary>A jar with portions for the drink's TakeCoffee (true when done or not in the recipe).</summary>
        public static bool HasCoffee(PantryStock stock, DrinkInProgress drink) => HasFor(stock, drink, StationId.TakeCoffee, stock.Jars);

        /// <summary>A carton with portions for the drink's TakeMilk (true when done or not in the recipe).</summary>
        public static bool HasMilk(PantryStock stock, DrinkInProgress drink) => HasFor(stock, drink, StationId.TakeMilk, stock.Milks);

        /// <summary>
        /// The recipe's own cup ingredient has a portion for its AddToCup step (true when the step is done or not in the
        /// recipe). The one check for the manual input (AddToCupStation.CanUse, before the cup is claimed) and CanFinish.
        /// </summary>
        public static bool HasCupIngredient(PantryStock stock, DrinkInProgress drink) =>
            !drink.Recipe.Steps.Contains(StationId.AddToCup) || drink.Done.Contains(StationId.AddToCup)
            || stock.CupIngredients[drink.Recipe.Ingredient] > 0;

        /// <summary>What the drink still needs and the stock has run out of, for the ticket: «кофе», «молоко», the ingredient.</summary>
        public static List<string> Missing(PantryStock stock, DrinkInProgress drink, AddToCupSettings cupIngredients)
        {
            var missing = new List<string>();
            if (!HasFor(stock, drink, StationId.TakeCoffee, stock.Jars)) missing.Add("кофе");
            if (!HasFor(stock, drink, StationId.TakeMilk, stock.Milks)) missing.Add("молоко");
            if (!HasCupIngredient(stock, drink)) missing.Add(cupIngredients.Items[drink.Recipe.Ingredient].Name);
            return missing;
        }

        /// <summary>
        /// Diagnostics: the portions left of what the order still needs («кофе 12, молоко 0, мороженое 3»); null when it
        /// needs nothing more from the stock.
        /// </summary>
        public static string StockLine(PantryStock stock, DrinkInProgress drink, AddToCupSettings cupIngredients)
        {
            var parts = new List<string>();
            bool Needs(StationId step) => drink.Recipe.Steps.Contains(step) && !drink.Done.Contains(step);
            if (Needs(StationId.TakeCoffee)) parts.Add($"кофе {stock.Jars.Sum()}");
            if (Needs(StationId.TakeMilk)) parts.Add($"молоко {stock.Milks.Sum()}");
            if (Needs(StationId.AddToCup))
                parts.Add($"{cupIngredients.Items[drink.Recipe.Ingredient].Name} {stock.CupIngredients[drink.Recipe.Ingredient]}");
            return parts.Count == 0 ? null : string.Join(", ", parts);
        }

        private static bool HasFor(PantryStock stock, DrinkInProgress drink, StationId step, IReadOnlyList<int> portions) =>
            !drink.Recipe.Steps.Contains(step) || drink.Done.Contains(step) || PickAvailable(portions, 0) >= 0;
    }
}
