using ScenesOperatingScripts;
using TweenScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts
{
    public class CompleteBoilingSystem : IGameSystem
    {
        public CompleteBoilingComponent Component;
        public CompleteBoilingMechanic Mechanic;

        public CompleteBoilingSystem(CompleteBoilingMechanic mechanic)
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