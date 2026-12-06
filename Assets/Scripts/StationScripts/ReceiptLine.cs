namespace StationScripts
{
    /// <summary>One line of the receipt: a plus and/or a multiplier.</summary>
    public readonly struct ReceiptLine
    {
        public readonly string Label;
        public readonly float Plus;
        public readonly float Multiplier;

        public ReceiptLine(string label, float plus, float multiplier)
        {
            Label = label;
            Plus = plus;
            Multiplier = multiplier;
        }

        public static ReceiptLine Add(string label, float plus) => new(label, plus, 1f);

        public static ReceiptLine Multiply(string label, float multiplier) => new(label, 0f, multiplier);
    }
}
