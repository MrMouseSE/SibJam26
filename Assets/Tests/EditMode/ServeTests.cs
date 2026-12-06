using System.Linq;
using NUnit.Framework;
using PointerScripts;
using StationScripts;
using StationScripts.PantryScripts;
using StationScripts.ServeScripts;

namespace Tests.EditMode
{
    public class ServeTests
    {
        [Test]
        public void Accuracy_CenterIsOne_EdgeIsZero()
        {
            Assert.AreEqual(1f, PresentationMechanic.Accuracy(0f, 0.5f), 1e-4f);
            Assert.AreEqual(0f, PresentationMechanic.Accuracy(0.5f, 0.5f), 1e-4f);
            Assert.AreEqual(0f, PresentationMechanic.Accuracy(2f, 0.5f), 1e-4f);
        }

        [Test]
        public void Evaluate_PerfectWithSpoon_PlusAndMultiplier()
        {
            var s = new ServeSettings();
            var result = PresentationMechanic.Evaluate(s, 1f, true, Compliment.None);

            Assert.AreEqual(s.MaxPlus, result.Lines[0].Plus, 1e-4f);
            Assert.AreEqual(s.SpoonPlus, result.Lines[1].Plus, 1e-4f);
            Assert.AreEqual(s.PerfectMultiplier, result.Lines[2].Multiplier, 1e-4f);
            CollectionAssert.Contains(result.Tags, "Идеальная подача");
            Assert.AreEqual(1, result.Ticks);
        }

        [Test]
        public void Evaluate_NoSpoon_NoMultiplier()
        {
            var result = PresentationMechanic.Evaluate(new ServeSettings(), 1f, false, Compliment.None);

            Assert.IsFalse(result.Lines.Any(l => l.Multiplier != 1f));
            Assert.IsEmpty(result.Tags);
        }

        [Test]
        public void Evaluate_Compliment_AddsPlusAndTick()
        {
            var s = new ServeSettings();
            var result = PresentationMechanic.Evaluate(s, 0.5f, false, Compliment.Chocolate);

            Assert.IsTrue(result.Lines.Any(l => l.Plus == s.ChocolatePlus));
            Assert.AreEqual(1 + s.ComplimentTicks, result.Ticks);
        }

        [Test]
        public void IsPantry_OnlyJarsAndCartons()
        {
            Assert.IsTrue(PantryMechanic.IsPantry(DragItemKind.CoffeeJar));
            Assert.IsTrue(PantryMechanic.IsPantry(DragItemKind.MilkCarton));
            Assert.IsFalse(PantryMechanic.IsPantry(DragItemKind.Saucer));
            Assert.IsFalse(PantryMechanic.IsPantry(DragItemKind.Chocolate));
        }
    }
}
