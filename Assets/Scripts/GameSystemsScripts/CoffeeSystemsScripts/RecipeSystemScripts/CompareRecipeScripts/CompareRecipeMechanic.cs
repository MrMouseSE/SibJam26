using System.Collections.Generic;
using System.Linq;
using CoffeeScripts;
using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using GameSystemsScripts.GameStateScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.CompareRecipeScripts
{
    public class CompareRecipeMechanic : IGameMechanic
    {
        public CompareRecipeComponent Component;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly CoffeeDescription _coffee;
        private readonly GameStateMechanic _gameState;

        public CompareRecipeMechanic(CompareRecipeComponent component, FillRecipeComponent fillRecipe,
            CoffeeDescription coffee, GameStateMechanic gameState)
        {
            Component = component;
            _fillRecipe = fillRecipe;
            _coffee = coffee;
            _gameState = gameState;
        }

        public void UpdateMechanic(float deltaTime)
        {
            List<CoffeeRecipeDescription> matchedRecipes =
                _coffee.Recipes.Where(recipe => recipe.CompareWithRecipe(_fillRecipe.RecipeContainers)).ToList();
            Component.CurrentRecipe = matchedRecipes.Count > 0 ?
                matchedRecipes.OrderByDescending(x=>x.RecipeMultiplier).ToList()[0] : _coffee.DefaultRecipe;
            _gameState.ChangeState(GameStates.StartBoil);
        }

        public void DisposeMechanic()
        {
        }
    }
}
