using System.Collections.Generic;
using System.Linq;
using CoffeeScripts.ElementsInventoryScripts;
using UnityEngine;

namespace CoffeeScripts
{
    [CreateAssetMenu(menuName = "Coffee/CoffeeDescription", fileName = "CoffeeDescription", order = 0)]
    public class CoffeeDescription : ScriptableObject
    {
        public int StartElementCount;
        public List<CoffeeElementDescription> StartAvailableElements;
        
        public CoffeeRecipeDescription DefaultRecipe;
        
        public CoffeeRecipeDescription[] Recipes;
        public List<CoffeeElementDescription> Elements;
        public ElementsHandDescription ElementsHand;

        public CoffeeElementDescription GetElementDescription(string elementName)
        {
            return Elements.First(x => x.ElementName == elementName);
        }
    }
}