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
        private float _peakFrom;
        private float _peakTo;
        private DragItem _cup;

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
            var center = (settings.PeakStart + settings.PeakEnd) * 0.5f;
            var half = (settings.PeakEnd - settings.PeakStart) * 0.5f * windowShare;
            _peakFrom = center - half;
            _peakTo = center + half;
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
            c.Hint.text = "Зажмите кнопку мыши и отпустите на зелёной зоне";
        }

        public void PlaceCup(DragItem cup)
        {
            var c = _component.Container;
            _cup = cup;
            cup.transform.position = c.CupSlot.position;
            c.Hint.text = "Зажмите кнопку мыши и отпустите на зелёной зоне";
        }

        public void FillCup(Sprite sprite)
        {
            _component.Container.Stream.gameObject.SetActive(false);
            DragMechanic.SetSprite(_cup, sprite);
        }

        public void ReleaseCup()
        {
            _cup.Home = _component.Container.CupSlot.position;
            _cup.Locked = false;
        }

        public void EmptyPortafilter()
        {
            var c = _component.Container;
            c.PortafilterItem.Renderer.sprite = c.PortafilterEmpty;
            c.PortafilterItem.Home = c.PortafilterRest.position;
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

            var stream = c.Stream;
            stream.gameObject.SetActive(v > 0f);
            stream.sprite = v < _peakFrom ? c.StreamDrip : v <= _peakTo ? c.StreamGood : c.StreamBlond;
            var size = stream.sprite.bounds.size;
            stream.transform.localScale = new Vector3(c.StreamSize.x / size.x, c.StreamSize.y / size.y, 1f);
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
            c.Stream.gameObject.SetActive(false);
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
