using ScenesOperatingScripts;

namespace GameSystemsScripts.GameStateScripts
{
    public class GameStateSystem : IGameSystem
    {
        public GameStateComponent Component;
        public GameStateMechanic Mechanic;

        public GameStateSystem(GameStateMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
            Mechanic.SetStartState();
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
        }
    }
}