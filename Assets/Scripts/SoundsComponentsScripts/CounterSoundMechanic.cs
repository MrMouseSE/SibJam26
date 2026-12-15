using StationScripts;
using UnityEngine;

namespace SoundsComponentsScripts
{
    /// <summary>The counter's action sounds through the shared pool and the SoundsFX mixer group.</summary>
    public class CounterSoundMechanic : ICounterSounds
    {
        private readonly CounterSoundComponent _component;

        public CounterSoundMechanic(CounterSoundComponent component)
        {
            _component = component;
        }

        public void SetContainer(CounterSoundContainer container)
        {
            _component.Container = container;
        }

        public void Play(CounterSound sound)
        {
            var c = _component.Container;
            SoundInstancerController.PlaySoundAtPosition(c.transform, Clip(c, sound));
        }

        /// <summary>The one clip of a sound: no random choice.</summary>
        public static AudioClip Clip(CounterSoundContainer c, CounterSound sound) => sound switch
        {
            CounterSound.PortafilterLock => c.PortafilterLock,
            CounterSound.GrindDone => c.GrindDone,
            CounterSound.MilkPour => c.MilkPour,
            _ => c.WaterPour
        };
    }
}
