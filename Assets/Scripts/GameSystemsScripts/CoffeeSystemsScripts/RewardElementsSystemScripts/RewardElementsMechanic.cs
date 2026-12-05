using CoffeeScripts.ElementsInventoryScripts;
using GameScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.GameStateScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelCompleteScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RewardElementsSystemScripts
{
    public class RewardElementsMechanic : IGameMechanic
    {
        public RewardElementsComponent Component;
        private readonly LevelCompleteComponent _levelComplete;
        private readonly LevelHandlerComponent _levelHandler;
        private readonly ElementsHandComponent _hand;
        private readonly GameStateMechanic _gameState;

        public RewardElementsMechanic(RewardElementsComponent component, LevelCompleteComponent levelComplete,
            LevelHandlerComponent levelHandler, ElementsHandComponent hand, GameStateMechanic gameState)
        {
            Component = component;
            _levelComplete = levelComplete;
            _levelHandler = levelHandler;
            _hand = hand;
            _gameState = gameState;
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (_levelComplete.IsLevelCompleted)
            {
                var levelAchievementDescription = _levelHandler.GetLevelAchievementDescription();
                foreach (var bonus in levelAchievementDescription.BonusElementsForAchieved)
                {
                    ElementsStaticInventory.AddElementToInventory(bonus.ElementName);
                }
                _hand.IsValuesUpdateNeed = true;
                _hand.AddHandSlotCapacityValue = levelAchievementDescription.AdditionalHandSlot;
                _hand.AddSwapCountValue = levelAchievementDescription.AdditionalSwap;
            }
            _gameState.ChangeState(GameStates.ChangeLevel);
        }

        public void DisposeMechanic()
        {
        }
    }
}
