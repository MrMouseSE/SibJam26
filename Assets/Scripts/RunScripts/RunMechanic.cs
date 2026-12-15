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

        /// <summary>What the load had to do about a bad save (RunSaveStore.LastLoadNote): the flow shows it once; null if nothing.</summary>
        public string LoadNote { get; private set; }

        public void LoadOrNew()
        {
            Run = _store.TryLoad(s => SaveProblem(_description, s), out var saved) ? saved : NewRun(_description, _seeds.NextSeed());
            LoadNote = _store.LastLoadNote;
            if (LoadNote != null) Debug.LogWarning($"[Run] {LoadNote}");
        }

        /// <summary>The player has seen LoadNote.</summary>
        public void ClearLoadNote() => LoadNote = null;

        /// <summary>
        /// What is wrong with a saved run for this description, null if nothing: the format, the map and its roads, a
        /// connected path from the first cafe, the current cafe, the buyout count (a week in play, waiting for the road, or
        /// the won run — Audit 2026-12-15 § 8), recipe and card indices. Follow-up audit § 21: every road leads exactly one
        /// step on and every cafe before the final has one (the final is reachable from anywhere), the starter recipes are
        /// open, a card's level, orders and stamps fit its level — else the run loads and crashes at the first guest.
        /// </summary>
        public static string SaveProblem(RunDescription d, RunState s)
        {
            if (s.Format != RunState.CurrentFormat) return $"формат {s.Format}, игра читает {RunState.CurrentFormat}";
            if (s.Map == null || s.Map.Count == 0) return "нет карты";
            for (var i = 0; i < s.Map.Count; i++)
            {
                var node = s.Map[i];
                if (node.Place < 0 || node.Place >= d.Places.Count) return $"узел {i}: кофейня {node.Place} вне списка";
                if (node.Next == null || node.Next.Any(n => n < 0 || n >= s.Map.Count)) return $"узел {i}: дорога вне карты";
            }

            var steps = MapMechanic.Steps(s.Map);
            for (var i = 0; i < s.Map.Count; i++)
            {
                var node = s.Map[i];
                if (node.Step < 0) return $"узел {i}: этап {node.Step}";
                if (node.Next.Any(n => s.Map[n].Step != node.Step + 1)) return $"узел {i}: дорога не на следующий этап";
                if (node.Step < steps - 1 && node.Next.Count == 0) return $"узел {i}: нет дороги дальше";
            }

            if (s.Path == null || s.Path.Count == 0) return "пустой путь";
            if (s.Path.Any(n => n < 0 || n >= s.Map.Count)) return "путь вне карты";
            if (s.Map[s.Path[0]].Step != 0) return "путь начинается не с первой кофейни";
            for (var i = 1; i < s.Path.Count; i++)
                if (!s.Map[s.Path[i - 1]].Next.Contains(s.Path[i])) return $"путь разорван после {i}-й кофейни";
            if (s.PlaceIndex != s.Map[MapMechanic.Current(s)].Place) return "текущая кофейня не на конце пути";

            if (s.BoughtOut != s.Path.Count - 1 && s.BoughtOut != s.Path.Count) return $"выкуплено {s.BoughtOut} при пути {s.Path.Count}";
            if (s.BoughtOut > steps || (s.BoughtOut == s.Path.Count && s.BoughtOut < steps && MapMechanic.Next(s).Count == 0))
                return "выкуп дальше конца карты";
            if (s.Recipes == null || s.Recipes.Any(r => r < 0 || r >= d.Menu.Count)) return "рецепт вне меню";
            if (s.Recipes.Count == 0) return "нет открытых рецептов";
            for (var r = 0; r < d.Menu.Count; r++)
                if (d.Menu[r].Starter && !s.Recipes.Contains(r)) return $"не открыт стартовый рецепт «{d.Menu[r].Name}»";
            if (s.Cards == null) return "нет картотеки";
            foreach (var card in s.Cards)
                if (card.Type < 0 || card.Type >= d.Guests.Count || card.Orders.Any(o => o < 0 || o >= d.Menu.Count))
                    return $"карта «{card.Name}» вне данных";
            foreach (var card in s.Cards)
            {
                var max = d.Regulars.MaxLevel;
                if (card.Level < 1 || card.Level > max) return $"карта «{card.Name}»: уровень {card.Level} из {max}";
                if (card.Level < max && card.Orders.Count == 0) return $"карта «{card.Name}»: нет заказов";
                if (card.Level == max && card.Orders.Count > 0) return $"карта «{card.Name}»: заказы на последнем уровне";
                if (card.Stamps < 0 || card.Stamps > card.Orders.Count) return $"карта «{card.Name}»: штампов {card.Stamps} из {card.Orders.Count}";
            }
            return null;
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
