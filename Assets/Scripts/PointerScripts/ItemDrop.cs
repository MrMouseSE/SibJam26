namespace PointerScripts
{
    /// <summary>An item released this frame and the ClickTarget under the pointer (null when none).</summary>
    public class ItemDrop
    {
        public DragItem Item;
        public ClickTarget Target;
        /// <summary>The nearest other item under the pointer (a carton over the pitcher, CarryRules.TargetOf); null when none.</summary>
        public DragItem OnItem;

        /// <summary>
        /// Where the item is released: the cursor on the item's plane plus the grab offset — where it would stand had it
        /// kept up with the cursor. The carried sprite lags behind a fast hand (DragMechanic.Follow); a station that scores
        /// where the item lands reads this point, never the sprite's position.
        /// </summary>
        public UnityEngine.Vector3 Point;
    }
}
