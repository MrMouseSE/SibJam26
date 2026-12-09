using System.Collections.Generic;
using PointerScripts;
using TMPro;
using UnityEngine;

namespace StationScripts.ServeScripts
{
    /// <summary>Scene references of the serving panel.</summary>
    public class ServeViewContainer : MonoBehaviour
    {
        /// <summary>The panel, active only while serving.</summary>
        public GameObject Root;

        public DragItem Saucer, Cup, Spoon, Cookie, Chocolate;
        public TMP_Text CookieCount, ChocolateCount, Hint;

        /// <summary>Syrups, sugar, spices: DragItem.Index is the place in AdditiveSettings.Items; "×N" under each.</summary>
        public List<DragItem> Additives = new();
        public List<TMP_Text> AdditiveCounts = new();

        /// <summary>Where the carried cup stands in the serve close-up before it goes onto the saucer.</summary>
        public Transform CupSpot;

        /// <summary>The saucer center on the tray.</summary>
        public Transform TrayCenter;

        /// <summary>World radius of the cup reach around the saucer center.</summary>
        public float Reach;

        /// <summary>Saucer-local offsets of the spoon and the compliment.</summary>
        public Vector3 SpoonOffset, ComplimentOffset, AdditiveOffset;

        /// <summary>Where the saucer flies when handed to the guest.</summary>
        public Transform GuestPoint;
    }
}
