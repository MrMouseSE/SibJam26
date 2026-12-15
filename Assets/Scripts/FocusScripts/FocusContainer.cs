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

        /// <summary>
        /// The general plan: world boxes of everything the player works with at the counter — stations, items, the line,
        /// the ticket, the HUD (CounterSceneBuilder). The camera keeps every box on screen at any window aspect.
        /// </summary>
        public Bounds[] Overview;

        /// <summary>The composed general plan (16:9): the camera never comes closer than this, only pulls back.</summary>
        public Vector3 OverviewHome;

        /// <summary>Screen share left free at each edge of the general plan.</summary>
        public float OverviewMargin = 0.02f;

        /// <summary>The camera holder of this scene: the general plan moves only its root.</summary>
        public CameraScripts.CameraHolder CameraHolder;
    }
}
