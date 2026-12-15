using System;
using System.Collections.Generic;
using System.Linq;
using BalanceSimulator;
using DifficultyScripts;
using RunScripts;
using UnityEngine;

namespace DifficultyCurve
{
    /// <summary>What the curves make of every cafe, and a quick simulator pass to compare them with the days to buy out.</summary>
    public static class DifficultyPreview
    {
        public class LeverCell
        {
            public DifficultyLeverSettings Lever;
            public float Level;
            public float Value;
            public string Text;
        }

        public class Row
        {
            public int Index;
            public string Name;
            public float Overall;
            public readonly List<LeverCell> Levers = new();
        }

        /// <summary>One row per cafe: the overall difficulty and every enabled lever's level and value.</summary>
        public static List<Row> Table(RunDescription run)
        {
            var s = run.Difficulty;
            var rows = new List<Row>();
            for (var i = 0; i < run.Places.Count; i++)
            {
                var row = new Row { Index = i, Name = run.Places[i].Name, Overall = DifficultyMechanic.Overall(s, i) };
                foreach (var lever in s.Levers.Where(l => l.Enabled))
                {
                    var value = DifficultyMechanic.Value(s, lever, i);
                    row.Levers.Add(new LeverCell
                    {
                        Lever = lever, Level = DifficultyMechanic.Level(s, lever, i), Value = value,
                        Text = DifficultyMechanic.Format(lever.Lever, value)
                    });
                }
                rows.Add(row);
            }
            return rows;
        }

        /// <summary>
        /// Average days to buy out each cafe over runs of the Fifo bot (BalanceSim.RunOne); NaN where no run got there.
        /// progress gets 0…1 after every run.
        /// </summary>
        public static float[] SimulatedDays(RunDescription run, int runs, int startSeed, Action<float> progress) =>
            Measure(run, runs, startSeed, progress).Days;

        public class Measurement
        {
            public float[] Days;      // average day of the buyout, NaN where no run got there
            public float[] FailShare; // failed weeks among the weeks played
        }

        /// <summary>The Fifo bot over runs: per cafe, the average day of the buyout and the share of failed weeks.</summary>
        public static Measurement Measure(RunDescription run, int runs, int startSeed, Action<float> progress)
        {
            var results = new List<SimRunResult>();
            for (var r = 0; r < runs; r++)
            {
                results.Add(BalanceSim.RunOne(run, BotStrategy.Fifo, startSeed + r));
                progress((r + 1f) / runs);
            }
            var m = new Measurement { Days = new float[run.Places.Count], FailShare = new float[run.Places.Count] };
            for (var p = 0; p < m.Days.Length; p++)
            {
                var all = results.SelectMany(x => x.Places).Where(s => s.PlaceIndex == p).ToList();
                var ok = all.Where(s => !s.Stuck && s.DaysInSuccessfulWeek > 0).ToList();
                var weeks = all.Sum(s => s.WeeksPlayed);
                m.Days[p] = ok.Count == 0 ? float.NaN : (float)ok.Average(s => s.DaysInSuccessfulWeek);
                m.FailShare[p] = weeks == 0 ? 0f : (weeks - ok.Count) / (float)weeks;
            }
            return m;
        }

        /// <summary>
        /// Fit the buyout lever so the Fifo bot buys out every cafe just in time: on day targetDays on average, with at most
        /// maxFail of the weeks failed. Each pass measures the bot and moves each price toward the target (a damped step,
        /// down when too many weeks fail), smooths it and keeps it from falling along the run; the prices go into the
        /// lever as Easy = the lowest, Hard = the highest, its own curve = what is left over the overall curve.
        /// The bot's income per day barely depends on the cafe, so "just in time" makes the prices nearly flat:
        /// the run then gets harder through the other levers. Returns the last measurement (before the last step).
        /// </summary>
        public static Measurement FitBuyout(RunDescription run, float targetDays, float maxFail, int runs, int passes,
            Action<float> progress)
        {
            var n = run.Places.Count;
            Measurement m = null;
            for (var pass = 0; pass < passes; pass++)
            {
                var prices = Enumerable.Range(0, n).Select(i => (float)DifficultyMechanic.For(run, i).BuyoutPrice).ToArray();
                m = Measure(run, runs, 1, p => progress((pass + p) / passes));
                var next = new float[n];
                for (var i = 0; i < n; i++)
                {
                    // NaN: no run bought it out — none came here (the map), or all failed (the fail share lowers it below)
                    next[i] = float.IsNaN(m.Days[i]) ? prices[i]
                        : prices[i] * Mathf.Clamp(Mathf.Pow(targetDays / m.Days[i], 0.75f), 0.85f, 1.3f);
                    if (m.FailShare[i] > 2f * maxFail) next[i] = prices[i] * 0.93f;
                    else if (m.FailShare[i] > maxFail) next[i] = Mathf.Min(next[i], prices[i] * 0.97f);
                }
                SetBuyout(run, NeverFalling(Smooth(next)));
            }
            return m;
        }

