using System;
using System.Collections.Generic;

namespace EquipmentScripts
{
    /// <summary>Equipment sold in the evening shop (Tools/Data/equipment.cs); the lots are ShopLotKind.Equipment.</summary>
    [Serializable]
    public class EquipmentSettings
    {
        public List<EquipmentDescription> Items = new();
    }
}
