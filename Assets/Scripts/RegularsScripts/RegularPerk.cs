using System;

namespace RegularsScripts
{
    /// <summary>
    /// What a regular of some guest type gets at a level (2 and 3 add up). Draft numbers: Tools/Data/regulars.cs.
    /// </summary>
    [Serializable]
    public class RegularPerk
    {
        /// <summary>Shown on the level choice and on the receipt.</summary>
        public string Text;

        public int Patience;
        public float Expectation;          // negative: easier to satisfy
        public float Plus;                 // receipt line, counts to the quality
        public float PayMultiplier = 1f;   // receipt line
        public float Hype;                 // extra hype when satisfied
        public float VisitChance;          // added to the daily chance to come

        public static RegularPerk operator +(RegularPerk a, RegularPerk b) => new()
        {
            Text = string.IsNullOrEmpty(a.Text) ? b.Text : string.IsNullOrEmpty(b.Text) ? a.Text : a.Text + "; " + b.Text,
            Patience = a.Patience + b.Patience,
            Expectation = a.Expectation + b.Expectation,
            Plus = a.Plus + b.Plus,
            PayMultiplier = a.PayMultiplier * b.PayMultiplier,
            Hype = a.Hype + b.Hype,
            VisitChance = a.VisitChance + b.VisitChance,
        };
    }
}
