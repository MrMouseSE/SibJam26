using TMPro;
using UnityEngine;

namespace StationScripts.SteamScripts
{
    /// <summary>Scene references of the steam overlay.</summary>
    public class SteamViewContainer : MonoBehaviour
    {
        /// <summary>The overlay, active only during the mini-game.</summary>
        public GameObject Root;

        /// <summary>Where the pitcher hangs under the wand tip (world); the item origin is its visual center.</summary>
        public Transform WandSlot;
        public float WandSlotX;

        /// <summary>Pitcher sprites while steaming; the item origin y (world) runs between PitcherLowY and PitcherHighY.</summary>
        public Sprite PitcherMilk, PitcherFoam;
        public float PitcherLowY, PitcherHighY;

        /// <summary>Thermometer needle, rotates around z; the sprite points up, the pivot is its hub.</summary>
        public Transform Needle;

        /// <summary>Steam puff at the wand tip.</summary>
        public SpriteRenderer Puff;
        public Sprite[] PuffFrames;

        /// <summary>Top-view inset of the milk surface.</summary>
        public SpriteRenderer Inset;
        public Sprite TopRaw, TopSilky, TopBubbly, TopCurdled;

        public TMP_Text Hint, Result;
    }
}
