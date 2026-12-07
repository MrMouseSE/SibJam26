namespace StationScripts.TampScripts
{
    /// <summary>What the tamp station needs from the screen.</summary>
    public interface ITampView
    {
        /// <summary>Opens the instruments: needle at 0, bubble centered, hint and result cleared.</summary>
        void Open(TampSettings s);

        /// <summary>Moves the bubble, tilt -1..1.</summary>
        void ShowTilt(float tilt);

        /// <summary>Turns the needle and presses the tamper down, tilted by the locked tilt.</summary>
        void ShowPressure(float pressure, float tilt);

        /// <summary>Shows the tamped or uneven puck and the result text.</summary>
        void ShowResult(string text, bool channel);

        /// <summary>The portafilter snaps to the mat slot (it is already locked).</summary>
        void PlacePortafilter(PointerScripts.DragItem item);

        /// <summary>The tamper stands above the basket; shows the working hint.</summary>
        void PlaceTamper(PointerScripts.DragItem tamper);

        /// <summary>Unlocks the portafilter (Home = the mat slot) and asks the player to carry it to the coffee machine.</summary>
        void ReleasePortafilter();

        /// <summary>Replaces the hint text.</summary>
        void ShowHint(string text);

        void Close();
    }
}
