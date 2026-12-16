// unity command script eval --file Tools/Data/recipes.cs --result-only
// The recipe progression (Docs/Progression.md, stage 1): RunDescription.Menu is the catalog. A run starts with the
// starters (espresso, americano, cappuccino); every cafe brings its signature recipe (PlaceInfo.Recipe), opened as
// soon as the cafe is chosen: the week there is already played with it, and its guests order it 3 times more often
// (SignatureRecipeWeight). The first recipes use the stations that exist; the cafes left empty wait for their recipe
// on a new step (the comments: «Добавить в чашку» — mocha, con panna…; a brewing station — tea, pour-over). The glace
// is the first recipe of «Добавить в чашку»: the shot, then a scoop of ice cream (AddToCupSettings.Items, Tools/Data/add_to_cup.cs).
// Idempotent: the five old recipes keep their menu indices (regular cards store indices), the new ones are appended
// once and updated by name. Then Tools/Data/cups.cs and Tools/Data/pour_milk.cs set their cups and pour bands.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using RunScripts;
using StationScripts;

const string RunPath = "Assets/Descriptions/Run/RunDescription.asset";
var run = AssetDatabase.LoadAssetAtPath<RunDescription>(RunPath);

DrinkRecipe Find(string name) => run.Menu.First(m => m.Name == name);
var espressoSteps = Find("Эспрессо").Steps;     // take coffee, grind, tamp, extract, serve
var pourSteps = Find("Капучино").Steps;          // … take milk, steam, pour milk, serve
var artSteps = Find("Латте").Steps;              // … take milk, steam, latte art, serve

// like: the closest old drink, its finished cup until the recipe has its own art (empty cups — Tools/Data/cups.cs)
void Recipe(string name, int price, List<StationId> steps, string like)
{
    var r = run.Menu.FirstOrDefault(m => m.Name == name);
    if (r == null) run.Menu.Add(r = new DrinkRecipe { Name = name });
    r.BasePrice = price;
    r.Steps = new List<StationId>(steps);
    r.Cup = Find(like).Cup;
    r.Starter = false;
    r.Weight = 1f;
}

Recipe("Ристретто", 45, espressoSteps, "Эспрессо");
Recipe("Кортадо", 40, pourSteps, "Макиато");
Recipe("Лунго", 30, espressoSteps, "Американо");
Recipe("Доппио", 55, espressoSteps, "Эспрессо");
Recipe("Большой латте", 65, artSteps, "Латте");
Recipe("Флэт уайт", 55, pourSteps, "Капучино");
var glaceSteps = new List<StationId>(espressoSteps);
glaceSteps.Insert(glaceSteps.IndexOf(StationId.Serve), StationId.AddToCup);
Recipe("Гляссе", 60, glaceSteps, "Латте");
Find("Гляссе").Ingredient = 0; // мороженое

// «Добавить в чашку» before the milk: the cup goes to the latte art spot twice (ingredient, then milk)
List<StationId> With(List<StationId> steps)
{
    var s = new List<StationId>(steps);
    var milk = s.Contains(StationId.LatteArt) ? s.IndexOf(StationId.LatteArt) : s.Contains(StationId.PourMilk) ? s.IndexOf(StationId.PourMilk) : s.IndexOf(StationId.Serve);
    s.Insert(milk, StationId.AddToCup);
    return s;
}
// name, price, steps, finished cup like, ingredient (Tools/Data/add_to_cup.cs)
foreach (var (name, price, steps, like, ingredient) in new (string, int, List<StationId>, string, int)[]
{
    ("Лавандовый латте", 75, With(artSteps), "Латте", 1),
    ("Мокко", 70, With(pourSteps), "Капучино", 2),
    ("Медовый латте", 75, With(artSteps), "Латте", 3),
    ("Пряный капучино", 65, With(pourSteps), "Капучино", 4),
    ("Кон панна", 60, With(espressoSteps), "Эспрессо", 5),
    ("Эспрессо-тоник", 60, With(espressoSteps), "Латте", 6),
    ("Бамбл", 65, With(espressoSteps), "Латте", 7),
})
{
    Recipe(name, price, steps, like);
    Find(name).Ingredient = ingredient;
}

