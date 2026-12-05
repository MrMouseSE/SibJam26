using GameScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.ShowCoffeScripts
{
    public class ShowCoffeeSystem : IGameSystem
    {
        public ShowCoffeeComponent Component;
        public ShowCoffeeMechanic Mechanic;

        public ShowCoffeeSystem(ShowCoffeeMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }
        
        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
            
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (gameSystemsHandler.StateSystem.Component.CurrentGameState != GameStates.CoffeeShow) return;
            Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
        }
    }
}