namespace StationScripts.ExtractScripts
{
    /// <summary>The extraction gauge on screen.</summary>
    public interface IExtractView
    {
        /// <summary>Shows the gauge with the zones (green zone shrunk by windowShare), hint text, v = 0.</summary>
        void Open(ExtractSettings settings, float windowShare);

        /// <summary>Gauge value 0..1.</summary>
        void ShowFill(float v);

        void ShowResult(string text);

        /// <summary>The portafilter snaps into the group (locked), the tamped sprite stays; shows the gauge hint.</summary>
        void PlacePortafilter(PointerScripts.DragItem item);

        /// <summary>Empty portafilter sprite; its Home is the rest spot by the grinder.</summary>
        void EmptyPortafilter();

        /// <summary>Replaces the hint text.</summary>
        void ShowHint(string text);

        void Close();
    }
}
