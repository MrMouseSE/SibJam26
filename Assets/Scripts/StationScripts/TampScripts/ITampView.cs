namespace StationScripts.TampScripts
{
    /// <summary>What the tamp station needs from the screen.</summary>
    public interface ITampView
    {
        /// <summary>Opens the overlay: portafilter ground, tamper up, needle at 0, bubble centered.</summary>
        void Open(TampSettings s);

        /// <summary>Moves the bubble, tilt -1..1.</summary>
        void ShowTilt(float tilt);

        /// <summary>Turns the needle and presses the tamper down, tilted by the locked tilt.</summary>
        void ShowPressure(float pressure, float tilt);

        /// <summary>Shows the tamped or uneven puck and the result text.</summary>
        void ShowResult(string text, bool channel);

        void Close();
    }
}
