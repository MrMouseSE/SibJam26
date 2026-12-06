using System;
using System.Collections.Generic;
using UnityEngine;

namespace RunScripts
{
    [Serializable]
    public class GuestCardState
    {
        public string CustomerId;
        public int Level = 1;
    }

    /// <summary>Everything that carries over between cafes; saved at the start of every week.</summary>
    [Serializable]
    public class RunState
    {
        public int PlaceIndex;          // current cafe, index into RunDescription.Places
        public int TotalDays;           // days played in bought-out weeks (achievements)
        public int CardsBought;         // guest cards bought over the run (card price grows with it)
        public int RegularsCap = 3;
        public List<GuestCardState> Cards = new();
        public List<string> Achievements = new();

        public RunState Clone() => JsonUtility.FromJson<RunState>(JsonUtility.ToJson(this));
    }
}
