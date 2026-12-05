using GameSystemsScripts.LevelsSystemScripts.GameCompleteSystemScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelCompleteScripts;
using SoundsComponentsScripts;

namespace GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts
{
    public class LevelHandlerMechanic
    {
        public LevelHandlerComponent Component;
        private readonly LevelCompleteComponent _levelComplete;
        private readonly GameCompleteComponent _gameComplete;

        public LevelHandlerMechanic(LevelHandlerComponent component, LevelCompleteComponent levelComplete,
            GameCompleteComponent gameComplete)
        {
            Component = component;
            _levelComplete = levelComplete;
            _gameComplete = gameComplete;
        }

        public void SetSoundContainer(SoundContainer soundContainer)
        {
            Component.AudioContainer = soundContainer;
            Component.AudioContainer.AppearClips = new SoundPair[1] { Component.DaysDescription.WinClip };
            Component.AudioContainer.DeathClips = new SoundPair[1] { Component.DaysDescription.LoseClip };
        }

        public void Advance()
        {
            if (_levelComplete.IsLevelCompleted)
            {
                if (Component.Level == Component.DaysDescription.DaysAchievementsDescriptions[Component.Day].LevelsAchievements.Count - 1)
                {
                    Component.Level = 0;
                    if (Component.Day < Component.DaysDescription.DaysAchievementsDescriptions.Count - 1)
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
        }
    }
}
