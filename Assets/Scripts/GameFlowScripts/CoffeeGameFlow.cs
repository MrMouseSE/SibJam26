using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts;
using GameStartupScripts;

namespace GameFlowScripts
{
    /// <summary>
    /// The single readable description of the game pass.
    /// All stages are run by the flow itself (direct calls to mechanics); GameStates is only a stage label
    /// (Stage records history and time in the stage, for the crash report and the future State Machine Debugger).
    /// </summary>
    public class CoffeeGameFlow
    {
        private readonly GameContext _game;

        public readonly StageTracker Stages = new StageTracker();

        public CoffeeGameFlow(GameContext game)
        {
            _game = game;
        }

        public async UniTask Run(CancellationToken ct)
        {
            Stages.Stage(GameStates.StartGame);
            await _game.StartGameMechanic.WaitStartPressed(ct);   // main menu, "New Game"
            _game.StartGameMechanic.EnterGame();
            while (true)
            {
                Stages.Stage(GameStates.DrawElements);
                _game.HandMechanic.ApplyPendingValues();   // rewards from the previous level
                await _game.DrawMechanic.Draw();           // deal the hand, wait for the appear animation

                Stages.Stage(GameStates.SelectElements);
                await SelectElements(ct);                  // until "Confirm" with at least one ingredient

                Stages.Stage(GameStates.CompareRecipe);
                _game.CompareRecipeMechanic.Match();

                Stages.Stage(GameStates.StartBoil);
                _game.StartBoilingMechanic.Begin();

                Stages.Stage(GameStates.BoilingCoffee);
                await _game.BoilingProcessMechanic.Boil(ct);   // until the button is pressed or the coffee overboils
                _game.CompleteBoilingMechanic.Complete();

                Stages.Stage(GameStates.CalculateValue);
                var score = _game.CalculateResultMechanic.Calculate();
                _game.InterfaceScoreMechanic.UpdateScore(score, _game.Animations.ScoreAnimationDuration);

                Stages.Stage(GameStates.ApproveRecipe);
                _game.ApproveRecipeMechanic.Consume();

                Stages.Stage(GameStates.CoffeeShow);
                await _game.ShowCoffeeMechanic.Show();                 // coffee card appears and hides

                Stages.Stage(GameStates.CompareLevelComplete);
                bool won = _game.LevelCompleteMechanic.IsCompleted();

                Stages.Stage(GameStates.RewardElements);
                if (won) _game.RewardElementsMechanic.Grant();

                Stages.Stage(GameStates.ChangeLevel);
                _game.LevelHandlerMechanic.Advance();
                if (_game.GameComplete.IsGameComplete)
                {
                    Stages.Stage(GameStates.GameOver);
                    // TODO: GAME COMPLETE HERE (restart or something) — there is no game-over screen yet
                    return;
                }

                Stages.Stage(GameStates.UpdateLevelView);
                _game.LevelViewMechanic.Show();
            }
        }

        /// <summary>Per-frame ingredient selection, same order as the old systems: redraw, click, confirm, fill recipe.</summary>
        private async UniTask SelectElements(CancellationToken ct)
        {
            _game.SelectionButtonsMechanic.ShowButtons();
            while (true)
            {
                await _game.Clock.NextFrame(ct);
                _game.RedrawMechanic.Tick();
                _game.ElementSelectionMechanic.Tick();
                if (_game.CompleteSelectionMechanic.TryConfirm()) break;   // the old FillRecipe did not run on the confirm frame
                _game.FillRecipeMechanic.Tick();
            }
            await _game.CompleteSelectionMechanic.Complete();
        }
    }
}
