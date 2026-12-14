using System.Collections.Generic;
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

        /// <summary>The panel title: latte art or milk pour.</summary>
        public TMP_Text Title;

        /// <summary>The vertical fill gauge of the milk pour.</summary>
        public GameObject FillGauge;

        /// <summary>The green band of the gauge (the view sets its local y and y scale).</summary>
        public Transform FillBand;

        /// <summary>The fill level bar of the gauge (the view sets its local y and y scale).</summary>
        public Transform FillLevel;

        /// <summary>World-local height of the gauge for fill 1.</summary>
        public float FillHeight;

        /// <summary>The ingredients of «Добавить в чашку»: DragItem.Index is the place in AddToCupSettings.Items; "×N" under each.</summary>
        public List<PointerScripts.DragItem> Ingredients = new();
        public List<TMP_Text> IngredientCounts = new();
    }
}
