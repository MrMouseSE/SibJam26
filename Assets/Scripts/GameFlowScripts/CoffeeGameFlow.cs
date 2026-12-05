using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts;
using GameStartupScripts;

namespace GameFlowScripts
{
    /// <summary>
    /// The single readable description of the game pass.
    /// All stages are run by the flow itself (direct calls to mechanics); GameStates is only a stage label
    /// (Stage records history and time in the stage).
    /// </summary>
    public class CoffeeGameFlow
    {
        private readonly GameContext _game;

        public readonly StageTracker Stages;

        public CoffeeGameFlow(GameContext game)
        {
            _game = game;
            Stages = new StageTracker(game.GameStateMechanic);
        }

        public async UniTask Run(CancellationToken ct)
        {
            await Stages.Stage(GameStates.StartGame, ct);
            await _game.StartGameMechanic.WaitStartPressed(ct);   // main menu, "New Game"
            _game.StartGameMechanic.EnterGame();
            // GameOver is unreachable for now (bug #2: level index overflows before IsGameComplete)
            while (true)
            {
                await Stages.Stage(GameStates.DrawElements, ct);
                _game.HandMechanic.ApplyPendingValues();   // rewards from the previous level
                await _game.DrawMechanic.Draw();           // deal the hand, wait for the appear animation

                await Stages.Stage(GameStates.SelectElements, ct);
                await SelectElements(ct);                  // until "Confirm" with at least one ingredient

                await Stages.Stage(GameStates.CompareRecipe, ct);
                _game.CompareRecipeMechanic.Match();

                await Stages.Stage(GameStates.StartBoil, ct);
                _game.StartBoilingMechanic.Begin();

                await Stages.Stage(GameStates.BoilingCoffee, ct);
                await _game.BoilingProcessMechanic.Boil(ct);   // until the button is pressed or the coffee overboils
                _game.CompleteBoilingMechanic.Complete();

                await Stages.Stage(GameStates.CalculateValue, ct);
                var score = _game.CalculateResultMechanic.Calculate();
                _game.InterfaceScoreMechanic.UpdateScore(score, _game.Animations.ScoreAnimationDuration);

                await Stages.Stage(GameStates.ApproveRecipe, ct);
                _game.ApproveRecipeMechanic.Consume();

                await Stages.Stage(GameStates.CoffeeShow, ct);
                await _game.ShowCoffeeMechanic.Show();                 // coffee card appears and hides

                await Stages.Stage(GameStates.CompareLevelComplete, ct);
                bool won = _game.LevelCompleteMechanic.IsCompleted();

                await Stages.Stage(GameStates.RewardElements, ct);
                if (won) _game.RewardElementsMechanic.Grant();

                await Stages.Stage(GameStates.ChangeLevel, ct);
                _game.LevelHandlerMechanic.Advance();

                await Stages.Stage(GameStates.UpdateLevelView, ct);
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
