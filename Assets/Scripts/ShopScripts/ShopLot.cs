using System;
using UnityEngine;

namespace ShopScripts
{
    /// <summary>What a shop lot refills.</summary>
    public enum ShopLotKind
    {
        CoffeeJar,
        MilkCarton,
        Cookie,
        Chocolate,

        /// <summary>A blank card of a regular guest (RunState.BlankCards); needs room in the card file.</summary>
        GuestCard,

        /// <summary>One more place in the card file (RunState.RegularsCap), up to RegularsSettings.MaxCap.</summary>
        CardFileSlot,

        /// <summary>Portions of one additive (PantryStock.Additives[Index]).</summary>
        Additive,

        /// <summary>A piece of equipment for this cafe (EquipmentSettings.Items[Index]); only an upgrade can be bought.</summary>
        Equipment,

        /// <summary>Portions of an ingredient of «Добавить в чашку» (PantryStock.CupIngredients[Index]); on sale only while an open recipe uses it.</summary>
        CupIngredient
    }

    /// <summary>One item of the shop catalog: a pack of portions of one jar / carton / compliment, a guest card, a card file slot.</summary>
    [Serializable]
    public class ShopLot
    {
        public string Name;
        public ShopLotKind Kind;

        /// <summary>Index in PantrySettings.Jars / Milks, AdditiveSettings.Items, AddToCupSettings.Items or EquipmentSettings.Items (ignored for the rest).</summary>
        public int Index;

        /// <summary>Portions of a jar / carton / compliment; cards and slots are bought one at a time.</summary>
        public int Portions;

        public int Price;

        /// <summary>Price grows by this for every card (GuestCard) or slot (CardFileSlot) bought over the run.</summary>
        public int PriceStep;

        /// <summary>Chance weight in the evening offer (not for a lot of the base shelf: it is always there).</summary>
        public float Weight = 1f;

        /// <summary>
        /// On the base shelf (owner, 2026-12-16): coffee and milk, every evening, any number of times; the drawn lots of the
        /// evening are the rest of the catalog.
        /// </summary>
        public bool Shelf;

        public Sprite Sprite;
    }
}
