using System;
using System.Collections.Generic;
using HypeScripts;
using QueueScripts;
using RegularsScripts;
using ShopScripts;
using StationScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PantryScripts;
using StationScripts.PourMilkScripts;
using StationScripts.ServeScripts;
using StationScripts.SteamScripts;
using StationScripts.TampScripts;
using UnityEngine;

namespace RunScripts
{
    [CreateAssetMenu(menuName = "SibJam26/Run Description", fileName = "RunDescription")]
    public class RunDescription : ScriptableObject
    {
        public int DaysPerWeek = 5;
        public int TicksPerShift = 40;
        public float StubStationQuality = 3f;
        public List<PlaceInfo> Places = new();
        public List<DrinkRecipe> Menu = new();

        /// <summary>The emergency drink, not on the menu: served instead of an order that cannot be made.</summary>
        public DrinkRecipe Water = new() { Name = "Вода", BasePrice = 5, Steps = { StationId.Water, StationId.Serve } };
        public HypeSettings Hype = new();
        public QueueSettings Queue = new();
        public List<GuestTypeInfo> Guests = new();
        public ExtractSettings Extract = new();
        public GrindSettings Grind = new();
        public TampSettings Tamp = new();
        public SteamSettings Steam = new();
        public LatteArtSettings LatteArt = new();
        public PourMilkSettings PourMilk = new();
        public PantrySettings Pantry = new();
        public ServeSettings Serve = new();
        public ShopSettings Shop = new();
        public RegularsSettings Regulars = new();
    }

    [Serializable]
    public class PlaceInfo
    {
        public string Name;
        public string Sprite;
        public int BuyoutPrice;
    }
}
