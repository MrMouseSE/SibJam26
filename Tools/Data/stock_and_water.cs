// unity command script eval --file Tools/Data/stock_and_water.cs --result-only
// Data of the cafe stock and the emergency water (Docs/Mechanics.md): start portions of every jar and carton,
// the weekly compliment stock (was per shift), the water recipe and its glass. Idempotent: run again after
// tuning the numbers here; the Balance Simulator report says how much a week consumes.
using UnityEditor;
using UnityEngine;
using RunScripts;
using StationScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
// About two days of a week: the rest is bought in the evening shop (Tools/Data/shop.cs)
const int JarPortions = 4;     // per roast; 3 jars
const int MilkPortions = 2;    // per carton; 4 cartons
const int Cookies = 8;         // per week
const int Chocolates = 4;

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
foreach (var jar in run.Pantry.Jars) jar.StartPortions = JarPortions;
foreach (var milk in run.Pantry.Milks) milk.StartPortions = MilkPortions;
run.Serve.StartCookies = Cookies;
run.Serve.StartChocolates = Chocolates;

run.Water ??= new DrinkRecipe();
run.Water.Name = "Вода";
run.Water.BasePrice = 5;
run.Water.Steps.Clear();
run.Water.Steps.Add(StationId.Water);
run.Water.Steps.Add(StationId.Serve);
run.Water.Cup = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Content/Textures/Sprites/Items/Serve/Glass_Latte_Empty.png");

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return $"jars ×{JarPortions}, milks ×{MilkPortions}, cookies {Cookies}, chocolates {Chocolates}; water cup {(run.Water.Cup != null ? run.Water.Cup.name : "MISSING")}";
