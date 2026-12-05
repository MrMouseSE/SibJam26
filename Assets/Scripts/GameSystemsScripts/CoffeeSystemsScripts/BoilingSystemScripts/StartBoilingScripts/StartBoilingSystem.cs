using GameScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.StartBoilingScripts
{
    public class StartBoilingSystem :IGameSystem
    {
        public StartBoilingComponent Component;
        public StartBoilingMechanic Mechanic;

        public StartBoilingSystem(StartBoilingMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }
        
        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (gameSystemsHandler.StateSystem.Component.CurrentGameState != GameStates.StartBoil) return;
            Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
        }
    }
}