// unity command script eval --file Tools/Data/map.cs --result-only
// The city map (Docs/Progression.md, stage 2): the acts of the cafes from Docs/Levels.md (I old centre 1–7,
// II outskirts 8–10, III the city grows 11–16, IV the big stage 17–20) and the path length. A map step holds cafes of
// one act, acts go in order; the first cafe starts every run, the last one (Звездочёт) is the final. A path of 10–12
// cafes out of 20 (owner decision 4 pending, the plan's proposal). Idempotent.
using System.Linq;
using UnityEditor;
using RunScripts;

var run = AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");
int[] lastOfAct = { 7, 10, 16, 20 };   // cafe numbers (1-based) closing acts I–IV
for (var i = 0; i < run.Places.Count; i++)
    run.Places[i].Act = 1 + lastOfAct.Count(last => i + 1 > last);
run.Map.MinPath = 10;
run.Map.MaxPath = 12;
EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join(", ", run.Places.Select(p => $"{p.Name}:{p.Act}"));
