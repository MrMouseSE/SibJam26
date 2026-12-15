using UnityEngine;

namespace StationScripts.ServeScripts
{
    /// <summary>Pure results of presenting the drink to the guest.</summary>
    public static class PresentationMechanic
    {
        /// <summary>1 in the center of the saucer, 0 at the reach.</summary>
        public static float Accuracy(float distance, float reach) => 1f - Mathf.Clamp01(distance / reach);

        /// <summary>
        /// The cup released at point (ItemDrop.Point, not the lagging sprite): on the saucer when within reach of its
        /// center on the tray plane; accuracy 1 in the center.
        /// </summary>
        public static bool OnSaucer(Vector3 point, Vector3 tray, float reach, out float accuracy)
        {
            var distance = new Vector2(point.x - tray.x, point.y - tray.y).magnitude;
            accuracy = Accuracy(distance, reach);
            return distance <= reach;
        }

        public static float Plus(ServeSettings s, Compliment c) => c switch
        {
            Compliment.Cookie => s.CookiePlus,
            Compliment.Chocolate => s.ChocolatePlus,
            _ => 0f
        };

        public static StationResult Evaluate(ServeSettings s, float accuracy, bool spoon, Compliment compliment)
        {
            var result = new StationResult();
            var perfect = accuracy >= s.PerfectAccuracy;
            result.Lines.Add(ReceiptLine.Add(perfect ? "Подача: аккуратно" : "Подача: неровно",
                Mathf.Round(Mathf.Lerp(s.MinPlus, s.MaxPlus, accuracy))));
            if (spoon) result.Lines.Add(ReceiptLine.Add("Ложечка", s.SpoonPlus));
            if (spoon && perfect)
            {
                result.Lines.Add(ReceiptLine.Multiply("Идеальная подача", s.PerfectMultiplier));
                result.Tags.Add("Идеальная подача");
            }

            if (compliment == Compliment.Cookie)
                result.Lines.Add(ReceiptLine.Add("Комплимент: печенье", s.CookiePlus));
            else if (compliment == Compliment.Chocolate)
                result.Lines.Add(ReceiptLine.Add("Комплимент: шоколадка", s.ChocolatePlus));

            result.Ticks = 1 + (compliment != Compliment.None ? s.ComplimentTicks : 0);
            return result;
        }
    }
}
