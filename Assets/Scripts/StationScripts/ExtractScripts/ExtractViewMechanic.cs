using PointerScripts;
using TMPro;
using UnityEngine;

namespace StationScripts.ExtractScripts
{
    /// <summary>Draws the extraction gauge: zones, fill marker, hint and result text.</summary>
    public class ExtractViewMechanic : IExtractView
    {
        public const string WarningHint = "Ещё миг — и брак: отпустите!";

        private readonly ExtractViewComponent _component;
        private ExtractZones _zones;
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

        public void Open(ExtractSettings settings, ExtractZones zones)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            _zones = zones;
            PlaceZone(c, c.UnderZone, 0f, zones.PeakStart);
            PlaceZone(c, c.PeakZone, zones.PeakStart, zones.PeakEnd);
            PlaceZone(c, c.OverZone, zones.PeakEnd, zones.WarningStart);
            PlaceZone(c, c.WarningZone, zones.WarningStart, ExtractZones.Burnt);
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
            var zone = ExtractMechanic.ZoneOf(_zones, v);
            stream.sprite = zone == ExtractZone.Under ? c.StreamDrip : zone == ExtractZone.Peak ? c.StreamGood : c.StreamBlond;
            if (zone == ExtractZone.Warning) c.Hint.text = WarningHint;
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
