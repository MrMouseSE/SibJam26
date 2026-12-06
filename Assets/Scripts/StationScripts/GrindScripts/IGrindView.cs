namespace StationScripts.GrindScripts
{
    /// <summary>The grinder controls on screen.</summary>
    public interface IGrindView
    {
        /// <summary>Controls on, dial angle, sample sprite, empty portafilter, hint, readout.</summary>
        void Open(GrindSettings settings, float setting, float target);

        /// <summary>Dial angle and sample sprite for the setting 0..1.</summary>
        void ShowSetting(float setting);

        /// <summary>Dose readout, portafilter sprite, button pressed.</summary>
        void ShowDose(float dose);

        /// <summary>Result text, button released.</summary>
        void ShowResult(string text);

        void Close();
    }
}
