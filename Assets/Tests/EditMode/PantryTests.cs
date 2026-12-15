using NUnit.Framework;
using PointerScripts;
using StationScripts;
using StationScripts.PantryScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class PantryTests
    {
        [Test]
        public void TakeCoffee_WritesGrindTargetTagAndPlus()
        {
            var jar = new PantrySettings().Jars[2];
            var result = PantryMechanic.TakeCoffee(jar);

            Assert.AreEqual(jar.GrindTarget, result.Values[DrinkValues.GrindTarget], 1e-4f);
            CollectionAssert.Contains(result.Tags, jar.Tag);
            Assert.AreEqual(jar.Plus, result.Lines[0].Plus, 1e-4f);
        }

        [Test]
        public void TakeMilk_TagAndPlus()
        {
            var milk = new PantrySettings().Milks[1];
            var result = PantryMechanic.TakeMilk(milk, 0);

            CollectionAssert.Contains(result.Tags, milk.Tag);
            Assert.AreEqual(milk.Plus, result.Lines[0].Plus, 1e-4f);
        }

        [Test]
        public void StepForAndTargetFor_MapItemKinds()
        {
            Assert.AreEqual(StationId.TakeCoffee, PantryMechanic.StepFor(DragItemKind.CoffeeJar));
            Assert.AreEqual(StationId.TakeMilk, PantryMechanic.StepFor(DragItemKind.MilkCarton));
            Assert.AreEqual(StationId.Grind, PantryMechanic.TargetFor(DragItemKind.CoffeeJar));
            Assert.AreEqual(StationId.Steam, PantryMechanic.TargetFor(DragItemKind.MilkCarton));
        }

        private static DragItem NewItem(out GameObject go)
        {
            go = new GameObject("item");
            var item = go.AddComponent<DragItem>();
            item.Renderer = go.AddComponent<SpriteRenderer>();
            return item;
        }

        [Test]
        public void UnclaimedDrop_LivesOneFrame_ItemReturnsHome()
        {
            var item = NewItem(out var go);
            var drag = new DragMechanic(new DragComponent(), new PointerComponent(), null);
            drag.Component.Drop = new ItemDrop { Item = item, Target = null };

            drag.TickDrops();

            Assert.IsNull(drag.Component.Drop);
            CollectionAssert.Contains(drag.Component.Returning, item);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void ClaimedDrop_LocksItem_NotReturning()
        {
            var item = NewItem(out var go);
            var drag = new DragMechanic(new DragComponent(), new PointerComponent(), null);
            drag.Component.Drop = new ItemDrop { Item = item, Target = null };

            drag.Claim();
            drag.TickDrops();

            Assert.IsTrue(item.Locked);
            Assert.AreSame(item, drag.Component.Claimed);
            CollectionAssert.DoesNotContain(drag.Component.Returning, item);
            Object.DestroyImmediate(go);
        }
    }
}
