// unity command script eval --file Tools/Data/shop.cs --result-only
// Catalog of the evening shop (Docs/GameDesign.md, «Вечер»): a lot per jar, per milk carton and per compliment;
// the lot icon is the item's own sprite. Jars and cartons are on the base shelf (owner, 2026-12-16): every evening, any
// number of times; LotsPerEvening lots are drawn from the rest. Idempotent: run again after tuning the numbers here; the Balance Simulator
// report says how much of the income the shop takes (column «shop %»).
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using RunScripts;
using ShopScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
const string Serve = "Assets/Content/Textures/Sprites/Items/Serve/";
int[] jarPrices = { 70, 70, 70 };
const int JarPortions = 6;
int[] milkPrices = { 44, 52, 60, 52 };
const int MilkPortions = 4;
const int LotsPerEvening = 6;

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
var catalog = new List<ShopLot>();
for (var i = 0; i < run.Pantry.Jars.Count; i++)
    catalog.Add(new ShopLot { Name = run.Pantry.Jars[i].Tag, Kind = ShopLotKind.CoffeeJar, Index = i, Portions = JarPortions,
        Price = jarPrices[i], Weight = 1f, Shelf = true, Sprite = run.Pantry.Jars[i].Sprite });
for (var i = 0; i < run.Pantry.Milks.Count; i++)
    catalog.Add(new ShopLot { Name = run.Pantry.Milks[i].Tag, Kind = ShopLotKind.MilkCarton, Index = i, Portions = MilkPortions,
        Price = milkPrices[i], Weight = 1f, Shelf = true, Sprite = run.Pantry.Milks[i].Sprite });
catalog.Add(new ShopLot { Name = "Печенье", Kind = ShopLotKind.Cookie, Portions = 6, Price = 25, Weight = 0.7f,
    Sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Serve + "Compliment_Cookie.png") });
catalog.Add(new ShopLot { Name = "Шоколадки", Kind = ShopLotKind.Chocolate, Portions = 3, Price = 30, Weight = 0.7f,
    Sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Serve + "Compliment_Chocolate.png") });

run.Shop ??= new ShopSettings();
// guest cards and card file slots are set by Tools/Data/regulars.cs, additives by Tools/Data/additives.cs,
// equipment by Tools/Data/equipment.cs, cup ingredients by Tools/Data/add_to_cup.cs: keep them
catalog.AddRange(run.Shop.Catalog.Where(l => l.Kind is ShopLotKind.GuestCard or ShopLotKind.CardFileSlot or ShopLotKind.Additive
    or ShopLotKind.Equipment or ShopLotKind.CupIngredient));
run.Shop.Catalog = catalog;
run.Shop.LotsPerEvening = LotsPerEvening;
EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join(", ", catalog.ConvertAll(l => $"{l.Name} ×{l.Portions} = {l.Price}{(l.Sprite == null ? " NO SPRITE" : "")}"));
