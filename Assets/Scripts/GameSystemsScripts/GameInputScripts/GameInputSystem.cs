using ScenesOperatingScripts;

namespace GameSystemsScripts.GameInputScripts
{
    public class GameInputSystem : IGameSystem
    {
        public GameInputMechanic Mechanic;
        public GameInputComponent Component;

        public GameInputSystem(GameInputMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (Component.IsInputLocked) return;
            Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
            Mechanic.DisposeMechanic();
        }
    }
}