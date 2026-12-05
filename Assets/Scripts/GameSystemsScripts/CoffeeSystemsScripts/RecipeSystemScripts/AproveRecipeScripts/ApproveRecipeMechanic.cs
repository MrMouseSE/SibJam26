using CoffeeScripts.ElementsInventoryScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.AproveRecipeScripts
{
    public class ApproveRecipeMechanic
    {
        public ApproveRecipeComponent Component;
        private readonly FillRecipeComponent _fillRecipe;

        public ApproveRecipeMechanic(ApproveRecipeComponent component, FillRecipeComponent fillRecipe)
        {
            Component = component;
            _fillRecipe = fillRecipe;
        }

        public void Consume()
        {
            foreach (var recipeContainer in _fillRecipe.RecipeContainers)
            {
                ElementsStaticInventory.RemoveElementInInventory(recipeContainer.ElementName);
            }
            _fillRecipe.RecipeContainers.Clear();
        }
    }
}
