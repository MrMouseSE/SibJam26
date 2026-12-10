// unity command script eval --file Tools/Data/equipment.cs --result-only
// Equipment in the evening shop (Docs/GameDesign.md, «Оборудование»): grinder, machine, tamper and pitcher in three
// tiers (used / new / pro). A bought piece serves its step for the rest of the week in this cafe: a plus to the step's
// receipt line, the pro tier a multiplier too, and an easier mini-game (Ease: zones wider by it, speeds lower by half). Draft numbers, tuned by the Balance Simulator report (lines
// «Equipment: …» and «Equipment pays back: …»). Idempotent: run again after tuning; Tools/Data/shop.cs keeps these lots.
using System.Linq;
using UnityEditor;
using UnityEngine;
using EquipmentScripts;
using RunScripts;
using ShopScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
const string Shop = "Assets/Content/Textures/Sprites/Items/Shop/";
const float LotWeight = 0.1f; // 12 lots: more and they push coffee and milk out of the evening offer
Sprite S(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Shop + name + ".png");

// plus and multiplier by tier: used, new, pro
float[] plus = { 3f, 5f, 6f };
float[] multiplier = { 1f, 1f, 1.1f };
float[] ease = { 0.2f, 0.35f, 0.5f };
string[] tierSprite = { "Used", "New", "Pro" };
// piece, sprite name, names by tier, prices by tier
var pieces = new (EquipmentPiece piece, string sprite, string[] names, int[] prices)[]
{
    (EquipmentPiece.Grinder, "Grinder", new[] { "Кофемолка б/у", "Кофемолка новая", "Кофемолка проф." }, new[] { 40, 80, 160 }),
    (EquipmentPiece.Machine, "Machine", new[] { "Кофемашина б/у", "Кофемашина новая", "Кофемашина проф." }, new[] { 50, 100, 200 }),
    (EquipmentPiece.Tamper, "Tamper", new[] { "Темпер б/у", "Темпер новый", "Темпер проф." }, new[] { 30, 60, 120 }),
    (EquipmentPiece.Pitcher, "Pitcher", new[] { "Питчер б/у", "Питчер новый", "Питчер проф." }, new[] { 30, 60, 120 }),
};

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
run.Equipment ??= new EquipmentSettings();
run.Equipment.Items.Clear();
run.Shop.Catalog.RemoveAll(l => l.Kind == ShopLotKind.Equipment);
foreach (var p in pieces)
    for (var t = 0; t < 3; t++)
    {
        var sprite = S($"Shop_{p.sprite}_{tierSprite[t]}");
        run.Shop.Catalog.Add(new ShopLot { Name = $"{p.names[t]} +{plus[t]:0}", Kind = ShopLotKind.Equipment,
            Index = run.Equipment.Items.Count, Price = p.prices[t], Weight = LotWeight, Sprite = sprite });
        run.Equipment.Items.Add(new EquipmentDescription { Name = p.names[t], Piece = p.piece, Tier = t + 1, Plus = plus[t],
            Multiplier = multiplier[t], Ease = ease[t], Sprite = sprite });
    }

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return string.Join(", ", run.Equipment.Items.Select((e, i) =>
    $"{e.Name} +{e.Plus}{(e.Multiplier != 1f ? $" ×{e.Multiplier}" : "")} ease {e.Ease} = {run.Shop.Catalog.First(l => l.Kind == ShopLotKind.Equipment && l.Index == i).Price}" +
    (e.Sprite == null ? " NO SPRITE" : "")));
