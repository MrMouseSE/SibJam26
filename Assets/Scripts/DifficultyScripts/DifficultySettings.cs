using System;
using System.Collections.Generic;
using UnityEngine;

namespace DifficultyScripts
{
    /// <summary>What a lever of the difficulty curve changes (Docs/Difficulty.md).</summary>
    public enum DifficultyLever
    {
        /// <summary>The buyout price of the cafe, money (replaces PlaceInfo.BuyoutPrice).</summary>
        BuyoutPrice,

        /// <summary>× guests arriving per tick, in every hype band.</summary>
        GuestFlow,

        /// <summary>× guest patience (the type's, a regular's perk is added on top).</summary>
        Patience,

        /// <summary>× the start expectation of the hype band.</summary>
        Expectation,

        /// <summary>Ease of every mini-game, added to the equipment's: above 0 wider zones, below 0 narrower.</summary>
        MiniGameWindows,

        /// <summary>The shop weight of every top-tier equipment lot.</summary>
        TopTierEquipmentWeight
    }

    /// <summary>
    /// One lever on the curve: its value in a cafe is Lerp(Easy, Hard, level), the level is the overall curve plus
    /// this lever's Offset curve, clamped to [0, 1]. A disabled lever keeps the base data.
    /// </summary>
    [Serializable]
    public class DifficultyLeverSettings
    {
        public DifficultyLever Lever;
        public bool Enabled = true;

        /// <summary>The value at level 0.</summary>
        public float Easy;

        /// <summary>The value at level 1.</summary>
        public float Hard;

        /// <summary>Added to the overall curve for this lever, by cafe number (1…N); no keys — 0 everywhere.</summary>
        public AnimationCurve Offset = new();
    }

    /// <summary>
    /// The difficulty of the run by cafe: the overall curve (x — cafe number 1…N, y — difficulty 0…1) and the levers
    /// it drives. DifficultyMechanic.For resolves them for a cafe at the start of its week.
    /// </summary>
    [Serializable]
    public class DifficultySettings
    {
        public AnimationCurve Overall = AnimationCurve.Linear(1f, 0f, 20f, 1f);
        public List<DifficultyLeverSettings> Levers = new();
    }
}
