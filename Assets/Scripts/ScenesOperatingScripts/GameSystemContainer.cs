using CounterScripts;
using FocusScripts;
using GameStartupScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.LatteArtScripts;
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
            context.DragMechanic.Register(context.ServeViewMechanic.Items);
        }
    }
}
