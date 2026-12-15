using System;

namespace MapScripts
{
    /// <summary>The city map (Docs/Progression.md, stage 2): how long a path through the city is.</summary>
    [Serializable]
    public class MapSettings
    {
        /// <summary>Columns of the map screen (scene builder): a path never has more steps.</summary>
        public const int MaxSteps = 12;

        /// <summary>Cafes in one step at most: the rows of the map screen.</summary>
        public const int MaxRows = 3;

        /// <summary>Cafes on the path, the first and the final ones included: the run seed picks a length in [Min, Max].</summary>
        public int MinPath = 10;
        public int MaxPath = 12;
    }
}
