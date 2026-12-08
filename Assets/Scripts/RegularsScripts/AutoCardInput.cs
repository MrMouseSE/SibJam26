using System.Threading;
using Cysharp.Threading.Tasks;

namespace RegularsScripts
{
    /// <summary>Dev / CLI auto-play only: like the Balance Simulator bot, hands out every card and always raises the level.</summary>
    public class AutoCardInput : ICardInput
    {
        public UniTask<bool> Answer(CardQuestion question, CancellationToken ct) => UniTask.FromResult(true);
    }
}
