namespace PointerScripts
{
    /// <summary>Which control a ClickTarget of kind Control is.</summary>
    public enum ControlId
    {
        None,
        GrindFiner,   // unused since the crank (2026-12-07)
        GrindCoarser, // unused since the crank (2026-12-07)
        GrindButton,
        LatteHeart,
        LatteTulip,
        LatteRosetta,
        ServeTray,
        ServeGuest,

        // the evening shop: lot slots (ShopMechanic.LotControl) and "open the next shift"
        ShopLot0,
        ShopLot1,
        ShopLot2,
        ShopLot3,
        ShopLot4,
        ShopLot5,
        ShopClose,

        // the grinder crank (appended: scene ints depend on the order)
        GrindDial,

        // portafilter slots of the close-ups
        GrindHolder,  // unused since the tactile counter (2026-12-07)
        TampMat,      // unused since the tactile counter (2026-12-07)
        ExtractGroup, // unused since the tactile counter (2026-12-07)

        // the tamper basket slot (appended: scene ints depend on the order)
        TampBasket,

        // the drip tray slot of the cup under the group (appended: scene ints depend on the order)
        ExtractCup,

        // the milk pitcher slot above the cup of the latte art (appended: scene ints depend on the order)
        LattePitcher,

        // the "no pattern" button of the latte art: a plain pour (appended: scene ints depend on the order)
        LattePlain,

        // the two buttons of the regular's card panel (appended: scene ints depend on the order)
        CardYes,
        CardNo,

        // the button of the run screen: move, retry, to the menu (appended: scene ints depend on the order)
        RunScreenOk,

        // a cafe on the city map, ClickTarget.Index — its node (appended: scene ints depend on the order)
        MapNode,

        // the slots of the evening shop's base shelf, ShopMechanic.ShelfControl (appended: scene ints depend on the order)
        ShopShelf0,
        ShopShelf1,
        ShopShelf2,
        ShopShelf3,
        ShopShelf4,
        ShopShelf5,
        ShopShelf6,
        ShopShelf7
    }
}
