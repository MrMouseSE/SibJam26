using GameStartupScripts;
using GameSystemsScripts.MainMenuSystems.StartGameSystemScripts;
using ScenesOperatingScripts;

namespace MainMenuScripts
{
    public class MainMenuSystemContainer : SceneSystemsContainer
    {
        public MenuButtonContainer StartButtonContainer;
        public MenuButtonContainer ExitButtonContainer;

        public override void InitializeSceneSystems(GameContext context)
        {
            context.StartGameMechanic.SetButtonContainer(StartButtonContainer);
            context.ExitGameMechanic.SetButtonContainer(ExitButtonContainer);
        }
    }
}
