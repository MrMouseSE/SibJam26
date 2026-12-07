using PointerScripts;
using UnityEngine;

namespace StationScripts.TampScripts
{
    /// <summary>Draws the tamp overlay: gauge, tamper, portafilter and level bubble.</summary>
    public class TampViewMechanic : ITampView
    {
        private readonly TampViewComponent _component;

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
            c.PortafilterItem.transform.position = c.PortafilterItem.Home;
            c.PortafilterItem.Locked = false;
            c.Portafilter.sprite = c.PortafilterGround;
            SetTamper(c, 0f, 0f);
            SetNeedle(c, 0f);
            ShowTilt(0f);
            c.Hint.text = "";
            c.Result.text = "";
        }

        public void PlacePortafilter(DragItem item)
        {
            var c = _component.Container;
            item.transform.position = c.MatSlot.position;
            c.Hint.text = "Нажмите кнопку мыши, когда пузырёк в центре, и держите до зелёной зоны";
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
            c.PortafilterItem.transform.position = c.PortafilterItem.Home;
            c.PortafilterItem.Locked = false;
            c.Root.SetActive(false);
        }

        private static void SetNeedle(TampViewContainer c, float pressure)
        {
            c.Needle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(c.NeedleEmptyAngle, c.NeedleFullAngle, pressure));
        }

        private static void SetTamper(TampViewContainer c, float pressure, float tilt)
        {
            var p = c.Tamper.localPosition;
            c.Tamper.localPosition = new Vector3(p.x, Mathf.Lerp(c.TamperUpY, c.TamperDownY, pressure), p.z);
            c.Tamper.localRotation = Quaternion.Euler(0f, 0f, -tilt * c.MaxTiltDegrees);
        }
    }
}
