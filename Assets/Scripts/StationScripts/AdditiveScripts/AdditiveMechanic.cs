using System.Collections.Generic;
using RunScripts;

namespace StationScripts.AdditiveScripts
{
    /// <summary>
    /// Pure rules of the additives: a guest asks for one with the chance of their type, the player adds one on the serving
    /// tray. Asked and added: a plus to the taste. Asked and missing, or added unasked: a minus.
    /// </summary>
    public static class AdditiveMechanic
    {
        public const int None = -1;

        /// <summary>The additive a new guest asks for: with the chance of the type, any of the list; else None. A type that never asks draws nothing.</summary>
        public static int Order(AdditiveSettings s, float chance, IRandom random)
        {
            if (chance <= 0f || random.Value() >= chance) return None;
            return random.Range(0, s.Items.Count);
        }

        /// <summary>"Латте + карамельный сироп".</summary>
        public static string OrderName(AdditiveSettings s, DrinkRecipe drink, int ordered) =>
            ordered == None ? drink.Name : $"{drink.Name} + {s.Items[ordered].Name}";

        /// <summary>The receipt lines of serving with the additive added (None: nothing added). A drink that is not the order gets none.</summary>
        public static List<ReceiptLine> Lines(AdditiveSettings s, DrinkInProgress drink, int added)
        {
            var lines = new List<ReceiptLine>();
            if (!drink.IsAsOrdered) return lines;
            var ordered = drink.OrderedAdditive;
            if (ordered != None && added == ordered) lines.Add(ReceiptLine.Add($"Добавка: {s.Items[ordered].Name}", s.Items[ordered].Plus));
            if (ordered != None && added != ordered) lines.Add(ReceiptLine.Add($"Забыли: {s.Items[ordered].Name}", -s.MissingPenalty));
            if (added != None && added != ordered) lines.Add(ReceiptLine.Add($"Не просили: {s.Items[added].Name}", -s.WrongPenalty));
            return lines;
        }

        /// <summary>The serving result gets the additive lines, the tag and the ticks of adding it.</summary>
        public static void AddTo(StationResult result, AdditiveSettings s, DrinkInProgress drink, int added)
        {
            result.Lines.AddRange(Lines(s, drink, added));
            if (added == None) return;
            result.Tags.Add(s.Items[added].Name);
            result.Ticks += s.Ticks;
        }
    }
}
