using PointerScripts;

namespace StationScripts.PortafilterScripts
{
    /// <summary>Keeps the portafilter and the tamper where a new drink expects them.</summary>
    public class EspressoToolsMechanic
    {
        private readonly EspressoToolsComponent _component;
        private readonly DragMechanic _drag;

        public EspressoToolsMechanic(EspressoToolsComponent component, DragMechanic drag)
        {
            _component = component;
            _drag = drag;
        }

        public void SetContainer(EspressoToolsContainer c)
        {
            _component.Container = c;
        }

        /// <summary>A new drink: the portafilter is empty at its rest spot, the tamper stands on its stand, the empty cup of the order waits on the warmer, the pitcher at its rest spot.</summary>
        public void ResetForDrink(DrinkRecipe order)
        {
            var c = _component.Container;
            c.Portafilter.Renderer.sprite = c.PortafilterEmpty;
            c.Portafilter.Home = c.PortafilterRest.position;
            DragMechanic.SetSprite(c.Cup, order.CupEmpty);
            c.Cup.Home = c.CupRest.position;
            c.Pitcher.Home = c.PitcherRest.position;
            foreach (var item in new[] { c.Portafilter, c.Tamper, c.Cup, c.Pitcher })
                if (_drag.Component.Grabbed != item) _drag.Release(item);
        }

        /// <summary>Thrown into the bin: the portafilter, the cup or the pitcher is empty and glides back to its rest spot.</summary>
        public void Empty(DragItem item, DrinkRecipe order)
        {
            var c = _component.Container;
            if (item == c.Portafilter)
            {
                c.Portafilter.Renderer.sprite = c.PortafilterEmpty;
                c.Portafilter.Home = c.PortafilterRest.position;
            }
            else if (item == c.Cup)
            {
                DragMechanic.SetSprite(c.Cup, order.CupEmpty);
                c.Cup.Home = c.CupRest.position;
            }
            else if (item == c.Pitcher)
            {
                c.Pitcher.Home = c.PitcherRest.position; // its sprite follows the drink (PantryViewMechanic.ShowDrink)
            }
            else
            {
                throw new System.ArgumentException($"Not a tool that can be emptied: {item.name}", nameof(item));
            }

            _drag.Release(item);
        }
    }
}
