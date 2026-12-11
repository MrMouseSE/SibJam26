// unity command script eval --file Tools/Data/difficulty.cs --result-only
// The difficulty curve by cafe (Docs/Difficulty.md): the overall curve (x — cafe 1…20, y — difficulty 0…1) and the
// levers it drives, each from Easy (level 0) to Hard (level 1), plus its own offset curve on top of the overall one.
// The buyout lever on a straight curve repeats the old prices 545 + 62·i. Draft numbers, checked by the Balance
// Simulator report (columns D and buyout). The owner bends the curves in the window SibJam26/Difficulty Curve;
// running this script again resets them to this draft.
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

Lever(DifficultyLever.BuyoutPrice, 545f, 1723f);           // the old line 545 + 62·i
Lever(DifficultyLever.GuestFlow, 0.95f, 1.1f);             // more guests later: more money and more pressure
Lever(DifficultyLever.Patience, 1.15f, 0.9f);              // guests wait less in the late cafes
Lever(DifficultyLever.Expectation, 0.9f, 1.15f);           // and expect more
Lever(DifficultyLever.MiniGameWindows, 0.1f, -0.1f);       // zones wider at first, narrower at the end
Lever(DifficultyLever.TopTierEquipmentWeight, 0.15f, 0.05f); // pro equipment rarer in the shop later

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join("; ", run.Difficulty.Levers.Select(l =>
    $"{l.Lever}: {DifficultyMechanic.Format(l.Lever, DifficultyMechanic.Value(run.Difficulty, l, 0))} → " +
    $"{DifficultyMechanic.Format(l.Lever, DifficultyMechanic.Value(run.Difficulty, l, last - 1))}"));
