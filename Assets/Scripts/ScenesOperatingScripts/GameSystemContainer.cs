using CounterScripts;
using GameStartupScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;

namespace ScenesOperatingScripts
{
    public class GameSystemContainer : SceneSystemsContainer
    {
        public CounterViewContainer CounterView;
        public ExtractViewContainer ExtractView;
        public GrindViewContainer GrindView;

        public override void InitializeSceneSystems(GameContext context)
        {
            context.CounterViewMechanic.SetContainer(CounterView);
            context.ExtractViewMechanic.SetContainer(ExtractView);
            context.GrindViewMechanic.SetContainer(GrindView);
        }
    }
}
