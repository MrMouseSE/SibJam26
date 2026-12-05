using System.Collections.Generic;
using UnityEngine;

namespace CoffeeScripts.ElementsInventoryScripts
{
    /// <summary>In-memory inventory of the current run; reset every launch (bug #8).</summary>
    public static class ElementsStaticInventory
    {
        public static readonly Dictionary<string, int> CurrentAvailableElements = new();

        public static void AddElementToInventory(string element)
        {
            CurrentAvailableElements[element]++;
        }

        public static void RemoveElementInInventory(string element)
        {
            CurrentAvailableElements[element]--;
        }

        public static void ResetToStart(CoffeeDescription description)
        {
            CurrentAvailableElements.Clear();
            foreach (var element in description.Elements)
            {
                CurrentAvailableElements[element.ElementName] = 0;
            }

            foreach (var element in description.StartAvailableElements)
            {
                CurrentAvailableElements[element.ElementName] = description.StartElementCount;
            }
        }
    }
}