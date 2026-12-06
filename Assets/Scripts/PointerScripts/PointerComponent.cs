namespace PointerScripts
{
    /// <summary>The click of the current frame (null when there was none) a click injected for the next frame, the button and the mouse viewport position.</summary>
    public class PointerComponent
    {
        public ClickTarget Clicked;
        public ClickTarget PendingClick;

        /// <summary>The left button is down this frame.</summary>
        public bool Held;

        /// <summary>Injected button state; null means the real mouse.</summary>
        public bool? HeldOverride;

        /// <summary>Mouse position as a 0..1 fraction of the screen.</summary>
        public UnityEngine.Vector2 Viewport;

        /// <summary>Injected viewport position; null means the real mouse.</summary>
        public UnityEngine.Vector2? ViewportOverride;
    }
}
