namespace PointerScripts
{
    /// <summary>The click of the current frame (null when there was none) and a click injected for the next frame.</summary>
    public class PointerComponent
    {
        public ClickTarget Clicked;
        public ClickTarget PendingClick;
    }
}
