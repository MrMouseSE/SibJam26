using TMPro;
using UnityEngine;

namespace CounterScripts
{
    /// <summary>One place in the line: guest sprite and the label (label parent holds the backing).</summary>
    public class QueueSlotView : MonoBehaviour
    {
        public SpriteRenderer Body;
        public TMP_Text Label;
    }
}
