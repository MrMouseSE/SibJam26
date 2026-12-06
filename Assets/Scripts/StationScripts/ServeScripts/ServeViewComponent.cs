using System.Collections.Generic;
using PointerScripts;
using UnityEngine;

namespace StationScripts.ServeScripts
{
    /// <summary>Holds the scene container of the serve view and the original state of its items.</summary>
    public class ServeViewComponent
    {
        public ServeViewContainer Container;

        /// <summary>Original Home, scale and order of every serve item, remembered by SetContainer.</summary>
        public readonly Dictionary<DragItem, ItemOrigin> Origins = new();
    }

    /// <summary>Where a serve item lives when it is not on the tray.</summary>
    public struct ItemOrigin
    {
        public Transform Parent;
        public Vector3 Home;
        public Quaternion Rotation;
        public Vector3 LocalPosition;
        public Vector3 Scale;
        public int Order;
    }
}
