using GameSystemsScripts.CameraSystem;
using PointerScripts;
using UnityEngine;

namespace StationScripts.GrindScripts
{
    /// <summary>Draws the grinder: crank dial, scale ticks, sample pile, button, portafilter, shake, stream, hint and readouts.</summary>
    public class GrindViewMechanic : IGrindView
    {
        private const float ShakeAmplitude = 0.02f;
        private const float ShakeHertz = 30f;
        private const float StreamMinWidth = 0.08f;
        private const float StreamMaxWidth = 0.14f;

        private readonly GrindViewComponent _component;
        private readonly GameCameraComponent _camera;
        private GrindSettings _settings;
        private float _target;
        private float _targetAngle;
        private float _angle;
        private bool _grinding;
        private Vector3 _home;

        public GrindViewMechanic(GrindViewComponent component, GameCameraComponent camera)
        {
            _component = component;
            _camera = camera;
        }

        public void SetContainer(GrindViewContainer c)
        {
            _component.Container = c;
            c.Controls.SetActive(false);
            c.Panel.SetActive(false);
            c.Ticks.SetActive(false);
            c.Stream.gameObject.SetActive(false);
            c.PortafilterItem.gameObject.SetActive(false);
            c.Button.sprite = c.ButtonUp;
            _home = c.Shake.localPosition;
        }

        public void Open(GrindSettings s, float setting, float target)
        {
            var c = _component.Container;
            _settings = s;
            _target = target;
            c.Controls.SetActive(true);
            c.Panel.SetActive(true);
            c.Ticks.SetActive(true);
            c.Stream.gameObject.SetActive(false);
            c.PortafilterItem.transform.position = c.PortafilterItem.Home;
            c.PortafilterItem.Locked = false;
            c.PortafilterItem.gameObject.SetActive(true);
            c.Portafilter.sprite = c.PortafilterEmpty;
            c.Button.sprite = c.ButtonUp;
            c.Hint.text = "Перетащите рожок под носик. Крутите ручку мышью: влево — тоньше, вправо — грубее. Зажмите кнопку — помол";
            c.Dose.text = $"Доза {0f:0.0} / {s.TargetDose:0} г";
            c.Result.text = "";
            _grinding = false;
            ShowSetting(setting);
            _angle = _targetAngle;
            c.Dial.localRotation = Quaternion.Euler(0f, 0f, _angle);
        }

        public void ShowSetting(float setting)
        {
            var c = _component.Container;
            _targetAngle = GrindMechanic.DialAngleOf(_settings, setting);
            var coarseness = GrindMechanic.Coarseness(_settings, _target, setting);
            c.Sample.sprite = coarseness == GrindCoarseness.Fine ? c.PileFine
                : coarseness == GrindCoarseness.Medium ? c.PileMedium
                : c.PileCoarse;
        }

        public Vector2 DialPoint(Vector2 viewport)
        {
            var c = _component.Container;
            var cam = _camera.CurrentCamera.CameraObject;
            var ray = cam.ViewportPointToRay(viewport);
            var center = c.Dial.position;
            var plane = new Plane(Vector3.forward, center);
            plane.Raycast(ray, out var distance);
            return (Vector2)(ray.GetPoint(distance) - center);
        }

        public void Tick(float dt)
        {
            var c = _component.Container;
            _angle = Mathf.LerpAngle(_angle, _targetAngle, 1f - Mathf.Exp(-20f * dt));
            c.Dial.localRotation = Quaternion.Euler(0f, 0f, _angle);
            if (!_grinding) return;
            var time = Time.time * ShakeHertz;
            var jitter = new Vector3(Mathf.PerlinNoise(time, 0.3f) - 0.5f, Mathf.PerlinNoise(0.7f, time) - 0.5f, 0f);
            c.Shake.localPosition = _home + jitter * (2f * ShakeAmplitude);
            var scale = c.Stream.transform.localScale;
            scale.x = Mathf.Lerp(StreamMinWidth, StreamMaxWidth, Mathf.PerlinNoise(time, 5.1f));
            c.Stream.transform.localScale = scale;
        }

        public void ShowDose(float dose)
        {
            var c = _component.Container;
            c.Dose.text = $"Доза {dose:0.0} / {_settings.TargetDose:0} г";
            c.Button.sprite = c.ButtonDown;
            SetGrinding(true);
            switch (GrindMechanic.DoseState(_settings, dose))
            {
                case GrindDose.Empty: c.Portafilter.sprite = c.PortafilterEmpty; break;
                case GrindDose.Under: c.Portafilter.sprite = c.PortafilterUnder; break;
                case GrindDose.Good: c.Portafilter.sprite = c.PortafilterGround; break;
                default: c.Portafilter.sprite = c.PortafilterOver; break;
            }
        }

        public void PlacePortafilter(DragItem item)
        {
            item.transform.position = _component.Container.HolderSlot.position;
            _component.Container.Hint.text = "Крутите ручку мышью: влево — тоньше, вправо — грубее. Зажмите кнопку — помол";
        }

        public void ShowHint(string text)
        {
            _component.Container.Hint.text = text;
        }

        public void ShowResult(string text)
        {
            var c = _component.Container;
            c.Result.text = text;
            c.Hint.text = "";
            c.Button.sprite = c.ButtonUp;
            SetGrinding(false);
        }

        public void Close()
        {
            var c = _component.Container;
            c.Controls.SetActive(false);
            c.Panel.SetActive(false);
            c.Ticks.SetActive(false);
            c.Hint.text = "";
            c.Dose.text = "";
            c.Result.text = "";
            c.PortafilterItem.transform.position = c.PortafilterItem.Home;
            c.PortafilterItem.Locked = false;
            c.PortafilterItem.gameObject.SetActive(false);
            SetGrinding(false);
            _angle = _targetAngle;
            c.Dial.localRotation = Quaternion.Euler(0f, 0f, _angle);
        }

        private void SetGrinding(bool on)
        {
            var c = _component.Container;
            _grinding = on;
            c.Stream.gameObject.SetActive(on);
            if (!on) c.Shake.localPosition = _home;
        }
    }
}
