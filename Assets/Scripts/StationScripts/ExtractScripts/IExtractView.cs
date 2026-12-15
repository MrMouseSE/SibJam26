namespace StationScripts.ExtractScripts
{
    /// <summary>The extraction gauge on screen.</summary>
    public interface IExtractView
    {
        /// <summary>Shows the gauge with the zones (ExtractMechanic.Zones: the bounds Evaluate judges by), hint text, v = 0.</summary>
        void Open(ExtractSettings settings, ExtractZones zones);

        /// <summary>Gauge value 0..1; the stream runs into the cup, its sprite follows the zone; the warning zone warns.</summary>
        void ShowFill(float v);

        void ShowResult(string text);

        /// <summary>The portafilter snaps into the group (locked), the tamped sprite stays; shows the gauge hint.</summary>
        void PlacePortafilter(PointerScripts.DragItem item);

        /// <summary>Empty portafilter sprite; its Home is the rest spot by the grinder.</summary>
        void EmptyPortafilter();

        /// <summary>The cup snaps onto the drip tray under the group (stays locked); shows the gauge hint.</summary>
        void PlaceCup(PointerScripts.DragItem cup);

        /// <summary>The stream stops and the cup shows the shot.</summary>
        void FillCup(UnityEngine.Sprite sprite);

        /// <summary>The cup is unlocked; its Home is the drip tray slot.</summary>
        void ReleaseCup();

        /// <summary>Replaces the hint text.</summary>
        void ShowHint(string text);

        void Close();
    }
}
