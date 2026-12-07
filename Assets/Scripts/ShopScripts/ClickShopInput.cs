using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using PointerScripts;
using RunScripts;

namespace ShopScripts
{
    /// <summary>The player clicks a lot to buy it or "Открыть смену" to close the shop; lots that cannot be bought do not react.</summary>
    public class ClickShopInput : IShopInput
    {
        private readonly PointerComponent _pointer;
        private readonly FrameClock _clock;

        public ClickShopInput(PointerComponent pointer, FrameClock clock)
        {
            _pointer = pointer;
            _clock = clock;
        }

        public async UniTask<int> NextChoice(ShopOffer offer, PlaceState place, CancellationToken ct)
        {
            while (true)
            {
                await _clock.NextFrame(ct);
                var target = _pointer.Clicked;
                if (target == null || target.Kind != ClickTargetKind.Control) continue;
                if (target.Control == ControlId.ShopClose) return ShopMechanic.Close;
                var index = ShopMechanic.LotIndex(target.Control);
                if (index >= 0 && index < offer.Lots.Count && ShopMechanic.CanBuy(place, offer, index)) return index;
            }
        }
    }
}
