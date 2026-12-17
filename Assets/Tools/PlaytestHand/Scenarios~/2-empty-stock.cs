using System.Collections;
using System.Linq;
using GameScripts;
using PointerScripts;
using StationScripts;
using GameFlowScripts;
using PlaytestHand;
IEnumerator Scenario()
{
    yield return Hand.NewGame();
    var ctx = Hand.Ctx;
    var stock = ctx.RunMechanic.Place.Stock;
    var glace = ctx.Run.Menu.First(m => m.Name == "Гляссе");
    ctx.RunMechanic.Run.Recipes.Add(ctx.Run.Menu.IndexOf(glace));   // the cafe of the glacé: its recipe is open
    stock.CupIngredients[glace.Ingredient] = 0;                       // no ice cream left
    Hand.Note($"glacé steps {string.Join(" → ", glace.Steps)}; ice cream (ingredient {glace.Ingredient}) set to 0");

    // 1. glacé without ice cream: the cup is refused at the latte spot, nothing hangs, water instead
    yield return Hand.Until(() => Hand.Stage == GameStates.TakeOrder && ctx.ActionClock.Day.Queue.Count > 0, "a guest");
    yield return Hand.Take(Hand.SlotFor("Гляссе", -1));
    foreach (var step in glace.Steps.TakeWhile(s => s != StationId.AddToCup)) yield return Hand.Step(step);
    var ticks = Hand.TicksLeft;
    yield return Hand.Drag(Hand.Item(DragItemKind.Cup), Hand.Station(StationId.LatteArt));
    yield return Hand.Frames(10);
    Hand.Note($"cup → latte spot: refused «{ctx.Notes[FlowNote.Refused]}», ticks {ticks} → {Hand.TicksLeft}, focused {ctx.Focus.IsFocused}");
    yield return Hand.EmergencyWater();
    yield return Hand.Serve();
    Hand.Note("stock after: " + Hand.StockLine());
    yield return Hand.AnswerPanels(false);

    // 2. refusal: the next guest is sent away
    yield return Hand.Until(() => Hand.Stage == GameStates.TakeOrder && ctx.ActionClock.Day.Queue.Count > 0, "a guest");
    var hype = ctx.RunMechanic.Place.Hype;
    yield return Hand.Take(0);
    yield return Hand.Click(Hand.Station(StationId.Refuse));
    yield return Hand.Until(() => Hand.Stage != GameStates.Prepare, "the refusal");
    Hand.Note($"refused: stage {Hand.Stage}, refused today {ctx.ActionClock.Day.Refused}, hype {hype:0.0} → {ctx.RunMechanic.Place.Hype:0.0}");
    yield return Hand.Frames(10);

    // 3. the last coffee portion, the cup in the bin: the redo has no coffee, the spent portion is not returned
    for (var i = 0; i < stock.Jars.Count; i++) stock.Jars[i] = i == 0 ? 1 : 0;
    ctx.PantryViewMechanic.ShowStock(stock);
    yield return Hand.Until(() => Hand.Stage == GameStates.TakeOrder && ctx.ActionClock.Day.Queue.Count > 0, "a guest");
    yield return Hand.Take(Hand.SlotFor("Эспрессо", -1));
    Hand.Note("before: " + Hand.StockLine());
    foreach (var step in new[] { StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract }) yield return Hand.Step(step);
    Hand.Note("after the shot: " + Hand.StockLine());
    yield return Hand.Trash(Hand.Item(DragItemKind.Cup));
    Hand.Note("after the bin: " + Hand.StockLine() + $"; ticket: {ctx.CounterView.Container.Ticket.text.Replace("\n", " | ")}");
    var jars = Hand.Live<DragItem>().Where(d => d.Kind == DragItemKind.CoffeeJar).ToList();
    Hand.Note($"coffee jars grabbable: {jars.Count(DragMechanic.CanGrab)} of {jars.Count}; cup grabbable: {DragMechanic.CanGrab(Hand.Item(DragItemKind.Cup))}");
    yield return Hand.EmergencyWater();
    yield return Hand.Serve();
    Hand.Note("end: " + Hand.StockLine());
    yield return Hand.AnswerPanels(false);
}
Hand.Run(Scenario());
return "started";
