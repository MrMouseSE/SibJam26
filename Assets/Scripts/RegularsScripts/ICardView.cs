using QueueScripts;
using RunScripts;

namespace RegularsScripts
{
    /// <summary>What the card questions need from the screen.</summary>
    public interface ICardView
    {
        /// <summary>"Hand a card to this guest?" with what a regular gets.</summary>
        void AskOffer(Guest guest, RunState run);

        /// <summary>"The card is full": the next level's perk against taking the card back.</summary>
        void AskFull(GuestCardState card);

        /// <summary>"Invite for tomorrow?": the visit chance with and without, invitations left this shift.</summary>
        void AskInvite(GuestCardState card, DayState day);

        void Close();
    }
}