        /// <summary>The buyout lever through the given prices per cafe (see FitBuyout).</summary>
        public static void SetBuyout(RunDescription run, float[] prices)
        {
            var s = run.Difficulty;
            var lever = s.Levers.FirstOrDefault(l => l.Lever == DifficultyLever.BuyoutPrice);
            if (lever == null) s.Levers.Insert(0, lever = new DifficultyLeverSettings { Lever = DifficultyLever.BuyoutPrice });
            lever.Enabled = true;
            lever.Easy = Mathf.Round(prices.Min());
            lever.Hard = Mathf.Max(lever.Easy + 1f, Mathf.Round(prices.Max()));
            var offset = new AnimationCurve();
            for (var i = 0; i < prices.Length; i++)
            {
                var level = (prices[i] - lever.Easy) / (lever.Hard - lever.Easy);
                offset.AddKey(new Keyframe(DifficultyMechanic.X(i), level - DifficultyMechanic.Overall(s, i)));
            }
            for (var k = 0; k < offset.length; k++)
            {
                UnityEditor.AnimationUtility.SetKeyLeftTangentMode(offset, k, UnityEditor.AnimationUtility.TangentMode.Linear);
                UnityEditor.AnimationUtility.SetKeyRightTangentMode(offset, k, UnityEditor.AnimationUtility.TangentMode.Linear);
            }
            lever.Offset = offset;
        }

        /// <summary>1-2-1 smoothing of the inner points: the simulator is noisy.</summary>
        public static float[] Smooth(float[] v) =>
            v.Select((x, i) => i == 0 || i == v.Length - 1 ? x : 0.25f * v[i - 1] + 0.5f * x + 0.25f * v[i + 1]).ToArray();

        /// <summary>The closest never-falling sequence (pool adjacent violators): a dip is averaged with its neighbors.</summary>
        public static float[] NeverFalling(float[] v)
        {
            var blocks = new List<(float sum, int count)>();
            foreach (var x in v)
            {
                blocks.Add((x, 1));
                while (blocks.Count > 1 && blocks[^2].sum / blocks[^2].count > blocks[^1].sum / blocks[^1].count)
                {
                    var b = blocks[^1];
                    blocks.RemoveAt(blocks.Count - 1);
                    blocks[^1] = (blocks[^1].sum + b.sum, blocks[^1].count + b.count);
                }
            }
            return blocks.SelectMany(b => Enumerable.Repeat(b.sum / b.count, b.count)).ToArray();
        }

        public static Color ColorOf(DifficultyLever lever) => lever switch
        {
            DifficultyLever.BuyoutPrice => new Color(0.95f, 0.75f, 0.25f),
            DifficultyLever.GuestFlow => new Color(0.35f, 0.75f, 0.95f),
            DifficultyLever.Patience => new Color(0.55f, 0.9f, 0.45f),
            DifficultyLever.Expectation => new Color(0.95f, 0.45f, 0.45f),
            DifficultyLever.MiniGameWindows => new Color(0.75f, 0.55f, 0.95f),
            DifficultyLever.TopTierEquipmentWeight => new Color(0.9f, 0.9f, 0.9f) * 0.75f,
            _ => Color.gray
        };
    }
}
