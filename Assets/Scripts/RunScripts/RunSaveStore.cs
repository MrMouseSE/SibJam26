using System.IO;
using UnityEngine;

namespace RunScripts
{
    /// <summary>Run save in a JSON file.</summary>
    public class RunSaveStore
    {
        public readonly string FilePath;

        public RunSaveStore(string filePath)
        {
            FilePath = filePath;
        }

        public static string DefaultPath => Path.Combine(Application.persistentDataPath, "run.json");

        public void Save(RunState state) => File.WriteAllText(FilePath, JsonUtility.ToJson(state, true));

        /// <summary>False only when there is no save; a broken file throws.</summary>
        public bool TryLoad(out RunState state)
        {
            if (!File.Exists(FilePath))
            {
                state = null;
                return false;
            }

            state = JsonUtility.FromJson<RunState>(File.ReadAllText(FilePath));
            return true;
        }

        public void Delete() => File.Delete(FilePath);
    }
}
