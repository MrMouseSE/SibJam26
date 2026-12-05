using AnimationDescriptionsScripts;
using CameraScripts;
using CoffeeScripts;
using GameFlowScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.StartBoilingScripts;
using GameSystemsScripts.CoffeeSystemsScripts.CalculateResultSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementSelectionScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsRedrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.SelectionButtonsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.AproveRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.CompareRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.ShowCoffeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RewardElementsSystemScripts;
using GameSystemsScripts.GameInputScripts;
using GameSystemsScripts.GameStateScripts;
using GameSystemsScripts.LevelsSystemScripts.GameCompleteSystemScripts;
using GameSystemsScripts.MainMenuSystems.StartGameSystemScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelCompleteScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;
using GameSystemsScripts.ScoreViewScripts.LevelViewScripts;
using LevelAchievementsScripts;

namespace GameStartupScripts
{
    /// <summary>
    /// Composition root of the game logic, without scenes: balance descriptions, all game state
    /// (components) and all mechanics. Every mechanic gets its dependencies through the constructor,
    /// so the constructor below is the full dependency graph of the game, in creation order.
    /// </summary>
    public class GameContext
    {
        // ── Balance (ScriptableObject) ────────────────────────────────────────────────
        public readonly AnimationsDescription Animations;
        public readonly CoffeeDescription Coffee;
        public readonly DaysAchievementsDescription Days;

        // ── Infrastructure ────────────────────────────────────────────────────────────
        public readonly FrameClock Clock = new();

        // ── Game state ────────────────────────────────────────────────────────────────
        public readonly GameStateComponent GameState = new();
        public readonly GameCameraComponent Camera;
        public readonly StartGameComponent StartGame = new();
        public readonly GameInputComponent Input = new();
        public readonly InterfaceScoreComponent InterfaceScore = new();
        public readonly ElementsHandComponent Hand;
        public readonly ElementsDrawComponent Draw = new();
        public readonly SelectionButtonComponent SelectionButtons = new();
        public readonly ElementsRedrawComponent Redraw = new();
        public readonly ElementSelectionComponent ElementSelection = new();
        public readonly CompleteSelectionComponent CompleteSelection = new();
        public readonly FillRecipeComponent FillRecipe = new();
        public readonly CompareRecipeComponent CompareRecipe = new();
        public readonly StartBoilingComponent StartBoiling = new();
        public readonly BoilingProcessComponent BoilingProcess;
        public readonly CompleteBoilingComponent CompleteBoiling = new();
        public readonly CalculateResultComponent CalculateResult = new();
        public readonly ApproveRecipeComponent ApproveRecipe = new();
        public readonly ShowCoffeeComponent ShowCoffee = new();
        public readonly LevelCompleteComponent LevelComplete;
        public readonly LevelHandlerComponent LevelHandler;
        public readonly RewardElementsComponent RewardElements;
        public readonly LevelViewComponent LevelView = new();
        public readonly GameCompleteComponent GameComplete = new();

        // ── Mechanics ─────────────────────────────────────────────────────────────────
        public readonly GameStateMechanic GameStateMechanic;
        public readonly GameCameraMechanic CameraMechanic;
        public readonly StartGameMechanic StartGameMechanic;
        public readonly GameInputMechanic InputMechanic;
        public readonly InterfaceScoreMechanic InterfaceScoreMechanic;
        public readonly ElementsHandMechanic HandMechanic;
        public readonly ElementsDrawMechanic DrawMechanic;
        public readonly SelectionButtonMechanic SelectionButtonsMechanic;
        public readonly ElementsRedrawMechanic RedrawMechanic;
        public readonly ElementSelectionMechanic ElementSelectionMechanic;
        public readonly CompleteSelectionMechanic CompleteSelectionMechanic;
        public readonly FillRecipeMechanic FillRecipeMechanic;
        public readonly CompareRecipeMechanic CompareRecipeMechanic;
        public readonly CompleteBoilingMechanic CompleteBoilingMechanic;
        public readonly StartBoilingMechanic StartBoilingMechanic;
        public readonly BoilingProcessMechanic BoilingProcessMechanic;
        public readonly CalculateResultMechanic CalculateResultMechanic;
        public readonly ApproveRecipeMechanic ApproveRecipeMechanic;
        public readonly ShowCoffeeMechanic ShowCoffeeMechanic;
        public readonly LevelCompleteMechanic LevelCompleteMechanic;
        public readonly LevelHandlerMechanic LevelHandlerMechanic;
        public readonly RewardElementsMechanic RewardElementsMechanic;
        public readonly LevelViewMechanic LevelViewMechanic;
        public readonly GameCompleteMechanic GameCompleteMechanic;

