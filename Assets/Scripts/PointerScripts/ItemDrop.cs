namespace PointerScripts
{
    /// <summary>An item released this frame and the ClickTarget under the pointer (null when none).</summary>
    public class ItemDrop
    {
        public DragItem Item;
        public ClickTarget Target;
        /// <summary>The nearest other item under the pointer (a carton over the pitcher, CarryRules.TargetOf); null when none.</summary>
        public DragItem OnItem;
    }
}
