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
            if (_calculateResult.ResultValue >
                Component.DaysDescription.DaysAchievementsDescriptions[_levelHandler.Day].
                    LevelsAchievements[_levelHandler.Level].LevelScoreToAchieve)
            {
                Component.IsLevelCompleted = true;
            }
            //TODO: not complete restart levels
            return Component.IsLevelCompleted;
        }
    }
}
