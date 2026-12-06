using GameStartupScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;
using GameSystemsScripts.ScoreViewScripts.LevelViewScripts;

namespace ScenesOperatingScripts
{
    public class GameSystemContainer : SceneSystemsContainer
    {
        public LevelViewContainer DayLevelViewContainer;

        public BoilCoffeeContainer BoilCoffeeContainer;

        public BoilButtonContainer BoilCompleteButtonContainer;
        public InterfaceScoreContainer InterfaceScoreContainer;

        public override void InitializeSceneSystems(GameContext context)
        {
            context.BoilingProcessMechanic.SetButtonContainer(BoilCoffeeContainer);

            context.CompleteBoilingMechanic.SetButtonContainer(BoilCompleteButtonContainer);

            context.InterfaceScoreMechanic.SetContainer(InterfaceScoreContainer);

            context.LevelViewMechanic.SetViewContainer(DayLevelViewContainer);
        }
    }
}
