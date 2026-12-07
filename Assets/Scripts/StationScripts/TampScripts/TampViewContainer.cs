using TMPro;
using UnityEngine;

namespace StationScripts.TampScripts
{
    /// <summary>Scene references of the tamp instruments panel (the mat, portafilter and tamper live on the counter).</summary>
    public class TampViewContainer : MonoBehaviour
    {
        /// <summary>The instruments panel, active only during the mini-game.</summary>
        public GameObject Root;

        /// <summary>The draggable portafilter (parent with collider); Portafilter is its sprite renderer.</summary>
        public PointerScripts.DragItem PortafilterItem;

        /// <summary>The mat spot where the portafilter snaps.</summary>
        public Transform MatSlot;

        public SpriteRenderer Portafilter;
        public Sprite PortafilterGround, PortafilterTamping, PortafilterTamped, PortafilterUneven;

        /// <summary>World x above the basket and the world y of the tamper up / pressed down.</summary>
        public float TamperX, TamperUpY, TamperDownY, MaxTiltDegrees = 12f;

        /// <summary>Gauge needle, rotates around z.</summary>
        public Transform Needle;
        public float NeedleEmptyAngle = 128f, NeedleFullAngle = -170f; // z angles; the needle sprite points up

        /// <summary>Level bubble, moves along local x.</summary>
        public Transform Bubble;
        public float BubbleRange;

        public TMP_Text Hint, Result;
    }
}
