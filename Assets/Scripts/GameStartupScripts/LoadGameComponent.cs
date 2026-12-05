using System;
using Cysharp.Threading.Tasks;
using AnimationDescriptionsScripts;
using CameraScripts;
using CoffeeScripts;
using CoffeeScripts.ElementsInventoryScripts;
using GameFlowScripts;
using GameScripts;
using GameSystemsScripts.CameraSystem;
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
        
        private AudioMixerHandler _audioMixerHandler;
        private GameContext _context;
        private CoffeeGameFlow _flow;

        private void Awake()
        {
            GameCrashHandler.Install();
            enabled = false; // Update starts once the scene containers are wired (see Bootstrap)
            Bootstrap().Forget(); // an exception here reaches GameCrashHandler via UniTaskScheduler
        }

        private void Update()
        {
            if (GameCrashHandler.HasCrashed)
            {
                enabled = false;
                return;
            }
            if (_context.ExitGame.IsGameExitProcess)
            {
                enabled = false; // the game stops updating, the app quits after a short delay
                _context.ExitGameMechanic.Exit();
                return;
            }

            try
            {
                var deltaTime = Time.deltaTime;
                // Per-frame work, in this order; then one frame of the game flow.
                if (_context.Camera.IsCameraUpdating) _context.CameraMechanic.Tick(deltaTime);
                if (!_context.Input.IsInputLocked) _context.InputMechanic.Tick(deltaTime);
                if (_flow.Stages.CurrentStage != GameStates.StartGame) _context.InterfaceScoreMechanic.Tick(deltaTime); // inventory panel, game scene only
                _context.Clock.Tick(deltaTime);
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
            _flow = new CoffeeGameFlow(_context);
            GameCrashHandler.ContextProvider = () => _flow.Stages.Describe();

            _audioMixerHandler = new AudioMixerHandler(GameAudioMixer);
            SettingsHandler.Mixer = _audioMixerHandler;
            var scenesLoading = SceneLoadingHandler.LoadScenes(ScenesLoadAtStart);

            foreach (var startAvailableElement in CoffeeDescription.StartAvailableElements)
            {
                PlayerPrefs.SetInt(startAvailableElement.ElementName, CoffeeDescription.StartElementCount);
            }

            ElementsStaticInventory.LoadCurrentAvailableElements(CoffeeDescription);
            _context.HandMechanic.InitializeHandValues(); // was ElementsHandSystem.Initialize
            _context.HandMechanic.FixHandCounts();

            await scenesLoading;
            SetMenuSceneActive();

            // Run's first statement sets the StartGame stage synchronously, so the per-frame list never sees an
            // uninitialized stage and the scene containers are wired.
            enabled = true;

            // Exceptions of the flow propagate to Bootstrap (UniTaskVoid) and reach GameCrashHandler.
            var destroyToken = this.GetCancellationTokenOnDestroy();
            try
            {
                await _flow.Run(destroyToken);
            }
            catch (OperationCanceledException exception) when (!destroyToken.IsCancellationRequested)
            {
                // Only leaving the scene may cancel the flow; anything else (e.g. a cancelled animation it awaited) is a bug.
                throw new InvalidOperationException("CoffeeGameFlow was cancelled while the game is running", exception);
            }
        }

        private void SetMenuSceneActive()
        {
            foreach (var sceneRoot in SceneLoadingHandler.SceneRoots)
            {
                sceneRoot.Value.Item2.InitializeSceneSystems(_context);
            }
            SceneLoadingHandler.SetSceneActive(SceneNamesConst.MainMenuScene);
            _context.Camera.CurrentCameraHolder =
                SceneLoadingHandler.SceneRoots[SceneNamesConst.MainMenuScene].Item2.GetCameraHolder();
            _context.Camera.IsCameraUpdating = true;
        }
    }
}
