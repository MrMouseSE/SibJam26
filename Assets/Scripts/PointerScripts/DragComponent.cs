using System.Collections.Generic;
using UnityEngine;

namespace PointerScripts
{
    /// <summary>Drag and drop state of the counter items.</summary>
    public class DragComponent
    {
        /// <summary>The item in the hand.</summary>
        public DragItem Grabbed;

        /// <summary>Lives exactly one frame (audit: stale data between frames).</summary>
        public ItemDrop Drop;

        /// <summary>The last drop accepted by the game; the station that animates it reads it.</summary>
        public DragItem Claimed;

        public readonly List<DragItem> Returning = new();

        /// <summary>Pointer Held of the previous frame.</summary>
        public bool WasHeld;

        public Vector3 GrabOffset;

        /// <summary>Sorting order of the grabbed item at the moment of the grab (close-ups lift renderers).</summary>
        public int GrabbedOrder;
        public float Tilt;

        /// <summary>
        /// What the running station waits for: an item of this kind on this slot (null: nothing). Diagnostics only
        /// (FlowNotes.Watch); set by PortafilterMechanic.TryPlace and the serve station, cleared by the flow after a step.
        /// </summary>
        public DragItemKind? ExpectedKind;
        public ControlId ExpectedSlot;
    }
}
