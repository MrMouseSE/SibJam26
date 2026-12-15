// unity command script eval --file Tools/Data/milk_requests.cs --result-only
// Audit 2026-12-15, plan task 15: a guest with a milk drink may ask for a certain milk (GuestTypeInfo.MilkChance,
// PantryMechanic.OrderMilk). The ticket names the carton and the portions left; the wrong one costs
// PantrySettings.WrongMilkPenalty — a minus with the reason on the receipt. A draft for the
// playtest: the gourmet and the blogger ask most often; the pensioner rarely. Idempotent.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using RunScripts;

var run = AssetDatabase.LoadAssetAtPath<RunDescription>("Assets/Descriptions/Run/RunDescription.asset");
var chances = new Dictionary<string, float>
{
    ["Пенсионер"] = 0.1f, ["Болтун"] = 0.2f, ["Офисный"] = 0.25f, ["Студент"] = 0.3f,
    ["Гурман"] = 0.45f, ["Сплетница"] = 0.25f, ["Блогер"] = 0.45f, ["Друг детства"] = 0.2f,
};
foreach (var g in run.Guests) g.MilkChance = chances[g.Name];
run.Pantry.WrongMilkPenalty = 6f;

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return "milk chances " + string.Join(", ", run.Guests.Select(g => $"{g.Name} {g.MilkChance:P0}")) + $"; wrong milk −{run.Pantry.WrongMilkPenalty}";
