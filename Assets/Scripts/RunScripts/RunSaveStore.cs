using System;
using System.IO;
using UnityEngine;

namespace RunScripts
{
    /// <summary>
    /// Run save in a JSON file. A save is written to a temporary file next to the main one, read back, then it replaces
    /// the main file; the replaced one stays as the last good copy (.bak). Reading checks the file (parse, then the
    /// run's own invariants) and falls back to the copy; a bad main file is kept aside (.broken) for diagnostics.
    /// The save is external data: parse errors are handled here, at the store's boundary, and nowhere else.
    /// </summary>
    public class RunSaveStore
    {
        public readonly string FilePath;

        public RunSaveStore(string filePath)
        {
            FilePath = filePath;
        }

        public static string DefaultPath => Path.Combine(Application.persistentDataPath, "run.json");

        /// <summary>The last good copy: the main file before the latest save.</summary>
        public string BackupPath => FilePath + ".bak";

        /// <summary>A main file that did not load is moved here, never deleted silently.</summary>
        public string BrokenPath => FilePath + ".broken";

        private string TempPath => FilePath + ".tmp";

        /// <summary>
        /// What the last TryLoad had to do about a bad main file (restored from the copy or a new run), for the player;
        /// null when the main file loaded or there was none.
        /// </summary>
        public string LastLoadNote { get; private set; }

        public void Save(RunState state)
        {
            var json = JsonUtility.ToJson(state, true);
            File.WriteAllText(TempPath, json);                   // written and closed
            if (File.ReadAllText(TempPath) != json) throw new IOException($"The save did not read back: {TempPath}");
            // the old main file becomes the copy; the first save (or after a broken file was moved aside) is a plain move
            Retry(() =>
            {
                if (File.Exists(FilePath)) File.Replace(TempPath, FilePath, BackupPath);
                else File.Move(TempPath, FilePath);
            }, SwapAttempts, attempt => System.Threading.Thread.Sleep(SwapWaitMs * attempt));
        }

        /// <summary>
        /// The swap of the files is retried this many times: Windows refuses it for a moment while another process (an
        /// antivirus, the search indexer) holds the file — 80 of 3000 rapid saves on the owner's machine (audit
        /// 2026-12-15, the editor run of the tests). Then the error goes on to the crash handler.
        /// </summary>
        public const int SwapAttempts = 8;

        private const int SwapWaitMs = 25;

        /// <summary>
        /// Runs op; a file error (IOException, UnauthorizedAccessException — a file held by another process) is retried
        /// after wait(attempt) up to attempts times in all, then rethrown. Any other exception goes on at once.
        /// </summary>
        public static void Retry(Action op, int attempts, Action<int> wait)
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    op();
                    return;
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException && attempt < attempts)
                {
                    wait(attempt); // the last attempt's error is not caught: it reaches the crash handler
                }
            }
        }

        /// <summary>False only when there is no usable save (see the overload).</summary>
        public bool TryLoad(out RunState state) => TryLoad(null, out state);

        /// <summary>
        /// The main file, else the last good copy. problem names what is wrong with a parsed run (null: fine), e.g.
        /// RunMechanic.SaveProblem. A main file that fails is moved to BrokenPath and LastLoadNote says so. False when
        /// nothing usable is left: the caller starts a new run.
        /// </summary>
        public bool TryLoad(Func<RunState, string> problem, out RunState state)
        {
            LastLoadNote = null;
            if (!File.Exists(FilePath) && !File.Exists(BackupPath))
            {
                state = null;
                return false;
            }

            if (TryRead(FilePath, problem, out state, out var mainError)) return true;

            var hadMain = File.Exists(FilePath);
            if (hadMain) File.Copy(FilePath, BrokenPath, true);  // kept for diagnostics before anything else
            if (hadMain) File.Delete(FilePath);                  // the next save starts a fresh main file, the copy stays

            if (TryRead(BackupPath, problem, out state, out var backupError))
            {
                LastLoadNote = hadMain
                    ? $"Сохранение не читается ({mainError}). Загружена последняя исправная копия; файл сохранён как {Path.GetFileName(BrokenPath)}."
                    : null;
                return true;
            }

            LastLoadNote = hadMain
                ? $"Сохранение не читается ({mainError}), исправной копии нет ({backupError}). Начинается новый забег; " +
                  $"файл сохранён как {Path.GetFileName(BrokenPath)}."
                : $"Резервная копия сохранения не читается ({backupError}). Начинается новый забег.";
            return false;
        }

        /// <summary>The run is over: the main file and the copy go, so the copy never brings a finished run back.</summary>
        public void Delete()
        {
            if (File.Exists(BackupPath)) File.Delete(BackupPath);
            if (File.Exists(TempPath)) File.Delete(TempPath);
            if (File.Exists(FilePath)) File.Delete(FilePath);
        }

        private static bool TryRead(string path, Func<RunState, string> problem, out RunState state, out string error)
        {
            state = null;
            if (!File.Exists(path))
            {
                error = "нет файла";
                return false;
            }

            var text = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(text))
            {
                error = "пустой файл";
                return false;
            }

            try
            {
                state = JsonUtility.FromJson<RunState>(text);
            }
            catch (ArgumentException e)                         // JsonUtility: a broken or cut file
            {
                error = e.Message;
                return false;
            }

            error = state == null ? "не забег" : problem?.Invoke(state);
            if (error == null) return true;
            state = null;
            return false;
        }
    }
}
