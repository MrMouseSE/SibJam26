using CoffeeScripts.ElementsInventoryScripts;
using GameStartupScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsRedrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.SelectionButtonsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.ShowCoffeScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;
using GameSystemsScripts.ScoreViewScripts.LevelViewScripts;
using SoundsComponentsScripts;

namespace ScenesOperatingScripts
{
    public class GameSystemContainer : SceneSystemsContainer
    {
        public ShowCoffeeContainer ShowCoffeeContainer;
        
        public SoundContainer WinLoseSoundsContainer;
        
        public LevelViewContainer DayLevelViewContainer;
        
        public BoilCoffeeContainer BoilCoffeeContainer;
        
        public GameButtonContainer RedrawButtonContainer;
        public GameButtonContainer CompleteButtonContainer;
        public BoilButtonContainer BoilCompleteButtonContainer;
        public ElementsDrawHandlerContainer ElementsDrawHandlerContainer;
        public InterfaceScoreContainer InterfaceScoreContainer;

        public override void InitializeSceneSystems(GameSystemsHandler systemsHandler, GameContext context)
        {
            ElementsDrawHandlerContainer.AppearAnimation.SetForceState(true);
            context.Draw.Container = ElementsDrawHandlerContainer;

            context.SelectionButtonsMechanic.SetButtonsContainers(CompleteButtonContainer, RedrawButtonContainer);

            context.RedrawMechanic.SetButtonContainer(RedrawButtonContainer);

            context.CompleteSelectionMechanic.SetButtonContainer(CompleteButtonContainer);

            context.BoilingProcessMechanic.SetButtonContainer(BoilCoffeeContainer);

            context.CompleteBoilingMechanic.SetButtonContainer(BoilCompleteButtonContainer);

            context.InterfaceScoreMechanic.SetContainer(InterfaceScoreContainer);

            context.LevelViewMechanic.SetViewContainer(DayLevelViewContainer);

            context.LevelHandlerMechanic.SetSoundContainer(WinLoseSoundsContainer);

            context.ShowCoffeeMechanic.SetContainer(ShowCoffeeContainer);
        }
    }
}
