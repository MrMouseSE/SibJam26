using PointerScripts;
using UnityEngine;

namespace StationScripts.PortafilterScripts
{
    /// <summary>The persistent espresso tools of the counter: one portafilter and one tamper.</summary>
    public class EspressoToolsContainer : MonoBehaviour
    {
        public DragItem Portafilter;
        public DragItem Tamper;

        /// <summary>Where the empty portafilter rests next to the grinder.</summary>
        public Transform PortafilterRest;

        public Sprite PortafilterEmpty;
    }
}
