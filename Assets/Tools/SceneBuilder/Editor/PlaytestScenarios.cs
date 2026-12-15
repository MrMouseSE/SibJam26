using RunScripts;
using UnityEditor;

namespace SceneBuilder
{
    /// <summary>
    /// Playtest scenarios switched in the data (plan task 16): the tutorial shift — the first shift of a new run starts with
    /// the lesson guests (RunDescription.Tutorial). A new run is needed to see it: delete the save or finish the run.
    /// </summary>
    public static class PlaytestScenarios
    {
        private const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
        private const string TutorialMenu = "SibJam26/Playtest/Tutorial Shift";

        [MenuItem(TutorialMenu)]
        public static void ToggleTutorial()
        {
            var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
            Undo.RecordObject(run, "Tutorial Shift");
            run.Tutorial.Enabled = !run.Tutorial.Enabled;
            EditorUtility.SetDirty(run);
            AssetDatabase.SaveAssets();
        }

        [MenuItem(TutorialMenu, true)]
        private static bool TutorialChecked()
        {
            var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
            Menu.SetChecked(TutorialMenu, run.Tutorial.Enabled);
            return true;
        }
    }
}
