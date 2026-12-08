using System.Threading;
using Cysharp.Threading.Tasks;

namespace RegularsScripts
{
    /// <summary>The player's answer on the card panel: true is the first button (hand out / raise).</summary>
    public interface ICardInput
    {
        UniTask<bool> Answer(CardQuestion question, CancellationToken ct);
    }
}
