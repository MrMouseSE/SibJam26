namespace ShopScripts
{
    /// <summary>The shift that just ended, shown in the evening.</summary>
    public readonly struct DayReport
    {
        public readonly int Served;
        public readonly int Satisfied;
        public readonly int Water;
        public readonly int Left;
        public readonly int Income;

        public DayReport(int served, int satisfied, int water, int left, int income)
        {
            Served = served;
            Satisfied = satisfied;
            Water = water;
            Left = left;
            Income = income;
        }
    }
}
