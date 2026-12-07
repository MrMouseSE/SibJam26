using PointerScripts;
using UnityEngine;

namespace StationScripts.PortafilterScripts
{
    /// <summary>The persistent espresso tools of the counter: one portafilter and one tamper.</summary>
    public class EspressoToolsContainer : MonoBehaviour
    {
        public DragItem Portafilter;
        public DragItem Tamper;

        /// <summary>The one cup of the counter.</summary>
        public DragItem Cup;

        /// <summary>The cup warmer on top of the machine: where the cup waits.</summary>
        public Transform CupRest;

        /// <summary>Where the empty portafilter rests next to the grinder.</summary>
        public Transform PortafilterRest;

        public Sprite PortafilterEmpty;

        /// <summary>The one milk pitcher of the counter.</summary>
        public DragItem Pitcher;

        /// <summary>Where the pitcher waits, left of the steam wand.</summary>
        public Transform PitcherRest;
    }
}
