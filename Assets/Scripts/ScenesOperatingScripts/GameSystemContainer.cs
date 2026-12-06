using CounterScripts;
using GameStartupScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.TampScripts;

namespace ScenesOperatingScripts
{
    public class GameSystemContainer : SceneSystemsContainer
    {
        public CounterViewContainer CounterView;
        public ExtractViewContainer ExtractView;
        public GrindViewContainer GrindView;
        public TampViewContainer TampView;

        public override void InitializeSceneSystems(GameContext context)
        {
            context.CounterViewMechanic.SetContainer(CounterView);
            context.ExtractViewMechanic.SetContainer(ExtractView);
            context.GrindViewMechanic.SetContainer(GrindView);
            context.TampViewMechanic.SetContainer(TampView);
        }
    }
}