        public GameContext(AnimationsDescription animations, CoffeeDescription coffee, DaysAchievementsDescription days,
            CameraContainer camera)
        {
            Animations = animations;
            Coffee = coffee;
            Days = days;

            Camera = new GameCameraComponent(camera);
            Hand = new ElementsHandComponent(coffee.ElementsHand);
            BoilingProcess = new BoilingProcessComponent(animations.Boil);
            LevelComplete = new LevelCompleteComponent(days);
            LevelHandler = new LevelHandlerComponent(days);
            RewardElements = new RewardElementsComponent(days);

            // Infrastructure
            GameStateMechanic = new GameStateMechanic(GameState);
            CameraMechanic = new GameCameraMechanic(Camera);
            StartGameMechanic = new StartGameMechanic(StartGame, Camera, Clock);
            InputMechanic = new GameInputMechanic(Input, Camera);
            InterfaceScoreMechanic = new InterfaceScoreMechanic(InterfaceScore, LevelHandler, coffee, animations);

            // Hand and ingredient selection
            HandMechanic = new ElementsHandMechanic(Hand);
            DrawMechanic = new ElementsDrawMechanic(Draw, Hand, animations);
            SelectionButtonsMechanic = new SelectionButtonMechanic(SelectionButtons, animations);
            RedrawMechanic = new ElementsRedrawMechanic(Redraw, Hand, FillRecipe, animations);
            ElementSelectionMechanic = new ElementSelectionMechanic(ElementSelection, animations, Input);
            CompleteSelectionMechanic = new CompleteSelectionMechanic(CompleteSelection, FillRecipe, Hand,
                SelectionButtons, Draw, animations);

            // Recipe
            FillRecipeMechanic = new FillRecipeMechanic(FillRecipe, ElementSelection, Input);
            CompareRecipeMechanic = new CompareRecipeMechanic(CompareRecipe, FillRecipe, coffee);

            // Boiling
            CompleteBoilingMechanic = new CompleteBoilingMechanic(CompleteBoiling, animations);
            StartBoilingMechanic = new StartBoilingMechanic(StartBoiling, CompleteBoilingMechanic, BoilingProcess,
                CameraMechanic, animations);
            BoilingProcessMechanic = new BoilingProcessMechanic(BoilingProcess, CompleteBoiling, CameraMechanic, animations,
                Clock);

            // Score and result
            CalculateResultMechanic = new CalculateResultMechanic(CalculateResult, FillRecipe, CompareRecipe,
                BoilingProcess);
            ApproveRecipeMechanic = new ApproveRecipeMechanic(ApproveRecipe, FillRecipe);
            ShowCoffeeMechanic = new ShowCoffeeMechanic(ShowCoffee, CompareRecipe, CalculateResult, animations);

            // Levels
            LevelCompleteMechanic = new LevelCompleteMechanic(LevelComplete, CalculateResult, LevelHandler);
            LevelHandlerMechanic = new LevelHandlerMechanic(LevelHandler, LevelComplete, GameComplete);
            RewardElementsMechanic = new RewardElementsMechanic(RewardElements, LevelHandler, Hand);
            LevelViewMechanic = new LevelViewMechanic(LevelView, LevelHandler, InterfaceScoreMechanic);
            GameCompleteMechanic = new GameCompleteMechanic(GameComplete);
        }
    }
}
