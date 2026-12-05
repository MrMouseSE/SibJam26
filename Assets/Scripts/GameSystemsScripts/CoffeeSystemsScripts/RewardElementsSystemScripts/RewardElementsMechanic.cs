using CoffeeScripts.ElementsInventoryScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;

namespace GameSystemsScripts.CoffeeSystemsScripts.RewardElementsSystemScripts
{
    public class RewardElementsMechanic
    {
        public RewardElementsComponent Component;
        private readonly LevelHandlerComponent _levelHandler;
        private readonly ElementsHandComponent _hand;

        public RewardElementsMechanic(RewardElementsComponent component, LevelHandlerComponent levelHandler,
            ElementsHandComponent hand)
        {
            Component = component;
            _levelHandler = levelHandler;
            _hand = hand;
        }

        public void Grant()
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
    }
}
