using System;
using Cysharp.Threading.Tasks;
using AnimationDescriptionsScripts;
using CameraScripts;
using CoffeeScripts;
using CoffeeScripts.ElementsInventoryScripts;
using GameFlowScripts;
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
using GameSystemsScripts.CoffeeSystemsScripts.RecipeSystemScripts.ShowCoffeScripts;
using GameSystemsScripts.CoffeeSystemsScripts.RewardElementsSystemScripts;
using GameSystemsScripts.GameInputScripts;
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
        private GameContext _context;
        private CoffeeGameFlow _flow;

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
            _context = new GameContext(AnimationsDescription, CoffeeDescription, DaysAchievementsDescription, CameraContainer);
            _flow = new CoffeeGameFlow(_context.GameStateMechanic); // must exist before InitializeSystems: StartGame happens there
            _gameSystemsHandler = new GameSystemsHandler();
            GameCrashHandler.ContextProvider = () => $"{_gameSystemsHandler.StateSystem.Mechanic.Describe()} Flow stage: {_flow.CurrentStage}.";

            _gameSystemsHandler.AddStateSystem(new GameStateSystem(_context.GameStateMechanic));
            _gameSystemsHandler.AddGameSystem(new GameCameraSystem(_context.CameraMechanic));
            _gameSystemsHandler.AddGameSystem(new GameInputSystem(_context.InputMechanic));
            _gameSystemsHandler.AddGameSystem(new InterfaceScoreSystem(_context.InterfaceScoreMechanic));

            _gameSystemsHandler.AddGameSystem(new ElementsHandSystem(_context.HandMechanic));
            _gameSystemsHandler.AddGameSystem(new ElementsDrawSystem(_context.DrawMechanic));
            _gameSystemsHandler.AddGameSystem(new SelectionButtonsSystem(_context.SelectionButtonsMechanic));
            _gameSystemsHandler.AddGameSystem(new ElementsRedrawSystem(_context.RedrawMechanic));
            _gameSystemsHandler.AddGameSystem(new ElementSelectionSystem(_context.ElementSelectionMechanic, _context.Input));
            _gameSystemsHandler.AddGameSystem(new CompleteSelectionSystem(_context.CompleteSelectionMechanic));

            _gameSystemsHandler.AddGameSystem(new FillRecipeSystem(_context.FillRecipeMechanic, _context.Input));
            _gameSystemsHandler.AddGameSystem(new CompareRecipeSystem(_context.CompareRecipeMechanic));

            _gameSystemsHandler.AddGameSystem(new StartBoilingSystem(_context.StartBoilingMechanic));
            _gameSystemsHandler.AddGameSystem(new BoilingProcessSystem(_context.BoilingProcessMechanic));
            _gameSystemsHandler.AddGameSystem(new CompleteBoilingSystem(_context.CompleteBoilingMechanic));

            _gameSystemsHandler.AddGameSystem(new CalculateResultSystem(_context.CalculateResultMechanic));
            _gameSystemsHandler.AddGameSystem(new ApproveRecipeSystem(_context.ApproveRecipeMechanic));
            _gameSystemsHandler.AddGameSystem(new ShowCoffeeSystem(_context.ShowCoffeeMechanic));

            _gameSystemsHandler.AddGameSystem(new LevelCompleteSystem(_context.LevelCompleteMechanic));
            _gameSystemsHandler.AddGameSystem(new LevelHandlerSystem(_context.LevelHandlerMechanic));
            _gameSystemsHandler.AddGameSystem(new RewardElementsSystem(_context.RewardElementsMechanic));
            _gameSystemsHandler.AddGameSystem(new LevelViewSystem(_context.LevelViewMechanic));
            _gameSystemsHandler.AddGameSystem(new GameCompleteSystem(_context.GameCompleteMechanic));
            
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

            // Divergence exceptions propagate to Bootstrap (UniTaskVoid) and reach GameCrashHandler.
            await _flow.Run(this.GetCancellationTokenOnDestroy());
        }

        private void SetMenuSceneActive()
        {
            foreach (var sceneRoot in SceneLoadingHandler.SceneRoots)
            {
                sceneRoot.Value.Item2.InitializeSceneSystems(_gameSystemsHandler, _context);
            }
            SceneLoadingHandler.SetSceneActive(SceneNamesConst.MainMenuScene);
            _context.Camera.CurrentCameraHolder =
                SceneLoadingHandler.SceneRoots[SceneNamesConst.MainMenuScene].Item2.GetCameraHolder();
            _context.Camera.IsCameraUpdating = true;
        }
    }
}
