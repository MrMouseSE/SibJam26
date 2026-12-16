// unity command script eval --file Tools/Data/regulars.cs --result-only
// Regular guests (Docs/GameDesign.md, «Постоянные гости»): a name for every person (customer sprite), the draft perks
// of every guest type at levels 2 and 3, visits and stamps, the guest card and card file slot lots of the evening shop.
// Idempotent: run again after tuning the numbers here; the Balance Simulator report says how often regulars come,
// how many cards the bot hands out and how many level up within a week (columns «regulars %», «lvl-up %»).
using System.Linq;
using UnityEditor;
using UnityEngine;
using RegularsScripts;
using RunScripts;
using ShopScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
const string ShopSprites = "Assets/Content/Textures/Sprites/Items/Shop/";

var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);
var r = run.Regulars ??= new RegularsSettings();
r.VisitChance = 0.8f;
r.ArriveWithin = 0.75f;
// stamps stay on the card between weeks; every level needs 6 orders on the card (owner, 2026-12-16: with 2 for level 2
// ~93% of the cards reached it within a week)
r.OrdersPerLevel = new() { 6, 6 };
r.MaxCap = 8;
r.GiveCardTicks = 1;
// invitations for tomorrow: a lever for level 3, never a sure visit
r.InvitesPerShift = 2;
r.InviteBonus = 0.15f;
r.InviteMaxChance = 0.97f; // above the Student's 0.95 at level 3
r.InviteTicks = 1;
r.InviteSecondVisitChance = 0.5f; // an invited regular may come twice that day
(string sprite, string name)[] names =
{
    ("Customer01_Grandma", "Зинаида Петровна"), ("Customer02_Grandpa", "Пётр Ильич"),
    ("Customer03_ChatterboxWoman", "Люда"), ("Customer04_ChatterboxMan", "Гена"),
    ("Customer05_OfficeWoman", "Ольга"), ("Customer06_OfficeMan", "Игорь"),
    ("Customer07_StudentBoy", "Тёма"), ("Customer08_StudentGirl", "Даша"),
    ("Customer09_GourmetMan", "Аркадий"), ("Customer10_GourmetWoman", "Вероника"),
    ("Customer11_GossipWoman", "Тамара"), ("Customer12_GossipMan", "Стас"),
    ("Customer13_BloggerWoman", "Кира"), ("Customer14_BloggerMan", "Макс"),
    ("Customer15_FriendMan", "Саня"), ("Customer16_FriendWoman", "Лена"),
};
r.Names = names.Select(n => new RegularName { Sprite = n.sprite, Name = n.name }).ToList();

// Draft traits by guest type (order of RunDescription.Guests); level 3 adds to level 2.
RegularPerk P(string text, int patience = 0, float expectation = 0f, float plus = 0f, float pay = 1f, float hype = 0f, float visit = 0f) =>
    new() { Text = text, Patience = patience, Expectation = expectation, Plus = plus, PayMultiplier = pay, Hype = hype, VisitChance = visit };
var perks = new (string type, RegularPerk l2, RegularPerk l3)[]
{
    ("Пенсионер", P("терпелив: +8 к терпению", patience: 8), P("ценит заботу: ожидание −6", expectation: -6f)),
    ("Болтун", P("нахваливает кофе: +3", plus: 3f), P("рассказывает всем: хайп +4", hype: 4f)),
    ("Офисный", P("платит без сдачи: ×1.15", pay: 1.15f), P("корпоративный счёт: ×1.3", pay: 1.3f)),
    ("Студент", P("заходит чаще: визит +10 %", visit: 0.1f), P("живёт рядом: визит +5 %, +6 к терпению", visit: 0.05f, patience: 6)),
    ("Гурман", P("ценит качество: ×1.2", pay: 1.2f), P("знаток: ×1.4, ожидание +4", pay: 1.4f, expectation: 4f)),
    ("Сплетница", P("разносит слухи: хайп +3", hype: 3f), P("лучшая реклама: хайп +6", hype: 6f)),
    ("Блогер", P("пишет пост: хайп +4", hype: 4f), P("вирусный обзор: хайп +6, ×1.1", hype: 6f, pay: 1.1f)),
    ("Друг детства", P("свой человек: ожидание −4", expectation: -4f), P("всегда поддержит: +5, +10 к терпению", plus: 5f, patience: 10)),
};
foreach (var (type, l2, l3) in perks)
{
    var g = run.Guests.First(x => x.Name == type);
    g.Level2 = l2;
    g.Level3 = l3;
}

// Shop: a blank card gets dearer with every card bought over the run, so does a card file slot.
run.Shop.Catalog.RemoveAll(l => l.Kind is ShopLotKind.GuestCard or ShopLotKind.CardFileSlot);
run.Shop.Catalog.Add(new ShopLot { Name = "Карта гостя", Kind = ShopLotKind.GuestCard, Price = 80, PriceStep = 40, Weight = 1.5f,
    Sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ShopSprites + "Shop_CardPack.png") });
run.Shop.Catalog.Add(new ShopLot { Name = "Место в картотеке", Kind = ShopLotKind.CardFileSlot, Price = 120, PriceStep = 60, Weight = 0.8f,
    Sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ShopSprites + "Shop_CapExpansion.png") });
run.Shop.LotsPerEvening = 6;

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
var missing = run.Shop.Catalog.Where(l => l.Sprite == null).Select(l => l.Name);
return $"names {r.Names.Count}, perks for {perks.Length} types, catalog {run.Shop.Catalog.Count} lots ({run.Shop.LotsPerEvening} an evening)" +
       (missing.Any() ? ", NO SPRITE: " + string.Join(", ", missing) : "");
