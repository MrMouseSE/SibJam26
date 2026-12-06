using UnityEngine;

namespace StationScripts.GrindScripts
{
    /// <summary>Draws the grinder: dial, sample pile, button, portafilter, hint and readouts.</summary>
    public class GrindViewMechanic : IGrindView
    {
        private readonly GrindViewComponent _component;
        private GrindSettings _settings;
        private float _target;

        public GrindViewMechanic(GrindViewComponent component)
        {
            _component = component;
        }

        public void SetContainer(GrindViewContainer c)
        {
            _component.Container = c;
            c.Controls.SetActive(false);
            c.Panel.SetActive(false);
            c.Portafilter.enabled = false;
            c.Button.sprite = c.ButtonUp;
        }

        public void Open(GrindSettings s, float setting, float target)
        {
            var c = _component.Container;
            _settings = s;
            _target = target;
            c.Controls.SetActive(true);
            c.Panel.SetActive(true);
            c.Portafilter.enabled = true;
            c.Portafilter.sprite = c.PortafilterEmpty;
            c.Button.sprite = c.ButtonUp;
            c.Hint.text = "Ручка: − тоньше, + грубее. Зажмите кнопку — доза";
            c.Dose.text = $"Доза {0f:0.0} / {s.TargetDose:0} г";
            c.Result.text = "";
            ShowSetting(setting);
        }

        public void ShowSetting(float setting)
        {
            var c = _component.Container;
            c.Dial.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(135f, -135f, setting));
            var coarseness = GrindMechanic.Coarseness(_settings, _target, setting);
            c.Sample.sprite = coarseness == GrindCoarseness.Fine ? c.PileFine
                : coarseness == GrindCoarseness.Medium ? c.PileMedium
                : c.PileCoarse;
        }

        public void ShowDose(float dose)
        {
            var c = _component.Container;
            c.Dose.text = $"Доза {dose:0.0} / {_settings.TargetDose:0} г";
            c.Button.sprite = c.ButtonDown;
            switch (GrindMechanic.DoseState(_settings, dose))
            {
                case GrindDose.Empty: c.Portafilter.sprite = c.PortafilterEmpty; break;
                case GrindDose.Under: c.Portafilter.sprite = c.PortafilterUnder; break;
                case GrindDose.Good: c.Portafilter.sprite = c.PortafilterGround; break;
                default: c.Portafilter.sprite = c.PortafilterOver; break;
            }
        }

        public void ShowResult(string text)
        {
            var c = _component.Container;
            c.Result.text = text;
            c.Hint.text = "";
            c.Button.sprite = c.ButtonUp;
        }

        public void Close()
        {
            var c = _component.Container;
            c.Controls.SetActive(false);
            c.Panel.SetActive(false);
            c.Hint.text = "";
            c.Dose.text = "";
            c.Result.text = "";
            c.Portafilter.enabled = false;
        }
    }
}
