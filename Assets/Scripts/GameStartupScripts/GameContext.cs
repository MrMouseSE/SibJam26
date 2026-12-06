using System.Collections.Generic;
using AnimationDescriptionsScripts;
using CameraScripts;
using GameFlowScripts;
using GameSystemsScripts.CameraSystem;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.BoilingProcessScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.CompleteBoilingScripts;
using GameSystemsScripts.CoffeeSystemsScripts.BoilingSystemScripts.StartBoilingScripts;
using GameSystemsScripts.GameInputScripts;
using GameSystemsScripts.MainMenuSystems.ExitGameSystemScripts;
using GameSystemsScripts.MainMenuSystems.StartGameSystemScripts;
using GameSystemsScripts.ScoreViewScripts.InterfaceScoreScripts;
using GameSystemsScripts.ScoreViewScripts.LevelViewScripts;
using RunScripts;
using StationScripts;

namespace GameStartupScripts
{
    /// <summary>
    /// Composition root of the game logic, without scenes: balance descriptions, all game state
    /// (components) and all mechanics. Every mechanic gets its dependencies through the constructor,
    /// so the constructor below is the full dependency graph of the game, in creation order.
    /// </summary>
    public class GameContext
    {
        // ── Balance (ScriptableObject) ────────────────────────────────────────────────
        public readonly AnimationsDescription Animations;
        public readonly RunDescription Run;

        // ── Infrastructure ────────────────────────────────────────────────────────────
        public readonly FrameClock Clock = new();
        public readonly ActionClock ActionClock = new();

        // ── Game state ────────────────────────────────────────────────────────────────
        public readonly GameCameraComponent Camera;
        public readonly StartGameComponent StartGame = new();
        public readonly ExitGameComponent ExitGame = new();
        public readonly GameInputComponent Input = new();
        public readonly InterfaceScoreComponent InterfaceScore = new();
        public readonly LevelViewComponent LevelView = new();
        // Boiling: becomes the Extract station (phase 3); not in the flow yet
        public readonly StartBoilingComponent StartBoiling = new();
        public readonly BoilingProcessComponent BoilingProcess;
        public readonly CompleteBoilingComponent CompleteBoiling = new();

        // ── Mechanics ─────────────────────────────────────────────────────────────────
        public readonly GameCameraMechanic CameraMechanic;
        public readonly StartGameMechanic StartGameMechanic;
        public readonly ExitGameMechanic ExitGameMechanic;
        public readonly GameInputMechanic InputMechanic;
        public readonly InterfaceScoreMechanic InterfaceScoreMechanic;
        public readonly LevelViewMechanic LevelViewMechanic;
        public readonly CompleteBoilingMechanic CompleteBoilingMechanic;
        public readonly StartBoilingMechanic StartBoilingMechanic;
        public readonly BoilingProcessMechanic BoilingProcessMechanic;

        // ── Run and stations ──────────────────────────────────────────────────────────
        public readonly RunMechanic RunMechanic;
        public readonly Dictionary<StationId, IStation> Stations = new();
        public readonly IOrderStation OrderStation;
        public readonly ICounterInput Counter;

        public GameContext(AnimationsDescription animations, RunDescription run, CameraContainer camera,
            RunSaveStore saveStore, ISeedSource seeds)
        {
            Animations = animations;
            Run = run;

            Camera = new GameCameraComponent(camera);
            BoilingProcess = new BoilingProcessComponent(animations.Boil);

            // Infrastructure
            CameraMechanic = new GameCameraMechanic(Camera);
            StartGameMechanic = new StartGameMechanic(StartGame, Camera, Clock);
            ExitGameMechanic = new ExitGameMechanic(ExitGame);
            InputMechanic = new GameInputMechanic(Input, Camera);
            InterfaceScoreMechanic = new InterfaceScoreMechanic(InterfaceScore, animations);
            LevelViewMechanic = new LevelViewMechanic(LevelView);

            // Boiling: becomes the Extract station (phase 3); not in the flow yet
            CompleteBoilingMechanic = new CompleteBoilingMechanic(CompleteBoiling, animations);
            StartBoilingMechanic = new StartBoilingMechanic(StartBoiling, CompleteBoilingMechanic, BoilingProcess,
                CameraMechanic, animations);
            BoilingProcessMechanic = new BoilingProcessMechanic(BoilingProcess, CompleteBoiling, CameraMechanic, animations,
                Clock);

            // Run and stations
            RunMechanic = new RunMechanic(run, saveStore, seeds);
            foreach (var id in new[]
                     {
                         StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                         StationId.TakeMilk, StationId.Steam, StationId.LatteArt, StationId.Serve
                     })
            {
                Stations[id] = new StubStation(id, Clock);
            }
            OrderStation = new StubOrderStation(run, () => RunMechanic.Place.Random, Clock);
            Counter = new AutoCounterInput(Stations);
        }
    }
}
