using TMPro;
using UnityEngine;

namespace StationScripts.LatteArtScripts
{
    /// <summary>Scene references of the latte art overlay.</summary>
    public class LatteArtViewContainer : MonoBehaviour
    {
        /// <summary>The overlay, active only during the mini-game.</summary>
        public GameObject Root;

        /// <summary>The three pattern buttons.</summary>
        public GameObject Buttons;

        /// <summary>Where the carried cup stands on the counter during the latte art and after it.</summary>
        public Transform LatteCupSlot;

        /// <summary>Where the carried pitcher stands over the cup while pouring (world); the view tilts it.</summary>
        public Transform PitcherPourSlot;

        /// <summary>The cup sprite.</summary>
        public Transform Cup;

        /// <summary>The liquid circle of the cup art, local to Root.</summary>
        public Vector2 CupCenter;
        public float CupRadius;

        /// <summary>Result art over the cup.</summary>
        public SpriteRenderer Art;

        /// <summary>Result sprites per pattern, each [Bad, Ok, Perfect].</summary>
        public Sprite[] HeartArt, TulipArt, RosettaArt;

        /// <summary>Inactive template dot, cloned under DotsRoot.</summary>
        public SpriteRenderer DotPrefab;
        public Transform DotsRoot;
        public Color DotDim, DotLit;

        public Transform Marker;
        public TMP_Text Hint, Result;
    }
}
