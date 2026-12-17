using System.Collections;
using GameScripts;
using PlaytestHand;
IEnumerator Scenario()
{
    yield return Hand.NewGame();
    foreach (var (name, milk) in new[] { ("Эспрессо", (int?)null), ("Американо", null), ("Капучино", 1) })
    {
        yield return Hand.Until(() => Hand.Stage == GameStates.TakeOrder && Hand.Ctx.ActionClock.Day.Queue.Count > 0, "a guest");
        var slot = Hand.SlotFor(name, milk);
        Hand.Note("stock before: " + Hand.StockLine());
        yield return Hand.Order(slot);
        Hand.Note("stock after:  " + Hand.StockLine());
        yield return Hand.AnswerPanels(false);
    }
}
Hand.Run(Scenario());
return "started";
