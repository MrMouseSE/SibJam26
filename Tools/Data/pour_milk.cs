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
    { "Латте", new Vector2(0.8f, 0.95f) },
    // recipes of the cafes (Tools/Data/recipes.cs)
    { "Кортадо", new Vector2(0.4f, 0.6f) },
    { "Флэт уайт", new Vector2(0.62f, 0.82f) },
    { "Большой латте", new Vector2(0.85f, 0.97f) },
    { "Мокко", new Vector2(0.75f, 0.92f) },
    { "Пряный капучино", new Vector2(0.75f, 0.92f) },
    { "Лавандовый латте", new Vector2(0.8f, 0.95f) },
    { "Медовый латте", new Vector2(0.8f, 0.95f) },
    { "Раф", new Vector2(0.7f, 0.9f) },
    { "Звёздный латте", new Vector2(0.85f, 0.97f) },
};

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
run.PourMilk ??= new PourMilkSettings();
var report = new List<string>();
foreach (var recipe in run.Menu)
{
    if (bands.TryGetValue(recipe.Name, out var band))
    {
        // the latte pours inside its LatteArt step (pattern or plain), no PourMilk step
        if (!recipe.Steps.Contains(StationId.LatteArt) && !recipe.Steps.Contains(StationId.PourMilk))
        {
            var serve = recipe.Steps.IndexOf(StationId.Serve);
            if (serve < 0) throw new System.Exception($"pour_milk.cs: «{recipe.Name}» has no Serve step");
            recipe.Steps.Insert(serve, StationId.PourMilk);
        }

        recipe.PourTarget = band;
        report.Add($"{recipe.Name}: pour {band.x}..{band.y}");
    }
    else
    {
        recipe.PourTarget = Vector2.zero;
    }
}

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join("; ", report);
