// unity command script eval --file Tools/Data/additives.cs --result-only
// Additives (Docs/Mechanics.md, «Добавки»), the trash bin and the refusal: the list by the serving tray, how often each
// guest type asks for one, the shop lots that restock them. Draft numbers, tuned by the Balance Simulator report
// (line «Additives: asked … missing …»). Idempotent: run again after tuning; Tools/Data/shop.cs keeps these lots.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using RunScripts;
using ShopScripts;
using StationScripts.AdditiveScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
const string Extras = "Assets/Content/Textures/Sprites/Items/Extras/";
Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Extras + name + ".png");

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
// name (as it reads after "+"), taste plus, start portions, sprite, shop portions, shop price
var items = new (string name, float plus, int start, string sprite, int portions, int price)[]
{
    ("карамельный сироп", 4f, 5, "Syrup_Caramel", 6, 30),
    ("ванильный сироп", 4f, 5, "Syrup_Vanilla", 6, 30),
    ("сахар", 2f, 6, "SugarBowl", 10, 15),
    ("корица", 3f, 5, "Shaker_Cinnamon", 8, 20),
};
run.Additives ??= new AdditiveSettings();
run.Additives.Items = items.Select(a => new AdditiveDescription { Name = a.name, Plus = a.plus, StartPortions = a.start, Sprite = S(a.sprite) }).ToList();
run.Additives.MissingPenalty = 5f;
run.Additives.WrongPenalty = 3f;
run.Additives.Ticks = 1;

// how often a guest of each type asks for an additive
var chances = new Dictionary<string, float>
{
    ["Пенсионер"] = 0.25f, ["Болтун"] = 0.25f, ["Офисный"] = 0.15f, ["Студент"] = 0.4f,
    ["Гурман"] = 0.1f, ["Сплетница"] = 0.35f, ["Блогер"] = 0.4f, ["Друг детства"] = 0.25f,
};
foreach (var g in run.Guests) g.AdditiveChance = chances[g.Name];

// the shop: one lot per additive (replaces the previous additive lots)
run.Shop.Catalog.RemoveAll(l => l.Kind == ShopLotKind.Additive);
for (var i = 0; i < items.Length; i++)
    run.Shop.Catalog.Add(new ShopLot { Name = char.ToUpper(items[i].name[0]) + items[i].name.Substring(1), Kind = ShopLotKind.Additive,
        Index = i, Portions = items[i].portions, Price = items[i].price, Weight = 0.5f, Sprite = S(items[i].sprite) });

// the bin and the refusal
run.TrashTicks = 1;
run.RefuseTicks = 1;
run.Hype.Refused = -8f;

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join(", ", run.Additives.Items.Select(a => $"{a.Name} +{a.Plus} ×{a.StartPortions}{(a.Sprite == null ? " NO SPRITE" : "")}")) +
       "; chances " + string.Join(", ", run.Guests.Select(g => $"{g.Name} {g.AdditiveChance:P0}"));
