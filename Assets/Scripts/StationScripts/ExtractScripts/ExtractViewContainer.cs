using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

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
        public SpriteRenderer UnderZone, PeakZone, OverZone;

        /// <summary>The last stretch before the burnt end of the gauge: a warning, the shot is burnt only at the top.</summary>
        [FormerlySerializedAs("BurntZone")] public SpriteRenderer WarningZone;

        /// <summary>Horizontal line moving with the fill value.</summary>
        public Transform Marker;

        /// <summary>The draggable portafilter (parent with collider) and its sprites.</summary>
        public PointerScripts.DragItem PortafilterItem;

        public Sprite PortafilterEmpty;

        /// <summary>Just under the machine group: where the portafilter snaps.</summary>
        public Transform GroupSlot;

        /// <summary>Where the emptied portafilter goes back: the rest spot by the grinder.</summary>
        public Transform PortafilterRest;

        /// <summary>On the drip tray under the group: where the cup stands during the shot.</summary>
        public Transform CupSlot;

        /// <summary>The coffee stream from the basket into the cup (hidden by default) and its sprites by gauge zone.</summary>
        public SpriteRenderer Stream;

        public Sprite StreamDrip, StreamGood, StreamBlond;

        /// <summary>World size the stream sprite is fitted to (basket bottom to cup top).</summary>
        public Vector2 StreamSize;

        public TMP_Text Hint;
        public TMP_Text Result;
    }
}
