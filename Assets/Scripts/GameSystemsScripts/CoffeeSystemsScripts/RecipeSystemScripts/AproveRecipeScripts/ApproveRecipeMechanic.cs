using CoffeeScripts.ElementsInventoryScripts;
using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using GameSystemsScripts.GameStateScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.AproveRecipeScripts
{
    public class ApproveRecipeMechanic : IGameMechanic
    {
        public ApproveRecipeComponent Component;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly GameStateMechanic _gameState;

        public ApproveRecipeMechanic(ApproveRecipeComponent component, FillRecipeComponent fillRecipe, GameStateMechanic gameState)
        {
            Component = component;
            _fillRecipe = fillRecipe;
            _gameState = gameState;
        }

        public void UpdateMechanic(float deltaTime)
        {
            foreach (var recipeContainer in _fillRecipe.RecipeContainers)
            {
                ElementsStaticInventory.RemoveElementInInventory(recipeContainer.ElementName);
            }
            _fillRecipe.RecipeContainers.Clear();
            _gameState.ChangeState(GameStates.CoffeeShow);
        }

        public void DisposeMechanic()
        {
        }
    }
}
