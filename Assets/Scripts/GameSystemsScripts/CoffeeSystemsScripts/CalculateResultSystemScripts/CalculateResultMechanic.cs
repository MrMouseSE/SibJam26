using AnimationDescriptionsScripts;
using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.CompareRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using GameSystemsScripts.GameStateScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.CalculateResultSystemScripts
{
    public class CalculateResultMechanic : IGameMechanic
    {
        public CalculateResultComponent Component;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly CompareRecipeComponent _compareRecipe;
        private readonly BoilingProcessComponent _boilingProcess;
        private readonly InterfaceScoreMechanic _interfaceScore;
        private readonly AnimationsDescription _animations;
        private readonly GameStateMechanic _gameState;

        public CalculateResultMechanic(CalculateResultComponent component, FillRecipeComponent fillRecipe,
            CompareRecipeComponent compareRecipe, BoilingProcessComponent boilingProcess,
            InterfaceScoreMechanic interfaceScore, AnimationsDescription animations, GameStateMechanic gameState)
        {
            Component = component;
            _fillRecipe = fillRecipe;
            _compareRecipe = compareRecipe;
            _boilingProcess = boilingProcess;
            _interfaceScore = interfaceScore;
            _animations = animations;
            _gameState = gameState;
        }

        public void UpdateMechanic(float deltaTime)
        {
            float vigorSumm = 0f;
            float vigorMult = 0f;
            float tasteSumm = 0f;
            float tasteMult = 0f;
            foreach (var container in _fillRecipe.RecipeContainers)
            {
                vigorSumm += container.ElementVigorValue;
                vigorMult += container.ElementVigorMultiplier;
                tasteSumm += container.ElementTesteValue;
                tasteMult += container.ElementTesteMultiplier;
            }
            Component.VigorSumm = vigorSumm;
            Component.VigorMultiplierSumm = vigorMult;
            Component.TasteSumm = tasteSumm;
            Component.TasteMultiplierSumm = tasteMult;
            Component.RecipeCostSumm = _compareRecipe.CurrentRecipe.RecipeCost;
            Component.RecipeMultiplier = _compareRecipe.CurrentRecipe.RecipeMultiplier;
            Component.BoilMultiplier = _boilingProcess.BoilMultiplier;
            Component.ResultValue = CalculateCoffeeValue();
            _interfaceScore.UpdateScore(Component.ResultValue, _animations.ScoreAnimationDuration);
            _gameState.ChangeState(GameStates.ApproveRecipe);
        }

        private float CalculateCoffeeValue()
        {
            return (Component.VigorSumm * Component.VigorMultiplierSumm + Component.TasteSumm * Component.TasteMultiplierSumm + Component.RecipeCostSumm)
                   * Component.RecipeMultiplier * Component.BoilMultiplier;
        }

        public void DisposeMechanic()
        {
        }
    }
}
