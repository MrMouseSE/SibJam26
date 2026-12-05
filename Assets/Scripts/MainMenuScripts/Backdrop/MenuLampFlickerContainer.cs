using UnityEngine;

namespace MainMenuScripts.Backdrop
{
    /// <summary>Lamp light layer: full intensity, rarely flickers with one of the patterns.</summary>
    public class MenuLampFlickerContainer : MonoBehaviour
    {
        public SpriteRenderer Glow;
        public FlickerPattern[] Patterns;
        public Vector2 IntervalSeconds = new(8f, 20f);

        private LampFlickerMechanic _mechanic;

        private void Start()
        {
            _mechanic = new LampFlickerMechanic(Patterns, IntervalSeconds, new System.Random(), Time.time);
        }

        private void Update()
        {
            var color = Glow.color;
            color.a = _mechanic.Evaluate(Time.time);
            Glow.color = color;
        }
    }
}
