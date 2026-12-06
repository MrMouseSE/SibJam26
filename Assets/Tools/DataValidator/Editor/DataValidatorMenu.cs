using System.Collections.Generic;
using System.Text;
using RunScripts;
using UnityEditor;
using UnityEngine;

namespace DataValidator
{
    public static class DataValidatorMenu
    {
        internal static List<(string Message, Object Asset)> CollectErrors()
        {
            var all = new List<(string, Object)>();
            foreach (var guid in AssetDatabase.FindAssets("t:RunDescription"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<RunDescription>(AssetDatabase.GUIDToAssetPath(guid));
                foreach (var e in RunDataValidator.Validate(asset)) all.Add((e, asset));
            }

            return all;
        }

        [MenuItem("SibJam26/Validate Data")]
        public static void ValidateMenu()
        {
            var errors = CollectErrors();
            foreach (var (message, asset) in errors) Debug.LogError(message, asset);
            if (errors.Count == 0) Debug.Log("Data OK");
        }

        /// <summary>Summary for CLI script eval.</summary>
        public static string ValidateAll()
        {
            var errors = CollectErrors();
            if (errors.Count == 0) return "Data OK";
            var sb = new StringBuilder($"{errors.Count} data errors:");
            foreach (var (message, _) in errors) sb.Append("\n- ").Append(message);
            return sb.ToString();
        }
    }

    /// <summary>Blocks entering play mode while the data has errors.</summary>
    [InitializeOnLoad]
    internal static class PlayModeDataGate
    {
        static PlayModeDataGate()
        {
            EditorApplication.playModeStateChanged += OnChanged;
        }

        private static void OnChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;
            var errors = DataValidatorMenu.CollectErrors();
            if (errors.Count == 0) return;
            foreach (var (message, asset) in errors) Debug.LogError(message, asset);
            EditorApplication.isPlaying = false;
            Debug.LogError("Play mode blocked: data errors (SibJam26/Validate Data)");
        }
    }
}
