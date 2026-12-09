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
            var active = drink != null && !drink.IsFinished;
            c.Hopper.sprite = active && drink.Done.Contains(StationId.TakeCoffee) ? c.HopperFull : c.HopperEmpty;
            SetPitcher(c, PitcherSprite(c, drink, active));
        }

        private static Sprite PitcherSprite(PantryViewContainer c, DrinkInProgress drink, bool active)
        {
            if (!active || drink.Done.Contains(StationId.LatteArt) || drink.Done.Contains(StationId.PourMilk)) return c.PitcherEmpty;
            if (drink.Done.Contains(StationId.Steam)) return c.PitcherFoam;
            return drink.Done.Contains(StationId.TakeMilk) ? c.PitcherMilk : c.PitcherEmpty;
        }

        /// <summary>The pitcher is an item: its sprite stays centered on the item origin.</summary>
        private static void SetPitcher(PantryViewContainer c, Sprite sprite)
        {
            c.Pitcher.sprite = sprite;
            c.Pitcher.transform.localPosition = -sprite.bounds.center;
        }

        public void FillHopper() => _component.Container.Hopper.sprite = _component.Container.HopperFull;

        public void FillPitcher() => SetPitcher(_component.Container, _component.Container.PitcherMilk);

        public void ShowStock(PantryStock stock)
        {
            var c = _component.Container;
            for (var i = 0; i < c.Items.Count; i++)
            {
                var item = c.Items[i];
                var portions = PantryMechanic.Portions(stock, item.Kind, item.Index);
                item.Empty = portions == 0;
                item.Renderer.color = item.Empty ? EmptyTint : Color.white;
                c.Counts[i].text = $"×{portions}";
                c.Counts[i].color = item.Empty ? EmptyCountColor : Color.white;
            }
        }

        private static readonly Color EmptyTint = new(0.35f, 0.35f, 0.35f, 0.6f);
        private static readonly Color EmptyCountColor = new(1f, 0.45f, 0.4f);
    }
}
