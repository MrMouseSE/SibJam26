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
            Run = _store.TryLoad(out var saved) ? saved : new RunState();
        }

        public bool IsRunComplete => Run.PlaceIndex >= _description.Places.Count;

        public PlaceInfo CurrentPlace => _description.Places[Run.PlaceIndex];

        /// <summary>A new seed every week start, retry or new cafe.</summary>
        public void StartWeek()
        {
            RegularsMechanic.StartWeek(Run);   // stamps burn before the save: a retried week starts without them too
            _store.Save(Run);
            _weekStart = Run.Clone();
            Place = new PlaceState(Run.PlaceIndex, _seeds.NextSeed(), CurrentPlace.BuyoutPrice);
            PantryMechanic.FillStart(Place.Stock, _description.Pantry, _description.Serve);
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
