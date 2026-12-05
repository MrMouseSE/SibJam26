using GameScripts;
using GameSystemsScripts.GameStateScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;

namespace GameSystemsScripts.ScoreViewScripts.LevelViewScripts
{
    public class LevelViewMechanic : IGameMechanic
    {
        public LevelViewComponent Component;
        private readonly LevelHandlerComponent _levelHandler;
        private readonly InterfaceScoreMechanic _interfaceScore;
        private readonly GameStateMechanic _gameState;

        public LevelViewMechanic(LevelViewComponent component, LevelHandlerComponent levelHandler,
            InterfaceScoreMechanic interfaceScore, GameStateMechanic gameState)
        {
            Component = component;
            _levelHandler = levelHandler;
            _interfaceScore = interfaceScore;
            _gameState = gameState;
        }

        public void SetViewContainer(LevelViewContainer container)
        {
            Component.Container = container;
            Component.Container.DayIndex.text = "1";
            Component.Container.LevelIndex.text = "1";
        }

        public void ShowRequiredScore()
        {
            _interfaceScore.ShowRequiredScore();
        }

        public void UpdateMechanic(float deltaTime)
        {
            var day = _levelHandler.DaysDescription.DaysAchievementsDescriptions[_levelHandler.Day];
            Component.Container.DayIndex.text = day.DayIndex.ToString();
            var level = day.LevelsAchievements[_levelHandler.Level];
            Component.Container.LevelIndex.text = level.Level.ToString();
            _gameState.ChangeState(GameStates.DrawElements);
            ShowRequiredScore();
        }

        public void DisposeMechanic()
        {
        }
    }
}
