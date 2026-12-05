using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.CompareRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.CalculateResultSystemScripts
{
    public class CalculateResultMechanic
    {
        public CalculateResultComponent Component;
        private readonly FillRecipeComponent _fillRecipe;
        private readonly CompareRecipeComponent _compareRecipe;
        private readonly BoilingProcessComponent _boilingProcess;

        public CalculateResultMechanic(CalculateResultComponent component, FillRecipeComponent fillRecipe,
            CompareRecipeComponent compareRecipe, BoilingProcessComponent boilingProcess)
        {
            Component = component;
            _fillRecipe = fillRecipe;
            _compareRecipe = compareRecipe;
            _boilingProcess = boilingProcess;
        }

        public float Calculate()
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
            return Component.ResultValue;
        }

        private float CalculateCoffeeValue()
        {
            return (Component.VigorSumm * Component.VigorMultiplierSumm + Component.TasteSumm * Component.TasteMultiplierSumm + Component.RecipeCostSumm)
                   * Component.RecipeMultiplier * Component.BoilMultiplier;
        }
    }
}
