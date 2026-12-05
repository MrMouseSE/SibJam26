using MainMenuScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.MainMenuSystems.ExitGameSystemScripts
{
    public class ExitGameSystem : IGameSystem
    {
        public ExitGameComponent Component;
        public ExitGameMechanic Mechanic;

        public ExitGameSystem(ExitGameMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (Component.IsGameExitProcess)
            {
                gameSystemsHandler.DisposeSystems();
            }
        }

        public void DisposeSystem()
        {
            Mechanic.DisposeMechanic();
        }
    }
}