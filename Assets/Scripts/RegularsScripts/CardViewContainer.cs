using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace RegularsScripts
{
    /// <summary>Scene references of the card panel: a question with two buttons (ControlId.CardYes / CardNo).</summary>
    public class CardViewContainer : MonoBehaviour
    {
        /// <summary>The panel, active only while a question is asked.</summary>
        public GameObject Root;

        public TMP_Text Title;
        public TMP_Text Text;
        public TMP_Text YesLabel;
        public TMP_Text NoLabel;

        /// <summary>The art, fit into an ArtSize square around its parent anchor; LevelCards[level - 1] is the card of that level.</summary>
        public SpriteRenderer CardArt;
        public float ArtSize = 3.4f;
        public List<Sprite> LevelCards;

        /// <summary>The invitation coupon (Items/Paper/InviteCoupon).</summary>
        public Sprite InviteArt;
    }
}
