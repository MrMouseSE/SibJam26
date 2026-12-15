namespace RunScreenScripts
{
    /// <summary>Which turn of the run the screen marks.</summary>
    public enum RunScreenKind
    {
        /// <summary>The cafe is bought out: move to the next one.</summary>
        BoughtOut,

        /// <summary>Five days without the buyout: the week starts over.</summary>
        Retry,

        /// <summary>All the cafes are bought out: the run is won.</summary>
        Victory,

        /// <summary>The save did not load: what was restored or that a new run starts.</summary>
        SaveNote
    }

    /// <summary>What a run screen says: a title, the text and the one button.</summary>
    public readonly struct RunScreen
    {
        public readonly RunScreenKind Kind;
        public readonly string Title;
        public readonly string Body;
        public readonly string Button;

        public RunScreen(RunScreenKind kind, string title, string body, string button)
        {
            Kind = kind;
            Title = title;
            Body = body;
            Button = button;
        }
    }
}
