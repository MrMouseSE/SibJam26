using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts;
using GameStartupScripts;

namespace GameFlowScripts
{
    /// <summary>
    /// The single readable description of the game pass.
    /// Stage = the stage is run by the flow itself (direct call to a mechanic).
    /// Mirror = the stage is still run by an old System; the flow waits for it to enter the state and
    /// throws if reality differs from this script. The migration replaces Mirror lines one by one.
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
            await Stages.Mirror(GameStates.StartGame, ct);        // menu, waits for "New Game" — StartGameSystem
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

                await Stages.Mirror(GameStates.CoffeeShow, ct);       // show the coffee — ShowCoffeeSystem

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
