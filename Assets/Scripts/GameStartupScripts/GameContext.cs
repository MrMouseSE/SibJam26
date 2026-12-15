using EquipmentScripts;
using System.Collections.Generic;
using AnimationDescriptionsScripts;
using CameraScripts;
using CounterScripts;
using FocusScripts;
using GameFlowScripts;
using GameSystemsScripts.CameraSystem;
using HypeScripts;
using QueueScripts;
using GameSystemsScripts.MainMenuSystems.ExitGameSystemScripts;
using GameSystemsScripts.MainMenuSystems.StartGameSystemScripts;
using PointerScripts;
using RegularsScripts;
using RunScripts;
using ShopScripts;
using SoundsComponentsScripts;
using StationScripts;
using StationScripts.AddToCupScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.HotWaterScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PourMilkScripts;
using StationScripts.PortafilterScripts;
using StationScripts.PantryScripts;
using StationScripts.ServeScripts;
using StationScripts.SteamScripts;
using StationScripts.TampScripts;
using StationScripts.WaterScripts;
using StationScripts.TrashScripts;
using StationScripts.RefuseScripts;
using RunScreenScripts;
using MapScripts;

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
        public readonly TampViewComponent TampView = new();
        public readonly SteamViewComponent SteamView = new();
        public readonly LatteArtViewComponent LatteArtView = new();
        public readonly DragComponent Drag = new();
        public readonly PantryViewComponent PantryView = new();
        public readonly ServeViewComponent ServeView = new();
        public readonly FocusComponent Focus = new();
        public readonly EspressoToolsComponent EspressoTools = new();
        public readonly ShopViewComponent ShopView = new();
        public readonly CardViewComponent CardView = new();
        public readonly RunScreenViewComponent RunScreenView = new();
        public readonly MapViewComponent MapView = new();
        public readonly CounterSoundComponent CounterSound = new();

        /// <summary>Diagnostics of the current stage: written by the flow, the counter feedback and the runner (Watch).</summary>
        public readonly FlowNotes Notes = new(m => UnityEngine.Debug.Log(m));

        // ── Mechanics ─────────────────────────────────────────────────────────────────
        public readonly GameCameraMechanic CameraMechanic;
        public readonly StartGameMechanic StartGameMechanic;
        public readonly ExitGameMechanic ExitGameMechanic;
        public readonly PointerMechanic PointerMechanic;
        public readonly CounterViewMechanic CounterViewMechanic;
        public readonly ExtractViewMechanic ExtractViewMechanic;
        public readonly GrindViewMechanic GrindViewMechanic;
        public readonly TampViewMechanic TampViewMechanic;
        public readonly SteamViewMechanic SteamViewMechanic;
        public readonly LatteArtViewMechanic LatteArtViewMechanic;
        public readonly DragMechanic DragMechanic;
        public readonly PantryViewMechanic PantryViewMechanic;
        public readonly ServeViewMechanic ServeViewMechanic;
        public readonly FocusMechanic FocusMechanic;
        public readonly EspressoToolsMechanic EspressoToolsMechanic;
        public readonly ShopViewMechanic ShopViewMechanic;
        public readonly CardViewMechanic CardViewMechanic;
        public readonly RunScreenViewMechanic RunScreenViewMechanic;
        public readonly MapViewMechanic MapViewMechanic;
        public readonly CounterSoundMechanic CounterSoundMechanic;

        // ── Run and stations ──────────────────────────────────────────────────────────
        public readonly RunMechanic RunMechanic;
        public readonly Dictionary<StationId, IStation> Stations = new();
        public IOrderStation OrderStation { get; private set; }
        public ICounterInput Counter { get; private set; }
        public IShopInput ShopInput { get; private set; }
        public ICardInput CardInput { get; private set; }
        public IRunScreenInput RunScreenInput { get; private set; }
        public IMapInput MapInput { get; private set; }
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
            GrindViewMechanic = new GrindViewMechanic(GrindView, Camera);
            TampViewMechanic = new TampViewMechanic(TampView);
            SteamViewMechanic = new SteamViewMechanic(SteamView);
            LatteArtViewMechanic = new LatteArtViewMechanic(LatteArtView, Camera);
            DragMechanic = new DragMechanic(Drag, Pointer, Camera);
            PantryViewMechanic = new PantryViewMechanic(PantryView);
            ServeViewMechanic = new ServeViewMechanic(ServeView, Clock);
            FocusMechanic = new FocusMechanic(Focus, Camera, Clock);
            EspressoToolsMechanic = new EspressoToolsMechanic(EspressoTools, DragMechanic);
            ShopViewMechanic = new ShopViewMechanic(ShopView, run, PointerMechanic);
            CardViewMechanic = new CardViewMechanic(CardView, run);
            RunScreenViewMechanic = new RunScreenViewMechanic(RunScreenView);
            MapViewMechanic = new MapViewMechanic(MapView, run);
            CounterSoundMechanic = new CounterSoundMechanic(CounterSound);

            // Run and stations
            RunMechanic = new RunMechanic(run, saveStore, seeds);
            Hype = new HypeMechanic(run.Hype);
            Queue = new QueueMechanic(run, Hype, () => RunMechanic.Run);
            Serving = new ServeMechanic(run, Hype);
            Stations[StationId.TakeCoffee] = new TakeCoffeeStation(Clock, DragMechanic, run.Pantry, PantryViewMechanic,
                () => RunMechanic.Place);
            Stations[StationId.TakeMilk] = new TakeMilkStation(Clock, DragMechanic, run.Pantry, PantryViewMechanic,
                () => RunMechanic.Place, CounterSoundMechanic);
            Stations[StationId.Grind] = new GrindStation(Pointer, DragMechanic, Clock, run.Grind,
                () => RunMechanic.Place, GrindViewMechanic, FocusMechanic, () => Ease(StationId.Grind), CounterSoundMechanic);
            Stations[StationId.Tamp] = new TampStation(Pointer, DragMechanic, Clock, run.Tamp,
                () => RunMechanic.Place.Random, TampViewMechanic, FocusMechanic, () => Ease(StationId.Tamp));
            Stations[StationId.Steam] = new SteamStation(Pointer, Clock, run.Steam,
                () => RunMechanic.Place.Random, SteamViewMechanic, DragMechanic, FocusMechanic, () => Ease(StationId.Steam));
            Stations[StationId.LatteArt] = new LatteArtStation(Pointer, DragMechanic, Clock, run.LatteArt, run.PourMilk, LatteArtViewMechanic, FocusMechanic);
            Stations[StationId.PourMilk] = new PourMilkStation(Pointer, DragMechanic, Clock, run.PourMilk, LatteArtViewMechanic, FocusMechanic);
            Stations[StationId.AddToCup] = new AddToCupStation(Pointer, DragMechanic, Clock, run, LatteArtViewMechanic,
                FocusMechanic, () => RunMechanic.Run, () => RunMechanic.Place);
            Stations[StationId.Extract] = new ExtractStation(Pointer, DragMechanic, Clock, run.Extract,
                () => RunMechanic.Place.Random, ExtractViewMechanic, FocusMechanic, () => Ease(StationId.Extract), CounterSoundMechanic);
            Stations[StationId.Serve] = new ServeStation(Clock, DragMechanic, () => RunMechanic.Place, run.Serve,
                run.Additives, ServeViewMechanic, FocusMechanic);
            Stations[StationId.AddHotWater] = new AddHotWaterStation(Clock, DragMechanic, CounterSoundMechanic);
            Stations[StationId.Water] = new WaterStation(Clock, run.Water);
            foreach (var id in new[] { StationId.TrashGrounds, StationId.TrashCup, StationId.TrashMilk })
                Stations[id] = new TrashStation(id, Clock, DragMechanic, EspressoToolsMechanic, FocusMechanic, run.TrashTicks);
            Stations[StationId.Refuse] = new RefuseStation(Clock, FocusMechanic, run.RefuseTicks);
            OrderStation = new ClickOrderStation(Pointer, Clock);
            Counter = new ClickCounterInput(Pointer, Clock, DragMechanic, Stations, FocusMechanic,
                new NotedCounterFeedback(CounterViewMechanic, Notes),
                () => RunMechanic.Place.Stock, run.AddToCup);
            ShopInput = new ClickShopInput(Pointer, Clock, run);
            CardInput = new ClickCardInput(Pointer, Clock);
            RunScreenInput = new ClickRunScreenInput(Pointer, Clock);
            MapInput = new ClickMapInput(Pointer, Clock);
        }

        /// <summary>How much the mini-game of a step is eased: the cafe's equipment (EquipmentMechanic.Ease) and its difficulty.</summary>
        private float Ease(StationId step) =>
            EquipmentMechanic.Ease(Run.Equipment, RunMechanic.Place, step) + RunMechanic.Place.Difficulty.WindowEase;

        /// <summary>
        /// Dev / CLI smoke only: the counter plays itself (recipe steps in order, orders without a click);
        /// coffee and milk are spent from the stock, water when they run out.
        /// </summary>
        public void EnableAutoPlay()
        {
            Stations[StationId.TakeCoffee] = new AutoPantryStation(StationId.TakeCoffee, Clock, Run.Pantry, () => RunMechanic.Place, 1);
            Stations[StationId.TakeMilk] = new AutoPantryStation(StationId.TakeMilk, Clock, Run.Pantry, () => RunMechanic.Place, 0);
            Stations[StationId.Grind] = new StubStation(StationId.Grind, Clock, Run.StubStationQuality);
            Stations[StationId.Tamp] = new StubStation(StationId.Tamp, Clock, Run.StubStationQuality);
            Stations[StationId.Steam] = new StubStation(StationId.Steam, Clock, Run.StubStationQuality);
            Stations[StationId.LatteArt] = new StubStation(StationId.LatteArt, Clock, Run.StubStationQuality);
            Stations[StationId.PourMilk] = new StubStation(StationId.PourMilk, Clock, Run.StubStationQuality);
            Stations[StationId.AddToCup] = new AutoAddToCupStation(Clock, Run.AddToCup, () => RunMechanic.Place);
            Stations[StationId.Extract] = new StubStation(StationId.Extract, Clock, Run.StubStationQuality);
            Stations[StationId.AddHotWater] = new StubStation(StationId.AddHotWater, Clock, 0f);
            Stations[StationId.Serve] = new AutoServeStation(Clock, Run.Additives, () => RunMechanic.Place, Run.StubStationQuality);
            Counter = new AutoCounterInput(Stations, () => RunMechanic.Place.Stock);
            OrderStation = new StubOrderStation(Clock);
            ShopInput = new AutoShopInput(Run);
            CardInput = new AutoCardInput();
            RunScreenInput = new AutoRunScreenInput();
            MapInput = new AutoMapInput();
            IdleTickSeconds = 0f;
        }
    }
}
