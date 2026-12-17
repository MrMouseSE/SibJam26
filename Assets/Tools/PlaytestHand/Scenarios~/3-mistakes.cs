using System.Collections;
using System.Linq;
using GameScripts;
using PointerScripts;
using StationScripts;
using PlaytestHand;
IEnumerator Scenario()
{
    yield return Hand.NewGame();
    var ctx = Hand.Ctx;
    yield return Hand.Until(() => Hand.Stage == GameStates.TakeOrder && ctx.ActionClock.Day.Queue.Count > 0, "a guest");
    yield return Hand.Take(Hand.SlotFor("Эспрессо", -1));

    // 1. wrong carries: refused with a reason, no tick spent
    yield return Hand.Refused(DragItemKind.Portafilter, StationId.Extract);
    yield return Hand.Refused(DragItemKind.Portafilter, StationId.Tamp);
    yield return Hand.Refused(DragItemKind.Cup, StationId.Serve);
    yield return Hand.Refused(DragItemKind.CoffeeJar, StationId.Steam);

    // 2. the grinder off the jar's setting narrows the window; the shot held to the end is burnt
    yield return Hand.Step(StationId.TakeCoffee);
    var target = Hand.Drink.Values[DrinkValues.GrindTarget];
    Hand.DialAt = target > 0.5f ? target - 0.3f : target + 0.3f;
    Hand.Burn = true;
    foreach (var step in new[] { StationId.Grind, StationId.Tamp, StationId.Extract }) yield return Hand.Step(step);
    Hand.Note($"defects {string.Join(",", Hand.Drink.Defects)}; ticket: {ctx.CounterView.Container.Ticket.text.Replace("\n", " | ")}");

    // 3. the redo: the cup in the bin takes the defect away; everything needed is back on the counter
    yield return Hand.Trash(Hand.Item(DragItemKind.Cup));
    Hand.Note($"defects after the bin: [{string.Join(",", Hand.Drink.Defects)}]");
    foreach (var kind in new[] { DragItemKind.Cup, DragItemKind.Portafilter, DragItemKind.Tamper, DragItemKind.CoffeeJar })
        Hand.Note($"{kind} grabbable: {Hand.Live<DragItem>().Any(d => d.Kind == kind && DragMechanic.CanGrab(d))}");
    Hand.DialAt = null;
    Hand.Burn = false;
    foreach (var step in new[] { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract }) yield return Hand.Step(step);
    Hand.Note($"defects after the redo: [{string.Join(",", Hand.Drink.Defects)}]; ticket: {ctx.CounterView.Container.Ticket.text.Replace("\n", " | ")}");
    yield return Hand.Serve();
    Hand.Note("stock: " + Hand.StockLine());
    yield return Hand.AnswerPanels(false);
}
Hand.Run(Scenario());
return "started";
