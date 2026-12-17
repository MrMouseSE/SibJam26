using System;
using System.Collections;
using System.Linq;
using GameScripts;
using PointerScripts;
using ShopScripts;
using PlaytestHand;
var ctx = Hand.Ctx;
string Cards() => string.Join("; ", ctx.RunMechanic.Run.Cards.Select(c => $"{c.Name} L{c.Level} {c.Stamps}/{c.Orders.Count}"));
string RunLine() { var r = ctx.RunMechanic.Run; return $"cards [{Cards()}] blank {r.BlankCards} bought {r.CardsBought} cap {r.RegularsCap} recipes {r.Recipes.Count} days {r.TotalDays}"; }
string Screen() { var c = ctx.RunScreenView.Container; return $"{c.Title.text} | {c.Body.text.Replace("\n", " ")} [{c.ButtonLabel.text}]"; }
string invited = null; int invitedDay = -1; string taken = null; int takenDay = -1; bool rigged = false; int evenings = 0;

IEnumerator Panel(bool yes) { yield return Hand.Until(() => Hand.HasControl(yes ? ControlId.CardYes : ControlId.CardNo), "the panel"); yield return Hand.Click(Hand.Control(yes ? ControlId.CardYes : ControlId.CardNo)); yield return Hand.Frames(5); }

IEnumerator Evening()
{
    yield return Hand.Until(() => Hand.HasControl(ControlId.ShopClose) && Hand.Shop.Offer != null, "the shop");
    evenings++;
    var place = ctx.RunMechanic.Place; var run = ctx.RunMechanic.Run; var offer = Hand.Shop.Offer;
    Hand.Note($"evening {evenings}: wallet {place.Wallet}; cards [{Cards()}]; lots: {string.Join(", ", offer.Lots.Select((l, i) => $"{i}:{l.Name} {l.Price}{(offer.IsShelf(i) ? " shelf" : "")}"))}");
    if (evenings == 1)
    {
        // a shelf coffee jar: the wallet and the stock change once
        var i = Enumerable.Range(0, offer.Lots.Count).First(k => offer.IsShelf(k) && offer.Lots[k].Kind == ShopLotKind.CoffeeJar);
        var lot = offer.Lots[i]; var w = place.Wallet; var jars = place.Stock.Jars[lot.Index];
        yield return Hand.Click(Hand.Control(ShopMechanic.ShelfControl(i - offer.Drawn)));
        yield return Hand.Frames(5);
        Hand.Note($"bought {lot.Name}: wallet {w} → {place.Wallet} (price {ShopMechanic.Price(lot, run)}), jar {lot.Index} {jars} → {place.Stock.Jars[lot.Index]} (+{lot.Portions})");
        var card = Enumerable.Range(0, offer.Drawn).FirstOrDefault(k => offer.Lots[k].Kind == ShopLotKind.GuestCard && ShopMechanic.CanBuy(ctx.Run, run, place, offer, k), -1);
        if (card >= 0)
        {
            w = place.Wallet; var blank = run.BlankCards;
            yield return Hand.Click(Hand.Control(ShopMechanic.LotControl(card)));
            yield return Hand.Frames(5);
            Hand.Note($"bought a blank card: wallet {w} → {place.Wallet}, blank {blank} → {run.BlankCards}, bought {run.CardsBought}");
        }
    }
    // like a player: coffee and milk for tomorrow from the shelf while the money lasts
    foreach (var kind in new[] { ShopLotKind.CoffeeJar, ShopLotKind.CoffeeJar, ShopLotKind.MilkCarton })
    {
        var k = Enumerable.Range(0, offer.Lots.Count).First(x => offer.IsShelf(x) && offer.Lots[x].Kind == kind);
        if (!ShopMechanic.CanBuy(ctx.Run, run, place, offer, k)) continue;
        yield return Hand.Click(Hand.Control(ShopMechanic.ShelfControl(k - offer.Drawn)));
        yield return Hand.Frames(3);
    }
    Hand.Note("after the shop: " + Hand.StockLine());
    if (ctx.RunMechanic.Run.BlankCards == 0 && ctx.RunMechanic.Run.Cards.Count == 0) { ctx.RunMechanic.Run.BlankCards = 1; Hand.Note("no card for sale or money: a blank card given for the scenario"); }
    yield return Hand.Click(Hand.Control(ControlId.ShopClose));
    yield return Hand.Frames(5);
}

