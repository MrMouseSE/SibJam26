using RunScripts;
using StationScripts;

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
