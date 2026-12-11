namespace DifficultyScripts
{
    /// <summary>
    /// The levers resolved for one cafe (DifficultyMechanic.For), kept in PlaceState for the week. The defaults
    /// change nothing: a lever that is not on the curve keeps the base data.
    /// </summary>
    public class PlaceDifficulty
    {
        /// <summary>The overall curve at this cafe, 0…1.</summary>
        public float Overall;

        public int BuyoutPrice;
        public float GuestFlow = 1f;
        public float Patience = 1f;
        public float Expectation = 1f;
        public float WindowEase;

        /// <summary>The shop weight of the top-tier equipment lots; null — the catalog's.</summary>
        public float? TopTierEquipmentWeight;
    }
}
