namespace PointerScripts
{
    /// <summary>Which control a ClickTarget of kind Control is.</summary>
    public enum ControlId
    {
        None,
        GrindFiner,
        GrindCoarser,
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
        ShopClose
    }
}
