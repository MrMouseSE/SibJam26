using DifficultyScripts;
using RecipeScripts;
using RegularsScripts;
using StationScripts.PantryScripts;
using UnityEngine;

namespace RunScripts
{
    /// <summary>The run: cafes, weeks, buyout, save and rollback.</summary>
    public class RunMechanic
    {
        public RunState Run { get; private set; }
        public PlaceState Place { get; private set; }

        private RunState _weekStart;
        private readonly RunDescription _description;
        private readonly RunSaveStore _store;
        private readonly ISeedSource _seeds;

        public RunMechanic(RunDescription description, RunSaveStore store, ISeedSource seeds)
        {
            _description = description;
            _store = store;
            _seeds = seeds;
        }

        public void LoadOrNew()
        {
            Run = _store.TryLoad(out var saved) && saved.Format == RunState.CurrentFormat ? saved : NewRun(_description);
        }

        public static RunState NewRun(RunDescription d)
        {
            var run = new RunState { Format = RunState.CurrentFormat };
            RecipeMechanic.NewRun(d, run);
            return run;
        }

        public bool IsRunComplete => Run.PlaceIndex >= _description.Places.Count;

        public PlaceInfo CurrentPlace => _description.Places[Run.PlaceIndex];

        /// <summary>A new seed every week start, retry or new cafe.</summary>
        public void StartWeek()
        {
            RecipeMechanic.Open(_description, Run, Run.PlaceIndex);   // the chosen cafe brings its recipe for this week
            _store.Save(Run);
            _weekStart = Run.Clone();
            var difficulty = DifficultyMechanic.For(_description, Run.PlaceIndex);   // the curve at this cafe
            Place = new PlaceState(Run.PlaceIndex, _seeds.NextSeed(), difficulty.BuyoutPrice) { Difficulty = difficulty };
            PantryMechanic.FillStart(Place.Stock, _description.Pantry, _description.Serve, _description.Additives,
                _description.AddToCup);
        }

        public void AddToWallet(float total)
        {
            Place.LastReceiptTotal = total;
            Place.Wallet += Mathf.RoundToInt(total);
        }

        /// <summary>Buyout is checked at the end of the day. True: the cafe is bought out.</summary>
        public bool EndDay()
        {
            Place.Day++;
            Run.TotalDays++;
            if (Place.Wallet < Place.BuyoutPrice) return false;
            Run.PlaceIndex++;
            return true;
        }

        public bool IsWeekOver => Place.Day >= _description.DaysPerWeek;

        /// <summary>Failed week: everything since the week start is undone.</summary>
        public void RollbackWeek() => Run = _weekStart.Clone();

        public void CompleteRun() => _store.Delete();
    }
}
