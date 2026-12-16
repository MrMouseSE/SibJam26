using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ShopScripts
{
    /// <summary>Scene references of the evening panel.</summary>
    public class ShopViewContainer : MonoBehaviour
    {
        /// <summary>The panel, active only in the evening.</summary>
        public GameObject Root;

        public TMP_Text Report;
        public TMP_Text Wallet;

        /// <summary>ShopMechanic.MaxLots slots, clickable by ControlId.ShopLot0 + index.</summary>
        public List<ShopSlotView> Slots;

        /// <summary>Distance between slot centers; tonight's lots are laid out centered.</summary>
        public float SlotStep;

        /// <summary>World size of the square every lot icon is fitted into.</summary>
        public float IconSize;

        /// <summary>ShopMechanic.MaxShelf slots of the base shelf, clickable by ControlId.ShopShelf0 + index.</summary>
        public List<ShopSlotView> Shelf;

        public float ShelfStep;
        public float ShelfIconSize;

        /// <summary>Local y of the tooltip pivot over a shelf slot (its top edge).</summary>
        public float ShelfTooltipY;

        /// <summary>
        /// The tooltip over the hovered lot: its pivot is the bottom edge, the slot's top; ShopViewMechanic unfolds it
        /// upwards by scaling y from 0 to 1.
        /// </summary>
        public Transform Tooltip;

        public TMP_Text TooltipText;

        /// <summary>Local y of the tooltip pivot (the top edge of a slot).</summary>
        public float TooltipY;

        /// <summary>The tooltip center stays within ±this, so over an edge lot it does not leave the screen.</summary>
        public float TooltipMaxX;

        /// <summary>Seconds to unfold the tooltip fully (folding is twice as fast).</summary>
        public float TooltipUnfoldSeconds = 0.18f;
    }
}
