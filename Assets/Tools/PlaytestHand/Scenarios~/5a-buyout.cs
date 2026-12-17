using System.Collections;
using System.Linq;
using GameScripts;
using PointerScripts;
using PlaytestHand;
var ctx = Hand.Ctx;
string Screen() { var c = ctx.RunScreenView.Container; return $"{c.Title.text} | {c.Body.text.Replace("\n", " ")} [{c.ButtonLabel.text}]"; }
string PlaceName(int node) { var n = ctx.RunMechanic.Run.Map[node]; var p = ctx.Run.Places[n.Place]; return $"{p.Name} (act {p.Act}, step {n.Step})"; }
IEnumerator ScreenOk()
{
    yield return Hand.Until(() => Hand.HasControl(ControlId.RunScreenOk), "the screen");
    Hand.Note("screen: " + Screen());
    yield return Hand.Click(Hand.Control(ControlId.RunScreenOk));
    yield return Hand.Frames(5);
}
/// a day with the buyout money: the evening of a buyout has no shop
IEnumerator BuyOutToday()
{
    yield return Hand.Until(() => Hand.Stage == GameStates.TakeOrder || Hand.Stage == GameStates.Prepare, "the shift", 60f);
    ctx.RunMechanic.Place.Wallet = 999999;
    Hand.Note($"cafe {ctx.Run.Places[ctx.RunMechanic.Run.PlaceIndex].Name}: wallet set to 999999 for the scenario");
    yield return Hand.Until(() => Hand.Stage == GameStates.NextPlace || Hand.Stage == GameStates.Victory, "the buyout", 240f);
}

IEnumerator Scenario()
{
    yield return Hand.NewGame();
    Hand.AutoShifts();
    yield return BuyOutToday();
    yield return ScreenOk();
    yield return Hand.Until(() => Hand.Stage == GameStates.ChooseNextPlace, "the map");
    var r = ctx.RunMechanic.Run;
    Hand.Note($"map: bought out {r.BoughtOut}, path [{string.Join(",", r.Path)}], roads forward: {string.Join(", ", MapScripts.MapMechanic.Next(r).Select(PlaceName))}; saved {System.IO.File.Exists(System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "run.json"))}");
}
Hand.Run(Scenario());
return "started";
