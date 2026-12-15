using System.Linq;
using DifficultyScripts;
using MapScripts;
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
            Run = _store.TryLoad(out var saved) && saved.Format == RunState.CurrentFormat ? saved : NewRun(_description, _seeds.NextSeed());
        }

        /// <summary>A new run: the starter recipes, the city map from the run seed, the first cafe.</summary>
        public static RunState NewRun(RunDescription d, int seed)
        {
            var run = new RunState { Format = RunState.CurrentFormat, Seed = seed, Map = MapMechanic.Generate(d, seed) };
            run.Path.Add(0);
            run.PlaceIndex = run.Map[0].Place;
            RecipeMechanic.NewRun(d, run);
            return run;
        }

        /// <summary>The final cafe of the path is bought out.</summary>
        public bool IsRunComplete => Run.BoughtOut >= MapMechanic.Steps(Run.Map);

        /// <summary>
        /// The current cafe is bought out and saved, the next one is not picked yet: BoughtOut == Path.Count (a week in
        /// play has BoughtOut == Path.Count - 1). A save in this state opens the map, the won week is not replayed.
        /// </summary>
        public bool IsChoosingNextPlace => Run.BoughtOut == Run.Path.Count && !IsRunComplete;

        /// <summary>After a buyout: the player picked the next cafe on the map (one of MapMechanic.Next).</summary>
        public void Choose(int node)
        {
            if (!IsChoosingNextPlace) throw new System.InvalidOperationException("No cafe to choose: the current one is not bought out");
            if (!MapMechanic.Next(Run).Contains(node))
                throw new System.ArgumentOutOfRangeException(nameof(node), node, "Not a road forward from the current cafe");
            Run.Path.Add(node);
            Run.PlaceIndex = Run.Map[node].Place;
        }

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
            Run.BoughtOut++;                 // the next cafe is picked on the map (Choose)
            _store.Save(Run);                // the won week is kept even if the game is closed before the map
            return true;
        }

        public bool IsWeekOver => Place.Day >= _description.DaysPerWeek;

        /// <summary>Failed week: everything since the week start is undone.</summary>
        public void RollbackWeek() => Run = _weekStart.Clone();

        public void CompleteRun() => _store.Delete();
    }
}
