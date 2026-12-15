using PointerScripts;
using TMPro;
using UnityEngine;

namespace MapScripts
{
    /// <summary>
    /// Scene references of the city map: a panel over everything with pools of cafe nodes and roads, placed by
    /// MapViewMechanic for the run's map (the scene builder makes MaxSteps × MaxRows nodes).
    /// </summary>
    public class MapViewContainer : MonoBehaviour
    {
        /// <summary>The panel, active only while the map is shown.</summary>
        public GameObject Root;
        public TMP_Text Title;
        public TMP_Text Choices;
        /// <summary>The area of the nodes: half width and half height around the map's center.</summary>
        public Vector2 HalfSize = new(6.6f, 2.1f);
        public Vector3 Center = new(0f, 0.4f, -0.03f);
        public float RoadWidth = 0.08f;
        public ClickTarget[] Nodes;          // ControlId.MapNode; Index — the node shown
        public SpriteRenderer[] NodeBacks;
        public TMP_Text[] NodeLabels;
        public SpriteRenderer[] Roads;       // unit-length bars, stretched between the nodes
    }
}
