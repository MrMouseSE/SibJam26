using System.Linq;
using RunScripts;
using UnityEngine;

namespace DifficultyScripts
{
    /// <summary>
    /// The difficulty curve (Docs/Difficulty.md): the overall curve gives a cafe its difficulty 0…1, each lever adds its
    /// own offset curve and turns the level into a value between Easy and Hard.
    /// </summary>
    public static class DifficultyMechanic
    {
        /// <summary>Cafe number on the curves' x axis: 1 for the first cafe.</summary>
        public static float X(int placeIndex) => placeIndex + 1;

        public static float Overall(DifficultySettings s, int placeIndex) => Mathf.Clamp01(s.Overall.Evaluate(X(placeIndex)));

        /// <summary>The lever's difficulty in the cafe: overall + offset, clamped to [0, 1].</summary>
        public static float Level(DifficultySettings s, DifficultyLeverSettings lever, int placeIndex) =>
            Mathf.Clamp01(s.Overall.Evaluate(X(placeIndex)) + lever.Offset.Evaluate(X(placeIndex)));

        public static float Value(DifficultySettings s, DifficultyLeverSettings lever, int placeIndex) =>
            Mathf.Lerp(lever.Easy, lever.Hard, Level(s, lever, placeIndex));

        /// <summary>The levers of a cafe, for its week.</summary>
        public static PlaceDifficulty For(RunDescription d, int placeIndex)
        {
            var s = d.Difficulty;
            var p = new PlaceDifficulty { Overall = Overall(s, placeIndex), BuyoutPrice = d.Places[placeIndex].BuyoutPrice };
            foreach (var lever in s.Levers.Where(l => l.Enabled))
            {
                var v = Value(s, lever, placeIndex);
                switch (lever.Lever)
                {
                    case DifficultyLever.BuyoutPrice: p.BuyoutPrice = Mathf.RoundToInt(v); break;
                    case DifficultyLever.GuestFlow: p.GuestFlow = v; break;
                    case DifficultyLever.Patience: p.Patience = v; break;
                    case DifficultyLever.Expectation: p.Expectation = v; break;
                    case DifficultyLever.MiniGameWindows: p.WindowEase = v; break;
                    case DifficultyLever.TopTierEquipmentWeight: p.TopTierEquipmentWeight = v; break;
                }
            }
            return p;
        }

        /// <summary>The patience of a guest type in this cafe, whole ticks.</summary>
        public static int Patience(int typePatience, PlaceDifficulty d) => Mathf.RoundToInt(typePatience * d.Patience);

        /// <summary>A lever's value in the units of its data, for tables and the validator.</summary>
        public static string Format(DifficultyLever lever, float v) => lever switch
        {
            DifficultyLever.BuyoutPrice => Mathf.RoundToInt(v).ToString(),
            DifficultyLever.MiniGameWindows => v.ToString("+0.00;-0.00;0"),
            DifficultyLever.TopTierEquipmentWeight => v.ToString("0.###"),
            _ => "×" + v.ToString("0.00")
        };

        public static string Title(DifficultyLever lever) => lever switch
        {
            DifficultyLever.BuyoutPrice => "Цена выкупа",
            DifficultyLever.GuestFlow => "Поток гостей",
            DifficultyLever.Patience => "Терпение",
            DifficultyLever.Expectation => "Ожидание",
            DifficultyLever.MiniGameWindows => "Окна мини-игр",
            DifficultyLever.TopTierEquipmentWeight => "Проф. оборудование в магазине",
            _ => lever.ToString()
        };
    }
}