IEnumerator Director(Func<bool> done)
{
    while (!done())
    {
        var day = ctx.RunMechanic.Place.Day;
        // a card one stamp from full, once: its next order raises the full-card panel
        if (!rigged && day >= 2 && ctx.RunMechanic.Run.Cards.Count > 0 && Hand.Stage == GameStates.TakeOrder)
        {
            var c = ctx.RunMechanic.Run.Cards[0]; c.Stamps = c.Orders.Count - 1; rigged = true;
            Hand.Note($"{c.Name}: stamps set to {c.Stamps}/{c.Orders.Count} for the scenario");
        }
        switch (Hand.Stage)
        {
            case GameStates.RegularCard:
                var g = ctx.ActionClock.Day.AtCounter;
                if (g?.Card != null && g.Card.IsFull)
                {
                    taken = g.Card.Name; takenDay = day;
                    Hand.Note($"{taken}'s card is full: take it back");
                    yield return Panel(false);
                    Hand.Note($"after: cards [{Cards()}], coming today [{string.Join(",", ctx.ActionClock.Day.RegularsComing.Select(r => r.Card.Name))}]");
                }
                else { Hand.Note($"a blank card to {g?.Type.Name}"); yield return Panel(true); Hand.Note($"cards [{Cards()}]"); }
                break;
            case GameStates.Invite:
                if (invited == null) { invited = ctx.ActionClock.Day.AtCounter.Card.Name; invitedDay = day; Hand.Note($"invite {invited} for tomorrow"); yield return Panel(true); }
                else yield return Panel(false);
                break;
            case GameStates.Evening:
                yield return Evening();
                break;
            case GameStates.RetryWeek:
                // the retried week waits for a click on its first guest: its start is read before anything is served
                typeof(GameStartupScripts.GameContext).GetField("<OrderStation>k__BackingField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    .SetValue(ctx, new StationScripts.ClickOrderStation(ctx.Pointer, ctx.Clock));
                goto case GameStates.NextPlace;
            case GameStates.NextPlace:
                yield return Hand.Until(() => Hand.HasControl(ControlId.RunScreenOk), "the screen");
                Hand.Note("screen: " + Screen());
                yield return Hand.Click(Hand.Control(ControlId.RunScreenOk));
                yield return Hand.Until(() => Hand.Stage != GameStates.RetryWeek && Hand.Stage != GameStates.NextPlace, "past the screen");
                break;
        }
        yield return null;
    }
}

IEnumerator Scenario()
{
    yield return Hand.NewGame();
    Hand.AutoShifts();
    var r = ctx.RunMechanic;
    typeof(RunScripts.PlaceState).GetField("BuyoutPrice").SetValue(r.Place, 1000000);   // this week cannot be bought out
    var start = RunLine(); var startStock = Hand.StockLine(); var seed = r.Place.WeekSeed;
    Hand.Note($"week start: {start}; {startStock}; buyout set to 1000000 for the scenario");
    yield return Director(() => Hand.Stage == GameStates.StartWeek || (Hand.Stage == GameStates.TakeOrder && r.Place.WeekSeed != seed));
    yield return Hand.Until(() => Hand.Stage == GameStates.TakeOrder || Hand.Stage == GameStates.Shift, "the retried week");
    Hand.Note($"retried week: {RunLine()}; {Hand.StockLine()}; day {r.Place.Day}; seed {seed} → {r.Place.WeekSeed}; buyout {r.Place.BuyoutPrice}");
    Hand.Note($"rollback check: run {(RunLine() == start ? "= week start" : "DIFFERS: " + start)}, stock {(Hand.StockLine() == startStock ? "= week start" : "DIFFERS: " + startStock)}");
    var byDay = Hand.Visits.Where(v => v.Card != null).GroupBy(v => (v.Day, v.Card)).Select(x => $"day {x.Key.Day + 1} {x.Key.Card} ×{x.Count()}");
    Hand.Note($"regular visits: {string.Join(", ", byDay)}; invited {invited} on day {invitedDay + 1}; taken {taken} on day {takenDay + 1}");
    Hand.Note($"visits after the card was taken: {Hand.Visits.Count(v => v.Card == taken && v.Day == takenDay) } that day (the visit that filled it included)");
}
Hand.Run(Scenario());
return "started";
