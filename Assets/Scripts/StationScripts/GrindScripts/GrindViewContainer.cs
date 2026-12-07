using TMPro;
using UnityEngine;

namespace StationScripts.GrindScripts
{
    /// <summary>Scene references of the grinder controls and the grind panel.</summary>
    public class GrindViewContainer : MonoBehaviour
    {
        /// <summary>The - / + buttons and the button collider, active only during the mini-game.</summary>
        public GameObject Controls;

        /// <summary>Rotates with the setting.</summary>
        public Transform Dial;

        public SpriteRenderer Button;
        public Sprite ButtonUp, ButtonDown;

        /// <summary>Ground coffee sample showing the current coarseness.</summary>
        public SpriteRenderer Sample;

        public Sprite PileFine, PileMedium, PileCoarse;

        /// <summary>The draggable portafilter (parent with collider); Portafilter is its sprite renderer.</summary>
        public PointerScripts.DragItem PortafilterItem;

        /// <summary>The spot under the spout where the portafilter snaps.</summary>
        public Transform HolderSlot;

        public SpriteRenderer Portafilter;
        public Sprite PortafilterEmpty, PortafilterUnder, PortafilterGround, PortafilterOver;

        /// <summary>Dark panel with Hint / Dose / Result, active only during the mini-game.</summary>
        public GameObject Panel;

        /// <summary>The whole grinder station (shakes while grinding).</summary>
        public Transform Shake;

        /// <summary>Placeholder stream of ground coffee from the spout to the portafilter.</summary>
        public SpriteRenderer Stream;

        /// <summary>Scale marks around the dial.</summary>
        public GameObject Ticks;

        public TMP_Text Hint, Dose, Result;
    }
}
