namespace PointerScripts
{
    /// <summary>What kind of item the player drags on the counter.</summary>
    public enum DragItemKind
    {
        CoffeeJar,
        MilkCarton,
        Saucer,
        Cup,
        Spoon,
        Cookie,
        Chocolate,
        Portafilter,
        Tamper,
        Pitcher,

        /// <summary>A syrup, sugar or spice by the serving tray; DragItem.Index is its place in AdditiveSettings.Items.</summary>
        Additive,

        /// <summary>An ingredient of «Добавить в чашку» in the latte art close-up; DragItem.Index is its place in AddToCupSettings.Items.</summary>
        CupIngredient
    }
}
