using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CoffeeScripts.ElementsInventoryScripts
{
    /// <summary>
    /// Deals ingredients like a deck: the hand never holds more copies of an ingredient than the inventory has (bug #5).
    /// </summary>
    public static class ElementDeck
    {
        public static int CountAvailable(IReadOnlyDictionary<string, int> inventory)
        {
            return inventory.Values.Where(count => count > 0).Sum();
        }

        public static string PickAvailable(IReadOnlyDictionary<string, int> inventory, IReadOnlyCollection<string> inHand)
        {
            var available = inventory
                .Where(pair => pair.Value - inHand.Count(name => name == pair.Key) > 0)
                .Select(pair => pair.Key)
                .ToList();
            return available[Random.Range(0, available.Count)];
        }
    }
}
