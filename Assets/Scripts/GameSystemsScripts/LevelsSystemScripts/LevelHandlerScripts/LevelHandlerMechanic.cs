using GameScripts;
using GameSystemsScripts.GameStateScripts;
using GameSystemsScripts.LevelsSystemScripts.GameCompleteSystemScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelCompleteScripts;
using SoundsComponentsScripts;

namespace GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts
{
    public class LevelHandlerMechanic : IGameMechanic
    {
        public LevelHandlerComponent Component;
        private readonly LevelCompleteComponent _levelComplete;
        private readonly GameCompleteComponent _gameComplete;
        private readonly GameStateMechanic _gameState;

        public LevelHandlerMechanic(LevelHandlerComponent component, LevelCompleteComponent levelComplete,
            GameCompleteComponent gameComplete, GameStateMechanic gameState)
        {
            Component = component;
            _levelComplete = levelComplete;
            _gameComplete = gameComplete;
            _gameState = gameState;
        }

        public void SetSoundContainer(SoundContainer soundContainer)
        {
            Component.AudioContainer = soundContainer;
            Component.AudioContainer.AppearClips = new SoundPair[1] { Component.DaysDescription.WinClip };
            Component.AudioContainer.DeathClips = new SoundPair[1] { Component.DaysDescription.LoseClip };
        }

        public void UpdateMechanic(float deltaTime)
        {
            if (_levelComplete.IsLevelCompleted)
            {
                if (Component.Level == Component.DaysDescription.DaysAchievementsDescriptions[Component.Day].LevelsAchievements.Count)
                {
                    Component.Level = 0;
                    if (Component.Day < Component.DaysDescription.DaysAchievementsDescriptions.Count)
                    {
                        Component.Day++;
                    }
                    else
                    {
                        _gameComplete.IsGameComplete = true;
                    }
                }
                else
                {
                    Component.AudioContainer.Play(SoundType.AppearSound);
                    Component.Level++;
                }
            }
            else
            {
                Component.AudioContainer.Play(SoundType.DeathSound);
                Component.Level = 0;
                Component.Day = 0;
            }
            _gameState.ChangeState(GameStates.UpdateLevelView);
        }

        public void DisposeMechanic()
        {
        }
    }
}
