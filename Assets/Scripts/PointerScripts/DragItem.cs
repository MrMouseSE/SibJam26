using System;
using UnityEngine;

namespace PointerScripts
{
    /// <summary>A jar or carton the player can drag; needs a BoxCollider and a SpriteRenderer.</summary>
    public class DragItem : MonoBehaviour
    {
        public DragItemKind Kind;

        /// <summary>Index in PantrySettings.Jars / Milks.</summary>
        public int Index;

        public SpriteRenderer Renderer;

        /// <summary>Set from transform.position by DragMechanic.Register.</summary>
        [NonSerialized] public Vector3 Home;

        [NonSerialized] public int HomeOrder;

        /// <summary>A station animates it: cannot be grabbed, does not return home by itself.</summary>
        [NonSerialized] public bool Locked;

        /// <summary>Out of stock (no portions left): stays home, cannot be grabbed.</summary>
        [NonSerialized] public bool Empty;
    }
}
