using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameStartupScripts
{
    /// <summary>
    /// Fail-fast: the first exception anywhere stops the game. This is the only place that catches
    /// exceptions, and it never lets the game continue.
    /// </summary>
    public static class GameCrashHandler
    {
        /// <summary>Extra context for the crash report (current state, transition history).</summary>
        public static Func<string> ContextProvider;

        /// <summary>What "stop the game" means. Editor: pause play mode. Build: quit.</summary>
        public static Action Halt = DefaultHalt;

        public static bool HasCrashed { get; private set; }

        private static bool _isInstalled;

        public static void Install()
        {
            if (_isInstalled) return;
            _isInstalled = true;
            HasCrashed = false;
            UniTaskScheduler.UnobservedTaskException += Crash;
            Application.logMessageReceived += OnLogMessageReceived;
        }

        public static void Uninstall()
        {
            if (!_isInstalled) return;
            _isInstalled = false;
            UniTaskScheduler.UnobservedTaskException -= Crash;
            Application.logMessageReceived -= OnLogMessageReceived;
        }

        public static void Crash(Exception exception)
        {
            if (exception is OperationCanceledException) return;
            if (HasCrashed) return;
            HasCrashed = true;

            Debug.LogError($"[CRASH] Game stopped on exception. {ContextProvider?.Invoke()}");
            Debug.LogException(exception);
            Halt();
        }

        // Exceptions Unity caught itself (MonoBehaviour callbacks, Addressables callbacks, etc.).
        private static void OnLogMessageReceived(string condition, string stackTrace, LogType type)
        {
            if (type != LogType.Exception) return;
            if (HasCrashed) return;
            HasCrashed = true;

            // Unity drops logs written from inside logMessageReceived, so the report goes out a tick later.
            var report = $"[CRASH] Game stopped on exception: {condition}. {ContextProvider?.Invoke()}";
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall += () => Debug.LogError(report);
#else
            Debug.LogError(report);
#endif
            Halt();
        }

        private static void DefaultHalt()
        {
#if UNITY_EDITOR
            Debug.Break();
#else
            Application.Quit(1);
#endif
        }
    }
}
