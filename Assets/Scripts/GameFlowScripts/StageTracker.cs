using System.Collections.Generic;
using GameScripts;
using UnityEngine;

namespace GameFlowScripts
{
    /// <summary>
    /// Plain stage label for CoffeeGameFlow: current stage, history, time in stage, the [Flow] log.
    /// Source of truth for the future State Machine Debugger.
    /// </summary>
    public class StageTracker
    {
        private const int HistoryLength = 20;

        private readonly Queue<string> _history = new Queue<string>();
        private bool _hasStage;

        public GameStates CurrentStage { get; private set; }
        public float StageStartTime { get; private set; }
        public IReadOnlyCollection<string> History => _history;

        public void Stage(GameStates stage)
        {
            var now = Time.realtimeSinceStartup;
            if (_hasStage)
            {
                var seconds = now - StageStartTime;
                _history.Enqueue($"{CurrentStage} {seconds:F2}s");
                if (_history.Count > HistoryLength) _history.Dequeue();
                Debug.Log($"[Flow] {stage} (previous {CurrentStage} took {seconds:F2}s)");
            }
            else
            {
                Debug.Log($"[Flow] {stage}");
            }

            _hasStage = true;
            CurrentStage = stage;
            StageStartTime = now;
        }

        /// <summary>Crash report context: current stage, time in it and recent stages.</summary>
        public string Describe()
        {
            return $"Stage: {CurrentStage} ({Time.realtimeSinceStartup - StageStartTime:F1}s). Recent stages: {string.Join("; ", _history)}";
        }
    }
}
