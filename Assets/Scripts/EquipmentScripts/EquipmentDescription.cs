using System;
using UnityEngine;

namespace EquipmentScripts
{
    /// <summary>One shop item of equipment: a piece of a tier; its step gets a plus (and the pro tier a multiplier).</summary>
    [Serializable]
    public class EquipmentDescription
    {
        public string Name;
        public EquipmentPiece Piece;

        /// <summary>1 — used, 2 — new, 3 — pro; 0 is the cafe's own equipment, not sold.</summary>
        public int Tier = 1;

        /// <summary>Added to the receipt with every step of the piece (EquipmentMechanic.StepOf).</summary>
        public float Plus;

        /// <summary>Receipt multiplier with every step of the piece; 1 — none.</summary>
        public float Multiplier = 1f;

        /// <summary>
        /// How much easier the mini-game of the step: its zones are wider by this share, its speeds lower by half of it
        /// (GrindMechanic / TampMechanic / ExtractMechanic / SteamMechanic.Eased).
        /// </summary>
        public float Ease;

        public Sprite Sprite;
    }
}
