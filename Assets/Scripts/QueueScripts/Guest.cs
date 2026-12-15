using RunScripts;
using StationScripts;
using StationScripts.AdditiveScripts;

namespace QueueScripts
{
    /// <summary>A guest in the line or at the counter.</summary>
    public class Guest
    {
        public readonly GuestTypeInfo Type;
        public readonly DrinkRecipe Order;
        public readonly string Sprite;
        public int Patience;
        public float Expectation;

        /// <summary>The card of a regular; null for a stranger.</summary>
        public readonly GuestCardState Card;

        /// <summary>The additive asked for with the drink (index in AdditiveSettings.Items), AdditiveMechanic.None for none.</summary>
        public int Additive = AdditiveMechanic.None;

        /// <summary>The milk asked for (index in PantrySettings.Milks), PantryMechanic.AnyMilk for no preference.</summary>
        public int Milk = StationScripts.PantryScripts.PantryMechanic.AnyMilk;

        /// <summary>The tutorial lesson this guest plays; null for everyone else.</summary>
        public TutorialScripts.TutorialLesson Lesson;

        public Guest(GuestTypeInfo type, DrinkRecipe order, string sprite, int patience, float expectation,
            GuestCardState card = null)
        {
            Card = card;
            Type = type;
            Order = order;
            Sprite = sprite;
            Patience = patience;
            Expectation = expectation;
        }
    }
}
