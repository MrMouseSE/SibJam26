using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;

namespace GameSystemsScripts.ScoreViewScripts.LevelViewScripts
{
    public class LevelViewMechanic
    {
        public LevelViewComponent Component;
        private readonly LevelHandlerComponent _levelHandler;
        private readonly InterfaceScoreMechanic _interfaceScore;

        public LevelViewMechanic(LevelViewComponent component, LevelHandlerComponent levelHandler,
            InterfaceScoreMechanic interfaceScore)
        {
            Component = component;
            _levelHandler = levelHandler;
            _interfaceScore = interfaceScore;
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

        public void Show()
        {
            var day = _levelHandler.DaysDescription.DaysAchievementsDescriptions[_levelHandler.Day];
            Component.Container.DayIndex.text = day.DayIndex.ToString();
            var level = day.LevelsAchievements[_levelHandler.Level];
            Component.Container.LevelIndex.text = level.Level.ToString();
            ShowRequiredScore();
        }
    }
}
