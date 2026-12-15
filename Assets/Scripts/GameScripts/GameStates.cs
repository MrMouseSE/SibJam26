namespace GameScripts
{
    public enum GameStates
    {
        StartGame,
        StartWeek,
        Shift,
        TakeOrder,
        Prepare,
        Serve,
        EndOfDay,
        RetryWeek,
        NextPlace,
        Victory,
        Evening,
        RegularCard,
        Invite,

        /// <summary>The guest at the counter was refused and leaves without a drink.</summary>
        Refused,

        /// <summary>After a buyout: the player picks the next cafe on the city map.</summary>
        ChooseNextPlace,

        /// <summary>The tutorial: a lesson's goal was missed, the player chooses to repeat it or go on.</summary>
        Lesson
    }
}
