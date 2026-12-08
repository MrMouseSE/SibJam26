using System.Threading;
using Cysharp.Threading.Tasks;
using RunScripts;

namespace ShopScripts
{
    /// <summary>Dev / CLI auto-play only: shops like the Balance Simulator bot (ShopMechanic.BotChoice).</summary>
    public class AutoShopInput : IShopInput
    {
        private readonly RunDescription _run;

        public AutoShopInput(RunDescription run)
        {
            _run = run;
        }

        public UniTask<int> NextChoice(ShopOffer offer, RunState run, PlaceState place, CancellationToken ct) =>
            UniTask.FromResult(ShopMechanic.BotChoice(_run, run, place, offer));
    }
}
