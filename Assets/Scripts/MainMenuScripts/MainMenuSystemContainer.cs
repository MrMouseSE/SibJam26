using GameStartupScripts;
using GameSystemsScripts.MainMenuSystems.ExitGameSystemScripts;
using GameSystemsScripts.MainMenuSystems.StartGameSystemScripts;
using ScenesOperatingScripts;

namespace MainMenuScripts
{
    public class MainMenuSystemContainer : SceneSystemsContainer
    {
        public MenuButtonContainer StartButtonContainer;
        public MenuButtonContainer ExitButtonContainer;

        public override void InitializeSceneSystems(GameSystemsHandler systemsHandler, GameContext context)
        {
            context.StartGameMechanic.SetButtonContainer(StartButtonContainer);
            systemsHandler.AddGameSystem(new ExitGameSystem(new ExitGameMechanic(new ExitGameComponent(ExitButtonContainer))));
        }
    }
}
