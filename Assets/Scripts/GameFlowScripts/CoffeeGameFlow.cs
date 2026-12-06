using System.Threading;
using Cysharp.Threading.Tasks;
using GameScripts;
using GameStartupScripts;

namespace GameFlowScripts
{
    /// <summary>
    /// The single readable description of the game pass: run, weeks, shifts, customers and stations.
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
            var run = _game.RunMechanic;
            while (!run.IsRunComplete)
            {
                Stages.Stage(GameStates.StartWeek);
                run.StartWeek();                                   // saves the run, new week seed, new cafe state
                _game.CounterViewMechanic.ShowPlace(run.Run.PlaceIndex);
                bool boughtOut = false;
                while (!boughtOut && !run.IsWeekOver)
                {
                    Stages.Stage(GameStates.Shift);
                    await Shift(ct);
                    // TODO: evening (shop, day report)
                    Stages.Stage(GameStates.EndOfDay);
                    boughtOut = run.EndDay();                      // buyout is checked at the end of the day
                }
                if (boughtOut)
                {
                    Stages.Stage(GameStates.NextPlace);
                }
                else
                {
                    Stages.Stage(GameStates.RetryWeek);
                    run.RollbackWeek();                            // the failed week is undone and replayed with a new seed
                }
            }
            Stages.Stage(GameStates.Victory);
            run.CompleteRun();                                     // the run is over, its save is removed
            // TODO: victory screen
        }

        /// <summary>One shift: customers are served until the ticks run out (the current drink is finished).</summary>
        private async UniTask Shift(CancellationToken ct)
        {
            _game.ActionClock.StartShift(_game.Run.TicksPerShift);
            ShowHud();
            while (!_game.ActionClock.IsShiftOver)
            {
                await ServeCustomer(ct);
            }
        }

        private void ShowHud() =>
            _game.CounterViewMechanic.ShowHud(_game.RunMechanic.Run, _game.RunMechanic.Place, _game.ActionClock.Day);

        /// <summary>Order, then the player's actions at the counter until the drink is served; every action costs ticks.</summary>
        private async UniTask ServeCustomer(CancellationToken ct)
        {
            Stages.Stage(GameStates.TakeOrder);
            _game.CounterViewMechanic.ShowWaitingCustomer();
            var drink = await _game.OrderStation.TakeOrder(ct);
            _game.ActionClock.Spend(1);
            _game.CounterViewMechanic.ShowDrink(drink);
            ShowHud();

            Stages.Stage(GameStates.Prepare);
            while (!drink.IsServed)
            {
                var station = await _game.Counter.NextAction(drink, ct);   // the player clicks a tool
                var result = await station.Use(drink, ct);                   // the mini-game (a stub for now)
                _game.ActionClock.Spend(result.Ticks);
                drink.Apply(station.Id, result);
                _game.CounterViewMechanic.ShowDrink(drink);
                ShowHud();
            }

            Stages.Stage(GameStates.Serve);
            _game.RunMechanic.AddToWallet(drink.Receipt.Total);
            _game.CounterViewMechanic.ShowReceipt(drink.Receipt);
            ShowHud();
            _game.ActionClock.Day.CustomersServed++;
        }
    }
}
