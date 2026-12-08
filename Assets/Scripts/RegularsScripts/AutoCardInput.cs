using System.Threading;
using Cysharp.Threading.Tasks;

namespace RegularsScripts
{
    /// <summary>Dev / CLI auto-play only: like the Balance Simulator bot, hands out every card, always raises the level and invites.</summary>
    public class AutoCardInput : ICardInput
    {
        public UniTask<bool> Answer(CardQuestion question, CancellationToken ct) => UniTask.FromResult(true);
    }
}
