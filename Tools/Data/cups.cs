// unity command script eval --file Tools/Data/cups.cs --result-only
// Data of the one cup of the counter (tactile counter, phase B): per recipe the empty cup that waits on the cup
// warmer and the cup with the espresso shot. Cup (the finished drink) is not touched. Idempotent.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using RunScripts;
using StationScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
const string Dir = "Assets/Content/Textures/Sprites/Items/Serve/";

Sprite Load(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Dir + name + ".png");

// recipe name -> (empty cup, cup with the shot); no glass-with-a-shot art yet for the latte
var table = new Dictionary<string, (string empty, string espresso)>
{
    { "Эспрессо", ("Cup_Espresso_Empty", "Cup_Espresso_Full") },
    { "Макиато", ("Cup_Espresso_Empty", "Cup_Espresso_Full") },
    { "Американо", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Капучино", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Латте", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
    // recipes of the cafes (Tools/Data/recipes.cs): the cups of the closest drink until their own art
    { "Ристретто", ("Cup_Espresso_Empty", "Cup_Espresso_Full") },
    { "Доппио", ("Cup_Espresso_Empty", "Cup_Espresso_Full") },
    { "Кортадо", ("Cup_Espresso_Empty", "Cup_Espresso_Full") },
    { "Лунго", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Флэт уайт", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Большой латте", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
    { "Гляссе", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
    { "Лавандовый латте", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
    { "Медовый латте", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
    { "Мокко", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Пряный капучино", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Кон панна", ("Cup_Espresso_Empty", "Cup_Espresso_Full") },
    { "Эспрессо-тоник", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
    { "Бамбл", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
    { "Кофе жерновами", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Раф", ("Cup_Cappuccino_Empty", "Cup_Cappuccino_Espresso") },
    { "Звёздный латте", ("Glass_Latte_Empty", "Glass_Latte_Empty") },
};

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
var report = new List<string>();
foreach (var recipe in run.Menu)
{
    if (!table.TryGetValue(recipe.Name, out var cups))
        throw new System.Exception($"cups.cs: no cups in the table for the menu recipe «{recipe.Name}»");
    recipe.CupEmpty = Load(cups.empty);
    recipe.CupEspresso = Load(cups.espresso);
    if (recipe.CupEmpty == null || recipe.CupEspresso == null)
        throw new System.Exception($"cups.cs: missing sprite for «{recipe.Name}»: {cups.empty} / {cups.espresso}");
    report.Add($"{recipe.Name}: {cups.empty} / {cups.espresso}");
}

// the water has no shot: the glass stays empty
run.Water.CupEmpty = Load("Glass_Latte_Empty");
run.Water.CupEspresso = Load("Glass_Latte_Empty");
if (run.Water.CupEmpty == null) throw new System.Exception("cups.cs: Glass_Latte_Empty is missing");
report.Add("Вода: Glass_Latte_Empty / Glass_Latte_Empty");

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join("; ", report);
