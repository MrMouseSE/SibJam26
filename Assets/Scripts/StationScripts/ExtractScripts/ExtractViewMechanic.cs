using PointerScripts;
using TMPro;
using UnityEngine;

namespace StationScripts.ExtractScripts
{
    /// <summary>Draws the extraction gauge: zones, fill marker, hint and result text.</summary>
    public class ExtractViewMechanic : IExtractView
    {
        private const float BurntStart = 0.95f;

        private readonly ExtractViewComponent _component;

        public ExtractViewMechanic(ExtractViewComponent component)
        {
            _component = component;
        }

        public void SetContainer(ExtractViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void Open(ExtractSettings settings, float windowShare)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            c.PortafilterItem.transform.position = c.PortafilterItem.Home;
            c.PortafilterItem.Locked = false;
            c.PortafilterItem.Renderer.sprite = c.PortafilterTamped;
            var center = (settings.PeakStart + settings.PeakEnd) * 0.5f;
            var half = (settings.PeakEnd - settings.PeakStart) * 0.5f * windowShare;
            PlaceZone(c, c.UnderZone, 0f, center - half);
            PlaceZone(c, c.PeakZone, center - half, center + half);
            PlaceZone(c, c.OverZone, center + half, BurntStart);
            PlaceZone(c, c.BurntZone, BurntStart, 1f);
            c.Hint.text = "";
            c.Result.text = "";
            ShowFill(0f);
        }

        public void PlacePortafilter(DragItem item)
        {
            var c = _component.Container;
            item.transform.position = c.GroupSlot.position;
            item.Renderer.sprite = c.PortafilterLocked;
            c.Hint.text = "Зажмите кнопку мыши и отпустите на зелёной зоне";
        }

        public void ShowHint(string text)
        {
            _component.Container.Hint.text = text;
        }

        public void ShowFill(float v)
        {
            var c = _component.Container;
            var p = c.Marker.localPosition;
            p.y = v * c.GaugeHeight;
            c.Marker.localPosition = p;
        }

        public void ShowResult(string text)
        {
            var c = _component.Container;
            c.Result.text = text;
            c.Hint.text = "";
        }

        public void Close()
        {
            var c = _component.Container;
            c.PortafilterItem.transform.position = c.PortafilterItem.Home;
            c.PortafilterItem.Locked = false;
            c.PortafilterItem.Renderer.sprite = c.PortafilterTamped;
            c.Root.SetActive(false);
        }

        private static void PlaceZone(ExtractViewContainer c, SpriteRenderer zone, float from, float to)
        {
            var t = zone.transform;
            var p = t.localPosition;
            p.y = (from + to) * 0.5f * c.GaugeHeight;
            t.localPosition = p;
            var s = t.localScale;
            s.y = (to - from) * c.GaugeHeight;
            t.localScale = s;
        }
    }
}
