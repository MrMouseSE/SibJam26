using StationScripts;
using UnityEngine;

namespace PointerScripts
{
    /// <summary>Clickable object of the counter; needs a Collider on the same GameObject. Station is used when Kind == Station.</summary>
    public class ClickTarget : MonoBehaviour
    {
        public ClickTargetKind Kind;
        public StationId Station;
        public int QueueSlot;
        public ControlId Control; // used when Kind == Control
        public int Index;         // ControlId.MapNode: the map node shown (MapViewMechanic)
    }
}
