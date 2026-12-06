using UnityEngine;

namespace FocusScripts
{
    /// <summary>Scene: the black backdrop, the close-up frames and the timings of the focus mode.</summary>
    public class FocusContainer : MonoBehaviour
    {
        public SpriteRenderer Backdrop;
        public FocusFrameContainer[] Frames;
        public float EnterSeconds = 0.35f;
        public float ExitSeconds = 0.3f;
        /// <summary>Share of the screen the frame takes (the limiting side).</summary>
        public float Fill = 0.92f;
        public float BackdropAlpha = 0.92f; // linear color space: 0.92 reads as a strong dim
    }
}
