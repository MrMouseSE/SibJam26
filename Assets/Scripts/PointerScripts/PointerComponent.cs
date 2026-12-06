namespace PointerScripts
{
    /// <summary>The click of the current frame (null when there was none) and a click injected for the next frame.</summary>
    public class PointerComponent
    {
        public ClickTarget Clicked;
        public ClickTarget PendingClick;

        /// <summary>The left button is down this frame.</summary>
        public bool Held;

        /// <summary>Injected button state; null means the real mouse.</summary>
        public bool? HeldOverride;
    }
}
