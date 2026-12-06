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

        void Close();
    }
}
