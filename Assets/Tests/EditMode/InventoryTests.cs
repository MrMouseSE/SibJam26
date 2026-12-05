using System.Collections.Generic;
using CoffeeScripts;
using CoffeeScripts.ElementsInventoryScripts;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class InventoryTests
    {
        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            ElementsStaticInventory.CurrentAvailableElements.Clear();
            foreach (var created in _created) Object.DestroyImmediate(created);
            _created.Clear();
        }

        private CoffeeElementDescription Element(string name)
        {
            var element = ScriptableObject.CreateInstance<CoffeeElementDescription>();
            element.ElementName = name;
            _created.Add(element);
            return element;
        }

        [Test]
        public void ResetToStart_EveryLaunchStartsFromStartElements()
        {
            // Bug #8
            var a = Element("A");
            var b = Element("B");
            var c = Element("C");
            var description = ScriptableObject.CreateInstance<CoffeeDescription>();
            _created.Add(description);
            description.Elements = new List<CoffeeElementDescription> { a, b, c };
            description.StartAvailableElements = new List<CoffeeElementDescription> { a, b };
            description.StartElementCount = 5;

            ElementsStaticInventory.ResetToStart(description);
            Assert.AreEqual(5, ElementsStaticInventory.CurrentAvailableElements["A"]);
            Assert.AreEqual(5, ElementsStaticInventory.CurrentAvailableElements["B"]);
            Assert.AreEqual(0, ElementsStaticInventory.CurrentAvailableElements["C"]);

            // a played run, then a new launch
            ElementsStaticInventory.CurrentAvailableElements["A"] = 1;
            ElementsStaticInventory.CurrentAvailableElements["C"] = 2;
            ElementsStaticInventory.ResetToStart(description);

            Assert.AreEqual(5, ElementsStaticInventory.CurrentAvailableElements["A"]);
            Assert.AreEqual(5, ElementsStaticInventory.CurrentAvailableElements["B"]);
            Assert.AreEqual(0, ElementsStaticInventory.CurrentAvailableElements["C"]);
        }
    }
}
