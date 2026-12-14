// unity command script eval --file Tools/Data/add_to_cup.cs --result-only
// «Добавить в чашку» (Docs/Mechanics.md, Docs/Progression.md idea 2): the ingredients a recipe puts into the cup on the
// latte art spot, the portion gauge, the shop lots that restock them. First ingredient: ice cream for the glace of the
// beach cafe (Tools/Data/recipes.cs). Draft numbers, tuned by the Balance Simulator report. The art is a placeholder
// (Docs/MissingAssets.md). Idempotent; then rebuild the scene (the ingredients stand in the latte art close-up).
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using RunScripts;
using ShopScripts;
using StationScripts.AddToCupScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
const string PlaceholderPath = "Assets/Content/Textures/Sprites/Placeholders/Placeholder.png";
var placeholder = AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderPath);
if (placeholder == null) throw new System.Exception("add_to_cup.cs: build the counter scene once, it makes " + PlaceholderPath);

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
// name (lower case), taste plus, start portions, green band of the portion, shop portions, shop price
var items = new (string name, float plus, int start, Vector2 target, int portions, int price)[]
{
    ("мороженое", 8f, 18, new Vector2(0.55f, 0.78f), 12, 50), // 10 / 8 ran out: water 5–8% after the beach (report 2026-12-14)
};
run.AddToCup ??= new AddToCupSettings();
run.AddToCup.Items = items.Select(i => new CupIngredientDescription
    { Name = i.name, Plus = i.plus, StartPortions = i.start, Target = i.target, Sprite = placeholder }).ToList();
run.AddToCup.FillSeconds = 1.6f;
run.AddToCup.AutoStopFill = 1.25f;
run.AddToCup.Falloff = 0.3f;
run.AddToCup.MaxPenalty = 4f;
run.AddToCup.ResultSeconds = 0.8f;

// the shop: one lot per ingredient, on sale only while an open recipe uses it (ShopMechanic.OnSale)
run.Shop.Catalog.RemoveAll(l => l.Kind == ShopLotKind.CupIngredient);
for (var i = 0; i < items.Length; i++)
    run.Shop.Catalog.Add(new ShopLot { Name = char.ToUpper(items[i].name[0]) + items[i].name.Substring(1), Kind = ShopLotKind.CupIngredient,
        Index = i, Portions = items[i].portions, Price = items[i].price, Weight = 0.8f, Sprite = placeholder });
// weight 0.8: at 1.5–2.5 the lot took a slot of the 6 from coffee and milk in every evening after the beach (water 5–8%)

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
var users = run.Menu.Where(m => m.Steps.Contains(StationScripts.StationId.AddToCup)).Select(m => $"{m.Name} ← {run.AddToCup.Items[m.Ingredient].Name}");
return string.Join(", ", run.AddToCup.Items.Select(a => $"{a.Name} +{a.Plus} ×{a.StartPortions} band {a.Target}")) +
       "; recipes: " + string.Join(", ", users);
