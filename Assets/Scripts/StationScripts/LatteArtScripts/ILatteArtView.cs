using System.Collections.Generic;
using UnityEngine;

namespace StationScripts.LatteArtScripts
{
    /// <summary>What the latte art station needs from the screen.</summary>
    public interface ILatteArtView
    {
        /// <summary>Shows the overlay with the pattern buttons.</summary>
        void Open(LatteArtSettings s);

        /// <summary>The carried cup snaps to the latte art cup spot on the counter (stays locked).</summary>
        void PlaceCup(PointerScripts.DragItem cup);

        /// <summary>The carried pitcher snaps to the pour spot over the cup, tilted (stays locked).</summary>
        void PlacePitcher(PointerScripts.DragItem pitcher);

        /// <summary>The pattern buttons appear.</summary>
        void ShowPatternChoice();

        /// <summary>Shows the overlay as the milk pour: gauge with the green band, no buttons.</summary>
        void OpenPour(Vector2 target);

        /// <summary>
        /// Shows the overlay as «Добавить в чашку»: the gauge with the ingredient's green band, the ingredients with
        /// portions left (portions parallel to AddToCupSettings.Items), no buttons.
        /// </summary>
        void OpenAdd(string ingredient, Vector2 target, IReadOnlyList<int> portions);

        /// <summary>The carried ingredient snaps over the cup (stays locked).</summary>
        void PlaceIngredient(PointerScripts.DragItem item);

        /// <summary>The gauge level shows the fill (1 = the rim).</summary>
        void ShowFill(float fill);

        /// <summary>Sets the pour result line.</summary>
        void ShowPourResult(string text);

        /// <summary>Sets the hint line.</summary>
        void ShowHint(string text);

        /// <summary>The cup shows the finished drink.</summary>
        void FinishCup(Sprite sprite);

        /// <summary>The cup is unlocked; its Home is the latte art cup spot.</summary>
        void ReleaseCup();

        /// <summary>Hides the buttons and places the guide dots (cup units).</summary>
        void ShowPattern(IReadOnlyList<Vector2> dots);

        /// <summary>Maps a viewport point onto the cup plane, in cup units.</summary>
        Vector2 CupPoint(Vector2 viewport);

        /// <summary>Pour frame: marker at the point, reached dots bright.</summary>
        void ShowPour(Vector2 cupPoint, IReadOnlyList<bool> reached);

        void ShowResult(string text, LattePattern p, LatteTier tier);

        void Close();
    }
}
