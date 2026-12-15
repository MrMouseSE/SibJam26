using System.Collections.Generic;
using UnityEngine;

namespace FocusScripts
{
    /// <summary>State of the focus mode: the camera home position and the lifted renderers.</summary>
    public class FocusComponent
    {
        public FocusContainer Container;
        /// <summary>CameraRoot position before entering.</summary>
        public Vector3 Home;
        public readonly Dictionary<Renderer, int> Lifted = new();
        public bool IsFocused;
        /// <summary>The close-up the camera is in (null on the general plan).</summary>
        public FocusFrameContainer Frame;
        /// <summary>A glide owns the camera: the general plan waits.</summary>
        public bool IsGliding;
        /// <summary>The window aspect the camera was last fitted to (0: not yet).</summary>
        public float Aspect;
    }
}
