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

foreach (var m in run.Menu) m.Starter = m.Name is "Эспрессо" or "Американо" or "Капучино";
foreach (var m in run.Menu.Where(m => m.Name is "Эспрессо" or "Американо" or "Капучино" or "Макиато" or "Латте")) m.Weight = 1f;
run.SignatureRecipeWeight = 3f;

// cafe -> its signature recipe (Docs/Levels.md, «Фишка»); empty — the recipe needs a step that does not exist yet
var signature = new Dictionary<string, string>
{
    { "Первая чашка", "" },               // забег начинается с трёх стартовых (владелец, 2026-12-14)
    { "Бирюзовая аптека", "Ристретто" },  // крепкий эспрессо «от всего»
    { "Синяя пластинка", "Латте" },       // вечерние и десертные
    { "Оранжерея", "" },                  // лавандовый латте — «Добавить в чашку»
    { "Перрон", "Кортадо" },              // «в дорогу»: маленький и быстрый
    { "Сдоба", "" },                      // мокко — «Добавить в чашку»: шоколад
    { "Читальня", "Лунго" },              // долгий напиток «на главу»
    { "Старая мельница", "" },            // кофе жерновами — свой помол
    { "Урожайный амбар", "" },            // пряный латте с мёдом — «Добавить в чашку»
    { "Причал", "Доппио" },               // крепкий «вахтенный»
    { "Шестерёнка", "Большой латте" },    // большие порции
    { "Ратуша", "Флэт уайт" },            // «протокольный»: безупречный налив
    { "Кампус", "" },                     // рецепт студентов — эксперимент
    { "Пляж", "Гляссе" },                 // холодный кофе с мороженым — «Добавить в чашку»
    { "Каток", "" },                      // какао, пряные — «Добавить в чашку»
    { "Стадион", "Макиато" },             // быстрый напиток для перерыва
    { "За кулисами", "" },                // кон панна — «Добавить в чашку»: сливки
    { "Аэроклуб", "" },                   // эспрессо-тоник — «Добавить в чашку»: тоник, лёд
    { "Облако", "" },                     // пуровер — станция заваривания
    { "Звездочёт", "" },                  // авторский рецепт сети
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
