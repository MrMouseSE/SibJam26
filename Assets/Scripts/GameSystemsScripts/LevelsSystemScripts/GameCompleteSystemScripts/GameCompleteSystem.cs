using ScenesOperatingScripts;

namespace GameSystemsScripts.LevelsSystemScripts.GameCompleteSystemScripts
{
    public class GameCompleteSystem : IGameSystem
    {
        public GameCompleteComponent Component;
        public GameCompleteMechanic Mechanic;

        public GameCompleteSystem(GameCompleteMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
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