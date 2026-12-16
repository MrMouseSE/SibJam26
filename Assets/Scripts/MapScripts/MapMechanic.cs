using System.Collections.Generic;
using System.Linq;
using DifficultyScripts;
using RunScripts;
using UnityEngine;

namespace MapScripts
{
    /// <summary>
    /// The city map (Docs/Progression.md, stage 2): after a buyout the player picks the next cafe among the roads
    /// forward. The map is new every run (the run seed) and goes only forward: the first cafe, then steps of 1–3 cafes
    /// of one act each (acts in order, PlaceInfo.Act; inside an act the cafes keep the order of the city), then the
    /// final step: the last cafes of the last act, up to three, the player picks one (owner, 2026-12-16: the final is
    /// any cafe of act IV; with four cafes in the act the first of them goes a step earlier).
    /// Every cafe is on the map once, a path visits one per step; roads never cross and every cafe is reachable.
    /// </summary>
    public static class MapMechanic
    {
        public static List<MapNode> Generate(RunDescription d, int seed)
        {
            var random = new SeededRandom(seed);
            var steps = new List<List<int>> { new() { 0 } };
            var n = d.Places.Count;
            if (n > 1)
            {
                var acts = Acts(d, out var final);
                var counts = Counts(acts.Select(a => a.Count).ToArray(), d.Map, random);
                for (var a = 0; a < acts.Count; a++)
                    steps.AddRange(Split(acts[a], counts[a], random));
                steps.Add(final);
            }

            var map = new List<MapNode>();
            var ids = new List<List<int>>();
            for (var s = 0; s < steps.Count; s++)
            {
                ids.Add(new List<int>());
                for (var j = 0; j < steps[s].Count; j++)
                {
                    ids[s].Add(map.Count);
                    map.Add(new MapNode { Place = steps[s][j], Step = s, Row = Row(j, steps[s].Count) });
                }
            }
            for (var s = 0; s + 1 < steps.Count; s++)
                Roads(map, ids[s], ids[s + 1], random);
            return map;
        }

        /// <summary>The cafes between the first one and the final step, by act in order; final — the final step.</summary>
        public static List<List<int>> Acts(RunDescription d, out List<int> final)
        {
            var acts = Enumerable.Range(1, d.Places.Count - 1).GroupBy(i => d.Places[i].Act).OrderBy(g => g.Key)
                .Select(g => g.ToList()).ToList();
            final = Final(acts[^1]);
            acts[^1] = acts[^1].Except(final).ToList();
            if (acts[^1].Count == 0) acts.RemoveAt(acts.Count - 1);
            return acts;
        }

        /// <summary>The final step: the last cafes of the last act, up to MaxRows, at least one left for the step before.</summary>
        public static List<int> Final(List<int> lastAct) =>
            lastAct.Skip(Mathf.Max(lastAct.Count - MapSettings.MaxRows, lastAct.Count == 1 ? 0 : 1)).ToList();

        /// <summary>Steps per act: an act of n cafes takes ceil(n/3)…ceil(n/2) steps (1–3 cafes each), the path length in [Min, Max].</summary>
        public static int[] Counts(int[] actSizes, MapSettings s, IRandom random)
        {
            var min = actSizes.Select(c => (c + 2) / 3).ToArray();
            var max = actSizes.Select(c => (c + 1) / 2).ToArray();
            var target = Mathf.Clamp(random.Range(s.MinPath, s.MaxPath + 1) - 2, min.Sum(), max.Sum());
            var counts = min.ToArray();
            while (counts.Sum() < target)
            {
                var open = Enumerable.Range(0, counts.Length).Where(a => counts[a] < max[a]).ToList();
                counts[open[random.Range(0, open.Count)]]++;
            }
            return counts;
        }

        /// <summary>
        /// The cafes of an act into k steps in the order of the city, as even as possible (sizes differ by one at most,
        /// their order is random). The order keeps the difficulty, a function of the cafe (DifficultyMechanic), growing along any path.
        /// </summary>
        private static IEnumerable<List<int>> Split(List<int> cafes, int k, IRandom random)
        {
            var pool = cafes.ToList();
            var sizes = Enumerable.Range(0, k).Select(i => pool.Count / k + (i < pool.Count % k ? 1 : 0)).ToList();
            for (var i = sizes.Count - 1; i > 0; i--)
            {
                var j = random.Range(0, i + 1);
                (sizes[i], sizes[j]) = (sizes[j], sizes[i]);
            }
            var at = 0;
            foreach (var size in sizes)
            {
                yield return pool.GetRange(at, size);
                at += size;
            }
        }

        /// <summary>One cafe — the middle row, two — top and bottom, three — all rows.</summary>
        private static int Row(int j, int count) => count switch
        {
            1 => 1,
            2 => j * 2,
            _ => j
        };

        /// <summary>A staircase from the top pair to the bottom pair: roads never cross, every cafe has one in and one out.</summary>
        private static void Roads(List<MapNode> map, List<int> from, List<int> to, IRandom random)
        {
            int i = 0, j = 0;
            map[from[0]].Next.Add(to[0]);
            while (i < from.Count - 1 || j < to.Count - 1)
            {
                var move = i == from.Count - 1 ? 1 : j == to.Count - 1 ? 0 : random.Range(0, 3);
                if (move != 1) i++;
                if (move != 0) j++;
                map[from[i]].Next.Add(to[j]);
            }
        }

        /// <summary>Cafes on a path through this map.</summary>
        public static int Steps(List<MapNode> map) => map.Count == 0 ? 0 : map.Max(x => x.Step) + 1;

        /// <summary>Where the player is: the last node of the path.</summary>
        public static int Current(RunState run) => run.Path[run.Path.Count - 1];

        /// <summary>The roads forward from the current cafe.</summary>
        public static List<int> Next(RunState run) => run.Map[Current(run)].Next;

        /// <summary>The bot's road (auto-play, the simulator): any of the roads forward.</summary>
        public static int BotChoice(RunState run, IRandom random)
        {
            var next = Next(run);
            return next[random.Range(0, next.Count)];
        }

        /// <summary>The cafe's label on the map: name, its signature recipe, the buyout there.</summary>
        public static string Label(RunDescription d, MapNode node)
        {
            var place = d.Places[node.Place];
            var recipe = RecipeScripts.RecipeMechanic.Signature(d, node.Place);
            return $"{place.Name}\n{(recipe < 0 ? "—" : "★ " + d.Menu[recipe].Name)}\n{DifficultyMechanic.For(d, node.Place).BuyoutPrice}";
        }

        /// <summary>The line under the map: the roads forward in full.</summary>
        public static string Choices(RunDescription d, RunState run)
        {
            var lines = Next(run).Select(i =>
            {
                var p = run.Map[i].Place;
                var recipe = RecipeScripts.RecipeMechanic.New(d, run, p);
                return $"«{d.Places[p].Name}» — " +
                       (recipe < 0 ? "без нового рецепта" : $"новый рецепт «{d.Menu[recipe].Name}»") +
                       $", выкуп {DifficultyMechanic.For(d, p).BuyoutPrice}";
            });
            return "Дороги отсюда: " + string.Join("; ", lines) + ".";
        }

        /// <summary>The title of the map screen.</summary>
        public static string Title(RunState run) =>
            $"Карта города: кофейня {run.Path.Count + 1} из {Steps(run.Map)} — куда дальше?";
    }
}
