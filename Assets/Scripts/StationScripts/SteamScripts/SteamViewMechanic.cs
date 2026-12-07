using PointerScripts;
using UnityEngine;

namespace StationScripts.SteamScripts
{
    /// <summary>Draws the steam instruments: thermometer, puff and the milk inset; moves the pitcher item.</summary>
    public class SteamViewMechanic : ISteamView
    {
        private const float FoamSpriteFrom = 0.2f;
        private const int PuffEveryCalls = 6;

        private readonly SteamViewComponent _component;
        private SteamSettings _settings;
        private int _puffCalls;
        private DragItem _pitcher;

        public SteamViewMechanic(SteamViewComponent component)
        {
            _component = component;
        }

        public void SetContainer(SteamViewContainer c)
        {
            _component.Container = c;
            c.Root.SetActive(false);
        }

        public void Open(SteamSettings s)
        {
            var c = _component.Container;
            _settings = s;
            _puffCalls = 0;
            c.Root.SetActive(true);
            c.Puff.gameObject.SetActive(false);
            SetNeedle(c, s, s.StartTemp);
            c.Inset.sprite = c.TopRaw;
            c.Hint.text = "Зажмите — пар. Мышь ниже — воздух (пена), выше — глубже (нагрев). Цель 60–65 °C";
            c.Result.text = "";
        }

        public void PlacePitcher(DragItem pitcher)
        {
            _pitcher = pitcher;
            ShowDepth(0f);
        }

        public void ShowDepth(float depth)
        {
            var c = _component.Container;
            var p = _pitcher.transform.position;
            _pitcher.transform.position = new Vector3(c.WandSlotX, Mathf.Lerp(c.PitcherLowY, c.PitcherHighY, depth), p.z);
        }

        public void ShowSteam(float temp, float foam, float depth)
        {
            var c = _component.Container;
            ShowDepth(depth);
            SetNeedle(c, _settings, temp);
            var sprite = foam > FoamSpriteFrom ? c.PitcherFoam : c.PitcherMilk;
            if (_pitcher.Renderer.sprite != sprite) DragMechanic.SetSprite(_pitcher, sprite);
            c.Puff.gameObject.SetActive(true);
            c.Puff.sprite = c.PuffFrames[_puffCalls / PuffEveryCalls % c.PuffFrames.Length];
            _puffCalls++;
        }

        public void ShowResult(string text, SteamTexture texture)
        {
            var c = _component.Container;
            c.Puff.gameObject.SetActive(false);
            c.Inset.sprite = texture switch
            {
                SteamTexture.Silky => c.TopSilky,
                SteamTexture.Bubbly => c.TopBubbly,
                SteamTexture.Curdled => c.TopCurdled,
                _ => c.TopRaw
            };
            c.Result.text = text;
            c.Hint.text = "";
        }

        public void Close()
        {
            var c = _component.Container;
            c.Hint.text = "";
            c.Result.text = "";
            c.Puff.gameObject.SetActive(false);
            c.Root.SetActive(false);
        }

        /// <summary>Piecewise linear fit to the thermometer art: its green arc is the ok band.</summary>
        private static void SetNeedle(SteamViewContainer c, SteamSettings s, float temp)
        {
            float angle;
            if (temp <= 0f) angle = 125f;
            else if (temp < s.OkMin) angle = Mathf.Lerp(125f, 37f, temp / s.OkMin);
            else if (temp < s.OkMax) angle = Mathf.Lerp(37f, -101f, Mathf.InverseLerp(s.OkMin, s.OkMax, temp));
            else if (temp < s.MaxTemp) angle = Mathf.Lerp(-101f, -150f, Mathf.InverseLerp(s.OkMax, s.MaxTemp, temp));
            else angle = -150f;
            c.Needle.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