// Five black drinks, five ways to make them (audit 2026-12-15, plan task 14): the espresso is the reference; the
// ristretto is a short shot (the green zone earlier on the gauge), the lungo a long one (later), the doppio a bigger
// dose (22 g — the same jar portion: one basket fill), the americano a shot topped up with hot water on the carafe
// (AddHotWater, before the serve). The validator keeps every shot reachable (RunDataValidator.ShotErrors).
foreach (var m in run.Menu)
{
    m.ShotShift = 0f;
    m.Dose = 0f;
}
Find("Ристретто").ShotShift = -0.2f;
Find("Лунго").ShotShift = 0.1f;
Find("Доппио").Dose = 22f;
var americano = Find("Американо");
americano.Steps = new List<StationId>(espressoSteps);
americano.Steps.Insert(americano.Steps.IndexOf(StationId.Serve), StationId.AddHotWater);
// follow-up audit 2026-12-15 § 25, plan task 19 (2026-12-16): at 15 the americano earned 7.4 a tick net of supplies
// against 14.1 for the espresso and 9.7 for the cappuccino (the other starters), with the top-up tick on top; 30 brings
// it level with the cappuccino and keeps the quick shots ahead
americano.BasePrice = 30;

// the three cafes that waited for a new station get a recipe on the steps that exist (owner, 2026-12-16):
// the mill — a double dose of fresh-ground coffee, a long shot and hot water; the cloud — the raf, steamed milk under
// whipped cream; the stargazer — the network's signature drink: a double dose, honey and the latte art, the dearest one
var millSteps = new List<StationId>(espressoSteps);
millSteps.Insert(millSteps.IndexOf(StationId.Serve), StationId.AddHotWater);
Recipe("Кофе жерновами", 50, millSteps, "Американо");
Find("Кофе жерновами").Dose = 22f;
Find("Кофе жерновами").ShotShift = 0.1f;
Recipe("Раф", 75, With(pourSteps), "Капучино");
Find("Раф").Ingredient = 5;            // взбитые сливки
Recipe("Звёздный латте", 90, With(artSteps), "Латте");
Find("Звёздный латте").Ingredient = 3; // мёд
Find("Звёздный латте").Dose = 22f;

foreach (var m in run.Menu) m.Starter = m.Name is "Эспрессо" or "Американо" or "Капучино";
foreach (var m in run.Menu.Where(m => m.Name is "Эспрессо" or "Американо" or "Капучино" or "Макиато" or "Латте")) m.Weight = 1f;
run.SignatureRecipeWeight = 3f;

// cafe -> its signature recipe (Docs/Levels.md, «Фишка»); empty — the recipe needs a step that does not exist yet
var signature = new Dictionary<string, string>
{
    { "Первая чашка", "" },               // забег начинается с трёх стартовых (владелец, 2026-12-14)
    { "Бирюзовая аптека", "Ристретто" },  // крепкий эспрессо «от всего»
    { "Синяя пластинка", "Латте" },       // вечерние и десертные
    { "Оранжерея", "Лавандовый латте" },  // травы и цветы из сада
    { "Перрон", "Кортадо" },              // «в дорогу»: маленький и быстрый
    { "Сдоба", "Мокко" },                 // десертный: какао + молоко
    { "Читальня", "Лунго" },              // долгий напиток «на главу»
    { "Старая мельница", "Кофе жерновами" }, // свой помол: двойная доза, долгий пролив, долив
    { "Урожайный амбар", "Медовый латте" }, // мёд с пасеки
    { "Причал", "Доппио" },               // крепкий «вахтенный»
    { "Шестерёнка", "Большой латте" },    // большие порции
    { "Ратуша", "Флэт уайт" },            // «протокольный»: безупречный налив
    { "Кампус", "Бамбл" },                // студенческий эксперимент: эспрессо на апельсиновом соке
    { "Пляж", "Гляссе" },                 // холодный кофе с мороженым — «Добавить в чашку»
    { "Каток", "Пряный капучино" },       // горячий пряный
    { "Стадион", "Макиато" },             // быстрый напиток для перерыва
    { "За кулисами", "Кон панна" },       // подача как представление: шапка сливок
    { "Аэроклуб", "Эспрессо-тоник" },     // «перед вылетом»: бодрящий холодный
    { "Облако", "Раф" },                  // «облако» взбитых сливок; пуровер — когда будет станция заваривания
    { "Звездочёт", "Звёздный латте" },    // авторский рецепт сети: самый дорогой
};
foreach (var place in run.Places)
{
    if (!signature.TryGetValue(place.Name, out var recipe)) throw new System.Exception($"recipes.cs: no line for the cafe «{place.Name}»");
    place.Recipe = recipe;
}

EditorUtility.SetDirty(run);
AssetDatabase.SaveAssets();
return $"menu {run.Menu.Count} (starters {string.Join(", ", run.Menu.Where(m => m.Starter).Select(m => m.Name))}); " +
       string.Join(", ", run.Places.Where(p => p.Recipe != "").Select(p => $"{p.Name} → {p.Recipe}"));
