using System;
using System.Collections.Generic;

namespace MapScripts
{
    /// <summary>A cafe on the city map: its step of the path, its row on the screen and the roads forward.</summary>
    [Serializable]
    public class MapNode
    {
        public int Place;                    // index into RunDescription.Places
        public int Step;                     // 0 — the first cafe, the last step — the final cafe
        public int Row;                      // 0…MapSettings.MaxRows-1, top to bottom; roads never cross
        public List<int> Next = new();       // nodes of the next step this one leads to; empty at the final
    }
}
