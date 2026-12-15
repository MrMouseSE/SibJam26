using System;
using System.Collections.Generic;
using HypeScripts;
using QueueScripts;
using RegularsScripts;
using ShopScripts;
using StationScripts;
using StationScripts.AdditiveScripts;
using StationScripts.ExtractScripts;
using StationScripts.GrindScripts;
using StationScripts.LatteArtScripts;
using StationScripts.PantryScripts;
using StationScripts.AddToCupScripts;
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
        /// <summary>The cafes in the order of the city: the first one starts every run, the last one is the final.</summary>
        public List<PlaceInfo> Places = new();
        /// <summary>The city map: the path length (MapScripts, Docs/Progression.md stage 2).</summary>
        public MapScripts.MapSettings Map = new();
        /// <summary>The recipe catalog: the starters are open from the start, the others come with cafes (RecipeScripts).</summary>
        public List<DrinkRecipe> Menu = new();
        /// <summary>The signature recipe of a cafe is ordered this many times more often there.</summary>
        public float SignatureRecipeWeight = 3f;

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

        /// <summary>The tutorial shift, a playtest scenario (off by default).</summary>
        public TutorialScripts.TutorialSettings Tutorial = new();
        public ServeSettings Serve = new();
        public ShopSettings Shop = new();
        public RegularsSettings Regulars = new();
        public AdditiveSettings Additives = new();

        /// <summary>«Добавить в чашку»: ice cream for the glace and the like (Docs/Progression.md).</summary>
        public AddToCupSettings AddToCup = new();
        public EquipmentScripts.EquipmentSettings Equipment = new();
        /// <summary>The difficulty curve by cafe and the levers it drives (Docs/Difficulty.md).</summary>
        public DifficultyScripts.DifficultySettings Difficulty = new();

        /// <summary>Throwing the portafilter, the cup or the pitcher into the bin.</summary>
        public int TrashTicks = 1;

        /// <summary>Apologizing to a refused guest.</summary>
        public int RefuseTicks = 1;
    }

    [Serializable]
    public class PlaceInfo
    {
        public string Name;
        public string Sprite;
        public int BuyoutPrice;
        /// <summary>The signature recipe (a Menu name), opened when the cafe is chosen; empty — none.</summary>
        public string Recipe;
        /// <summary>The act of the city (Docs/Levels.md, 1…4): a map step holds cafes of one act, acts go in order.</summary>
        public int Act;
    }
}
