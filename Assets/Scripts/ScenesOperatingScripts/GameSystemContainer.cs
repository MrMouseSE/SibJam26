using CounterScripts;
using GameStartupScripts;

namespace ScenesOperatingScripts
{
    public class GameSystemContainer : SceneSystemsContainer
    {
        public CounterViewContainer CounterView;

        public override void InitializeSceneSystems(GameContext context)
        {
            context.CounterViewMechanic.SetContainer(CounterView);
        }
    }
}
