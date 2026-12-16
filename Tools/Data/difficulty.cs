// unity command script eval --file Tools/Data/difficulty.cs --result-only
// The difficulty curve by cafe (Docs/Difficulty.md): the overall curve (x — cafe 1…20, y — difficulty 0…1) and the
// levers it drives, each from Easy (level 0) to Hard (level 1), plus its own offset curve on top of the overall one.
// The buyout prices are fitted so the Fifo bot buys out just in time (window SibJam26/Difficulty Curve, «Подогнать
// выкуп», day 4.6, ≤ 10% failed weeks, 2026-12-11, refitted 2026-12-14): the lever goes through them with its own curve. Draft numbers,
// checked by the Balance Simulator report (columns D and buyout). The owner bends the curves in the window; running
// this script again resets them to this draft. After a change of the other levers, fit the buyout again there.
using System.Linq;
using UnityEditor;
using UnityEngine;
using DifficultyScripts;
using RunScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
var last = run.Places.Count;

run.Difficulty.Overall = AnimationCurve.Linear(1f, 0f, last, 1f);
run.Difficulty.Levers.Clear();
void Lever(DifficultyLever lever, float easy, float hard) =>
    run.Difficulty.Levers.Add(new DifficultyLeverSettings { Lever = lever, Easy = easy, Hard = hard, Offset = new AnimationCurve() });

Lever(DifficultyLever.BuyoutPrice, 545f, 1723f);           // replaced by the fitted prices below
Lever(DifficultyLever.GuestFlow, 0.95f, 1.1f);             // more guests later: more money and more pressure
Lever(DifficultyLever.Patience, 1.15f, 0.9f);              // guests wait less in the late cafes
Lever(DifficultyLever.Expectation, 0.9f, 1.15f);           // and expect more
Lever(DifficultyLever.MiniGameWindows, 0.1f, -0.1f);       // zones wider at first, narrower at the end
Lever(DifficultyLever.TopTierEquipmentWeight, 0.15f, 0.05f); // pro equipment rarer in the shop later

// refitted 2026-12-15 on the city map: a path of 10–12 cafes opens ~half the recipes (menu 3 → ~10), the bot earns
// ~500 → ~600 a day; cafes off a run's path have no data and keep their price (DifficultyPreview.FitBuyout);
// refitted 2026-12-16 after the owner's decisions: regulars level up every 6 orders, the base shelf of the shop, the
// final picked among the last cafes of act IV, recipes for the mill, the cloud and the stargazer
float[] fitted = { 1604, 1773, 1856, 1881, 1881, 1913, 1955, 2023, 2097, 2108, 2108, 2108, 2133, 2133, 2133, 2133, 2133, 2133, 2133, 2148 };
DifficultyCurve.DifficultyPreview.SetBuyout(run, fitted.Take(last).ToArray());

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join("; ", run.Difficulty.Levers.Select(l =>
    $"{l.Lever}: {DifficultyMechanic.Format(l.Lever, DifficultyMechanic.Value(run.Difficulty, l, 0))} → " +
    $"{DifficultyMechanic.Format(l.Lever, DifficultyMechanic.Value(run.Difficulty, l, last - 1))}"));
