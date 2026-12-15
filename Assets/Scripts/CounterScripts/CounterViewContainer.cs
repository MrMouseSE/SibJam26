using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CounterScripts
{
    /// <summary>Scene view of the counter: cafe background, guests, line, stations and texts.</summary>
    public class CounterViewContainer : MonoBehaviour
    {
        public SpriteRenderer Background;
        public List<Sprite> PlaceBackgrounds;   // index = place index in RunDescription.Places
        public SpriteRenderer Customer;          // the guest at the counter
        public List<Sprite> CustomerSprites;
        public GameObject CustomerPrompt;        // "choose a guest in the line"
        public List<QueueSlotView> QueueSlots;   // index = place in the line
        public List<StationViewContainer> Stations;
        public TMP_Text Ticket;
        public TMP_Text Receipt;
        public TMP_Text Hud;
        public SpriteRenderer Pitcher;           // lit as the target of a carried milk carton
    }
}
