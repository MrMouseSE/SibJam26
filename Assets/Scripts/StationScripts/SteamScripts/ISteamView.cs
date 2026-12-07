namespace StationScripts.SteamScripts
{
    /// <summary>What the steam station needs from the screen.</summary>
    public interface ISteamView
    {
        /// <summary>Shows the overlay in its start state.</summary>
        void Open(SteamSettings s);

        /// <summary>The carried pitcher snaps under the wand tip at the low position (stays locked).</summary>
        void PlacePitcher(PointerScripts.DragItem pitcher);

        /// <summary>Moves the pitcher item: depth 0 is low (tip at the surface), 1 is high (tip deep).</summary>
        void ShowDepth(float depth);

        /// <summary>Steaming frame: needle, puff and pitcher.</summary>
        void ShowSteam(float temp, float foam, float depth);

        void ShowResult(string text, SteamTexture texture);

        void Close();
    }
}
