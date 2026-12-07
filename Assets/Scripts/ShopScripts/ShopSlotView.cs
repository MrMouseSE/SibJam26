using TMPro;
using UnityEngine;

namespace ShopScripts
{
    /// <summary>One lot on the shop counter: icon, name, price tag.</summary>
    public class ShopSlotView : MonoBehaviour
    {
        public SpriteRenderer Back;
        public SpriteRenderer Icon;
        public TMP_Text Name;
        public TMP_Text Price;
        public BoxCollider Collider;
    }
}
