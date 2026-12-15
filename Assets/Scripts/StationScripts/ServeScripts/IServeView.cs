using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using PointerScripts;
using UnityEngine;

namespace StationScripts.ServeScripts
{
    /// <summary>What the serving station needs from the screen.</summary>
    public interface IServeView
    {
        /// <summary>Show the panel: compliment and additive items visible by stock, "×N" labels, hint.</summary>
        void Open(DrinkRecipe recipe, int cookies, int chocolates, IReadOnlyList<int> additives);

        /// <summary>The persistent cup snaps to the cup spot (Home too), shows the finished drink, is unlocked.</summary>
        void BringCup(Sprite sprite);

        /// <summary>World point of the saucer center on the tray.</summary>
        Vector3 TrayPoint { get; }

        /// <summary>World radius around the saucer center where the cup may stand.</summary>
        float SaucerReach { get; }

        /// <summary>Remember its original Home once, then Home = TrayPoint (the caller releases it).</summary>
        void PlaceSaucer(DragItem saucer);

        /// <summary>The cup stands where it was released (the scored point, xy), parented to the saucer, above it.</summary>
        void PlaceCup(DragItem cup, Vector3 at);

        /// <summary>Parent to the saucer at the spoon offset, above the cup.</summary>
        void PlaceSpoon(DragItem spoon);

        /// <summary>Parent to the saucer at the compliment offset, above the saucer.</summary>
        void PlaceCompliment(DragItem item);
        /// <summary>Parent to the saucer at the additive offset, next to the cup.</summary>
        void PlaceAdditive(DragItem item);

        void ShowHint(string text);

        /// <summary>The saucer flies to the guest, shrinks and hides.</summary>
        UniTask HandOver(DragItem saucer, ServeSettings s, CancellationToken ct);

        /// <summary>Restore every item (parent, Home, position, rotation, scale, order, unlocked), hide the panel.</summary>
        void Close();
    }
}
