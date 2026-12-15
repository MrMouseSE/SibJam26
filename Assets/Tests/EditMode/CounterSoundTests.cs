using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ScenesOperatingScripts;
using SoundsComponentsScripts;
using StationScripts;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Tests.EditMode
{
    /// <summary>Audit 2026-12-15 § 4: the counter's actions had no sound; one sound per accepted gesture.</summary>
    public class CounterSoundTests
    {
        /// <summary>Records what the stations ask to play.</summary>
        public class RecordingSounds : ICounterSounds
        {
            public readonly List<CounterSound> Played = new();
            public void Play(CounterSound sound) => Played.Add(sound);
            public int Count(CounterSound sound) => Played.Count(s => s == sound);
        }

        private const string GameScenePath = "Assets/Scenes/GameScene.unity";

        [Test]
        public void GameScene_EverySoundHasAClip()
        {
            var scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Additive);
            try
            {
                var systems = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<GameSystemContainer>(true)).Single();
                Assert.IsNotNull(systems.CounterSound, "rebuild GameScene: SibJam26/Build Counter Scene");
                foreach (CounterSound sound in System.Enum.GetValues(typeof(CounterSound)))
                    Assert.IsNotNull(CounterSoundMechanic.Clip(systems.CounterSound, sound), sound + ": the clip is missing");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
