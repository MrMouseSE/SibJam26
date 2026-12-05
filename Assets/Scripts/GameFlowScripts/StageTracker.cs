using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts;
using GameSystemsScripts.GameStateScripts;
using UnityEngine;

namespace GameFlowScripts
{
    /// <summary>
    /// Stage bookkeeping for CoffeeGameFlow: current stage, history, time in stage, the [Flow] log.
    /// Mirror = the stage is still run by an old System, which will move the game on.
    /// Stage = the stage is run by the flow itself, nothing else will move the game on.
    /// Throws if the game goes to a stage the flow script does not expect.
    /// </summary>
    public class StageTracker
    {
        private const int HistoryLength = 20;

        private readonly GameStateMechanic _gameState;
        private readonly Queue<GameStates> _pending = new Queue<GameStates>();
        private readonly Queue<string> _history = new Queue<string>();
        private UniTaskCompletionSource _signal = new UniTaskCompletionSource();
        private bool _hasStage;
        private bool _currentDrivenByFlow;

        public GameStates CurrentStage { get; private set; }
        public float StageStartTime { get; private set; }
        public IReadOnlyCollection<string> History => _history;

        public StageTracker(GameStateMechanic gameState)
        {
            _gameState = gameState;
            _gameState.StateChanged += OnStateChanged;
        }

        /// <summary>The stage is still run by an old System, which will move the game on.</summary>
        public UniTask Mirror(GameStates stage, CancellationToken ct)
        {
            return Enter(stage, false, ct);
        }

        /// <summary>The stage is run by the flow itself; nothing else will move the game on.</summary>
        public UniTask Stage(GameStates stage, CancellationToken ct)
        {
            return Enter(stage, true, ct);
        }

        private async UniTask Enter(GameStates stage, bool drivenByFlow, CancellationToken ct)
        {
            if (_currentDrivenByFlow)
            {
                _gameState.ChangeState(stage); // synchronously enqueues through StateChanged
            }

            while (_pending.Count == 0)
            {
                await _signal.Task.AttachExternalCancellation(ct);
            }

            var actual = _pending.Dequeue();
            if (actual != stage)
            {
                throw new InvalidOperationException($"CoffeeGameFlow expected {stage}, but the game went to {actual}");
            }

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
            _currentDrivenByFlow = drivenByFlow;
        }

        private void OnStateChanged(GameStates state)
        {
            if (state == GameStates.AwaitAnimation) return;

            _pending.Enqueue(state);
            var signal = _signal;
            _signal = new UniTaskCompletionSource();
            signal.TrySetResult();
        }
    }
}
