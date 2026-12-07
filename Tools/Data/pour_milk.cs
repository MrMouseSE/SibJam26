// unity command script eval --file Tools/Data/pour_milk.cs --result-only
// Data of the milk pour step (tactile counter, phase C): PourMilk goes right before Serve in macchiato and cappuccino,
// each recipe gets its green band (PourTarget), the settings object is created if missing. Idempotent.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using RunScripts;
using StationScripts;
using StationScripts.PourMilkScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";

// recipe name -> band of the cup fill share; the others have no pour (0, 0)
var bands = new Dictionary<string, Vector2>
{
    { "Макиато", new Vector2(0.15f, 0.35f) },
    { "Капучино", new Vector2(0.75f, 0.92f) },
};

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
run.PourMilk ??= new PourMilkSettings();
var report = new List<string>();
foreach (var recipe in run.Menu)
{
    if (bands.TryGetValue(recipe.Name, out var band))
    {
        if (!recipe.Steps.Contains(StationId.PourMilk))
        {
            var serve = recipe.Steps.IndexOf(StationId.Serve);
            if (serve < 0) throw new System.Exception($"pour_milk.cs: «{recipe.Name}» has no Serve step");
            recipe.Steps.Insert(serve, StationId.PourMilk);
        }

        recipe.PourTarget = band;
        report.Add($"{recipe.Name}: PourMilk {band.x}..{band.y}");
    }
    else
    {
        recipe.PourTarget = Vector2.zero;
    }
}

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join("; ", report);
