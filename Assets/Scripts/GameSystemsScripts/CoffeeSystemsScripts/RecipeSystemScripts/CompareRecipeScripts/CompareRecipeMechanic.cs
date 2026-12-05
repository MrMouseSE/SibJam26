using System.Collections.Generic;
using System.Linq;
using CoffeeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.CompareRecipeScripts
{
    public class CompareRecipeMechanic
    {
        public CompareRecipeComponent Component;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly CoffeeDescription _coffee;

        public CompareRecipeMechanic(CompareRecipeComponent component, FillRecipeComponent fillRecipe,
            CoffeeDescription coffee)
        {
            Component = component;
            _fillRecipe = fillRecipe;
            _coffee = coffee;
        }

        public void Match()
        {
            List<CoffeeRecipeDescription> matchedRecipes =
                _coffee.Recipes.Where(recipe => recipe.CompareWithRecipe(_fillRecipe.RecipeContainers)).ToList();
            Component.CurrentRecipe = matchedRecipes.Count > 0 ?
                matchedRecipes.OrderByDescending(x=>x.RecipeMultiplier).ToList()[0] : _coffee.DefaultRecipe;
        }
    }
}
