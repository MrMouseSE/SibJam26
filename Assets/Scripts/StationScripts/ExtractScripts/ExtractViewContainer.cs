using TMPro;
using UnityEngine;

namespace StationScripts.ExtractScripts
{
    /// <summary>Scene references of the extraction gauge overlay.</summary>
    public class ExtractViewContainer : MonoBehaviour
    {
        /// <summary>Whole overlay, inactive when closed.</summary>
        public GameObject Root;

        /// <summary>Gauge local space: y 0..GaugeHeight from here.</summary>
        public Transform GaugeBottom;

        public float GaugeHeight = 5f;

        /// <summary>Placeholder rects (pivot center).</summary>
        public SpriteRenderer UnderZone, PeakZone, OverZone, BurntZone;

        /// <summary>Horizontal line moving with the fill value.</summary>
        public Transform Marker;

        /// <summary>The draggable portafilter (parent with collider) and its sprites.</summary>
        public PointerScripts.DragItem PortafilterItem;

        public Sprite PortafilterTamped, PortafilterLocked;

        /// <summary>Just under the machine group: where the portafilter snaps.</summary>
        public Transform GroupSlot;

        public TMP_Text Hint;
        public TMP_Text Result;
    }
}
