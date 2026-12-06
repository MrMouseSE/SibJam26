using StationScripts;
using UnityEngine;

namespace FocusScripts
{
    /// <summary>Scene: a station close-up. Its position is the frame center (z = content plane).</summary>
    public class FocusFrameContainer : MonoBehaviour
    {
        public StationId Station;
        public Vector2 Size;
        public Transform[] Lift;
    }
}
