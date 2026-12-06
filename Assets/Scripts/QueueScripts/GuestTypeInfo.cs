using System;
using System.Collections.Generic;

namespace QueueScripts
{
    /// <summary>A kind of guest: how often it comes, patience, expectation, sprites.</summary>
    [Serializable]
    public class GuestTypeInfo
    {
        public string Name;
        public float Weight = 1f;
        public int Patience = 14;
        public float ExpectationBonus;
        public List<string> Sprites = new();
    }
}
