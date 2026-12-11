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
        public static float[] SimulatedDays(RunDescription run, int runs, int startSeed, Action<float> progress)
        {
            var results = new List<SimRunResult>();
            for (var r = 0; r < runs; r++)
            {
                results.Add(BalanceSim.RunOne(run, BotStrategy.Fifo, startSeed + r));
                progress((r + 1f) / runs);
            }
            var days = new float[run.Places.Count];
            for (var p = 0; p < days.Length; p++)
            {
                var ok = results.SelectMany(x => x.Places)
                    .Where(s => s.PlaceIndex == p && !s.Stuck && s.DaysInSuccessfulWeek > 0).ToList();
                days[p] = ok.Count == 0 ? float.NaN : (float)ok.Average(s => s.DaysInSuccessfulWeek);
            }
            return days;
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
