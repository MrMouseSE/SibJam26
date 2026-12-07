using System.Threading;
using Cysharp.Threading.Tasks;
using RunScripts;

namespace ShopScripts
{
    /// <summary>Dev / CLI auto-play only: shops like the Balance Simulator bot (ShopMechanic.BotChoice).</summary>
    public class AutoShopInput : IShopInput
    {
        public UniTask<int> NextChoice(ShopOffer offer, PlaceState place, CancellationToken ct) =>
            UniTask.FromResult(ShopMechanic.BotChoice(place, offer));
    }
}
