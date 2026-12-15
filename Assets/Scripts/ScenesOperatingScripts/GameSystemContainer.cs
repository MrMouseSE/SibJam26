using CounterScripts;
using FocusScripts;
using GameStartupScripts;
using MapScripts;
using RegularsScripts;
using RunScreenScripts;
using ShopScripts;
using SoundsComponentsScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PortafilterScripts;
using StationScripts.PantryScripts;
using StationScripts.ServeScripts;
using StationScripts.SteamScripts;
using StationScripts.TampScripts;

namespace ScenesOperatingScripts
{
    public class GameSystemContainer : SceneSystemsContainer
    {
        public CounterViewContainer CounterView;
        public ExtractViewContainer ExtractView;
        public GrindViewContainer GrindView;
        public TampViewContainer TampView;
        public SteamViewContainer SteamView;
        public LatteArtViewContainer LatteArtView;
        public PantryViewContainer PantryView;
        public ServeViewContainer ServeView;
        public FocusContainer Focus;
        public EspressoToolsContainer EspressoTools;
        public ShopViewContainer ShopView;
        public CardViewContainer CardView;
        public RunScreenViewContainer RunScreenView;
        public MapViewContainer MapView;
        public CounterSoundContainer CounterSound;

        public override void InitializeSceneSystems(GameContext context)
        {
            context.CounterViewMechanic.SetContainer(CounterView);
            context.ExtractViewMechanic.SetContainer(ExtractView);
            context.GrindViewMechanic.SetContainer(GrindView);
            context.TampViewMechanic.SetContainer(TampView);
            context.SteamViewMechanic.SetContainer(SteamView);
            context.LatteArtViewMechanic.SetContainer(LatteArtView);
            context.PantryViewMechanic.SetContainer(PantryView);
            context.DragMechanic.Register(PantryView.Items);
            context.ServeViewMechanic.SetContainer(ServeView);
            context.FocusMechanic.SetContainer(Focus);
            context.EspressoToolsMechanic.SetContainer(EspressoTools);
            context.ShopViewMechanic.SetContainer(ShopView);
            context.CardViewMechanic.SetContainer(CardView);
            context.RunScreenViewMechanic.SetContainer(RunScreenView);
            context.MapViewMechanic.SetContainer(MapView);
            context.CounterSoundMechanic.SetContainer(CounterSound);
            context.DragMechanic.Register(context.ServeViewMechanic.Items);
            context.DragMechanic.Register(context.LatteArtViewMechanic.Items);
            context.DragMechanic.Register(new[] { EspressoTools.Portafilter, EspressoTools.Tamper, EspressoTools.Pitcher });
        }
    }
}
