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
    /// The single readable description of the game pass. In mirror mode every Stage waits for the old
    /// systems to move the game into that state and throws if reality differs from this script.
    /// The next migration step replaces each Stage line with a direct call to the mechanic and
    /// deletes its System.
    /// </summary>
    public class CoffeeGameFlow
    {
        private const int HistoryLength = 20;

        private readonly Queue<GameStates> _pending = new Queue<GameStates>();
        private readonly Queue<string> _history = new Queue<string>();
        private UniTaskCompletionSource _signal = new UniTaskCompletionSource();
        private bool _hasStage;

        public GameStates CurrentStage { get; private set; }
        public float StageStartTime { get; private set; }
        public IReadOnlyCollection<string> History => _history;

        public CoffeeGameFlow(GameStateMechanic gameState)
        {
            gameState.StateChanged += OnStateChanged;
        }

        public async UniTask Run(CancellationToken ct)
        {
            await Stage(GameStates.StartGame, ct);       // menu, waits for "New Game" — StartGameSystem
            // GameOver is unreachable for now (bug #2: level index overflows before IsGameComplete)
            while (true)
            {
                await Stage(GameStates.DrawElements, ct);          // draw hand — ElementsDrawSystem
                await Stage(GameStates.SelectElements, ct);        // player picks elements — CompleteSelectionSystem
                await Stage(GameStates.CompareRecipe, ct);         // match recipe — CompareRecipeSystem
                await Stage(GameStates.StartBoil, ct);             // boil intro — StartBoilingSystem
                await Stage(GameStates.BoilingCoffee, ct);         // boil minigame — BoilingProcessSystem + CompleteBoilingSystem
                await Stage(GameStates.CalculateValue, ct);        // score — CalculateResultSystem
                await Stage(GameStates.ApproveRecipe, ct);         // consume elements — ApproveRecipeSystem
                await Stage(GameStates.CoffeeShow, ct);            // show the coffee — ShowCoffeeSystem
                await Stage(GameStates.CompareLevelComplete, ct);  // level goal check — LevelCompleteSystem
                await Stage(GameStates.RewardElements, ct);        // reward — RewardElementsSystem
                await Stage(GameStates.ChangeLevel, ct);           // advance level — LevelHandlerSystem
                await Stage(GameStates.UpdateLevelView, ct);       // level view — LevelViewSystem
            }
        }

        private async UniTask Stage(GameStates expected, CancellationToken ct)
        {
            while (_pending.Count == 0)
            {
                await _signal.Task.AttachExternalCancellation(ct);
            }

            var actual = _pending.Dequeue();
            if (actual != expected)
            {
                throw new InvalidOperationException($"CoffeeGameFlow expected {expected}, but the game went to {actual}");
            }

            var now = Time.realtimeSinceStartup;
            if (_hasStage)
            {
                var seconds = now - StageStartTime;
                _history.Enqueue($"{CurrentStage} {seconds:F2}s");
                if (_history.Count > HistoryLength) _history.Dequeue();
                Debug.Log($"[Flow] {expected} (previous {CurrentStage} took {seconds:F2}s)");
            }
            else
            {
                Debug.Log($"[Flow] {expected}");
            }

            _hasStage = true;
            CurrentStage = expected;
            StageStartTime = now;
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
