using System.Collections.Generic;

namespace StationScripts
{
    /// <summary>Total = (Base + sum of Plus) x product of Multiplier.</summary>
    public class Receipt
    {
        public float Base;
        public readonly List<ReceiptLine> Lines = new();

        public float Total
        {
            get
            {
                var plus = Base;
                var multiplier = 1f;
                foreach (var line in Lines)
                {
                    plus += line.Plus;
                    multiplier *= line.Multiplier;
                }

                return plus * multiplier;
            }
        }
    }
}
