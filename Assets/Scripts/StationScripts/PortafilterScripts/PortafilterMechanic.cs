using PointerScripts;

namespace StationScripts.PortafilterScripts
{
    /// <summary>Shared rule of the close-ups: a carried tool is brought to a slot with the mouse.</summary>
    public static class PortafilterMechanic
    {
        /// <summary>This frame's drop is the portafilter on the slot: claim it (locked) and return true.</summary>
        public static bool TryPlace(DragMechanic drag, ControlId slot, out DragItem item) =>
            TryPlace(drag, DragItemKind.Portafilter, slot, out item);

        /// <summary>This frame's drop is an item of the kind on the slot: claim it (locked) and return true.</summary>
        public static bool TryPlace(DragMechanic drag, DragItemKind kind, ControlId slot, out DragItem item)
        {
            var drop = drag.Component.Drop;
            if (drop != null && drop.Item.Kind == kind && drop.Target != null
                && drop.Target.Kind == ClickTargetKind.Control && drop.Target.Control == slot)
            {
                item = drop.Item;
                drag.Claim();
                drag.Expect(null);
                return true;
            }

            drag.Expect(kind, slot); // the diagnostics see what the station waits for
            item = null;
            return false;
        }
    }
}
