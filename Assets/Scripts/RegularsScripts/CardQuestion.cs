namespace RegularsScripts
{
    /// <summary>What the card panel asks; the answer "yes" is the first button.</summary>
    public enum CardQuestion
    {
        /// <summary>A satisfied stranger: hand them a blank card (costs a tick)?</summary>
        Offer,

        /// <summary>The card is full: raise the level (yes) or take the card back (no)?</summary>
        Full,

        /// <summary>A satisfied regular: invite them for tomorrow (costs a tick, limited per shift)?</summary>
        Invite
    }
}
