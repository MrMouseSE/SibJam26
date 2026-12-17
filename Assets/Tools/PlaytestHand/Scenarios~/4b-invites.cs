using System;
using System.Collections;
using System.Linq;
using GameScripts;
using PointerScripts;
using ShopScripts;
using PlaytestHand;
var ctx = Hand.Ctx;
string Cards() => string.Join("; ", ctx.RunMechanic.Run.Cards.Select(c => $"{c.Name} L{c.Level} {c.Stamps}/{c.Orders.Count}{(c.Invited ? " invited" : "")}"));
IEnumerator Panel(bool yes) { yield return Hand.Until(() => Hand.HasControl(yes ? ControlId.CardYes : ControlId.CardNo), "the panel"); yield return Hand.Click(Hand.Control(yes ? ControlId.CardYes : ControlId.CardNo)); yield return Hand.Frames(5); }
var invited = new System.Collections.Generic.List<(string Name, int Day)>();
int loggedDay = -1;
IEnumerator Scenario()
{
    yield return Hand.NewGame();
    Hand.AutoShifts();
    ctx.RunMechanic.Run.BlankCards = 2;
    ctx.Run.Regulars.InviteSecondVisitChance = 1f;   // in memory only: an invited regular always comes twice
    Hand.Note("two blank cards and a sure second visit, for the scenario");
    while (ctx.RunMechanic.Place.Day < 3)
    {
        var day = ctx.RunMechanic.Place.Day;
        if (day != loggedDay && Hand.Stage == GameStates.TakeOrder)
        {
            loggedDay = day;
            Hand.Note($"day {day + 1} morning: cards [{Cards()}]; coming [{string.Join(", ", ctx.ActionClock.Day.RegularsComing.Select(r => $"{r.Card.Name}@{r.ArriveAt}"))}]");
        }
        switch (Hand.Stage)
        {
            case GameStates.RegularCard:
                var g = ctx.ActionClock.Day.AtCounter;
                var full = g?.Card != null && g.Card.IsFull;
                Hand.Note(full ? $"{g.Card.Name}'s card is full: raise" : $"a blank card to {g?.Type.Name}");
                yield return Panel(true);
                break;
            case GameStates.Invite:
                var name = ctx.ActionClock.Day.AtCounter.Card.Name;
                invited.Add((name, day));
                Hand.Note($"invite {name} for tomorrow");
                yield return Panel(true);
                break;
            case GameStates.Evening:
                yield return Hand.Until(() => Hand.HasControl(ControlId.ShopClose) && Hand.Shop.Offer != null, "the shop");
                var offer = Hand.Shop.Offer; var place = ctx.RunMechanic.Place; var run = ctx.RunMechanic.Run;
                foreach (var kind in new[] { ShopLotKind.CoffeeJar, ShopLotKind.CoffeeJar, ShopLotKind.MilkCarton })
                {
                    var k = Enumerable.Range(0, offer.Lots.Count).First(x => offer.IsShelf(x) && offer.Lots[x].Kind == kind);
                    if (!ShopMechanic.CanBuy(ctx.Run, run, place, offer, k)) continue;
                    yield return Hand.Click(Hand.Control(ShopMechanic.ShelfControl(k - offer.Drawn)));
                    yield return Hand.Frames(3);
                }
                yield return Hand.Click(Hand.Control(ControlId.ShopClose));
                yield return Hand.Frames(5);
                break;
        }
        yield return null;
    }
    var byDay = Hand.Visits.Where(v => v.Card != null).GroupBy(v => (v.Day, v.Card)).Select(x => $"day {x.Key.Day + 1} {x.Key.Card} ×{x.Count()}");
    Hand.Note($"regular visits: {string.Join(", ", byDay)}");
    Hand.Note($"invited: {string.Join(", ", invited.Select(i => $"{i.Name} on day {i.Day + 1}"))}");
}
Hand.Run(Scenario());
return "started";
