using System;
using Cysharp.Threading.Tasks;
using AnimationDescriptionsScripts;
using CameraScripts;
using GameFlowScripts;
using GameScripts;
using GameSystemsScripts.CameraSystem;
using MainMenuScripts.SettingsHanlderScripts;
using RunScripts;
using ScenesOperatingScripts;
using SoundsComponentsScripts;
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
        public RunDescription RunDescription;
        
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
                _context.FocusMechanic.Tick(); // the general plan / close-up follows the window aspect
                if (_context.Camera.IsCameraUpdating) _context.CameraMechanic.Tick(deltaTime);
                _context.PointerMechanic.Tick();
                _context.DragMechanic.Tick();
                _context.ShopViewMechanic.Tick(deltaTime); // interface: the tooltip of the hovered shop lot
                _context.Clock.Tick(deltaTime);
                _context.Notes.Watch(_context.Drag); // diagnostics: what the station waits for, logged once per change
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
            _context = new GameContext(AnimationsDescription, RunDescription, CameraContainer, new RunSaveStore(RunSaveStore.DefaultPath), new ClockSeedSource());
            _context.RunMechanic.LoadOrNew(); // the run continues from the start of the saved week
            _flow = new CoffeeGameFlow(_context);
            GameCrashHandler.ContextProvider = () => _flow.Stages.Describe();

            _audioMixerHandler = new AudioMixerHandler(GameAudioMixer);
            SettingsHandler.Mixer = _audioMixerHandler;
            var scenesLoading = SceneLoadingHandler.LoadScenes(ScenesLoadAtStart);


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
