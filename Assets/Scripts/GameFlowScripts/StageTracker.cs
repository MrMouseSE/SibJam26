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

        /// <summary>Diagnostic lines of the current stage (station, what it waits for, stock, last refusal).</summary>
        public readonly FlowNotes Notes;

        public StageTracker(FlowNotes notes)
        {
            Notes = notes;
        }

        public StageTracker() : this(new FlowNotes(m => Debug.Log(m)))
        {
        }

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

            Notes.Clear(); // a new stage: nothing of the previous one stays
            _hasStage = true;
            CurrentStage = stage;
            StageStartTime = now;
        }

        /// <summary>Crash report context: current stage, time in it and recent stages.</summary>
        public string Describe()
        {
            var notes = string.Join("; ", Notes.Lines());
            return $"Stage: {CurrentStage} ({Time.realtimeSinceStartup - StageStartTime:F1}s)" +
                   (notes.Length == 0 ? "" : $" [{notes}]") + $". Recent stages: {string.Join("; ", _history)}";
        }
    }
}
