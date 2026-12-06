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
    }
}
