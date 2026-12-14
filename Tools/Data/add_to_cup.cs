// unity command script eval --file Tools/Data/add_to_cup.cs --result-only
// «Добавить в чашку» (Docs/Mechanics.md, Docs/Progression.md idea 2): the ingredients a recipe puts into the cup on the
// latte art spot, the portion gauge, the shop lots that restock them. One ingredient per signature recipe of a cafe
// (Tools/Data/recipes.cs): ice cream — glace (Пляж), lavender — Оранжерея, cocoa — mocha (Сдоба), honey — Амбар,
// nutmeg — Каток, cream — con panna (Кулисы), tonic — Аэроклуб, orange juice — bumble (Кампус). Indices are kept:
// recipes name an ingredient by index, append new ones at the end. Draft numbers, tuned by the Balance Simulator report. The art is a placeholder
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
const string Extras = "Assets/Content/Textures/Sprites/Items/Extras/";
var placeholder = AssetDatabase.LoadAssetAtPath<Sprite>(PlaceholderPath);
Sprite S(string name) => name == null ? placeholder : AssetDatabase.LoadAssetAtPath<Sprite>(Extras + name + ".png") ?? throw new System.Exception($"add_to_cup.cs: no sprite {name}");
if (placeholder == null) throw new System.Exception("add_to_cup.cs: build the counter scene once, it makes " + PlaceholderPath);

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
// name (lower case), taste plus, start portions, green band of the portion, sprite (null — placeholder), shop portions, price
// start 18 a week: with 10 the ice cream ran out at the beach (water 5.4%, report 2026-12-14)
var items = new (string name, float plus, int start, Vector2 target, string sprite, int portions, int price)[]
{
    ("мороженое", 8f, 18, new Vector2(0.55f, 0.78f), null, 12, 50),
    ("лавандовый сироп", 6f, 18, new Vector2(0.3f, 0.5f), "Syrup_Lavender", 12, 40),
    ("какао", 6f, 18, new Vector2(0.45f, 0.65f), "Shaker_Cocoa", 12, 35),
    ("мёд", 7f, 18, new Vector2(0.35f, 0.55f), "Honey_Jar", 12, 45),
    ("мускатный орех", 5f, 18, new Vector2(0.2f, 0.38f), "Shaker_Nutmeg", 12, 30),
    ("взбитые сливки", 7f, 18, new Vector2(0.6f, 0.85f), null, 12, 45),
    ("тоник", 6f, 18, new Vector2(0.65f, 0.88f), null, 12, 35),
    ("апельсиновый сок", 6f, 18, new Vector2(0.6f, 0.82f), null, 12, 35),
};
run.AddToCup ??= new AddToCupSettings();
run.AddToCup.Items = items.Select(i => new CupIngredientDescription
    { Name = i.name, Plus = i.plus, StartPortions = i.start, Target = i.target, Sprite = S(i.sprite) }).ToList();
run.AddToCup.FillSeconds = 1.6f;
run.AddToCup.AutoStopFill = 1.25f;
run.AddToCup.Falloff = 0.3f;
run.AddToCup.MaxPenalty = 4f;
run.AddToCup.ResultSeconds = 0.8f;

// the shop: one lot per ingredient, on sale only while an open recipe uses it (ShopMechanic.OnSale)
run.Shop.Catalog.RemoveAll(l => l.Kind == ShopLotKind.CupIngredient);
for (var i = 0; i < items.Length; i++)
    run.Shop.Catalog.Add(new ShopLot { Name = char.ToUpper(items[i].name[0]) + items[i].name.Substring(1), Kind = ShopLotKind.CupIngredient,
        Index = i, Portions = items[i].portions, Price = items[i].price, Weight = 0.25f, Sprite = S(items[i].sprite) });
// weight 0.25: the 18 start portions last a week, but 8 lots at 0.8 took the evening's 6 slots from coffee and milk —
// water 12–15% at the end of the run (report 2026-12-14); with one ingredient 1.5–2.5 already did it after the beach

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
var users = run.Menu.Where(m => m.Steps.Contains(StationScripts.StationId.AddToCup)).Select(m => $"{m.Name} ← {run.AddToCup.Items[m.Ingredient].Name}");
return string.Join(", ", run.AddToCup.Items.Select(a => $"{a.Name} +{a.Plus} ×{a.StartPortions} band {a.Target}")) +
       "; recipes: " + string.Join(", ", users);
