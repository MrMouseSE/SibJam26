using System.Collections.Generic;
using System.Linq;
using CoffeeScripts.ElementsInventoryScripts;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class ElementDeckTests
    {
        [Test]
        public void PickAvailable_NeverDealsMoreCopiesThanInventory()
        {
            // Bug #5
            var inventory = new Dictionary<string, int> { ["A"] = 1, ["B"] = 2, ["C"] = 0 };
            var inHand = new List<string>();
            for (int i = 0; i < 3; i++)
                inHand.Add(ElementDeck.PickAvailable(inventory, inHand));

            Assert.AreEqual(1, inHand.Count(x => x == "A"));
            Assert.AreEqual(2, inHand.Count(x => x == "B"));
            Assert.AreEqual(0, inHand.Count(x => x == "C"));
        }

        [Test]
        public void PickAvailable_SkipsElementsAlreadyAllInHand()
        {
            var inventory = new Dictionary<string, int> { ["A"] = 1, ["B"] = 5 };
            var inHand = new List<string> { "A" };
            for (int i = 0; i < 50; i++)
                Assert.AreEqual("B", ElementDeck.PickAvailable(inventory, inHand));
        }

        [Test]
        public void CountAvailable_SumsPositiveCounts()
        {
            var inventory = new Dictionary<string, int> { ["A"] = 2, ["B"] = 0, ["C"] = 3 };
            Assert.AreEqual(5, ElementDeck.CountAvailable(inventory));
        }
    }
}
