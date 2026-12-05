using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.CalculateResultSystemScripts;
using GameSystemsScripts.GameStateScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;

namespace GameSystemsScripts.LevelsSystemScripts.LevelCompleteScripts
{
    public class LevelCompleteMechanic : IGameMechanic
    {
        public LevelCompleteComponent Component;
        private readonly CalculateResultComponent _calculateResult;
        private readonly LevelHandlerComponent _levelHandler;
        private readonly GameStateMechanic _gameState;

        public LevelCompleteMechanic(LevelCompleteComponent component, CalculateResultComponent calculateResult,
            LevelHandlerComponent levelHandler, GameStateMechanic gameState)
        {
            Component = component;
            _calculateResult = calculateResult;
            _levelHandler = levelHandler;
            _gameState = gameState;
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (_calculateResult.ResultValue >
                Component.DaysDescription.DaysAchievementsDescriptions[_levelHandler.Day].
                    LevelsAchievements[_levelHandler.Level].LevelScoreToAchieve)
            {
                Component.IsLevelCompleted = true;
            }
            _gameState.ChangeState(GameStates.RewardElements);
            //TODO: not complete restart levels
        }

        public void DisposeMechanic()
        {
        }
    }
}
