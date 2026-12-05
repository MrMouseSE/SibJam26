using GameSystemsScripts.CoffeeSystemsScripts.CalculateResultSystemScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;

namespace GameSystemsScripts.LevelsSystemScripts.LevelCompleteScripts
{
    public class LevelCompleteMechanic
    {
        public LevelCompleteComponent Component;
        private readonly CalculateResultComponent _calculateResult;
        private readonly LevelHandlerComponent _levelHandler;

        public LevelCompleteMechanic(LevelCompleteComponent component, CalculateResultComponent calculateResult,
            LevelHandlerComponent levelHandler)
        {
            Component = component;
            _calculateResult = calculateResult;
            _levelHandler = levelHandler;
        }

        public bool IsCompleted()
        {
            Component.IsLevelCompleted = _calculateResult.ResultValue >
                Component.DaysDescription.DaysAchievementsDescriptions[_levelHandler.Day].
                    LevelsAchievements[_levelHandler.Level].LevelScoreToAchieve;
            return Component.IsLevelCompleted;
        }
    }
}
