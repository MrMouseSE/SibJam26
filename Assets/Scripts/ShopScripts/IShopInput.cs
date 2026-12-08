using System.Threading;
using Cysharp.Threading.Tasks;
using RunScripts;

namespace ShopScripts
{
    /// <summary>The player's next move in the shop: a lot index to buy (only one that CanBuy), or ShopMechanic.Close.</summary>
    public interface IShopInput
    {
        UniTask<int> NextChoice(ShopOffer offer, RunState run, PlaceState place, CancellationToken ct);
    }
}
