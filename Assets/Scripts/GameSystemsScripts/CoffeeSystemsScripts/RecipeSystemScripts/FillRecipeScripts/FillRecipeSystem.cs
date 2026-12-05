using GameScripts;
using GameSystemsScripts.GameInputScripts;
using ScenesOperatingScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts
{
    public class FillRecipeSystem : IGameSystem
    {
        public FillRecipeComponent Component;
        public FillRecipeMechanic Mechanic;

        private readonly GameInputComponent _input;

        public FillRecipeSystem(FillRecipeMechanic mechanic, GameInputComponent input)
        {
            Mechanic = mechanic;
            Component = mechanic.Component;
            _input = input;
        }

        public void Initialize(GameSystemsHandler gameSystemsHandler)
        {
        }

        public void UpdateSystem(GameSystemsHandler gameSystemsHandler, float deltaTime)
        {
            if (gameSystemsHandler.StateSystem.Component.CurrentGameState != GameStates.SelectElements) return;
            if (!_input.MouseWasPressedThisFrame) return;
            Mechanic.UpdateMechanic(deltaTime);
        }

        public void DisposeSystem()
        {
        }
    }
} 