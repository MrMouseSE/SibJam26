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
    }
}
