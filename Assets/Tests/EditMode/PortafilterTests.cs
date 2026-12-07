using System.Collections.Generic;
using NUnit.Framework;
using PointerScripts;
using StationScripts.PortafilterScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class PortafilterTests
    {
        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        /// <summary>A drag mechanic that was never ticked (no camera needed).</summary>
        public static DragMechanic NewDrag() => new(new DragComponent(), new PointerComponent(), null);

        /// <summary>This frame's drop: an item of the kind on a control slot.</summary>
        public static DragItem SetDrop(DragMechanic drag, DragItemKind kind, ControlId slot, List<Object> created)
        {
            var itemGo = new GameObject("item");
            created.Add(itemGo);
            var item = itemGo.AddComponent<DragItem>();
            item.Kind = kind;
            item.Renderer = itemGo.AddComponent<SpriteRenderer>();
            var slotGo = new GameObject("slot");
            created.Add(slotGo);
            var target = slotGo.AddComponent<ClickTarget>();
            target.Kind = ClickTargetKind.Control;
            target.Control = slot;
            drag.Component.Drop = new ItemDrop { Item = item, Target = target };
            return item;
        }

        [Test]
        public void TryPlace_PortafilterOnSlot_Claims()
        {
            var drag = NewDrag();
            var item = SetDrop(drag, DragItemKind.Portafilter, ControlId.GrindHolder, _created);

            var placed = PortafilterMechanic.TryPlace(drag, ControlId.GrindHolder, out var result);

            Assert.IsTrue(placed);
            Assert.AreSame(item, result);
            Assert.IsTrue(item.Locked);
            Assert.IsNull(drag.Component.Drop);
            Assert.AreSame(item, drag.Component.Claimed);
        }

        [Test]
        public void TryPlace_WrongSlotOrItem_LeavesDrop()
        {
            var drag = NewDrag();
            SetDrop(drag, DragItemKind.Portafilter, ControlId.TampMat, _created);
            Assert.IsFalse(PortafilterMechanic.TryPlace(drag, ControlId.GrindHolder, out var item));
            Assert.IsNull(item);
            Assert.IsNotNull(drag.Component.Drop);

            SetDrop(drag, DragItemKind.CoffeeJar, ControlId.GrindHolder, _created);
            Assert.IsFalse(PortafilterMechanic.TryPlace(drag, ControlId.GrindHolder, out item));
            Assert.IsNull(item);
            Assert.IsNotNull(drag.Component.Drop);
            Assert.IsFalse(drag.Component.Drop.Item.Locked);
        }
    }
}
