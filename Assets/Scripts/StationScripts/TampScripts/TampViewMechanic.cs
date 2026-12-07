using PointerScripts;
using UnityEngine;

namespace StationScripts.TampScripts
{
    /// <summary>Draws the tamp instruments: gauge and level bubble; moves the tamper and portafilter items.</summary>
    public class TampViewMechanic : ITampView
    {
        private readonly TampViewComponent _component;
        private DragItem _tamper;

        public TampViewMechanic(TampViewComponent component)
        {
            _component = component;
        }

        public void SetContainer(TampViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void Open(TampSettings s)
        {
            var c = _component.Container;
            c.Root.SetActive(true);
            SetNeedle(c, 0f);
            ShowTilt(0f);
            c.Hint.text = "";
            c.Result.text = "";
        }

        public void PlacePortafilter(DragItem item)
        {
            var c = _component.Container;
            item.transform.position = c.MatSlot.position;
        }

        public void PlaceTamper(DragItem tamper)
        {
            var c = _component.Container;
            _tamper = tamper;
            SetTamper(c, 0f, 0f);
            c.Hint.text = "Нажмите кнопку мыши, когда пузырёк в центре, и держите до зелёной зоны";
        }

        public void ReleasePortafilter()
        {
            var c = _component.Container;
            c.PortafilterItem.Locked = false;
            c.PortafilterItem.Home = c.MatSlot.position;
            c.Hint.text = "Отнесите рожок в кофемашину";
        }

        public void ShowHint(string text)
        {
            _component.Container.Hint.text = text;
        }

        public void ShowTilt(float tilt)
        {
            var c = _component.Container;
            var p = c.Bubble.localPosition;
            c.Bubble.localPosition = new Vector3(tilt * c.BubbleRange, p.y, p.z);
        }

        public void ShowPressure(float pressure, float tilt)
        {
            var c = _component.Container;
            SetNeedle(c, pressure);
            SetTamper(c, pressure, tilt);
            c.Portafilter.sprite = c.PortafilterTamping;
        }

        public void ShowResult(string text, bool channel)
        {
            var c = _component.Container;
            c.Portafilter.sprite = channel ? c.PortafilterUneven : c.PortafilterTamped;
            SetTamper(c, 0f, 0f);
            c.Hint.text = "";
            c.Result.text = text;
        }

        public void Close()
        {
            var c = _component.Container;
            c.Hint.text = "";
            c.Result.text = "";
            c.Root.SetActive(false);
        }

        private static void SetNeedle(TampViewContainer c, float pressure)
        {
            c.Needle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(c.NeedleEmptyAngle, c.NeedleFullAngle, pressure));
        }

        private void SetTamper(TampViewContainer c, float pressure, float tilt)
        {
            var p = _tamper.transform.position;
            _tamper.transform.position = new Vector3(c.TamperX, Mathf.Lerp(c.TamperUpY, c.TamperDownY, pressure), p.z);
            _tamper.transform.rotation = Quaternion.Euler(0f, 0f, -tilt * c.MaxTiltDegrees);
        }
    }
}
