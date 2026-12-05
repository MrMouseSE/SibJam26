using GameScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts
{
    public class ElementsDrawSystem : IGameSystem
    {
        public ElementsDrawComponent Component;
        public ElementsDrawMechanic Mechanic;

        public ElementsDrawSystem(ElementsDrawMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (gameSystemsHandler.StateSystem.Component.CurrentGameState != GameStates.DrawElements) return;
            Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
        }
    }
}