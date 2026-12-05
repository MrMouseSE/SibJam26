using AnimationDescriptionsScripts;
using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.CalculateResultSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.CompareRecipeScripts;
using GameSystemsScripts.GameStateScripts;
using SoundsComponentsScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.ShowCoffeScripts
{
    public class ShowCoffeeMechanic : IGameMechanic
    {
        public ShowCoffeeComponent Component;
        private readonly CompareRecipeComponent _compareRecipe;
        private readonly CalculateResultComponent _calculateResult;
        private readonly AnimationsDescription _animations;
        private readonly GameStateMechanic _gameState;

        public ShowCoffeeMechanic(ShowCoffeeComponent component, CompareRecipeComponent compareRecipe,
            CalculateResultComponent calculateResult, AnimationsDescription animations, GameStateMechanic gameState)
        {
            Component = component;
            _compareRecipe = compareRecipe;
            _calculateResult = calculateResult;
            _animations = animations;
            _gameState = gameState;
        }

        public void SetContainer(ShowCoffeeContainer container)
        {
            container.CoffeShowAnimation.SetForceState(true);
            Component.Container = container;
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (Component.IsCoffeeShowing) return;
            Component.IsCoffeeShowing = true;
            var result = _calculateResult;
            var container = Component.Container;
            var recipe = _compareRecipe.CurrentRecipe;
            container.CoffeShowRenderer.sprite = recipe.CoffeeSprite;
            container.CoffeNameText.text = recipe.RecipeName;
            SetCounts(container, result);
            /*container.ElementsVigodText.text = result.VigorSumm.ToString("0");
            container.ElementsVigodMultText.text = result.VigorMultiplierSumm.ToString("0");
            container.ElementsTasteText.text = result.TasteSumm.ToString("0");
            container.ElementTasteMultText.text = result.TasteMultiplierSumm.ToString("0");
            container.CoffeValueText.text = result.RecipeCostSumm.ToString("0");
            container.CoffeMultText.text = result.RecipeMultiplier.ToString("0");
            container.BoilValueText.text = result.BoilMultiplier.ToString("0");
            container.FullScoreText.text = result.ResultValue.ToString("0");*/
            container.CoffeShowAudioContainer.Play(SoundType.AppearSound);
            UniTaskAnimationLazyObject animObj = new(container.CoffeShowAnimation, ref container.CancelToken,
                _animations.ShowCoffeeDuration,true);
            animObj.AnimationCompleted += OnShowEnd;
            animObj.Play().Forget();
        }

        private void SetCounts(ShowCoffeeContainer container, CalculateResultComponent result)
        {
            container.Vigor.ToCount = result.VigorSumm;
            container.Vigor.AnimateByUpdate = true;
            container.VigorMult.Loop = false;
            container.VigorMult.ToCount = result.VigorMultiplierSumm;
            container.VigorMult.AnimateByUpdate = true;
            container.VigorMult.Loop = false;
            container.Taste.ToCount = result.TasteSumm;
            container.Taste.AnimateByUpdate = true;
            container.TasteMult.Loop = false;
            container.TasteMult.ToCount = result.TasteMultiplierSumm;
            container.TasteMult.AnimateByUpdate = true;
            container.TasteMult.Loop = false;
            container.Coffe.ToCount = result.RecipeCostSumm;
            container.Coffe.AnimateByUpdate = true;
            container.Coffe.Loop = false;
            container.CoffeMult.ToCount = result.RecipeMultiplier;
            container.Coffe.AnimateByUpdate = true;
            container.Coffe.Loop = false;
            container.Boil.ToCount = result.BoilMultiplier;
            container.Boil.AnimateByUpdate = true;
            container.Boil.Loop = false;
            container.Full.ToCount = result.ResultValue;
            container.Full.AnimateByUpdate = true;
            container.Full.Loop = false;
        }

        private void OnShowEnd(UniTaskAnimationLazyObject obj)
        {
            obj.AnimationCompleted -= OnShowEnd;
            obj.AnimationCompleted += OnAnimationComplete;
            obj.Play(true).Forget();
        }

        private void OnAnimationComplete(UniTaskAnimationLazyObject obj)
        {
            obj.AnimationCompleted -= OnAnimationComplete;
            _gameState.ChangeState(GameStates.CompareLevelComplete);
            Component.IsCoffeeShowing = false;
        }

        public void DisposeMechanic()
        {
        }
    }
}
