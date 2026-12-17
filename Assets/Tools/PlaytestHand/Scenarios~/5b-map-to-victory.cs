using System.Collections;
using System.Linq;
using GameScripts;
using PointerScripts;
using MapScripts;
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
    // the reopened game: «Новая игра» continues the saved run on the map
    yield return Hand.Until(() => Hand.Stage == GameStates.StartGame, "the main menu");
    yield return Hand.Frames(10);
    var button = ctx.StartGameMechanic.Component.ButtonContainer;
    button.SendMessage("OnMouseDown"); yield return Hand.Frames(3); button.SendMessage("OnMouseUp");
    yield return Hand.Until(() => Hand.Stage == GameStates.ChooseNextPlace, "the map after the restart", 60f);
    var r = ctx.RunMechanic.Run;
    Hand.Note($"reopened on the map: bought out {r.BoughtOut}, path [{string.Join(",", r.Path)}]");
    Hand.AutoShifts();
    var steps = MapMechanic.Steps(r.Map);
    while (true)
    {
        yield return Hand.Until(() => Hand.Stage == GameStates.ChooseNextPlace, "the map", 60f);
        var next = MapMechanic.Next(ctx.RunMechanic.Run);
        var step = ctx.RunMechanic.Run.Map[next[0]].Step;
        Hand.Note($"step {step} of {steps - 1}: roads {string.Join(", ", next.Select(PlaceName))}");
        // a cafe not on a road forward: the click does nothing
        var wrong = Enumerable.Range(0, ctx.RunMechanic.Run.Map.Count).Where(i => !next.Contains(i) && Hand.Live<ClickTarget>().Any(t => t.Control == ControlId.MapNode && t.Index == i)).ToList();
        if (wrong.Count > 0)
        {
            yield return Hand.Click(Hand.Control(ControlId.MapNode, wrong[0]));
            yield return Hand.Frames(15);
            Hand.Note($"click on {PlaceName(wrong[0])} (not forward): stage {Hand.Stage}");
        }
        var pick = next[next.Count - 1];
        yield return Hand.Click(Hand.Control(ControlId.MapNode, pick));
        yield return Hand.Until(() => Hand.Stage != GameStates.ChooseNextPlace, "the move");
        Hand.Note($"moved to {PlaceName(pick)}: place {ctx.RunMechanic.Run.PlaceIndex}, path [{string.Join(",", ctx.RunMechanic.Run.Path)}]");
        yield return BuyOutToday();
        if (Hand.Stage == GameStates.Victory) break;
        yield return ScreenOk();
    }
    yield return ScreenOk();
    yield return Hand.Until(() => Hand.Stage == GameStates.StartGame, "the main menu after the victory");
    Hand.Note($"main menu; save exists {System.IO.File.Exists(System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "run.json"))}");
    var oldSeed = ctx.RunMechanic.Run.Seed;
    yield return Hand.NewGame();
    var n = ctx.RunMechanic.Run;
    Hand.Note($"new run: place {n.PlaceIndex}, bought out {n.BoughtOut}, path [{string.Join(",", n.Path)}], cards {n.Cards.Count}, map seed {oldSeed} → {n.Seed}");
}
Hand.Run(Scenario());
return "started";
