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

        /// <summary>A new drink: the portafilter is empty at its rest spot, the tamper stands on its stand.</summary>
        public void ResetForDrink()
        {
            var c = _component.Container;
            c.Portafilter.Renderer.sprite = c.PortafilterEmpty;
            c.Portafilter.Home = c.PortafilterRest.position;
            foreach (var item in new[] { c.Portafilter, c.Tamper })
                if (_drag.Component.Grabbed != item) _drag.Release(item);
        }
    }
}
