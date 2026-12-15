using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SoundsComponentsScripts;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SceneBuilder
{
    /// <summary>
    /// Audit 2026-12-15 § 4: MusicObjectPrefab listed two clips that no longer exist (guids 4455b952…, eccba45c…), and
    /// MainMenuScene kept overrides for entries 1–4 that its list of one never reaches. Each scene plays its own one
    /// track (menu — main_menu_theme, game — game_theme). The cleanup gives the prefab one live default track and drops
    /// the overrides past each instance's list; the tracks the scenes play stay as they are. Idempotent.
    /// Menu SibJam26/Clean Music Prefab, or script eval: SceneBuilder.MusicPrefabCleanup.Run().
    /// </summary>
    public static class MusicPrefabCleanup
    {
        public const string PrefabPath = "Assets/Content/Prefabs/UniversalPrefabs/MusicObjectPrefab.prefab";
        public const string DefaultTrackPath = "Assets/Content/Sounds/Music/main_menu_theme.ogg";
        public static readonly string[] ScenePaths = { "Assets/Scenes/MainMenuScene.unity", "Assets/Scenes/GameScene.unity" };

        private static readonly Regex ClipEntry = new(@"^MusicClips\.Array\.data\[(\d+)\]");

        [MenuItem("SibJam26/Clean Music Prefab")]
        public static string Run()
        {
            var report = new StringBuilder();
            CleanPrefab(report);
            foreach (var path in ScenePaths) CleanScene(path, report);
            Debug.Log("[MusicPrefabCleanup]\n" + report);
            return report.ToString();
        }

        private static void CleanPrefab(StringBuilder report)
        {
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            var music = root.GetComponent<MusicContainer>();
            var missing = music.MusicClips.Count(p => p.Sound == null);
            if (missing > 0 || music.MusicClips.Length != 1)
            {
                var track = AssetDatabase.LoadAssetAtPath<AudioClip>(DefaultTrackPath);
                music.MusicClips = new[] { new SoundPair { Name = "MainMenuMusic", Sound = track } };
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                report.AppendLine($"prefab: {missing} missing clips removed, default track {track.name}");
            }
            else report.AppendLine("prefab: clean");

            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void CleanScene(string path, StringBuilder report)
        {
            var wasOpen = EditorSceneManager.GetSceneByPath(path).isLoaded;
            var scene = wasOpen ? EditorSceneManager.GetSceneByPath(path) : EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            foreach (var music in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<MusicContainer>(true)))
            {
                var instance = PrefabUtility.GetOutermostPrefabInstanceRoot(music.gameObject);
                if (instance == null || PrefabUtility.GetCorrespondingObjectFromSource(instance) != prefab) continue;

                var size = music.MusicClips.Length;
                var mods = PrefabUtility.GetPropertyModifications(instance);
                var kept = mods.Where(m => !PastTheList(m, size)).ToArray();
                if (kept.Length != mods.Length)
                {
                    PrefabUtility.SetPropertyModifications(instance, kept);
                    EditorSceneManager.MarkSceneDirty(scene);
                }

                var tracks = string.Join(", ", music.MusicClips.Select(p => p.Sound == null ? "MISSING" : p.Sound.name));
                report.AppendLine($"{scene.name}: {mods.Length - kept.Length} stale overrides removed; plays {tracks}");
            }

            if (scene.isDirty) EditorSceneManager.SaveScene(scene);
            if (!wasOpen) EditorSceneManager.CloseScene(scene, true);
        }

        /// <summary>An override of a MusicClips entry the instance's list (of size) does not reach.</summary>
        public static bool PastTheList(PropertyModification m, int size)
        {
            var match = ClipEntry.Match(m.propertyPath);
            return match.Success && int.Parse(match.Groups[1].Value) >= size;
        }
    }
}
