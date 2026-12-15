using System;
using System.Collections.Generic;

namespace StationScripts.PantryScripts
{
    /// <summary>Balance of the coffee shelf and the milk fridge.</summary>
    [Serializable]
    public class PantrySettings
    {
        public List<CoffeeJarDescription> Jars = new()
        {
            new() { Name = "светлая обжарка", Tag = "Светлая обжарка", GrindTarget = 0.35f, Plus = 3f },
            new() { Name = "средняя обжарка", Tag = "Средняя обжарка", GrindTarget = 0.5f, Plus = 3f },
            new() { Name = "тёмная обжарка", Tag = "Тёмная обжарка", GrindTarget = 0.65f, Plus = 3f },
        };

        public List<MilkDescription> Milks = new()
        {
            new() { Name = "коровье", Tag = "Коровье молоко", Plus = 3f },
            new() { Name = "овсяное", Tag = "Овсяное молоко", Plus = 4f },
            new() { Name = "миндальное", Tag = "Миндальное молоко", Plus = 5f },
            new() { Name = "безлактозное", Tag = "Безлактозное молоко", Plus = 4f },
        };

        /// <summary>The guest asked for one milk and got another: minus to the taste (the reason on the receipt).</summary>
        public float WrongMilkPenalty = 6f;

        public float FlySeconds = 0.25f;  // to the pour point and back
        public float TiltSeconds = 0.2f;
        public float PourSeconds = 0.35f;
        public float PourAngle = -110f;   // z degrees while pouring
    }
}
