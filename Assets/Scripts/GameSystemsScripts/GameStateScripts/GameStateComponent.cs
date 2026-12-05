using System.Collections.Generic;
using GameScripts;

namespace GameSystemsScripts.GameStateScripts
{
    public class GameStateComponent
    {
        public const int HistoryLength = 10;

        public GameStates CurrentGameState;
        public GameStates PreviousGameState;

        /// <summary>Last transitions, oldest first: "From -> To (frame N)".</summary>
        public readonly Queue<string> History = new Queue<string>();
    }
}
