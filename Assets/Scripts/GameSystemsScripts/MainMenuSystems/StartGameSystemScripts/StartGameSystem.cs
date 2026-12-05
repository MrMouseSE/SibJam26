using GameScripts;
using MainMenuScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.MainMenuSystems.StartGameSystemScripts
{
    public class StartGameSystem : IGameSystem
    {
        public StartGameMechanic Mechanic;
        public StartGameComponent Component;

        public StartGameSystem(StartGameMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (Component.IsActionLock) return;
            if (gameSystemsHandler.StateSystem.Component.CurrentGameState != GameStates.StartGame) return;
            if (Component.IsStartGameButtonPushed) Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
            Mechanic.DisposeMechanic();
        }
    }
}