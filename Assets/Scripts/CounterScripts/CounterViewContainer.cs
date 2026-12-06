using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CounterScripts
{
    /// <summary>Scene view of the counter: cafe background, guest, stations and texts.</summary>
    public class CounterViewContainer : MonoBehaviour
    {
        public SpriteRenderer Background;
        public List<Sprite> PlaceBackgrounds;   // index = place index in RunDescription.Places
        public SpriteRenderer Customer;
        public List<Sprite> CustomerSprites;
        public GameObject CustomerPrompt;        // "click the guest to take the order"
        public List<StationViewContainer> Stations;
        public TMP_Text Ticket;
        public TMP_Text Receipt;
        public TMP_Text Hud;
    }
}
