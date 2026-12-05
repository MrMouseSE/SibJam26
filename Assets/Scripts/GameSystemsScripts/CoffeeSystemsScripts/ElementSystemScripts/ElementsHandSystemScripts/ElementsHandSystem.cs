using CoffeeScripts.ElementsInventoryScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts
{
    public class ElementsHandSystem : IGameSystem
    {
        public ElementsHandComponent Component;
        public ElementsHandMechanic Mechanic;

        public ElementsHandSystem(ElementsHandMechanic mechanic)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
            Mechanic.InitializeHandValues();
            Mechanic.FixHandCounts();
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