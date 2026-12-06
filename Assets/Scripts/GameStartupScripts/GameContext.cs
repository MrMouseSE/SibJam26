using System.Collections.Generic;
using AnimationDescriptionsScripts;
using CameraScripts;
using CounterScripts;
using GameFlowScripts;
using GameSystemsScripts.CameraSystem;
using HypeScripts;
using QueueScripts;
using GameSystemsScripts.MainMenuSystems.ExitGameSystemScripts;
using GameSystemsScripts.MainMenuSystems.StartGameSystemScripts;
using PointerScripts;
using RunScripts;
using StationScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;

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
        public readonly PointerComponent Pointer = new();
        public readonly CounterViewComponent CounterView = new();
        public readonly ExtractViewComponent ExtractView = new();
        public readonly GrindViewComponent GrindView = new();

        // ── Mechanics ─────────────────────────────────────────────────────────────────
        public readonly GameCameraMechanic CameraMechanic;
        public readonly StartGameMechanic StartGameMechanic;
        public readonly ExitGameMechanic ExitGameMechanic;
        public readonly PointerMechanic PointerMechanic;
        public readonly CounterViewMechanic CounterViewMechanic;
        public readonly ExtractViewMechanic ExtractViewMechanic;
        public readonly GrindViewMechanic GrindViewMechanic;

        // ── Run and stations ──────────────────────────────────────────────────────────
        public readonly RunMechanic RunMechanic;
        public readonly Dictionary<StationId, IStation> Stations = new();
        public IOrderStation OrderStation { get; private set; }
        public ICounterInput Counter { get; private set; }
        public readonly HypeMechanic Hype;
        public readonly QueueMechanic Queue;
        public readonly ServeMechanic Serving;
        public float IdleTickSeconds { get; private set; } = 0.4f;

        public GameContext(AnimationsDescription animations, RunDescription run, CameraContainer camera,
            RunSaveStore saveStore, ISeedSource seeds)
        {
            Animations = animations;
            Run = run;

            Camera = new GameCameraComponent(camera);

            // Infrastructure
            CameraMechanic = new GameCameraMechanic(Camera);
            StartGameMechanic = new StartGameMechanic(StartGame, Camera, Clock);
            ExitGameMechanic = new ExitGameMechanic(ExitGame);
            PointerMechanic = new PointerMechanic(Pointer, Camera);
            CounterViewMechanic = new CounterViewMechanic(CounterView, run);

            ExtractViewMechanic = new ExtractViewMechanic(ExtractView);
            GrindViewMechanic = new GrindViewMechanic(GrindView);

            // Run and stations
            RunMechanic = new RunMechanic(run, saveStore, seeds);
            Hype = new HypeMechanic(run.Hype);
            Queue = new QueueMechanic(run, Hype);
            Serving = new ServeMechanic(run, Hype);
            foreach (var id in new[]
                     {
                         StationId.TakeCoffee, StationId.Grind, StationId.Tamp, StationId.Extract,
                         StationId.TakeMilk, StationId.Steam, StationId.LatteArt, StationId.Serve
                     })
            {
                Stations[id] = new StubStation(id, Clock, run.StubStationQuality);
            }
            Stations[StationId.Grind] = new GrindStation(Pointer, Clock, run.Grind,
                () => RunMechanic.Place, GrindViewMechanic);
            Stations[StationId.Extract] = new ExtractStation(Pointer, Clock, run.Extract,
                () => RunMechanic.Place.Random, ExtractViewMechanic);
            OrderStation = new ClickOrderStation(Pointer, Clock);
            Counter = new ClickCounterInput(Pointer, Clock, Stations);
        }

        /// <summary>Dev / CLI smoke only: the counter plays itself (recipe steps in order, orders without a click).</summary>
        public void EnableAutoPlay()
        {
            Stations[StationId.Grind] = new StubStation(StationId.Grind, Clock, Run.StubStationQuality);
            Stations[StationId.Extract] = new StubStation(StationId.Extract, Clock, Run.StubStationQuality);
            Counter = new AutoCounterInput(Stations);
            OrderStation = new StubOrderStation(Clock);
            IdleTickSeconds = 0f;
        }
    }
}
