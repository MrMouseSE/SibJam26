using UnityEngine;

namespace StationScripts.PantryScripts
{
    /// <summary>Draws the hopper and the pitcher as empty or filled.</summary>
    public class PantryViewMechanic : IPantryView
    {
        private readonly PantryViewComponent _component;

        public PantryViewMechanic(PantryViewComponent component)
        {
            _component = component;
        }

        public Vector3 HopperPourPoint => _component.Container.HopperPour.position;
        public Vector3 PitcherPourPoint => _component.Container.PitcherPour.position;

        public void SetContainer(PantryViewContainer c)
        {
            _component.Container = c;
            ShowDrink(null);
        }

        public void ShowDrink(DrinkInProgress drink)
        {
            var c = _component.Container;
            var active = drink != null && !drink.IsServed;
            c.Hopper.sprite = active && drink.Done.Contains(StationId.TakeCoffee) ? c.HopperFull : c.HopperEmpty;
            c.Pitcher.sprite = active && drink.Done.Contains(StationId.TakeMilk) ? c.PitcherMilk : c.PitcherEmpty;
        }

        public void FillHopper() => _component.Container.Hopper.sprite = _component.Container.HopperFull;

        public void FillPitcher() => _component.Container.Pitcher.sprite = _component.Container.PitcherMilk;
    }
}
