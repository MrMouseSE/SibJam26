using System.Threading;
using Cysharp.Threading.Tasks;
using EquipmentScripts;
using GameScripts;
using RunScripts;
using GameStartupScripts;
using MapScripts;
using QueueScripts;
using RegularsScripts;
using RunScreenScripts;
using ShopScripts;
using StationScripts;
using StationScripts.PantryScripts;
using TutorialScripts;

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

        public readonly StageTracker Stages;

        public CoffeeGameFlow(GameContext game)
        {
            _game = game;
            Stages = new StageTracker(game.Notes);
        }

        public async UniTask Run(CancellationToken ct)
        {
            while (true)                                           // a won run returns to the menu
            {
                Stages.Stage(GameStates.StartGame);
                await _game.StartGameMechanic.WaitStartPressed(ct);   // main menu, "New Game"
                _game.StartGameMechanic.EnterGame();
                await PlayRun(ct);
                _game.StartGameMechanic.ReturnToMenu();
                _game.RunMechanic.LoadOrNew();                     // the save is removed: a new run
            }
        }

        /// <summary>A path through the city map, a week per cafe: buyout → the next cafe picked on the map, a failed week → replayed.</summary>
        private async UniTask PlayRun(CancellationToken ct)
        {
            var run = _game.RunMechanic;
            if (run.LoadNote != null)                              // the save was bad: restored from its copy or a new run
            {
                await ShowRunScreen(RunScreenMechanic.SaveNote(run.LoadNote), ct);
                run.ClearLoadNote();
            }

            while (!run.IsRunComplete)
            {
                if (run.IsChoosingNextPlace)                       // after a buyout (saved), also when the game reopens
                {
                    Stages.Stage(GameStates.ChooseNextPlace);
                    _game.CounterViewMechanic.ShowPlace(run.Run.PlaceIndex);   // the bought-out cafe behind the map
                    await ChooseNextPlace(ct);
                }

                Stages.Stage(GameStates.StartWeek);
                run.StartWeek();                                   // saves the run, new week seed, new cafe state
                _game.CounterViewMechanic.ShowPlace(run.Run.PlaceIndex);
                _game.PantryViewMechanic.ShowStock(run.Place.Stock);   // the start stock of the week
                bool boughtOut = false;
                DayReport report = default;                        // the week has at least one day
                while (!boughtOut && !run.IsWeekOver)
                {
                    Stages.Stage(GameStates.Shift);
                    var walletBefore = run.Place.Wallet;
                    await Shift(ct);
                    var day = _game.ActionClock.Day;
                    report = new DayReport(day.CustomersServed, day.Satisfied, day.WaterServed, day.GuestsLeft,
                        run.Place.Wallet - walletBefore, day.Refused);
                    Stages.Stage(GameStates.EndOfDay);
                    boughtOut = run.EndDay();                      // buyout is checked at the end of the day
                    if (ShopMechanic.IsOpenTonight(boughtOut, run.IsWeekOver))
                    {
                        Stages.Stage(GameStates.Evening);
                        await Evening(report, ct);                 // the shop spends the buyout wallet on stock
                    }
                }
                if (boughtOut)
                {
                    Stages.Stage(GameStates.NextPlace);
                    if (!run.IsRunComplete)                        // the last buyout is the victory screen
                        await ShowRunScreen(RunScreenMechanic.BoughtOut(_game.Run, run.Run, run.Place, report), ct);
                }                                                  // the map opens at the top of the loop
                else
                {
                    Stages.Stage(GameStates.RetryWeek);
                    await ShowRunScreen(RunScreenMechanic.Retry(_game.Run, run.Place, report), ct);
                    run.RollbackWeek();                            // the failed week is undone and replayed with a new seed
                }
            }
            Stages.Stage(GameStates.Victory);
            run.CompleteRun();                                     // the run is over, its save is removed
            await ShowRunScreen(RunScreenMechanic.Victory(_game.Run, run.Run), ct);
        }

        /// <summary>A screen between the weeks: shown until its button is pressed.</summary>
        private async UniTask ShowRunScreen(RunScreen screen, CancellationToken ct)
        {
            _game.RunScreenViewMechanic.Show(screen);
            await _game.RunScreenInput.Confirm(screen, ct);
            _game.RunScreenViewMechanic.Hide();
        }

        /// <summary>The city map until a cafe the current one leads to is clicked; the week there starts next.</summary>
        private async UniTask ChooseNextPlace(CancellationToken ct)
        {
            var run = _game.RunMechanic;
            _game.MapViewMechanic.Show(run.Run);
            var node = await _game.MapInput.Choose(run.Run, ct);
            run.Choose(node);
            _game.MapViewMechanic.Hide();
        }

        /// <summary>The evening shop: tonight's lots from the week random; the player buys until "open the next shift".</summary>
        private async UniTask Evening(DayReport report, CancellationToken ct)
        {
            var place = _game.RunMechanic.Place;
            var state = _game.RunMechanic.Run;
            var offer = ShopMechanic.Offer(_game.Run.Shop, _game.Run.Equipment, place.Difficulty, place.Random,
                ShopMechanic.OnSale(_game.Run, state));
            _game.ShopViewMechanic.Open(offer, report, state, place);
            while (true)
            {
                var choice = await _game.ShopInput.NextChoice(offer, state, place, ct);
                if (choice == ShopMechanic.Close) break;
                ShopMechanic.Buy(_game.Run, state, place, offer, choice);   // ingredients to the stock, cards to the run
                _game.ShopViewMechanic.Show(offer, state, place);
                _game.PantryViewMechanic.ShowStock(place.Stock);
            }

            _game.ShopViewMechanic.Close();
        }

        /// <summary>One shift: guests are served until the ticks run out (the current drink is finished).</summary>
        private async UniTask Shift(CancellationToken ct)
        {
            var run = _game.RunMechanic;
            _game.ActionClock.StartShift(_game.Run.TicksPerShift);
            _game.Queue.OpenShift(_game.ActionClock.Day, run.Place);
            _game.CounterViewMechanic.ShowQueue(_game.ActionClock.Day.Queue);
            ShowHud();
            while (!_game.ActionClock.IsShiftOver)
            {
                if (_game.ActionClock.Day.Queue.Count == 0)
                {
                    await IdleTick(ct);                            // nobody in line: time passes by itself
                    continue;
                }

                await ServeGuest(ct);
            }

            _game.Queue.Close(_game.ActionClock.Day);                   // closing time: the rest of the line goes home
            _game.CounterViewMechanic.ShowQueue(_game.ActionClock.Day.Queue);
            ShowHud();
        }

        /// <summary>
        /// Time passes: the line waits, guests leave and arrive, hype moves (QueueMechanic.PassTick, after closing time
        /// nothing moves); then the view is refreshed.
        /// </summary>
        private void PassTicks(int ticks)
        {
            var day = _game.ActionClock.Day;
            for (var i = 0; i < ticks; i++) _game.Queue.PassTick(_game.ActionClock, _game.RunMechanic.Place, out _);

            _game.CounterViewMechanic.ShowQueue(day.Queue);
            ShowHud();
        }

        /// <summary>One tick with an empty line, spread over real time (IdleTickSeconds; 0 is one frame).</summary>
        private async UniTask IdleTick(CancellationToken ct)
        {
            PassTicks(1);
            var waited = 0f;
            do
            {
                waited += await _game.Clock.NextFrame(ct);
            } while (waited < _game.IdleTickSeconds);
        }

        private void ShowHud()
        {
            var run = _game.RunMechanic;
            _game.CounterViewMechanic.ShowHud(run.Run, run.Place, _game.ActionClock.Day,
                _game.Hype.Band(run.Place.Hype));
        }

        /// <summary>Diagnostics: what the order still needs from the stock (written once per change).</summary>
        private void NoteStock(DrinkInProgress drink) =>
            _game.Notes.Set(FlowNote.Stock, PantryMechanic.StockLine(_game.RunMechanic.Place.Stock, drink, _game.Run.AddToCup));

        /// <summary>Choose a guest, then the player's actions at the counter until the drink is served; every action costs ticks.</summary>
        private async UniTask ServeGuest(CancellationToken ct)
        {
            var run = _game.RunMechanic;
            var day = _game.ActionClock.Day;

            Stages.Stage(GameStates.TakeOrder);
            _game.CounterViewMechanic.ShowChooseGuest();
            var guest = await _game.OrderStation.ChooseGuest(day.Queue, ct);   // the player clicks a guest in the line
            _game.Queue.TakeToCounter(day, guest);                              // the guest is frozen at the counter
            var drink = new DrinkInProgress(guest.Order, guest.Additive, guest.Milk);
            _game.EspressoToolsMechanic.ResetForDrink(guest.Order); // every drink starts with the tools in place
            _game.CounterViewMechanic.ShowGuestAtCounter(guest);
            PassTicks(1);
            _game.CounterViewMechanic.ShowDrink(drink, guest, run.Place.Stock);
            _game.PantryViewMechanic.ShowDrink(drink);

            Stages.Stage(GameStates.Prepare);
            NoteStock(drink);
            while (!drink.IsFinished)
            {
                var station = await _game.Counter.NextAction(drink, ct);   // the player clicks a tool, drops an item, throws one away or refuses
                _game.Notes.Set(FlowNote.Station, StationTitles.Title(station.Id));
                var result = await station.Use(drink, ct);                   // the mini-game; coffee and milk spend the stock
                _game.Notes.Set(FlowNote.Station, null);
                _game.DragMechanic.Expect(null);                             // the step is over: it waits for nothing
                EquipmentMechanic.AddTo(result, _game.Run.Equipment, run.Place, station.Id); // the cafe's equipment adds to its step
                PassTicks(result.Ticks);
                drink.Apply(station.Id, result);                             // water instead: the cup is poured out; the bin undoes steps
                _game.CounterViewMechanic.ShowDrink(drink, guest, run.Place.Stock);
                _game.PantryViewMechanic.ShowDrink(drink);
                _game.PantryViewMechanic.ShowStock(run.Place.Stock);
                NoteStock(drink);
            }

            if (drink.IsRefused)
            {
                Stages.Stage(GameStates.Refused);
                _game.Serving.Refuse(run.Place);                                 // no money, the hype drops
                day.Refused++;
                _game.CounterViewMechanic.ShowRefused(drink);
                ShowHud();
                if (guest.Lesson != null) await LessonGoal(guest, drink, ct);
                _game.Queue.LeaveCounter(day);
                return;
            }

            Stages.Stage(GameStates.Serve);
            var satisfied = _game.Serving.Settle(guest, drink, run.Place);   // perks, tip, hype multiplier, hype change; water never satisfies
            var card = RegularsMechanic.Stamp(_game.Run, guest, drink, satisfied); // a regular's order from the card: a stamp
            if (satisfied) day.Satisfied++;
            if (!drink.IsAsOrdered) day.WaterServed++;
            if (guest.Lesson != null) // the lesson's request, apart from the taste
                drink.Receipt.Lines.Add(ReceiptLine.Add(TutorialMechanic.Goal(guest.Lesson, drink, _game.Run.Pantry).Line, 0f));
            run.AddToWallet(drink.Receipt.Total);
            _game.CounterViewMechanic.ShowReceipt(drink.Receipt, satisfied);
            ShowHud();
            day.CustomersServed++;

            if (card == CardEvent.Full) await CardFull(guest.Card, ct);
            else if (satisfied && RegularsMechanic.CanGiveCard(run.Run, guest)) await OfferCard(guest, ct);
            if (RegularsMechanic.CanInvite(_game.Run, run.Run, day, guest, satisfied)) await Invite(guest, ct);
            if (guest.Lesson != null) await LessonGoal(guest, drink, ct);
            _game.Queue.LeaveCounter(day);
        }

        /// <summary>The tutorial: a lesson whose goal was missed may be tried again (the player chooses), else the next one.</summary>
        private async UniTask LessonGoal(Guest guest, DrinkInProgress drink, CancellationToken ct)
        {
            var tutorial = _game.Run.Tutorial;
            var day = _game.ActionClock.Day;
            var goal = TutorialMechanic.Goal(guest.Lesson, drink, _game.Run.Pantry);
            if (goal.Done || !TutorialMechanic.CanRepeat(tutorial, day)) return;
            Stages.Stage(GameStates.Lesson);
            _game.CardViewMechanic.AskRepeat(goal.Line);
            var repeat = await _game.CardInput.Answer(CardQuestion.RepeatLesson, ct);
            _game.CardViewMechanic.Close();
            if (repeat) TutorialMechanic.Repeat(tutorial, day, guest.Lesson, _game.Run.Pantry, _game.RunMechanic.Place.Stock);
        }

        /// <summary>A satisfied regular and invitations left this shift: the player may invite them for tomorrow (costs ticks).</summary>
        private async UniTask Invite(Guest guest, CancellationToken ct)
        {
            var day = _game.ActionClock.Day;
            Stages.Stage(GameStates.Invite);
            _game.CardViewMechanic.AskInvite(guest.Card, day);
            var invite = await _game.CardInput.Answer(CardQuestion.Invite, ct);
            _game.CardViewMechanic.Close();
            if (!invite) return;
            RegularsMechanic.Invite(_game.Run, _game.RunMechanic.Run, day, guest);
            PassTicks(_game.Run.Regulars.InviteTicks);
        }

        /// <summary>A satisfied stranger and a blank card in hand: the player may make them a regular (costs ticks).</summary>
        private async UniTask OfferCard(Guest guest, CancellationToken ct)
        {
            var run = _game.RunMechanic;
            Stages.Stage(GameStates.RegularCard);
            _game.CardViewMechanic.AskOffer(guest, run.Run);
            var give = await _game.CardInput.Answer(CardQuestion.Offer, ct);
            _game.CardViewMechanic.Close();
            if (!give) return;
            RegularsMechanic.GiveCard(_game.Run, run.Run, guest, run.Place.Random);
            PassTicks(_game.Run.Regulars.GiveCardTicks);
        }

        /// <summary>The card is full: raise the regular's level (the slot stays taken) or take the card back (the slot is free).</summary>
        private async UniTask CardFull(GuestCardState card, CancellationToken ct)
        {
            var run = _game.RunMechanic;
            Stages.Stage(GameStates.RegularCard);
            _game.CardViewMechanic.AskFull(card);
            var raise = await _game.CardInput.Answer(CardQuestion.Full, ct);
            _game.CardViewMechanic.Close();
            if (raise) RegularsMechanic.Raise(_game.Run, run.Run, card, run.Place.Random);
            else RegularsMechanic.Take(run.Run, card);
            ShowHud();
        }
    }
}
