using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementSelectionScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts
{
    public class FillRecipeMechanic : IGameMechanic
    {
        public FillRecipeComponent Component;
        private readonly ElementSelectionComponent _elementSelection;

        public FillRecipeMechanic(FillRecipeComponent component, ElementSelectionComponent elementSelection)
        {
            Component = component;
            _elementSelection = elementSelection;
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (_elementSelection.CurrentTouchedContainer == null) return;
            if (Component.RecipeContainers.Contains(_elementSelection.CurrentTouchedContainer))
            {
                Component.RecipeContainers.Remove(_elementSelection.CurrentTouchedContainer);
            }
            else
            {
                Component.RecipeContainers.Add(_elementSelection.CurrentTouchedContainer);
            }
        }

        public void DisposeMechanic()
        {
        }
    }
}
