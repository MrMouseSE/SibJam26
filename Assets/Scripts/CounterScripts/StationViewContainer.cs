using StationScripts;
using TMPro;
using UnityEngine;

namespace CounterScripts
{
    /// <summary>Scene view of one station on the counter.</summary>
    public class StationViewContainer : MonoBehaviour
    {
        public StationId Station;
        public SpriteRenderer Body;
        public TMP_Text Label;
    }
}
