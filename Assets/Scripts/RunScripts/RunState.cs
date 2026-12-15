using System;
using System.Collections.Generic;
using UnityEngine;

namespace RunScripts
{
    /// <summary>A regular guest: one person (sprite) with a card; carried through the whole run.</summary>
    [Serializable]
    public class GuestCardState
    {
        public int Type;                      // index into RunDescription.Guests
        public string Sprite;                 // the person: no stranger is drawn with this sprite
        public string Name;
        public int Level = 1;
        public List<int> Orders = new();      // menu indices of this level's orders; empty at the last level
        public int Stamps;                    // orders done this week; burn at every week start
        public bool Invited;                  // invited for tomorrow: a higher visit chance, spent by the next morning

        public bool IsFull => Orders.Count > 0 && Stamps >= Orders.Count;
    }

    /// <summary>Everything that carries over between cafes; saved at the start of every week.</summary>
    [Serializable]
    public class RunState
    {
        /// <summary>The save format: a save of another format starts a new run.</summary>
        public const int CurrentFormat = 3;
        public int Format;              // 0 in saves before the format was written

        public int PlaceIndex;          // current cafe, index into RunDescription.Places
        public int Seed;                // the run seed: the city map (MapScripts)
        public List<MapScripts.MapNode> Map = new();
        public List<int> Path = new();  // map nodes of the cafes played: the bought-out ones and the current one (last)
        public int BoughtOut;           // cafes bought out; the run is won when it reaches the path length
        public int TotalDays;           // days played in bought-out weeks (achievements)
        public int CardsBought;         // guest cards bought over the run (card price grows with it)
        public int CapBought;           // card file expansions bought over the run
        public int RegularsCap = 3;     // cards at most in hand of guests, blank cards included
        public int BlankCards;          // bought, not given yet
        public List<GuestCardState> Cards = new();
        public List<int> Recipes = new();   // open recipes, indices into RunDescription.Menu (RecipeScripts)
        public List<string> Achievements = new();

        public RunState Clone() => JsonUtility.FromJson<RunState>(JsonUtility.ToJson(this));
    }
}
