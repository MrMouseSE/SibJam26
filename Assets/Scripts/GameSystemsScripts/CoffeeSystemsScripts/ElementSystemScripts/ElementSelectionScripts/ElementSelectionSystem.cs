using CoffeeScripts;
using GameScripts;
using GameSystemsScripts.GameInputScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementSelectionScripts
{
    public class ElementSelectionSystem : IGameSystem
    {
        public ElementSelectionComponent SelectionComponent;
        public ElementSelectionMechanic SelectionMechanic;

        private readonly GameInputComponent _input;

        public ElementSelectionSystem(ElementSelectionMechanic mechanic, GameInputComponent input)
        {
            SelectionMechanic = mechanic;
            SelectionComponent = mechanic.Component;
            _input = input;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (gameSystemsHandler.StateSystem.Component.CurrentGameState != GameStates.SelectElements) return;
            if (!_input.MouseWasPressedThisFrame) return;
            if (_input.MousePressedHitColliders.Count == 0) return;
            SelectionMechanic.Component.CurrentTouchedContainer =
                _input.MousePressedHitColliders[0].GetComponent<ElementContainer>();
            SelectionMechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
        }
    }
}