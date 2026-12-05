using System;
using Cysharp.Threading.Tasks;
using AnimationDescriptionsScripts;
using CameraScripts;
using CoffeeScripts;
using CoffeeScripts.ElementsInventoryScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.StartBoilingScripts;
using GameSystemsScripts.CoffeeSystemsScripts.CalculateResultSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.CompleteSelectionSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsDrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementSelectionScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsHandSystemScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.ElementsRedrawScripts;
using GameSystemsScripts.CoffeeSystemsScripts.ElementSystemScripts.SelectionButtonsScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.AproveRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.CompareRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.FillRecipeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.RecipeHandlerScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.ShowCoffeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RewardElementsSystemScripts;
using GameSystemsScripts.GameInputScripts;
using GameSystemsScripts.GameSpeedScripts;
using GameSystemsScripts.GameStateScripts;
using GameSystemsScripts.LevelsSystemScripts.GameCompleteSystemScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelCompleteScripts;
using GameSystemsScripts.LevelsSystemScripts.LevelHandlerScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;
using GameSystemsScripts.ScoreViewScripts.LevelViewScripts;
using LevelAchievementsScripts;
using MainMenuScripts.SettingsHanlderScripts;
using ScenesOperatingScripts;
using SoundsComponentsScripts;
using SupportScripts;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;

namespace GameStartupScripts
{
    public class LoadGameComponent : MonoBehaviour
    {
        public AssetReference SoundObjectReference;
        public AssetReference[] ScenesLoadAtStart;
        public AudioMixer GameAudioMixer;
        public SettingsHandlerContainer SettingsHandler;
        public CameraContainer CameraContainer;
        public AnimationsDescription AnimationsDescription;
        public CoffeeDescription CoffeeDescription;
        public DaysAchievementsDescription DaysAchievementsDescription;
        
        private GameSystemsHandler _gameSystemsHandler;
        private AudioMixerHandler _audioMixerHandler;
        
        private void Awake()
        {
            GameCrashHandler.Install();
            enabled = false; // Update starts once the systems are initialized
            Bootstrap().Forget(); // an exception here reaches GameCrashHandler via UniTaskScheduler
        }

        private void Update()
        {
            if (GameCrashHandler.HasCrashed || !_gameSystemsHandler.IsRunning)
            {
                enabled = false;
                return;
            }

            try
            {
                _gameSystemsHandler.UpdateSystems(Time.deltaTime);
            }
            catch (Exception exception)
            {
                // Not "log and continue": the crash handler stops the game.
                GameCrashHandler.Crash(exception);
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            GameCrashHandler.Uninstall();
        }

        private async UniTaskVoid Bootstrap()
        {
            await SoundInstancerController.SetRefObjects(SoundObjectReference, GameAudioMixer);
            StaticElementFactory.CoffeeDescription = CoffeeDescription;
            _gameSystemsHandler = new GameSystemsHandler();
            GameCrashHandler.ContextProvider = () => _gameSystemsHandler.StateSystem.Mechanic.Describe();

            _gameSystemsHandler.AddStateSystem(new GameStateSystem());
            _gameSystemsHandler.AddGameSystem(new GameCameraSystem(CameraContainer));
            _gameSystemsHandler.AddGameSystem(new GameInputSystem());
            _gameSystemsHandler.AddGameSystem(new GameSpeedSystem(AnimationsDescription));
            _gameSystemsHandler.AddGameSystem(new RecipeHandlerSystem(CoffeeDescription));
            _gameSystemsHandler.AddGameSystem(new InterfaceScoreSystem());
            
            _gameSystemsHandler.AddGameSystem(new ElementsHandSystem(CoffeeDescription.ElementsHand));
            _gameSystemsHandler.AddGameSystem(new ElementsDrawSystem());
            _gameSystemsHandler.AddGameSystem(new SelectionButtonsSystem());
            _gameSystemsHandler.AddGameSystem(new ElementsRedrawSystem());
            _gameSystemsHandler.AddGameSystem(new ElementSelectionSystem());
            _gameSystemsHandler.AddGameSystem(new CompleteSelectionSystem());
                
            _gameSystemsHandler.AddGameSystem(new FillRecipeSystem());
            _gameSystemsHandler.AddGameSystem(new CompareRecipeSystem());
            
            _gameSystemsHandler.AddGameSystem(new StartBoilingSystem());
            _gameSystemsHandler.AddGameSystem(new BoilingProcessSystem(AnimationsDescription.Boil));
            _gameSystemsHandler.AddGameSystem(new CompleteBoilingSystem());
            
            _gameSystemsHandler.AddGameSystem(new CalculateResultSystem());
            _gameSystemsHandler.AddGameSystem(new ApproveRecipeSystem());
            _gameSystemsHandler.AddGameSystem(new ShowCoffeeSystem());
            
            _gameSystemsHandler.AddGameSystem(new LevelCompleteSystem(DaysAchievementsDescription));
            _gameSystemsHandler.AddGameSystem(new LevelHandlerSystem(DaysAchievementsDescription));
            _gameSystemsHandler.AddGameSystem(new RewardElementsSystem(DaysAchievementsDescription));
            _gameSystemsHandler.AddGameSystem(new LevelViewSystem());
            _gameSystemsHandler.AddGameSystem(new GameCompleteSystem());
            
            _audioMixerHandler = new AudioMixerHandler(GameAudioMixer);
            SettingsHandler.Mixer = _audioMixerHandler;
            var scenesLoading = SceneLoadingHandler.LoadScenes(ScenesLoadAtStart);

            foreach (var startAvailableElement in CoffeeDescription.StartAvailableElements)
            {
                PlayerPrefs.SetInt(startAvailableElement.ElementName, CoffeeDescription.StartElementCount);
            }

            ElementsStaticInventory.LoadCurrentAvailableElements(CoffeeDescription);
            _gameSystemsHandler.InitializeSystems();
            enabled = true;

            await scenesLoading;
            SetMenuSceneActive();
        }

        private void SetMenuSceneActive()
        {
            foreach (var sceneRoot in SceneLoadingHandler.SceneRoots)
            {
                sceneRoot.Value.Item2.InitializeSceneSystems(_gameSystemsHandler);
            }
            SceneLoadingHandler.SetSceneActive(SceneNamesConst.MainMenuScene);
            var cameraSystem = _gameSystemsHandler.GetGameSystem(typeof(GameCameraSystem)) as GameCameraSystem;
            cameraSystem.Component.CurrentCameraHolder = 
                SceneLoadingHandler.SceneRoots[SceneNamesConst.MainMenuScene].Item2.GetCameraHolder();
            cameraSystem.Component.IsCameraUpdating = true;
        }
    }
}
