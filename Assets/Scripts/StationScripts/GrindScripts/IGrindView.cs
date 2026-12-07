using UnityEngine;

namespace StationScripts.GrindScripts
{
    /// <summary>The grinder controls on screen.</summary>
    public interface IGrindView
    {
        /// <summary>Controls on, dial angle, sample sprite, hint, readout.</summary>
        void Open(GrindSettings settings, float setting, float target);

        /// <summary>Target dial angle and sample sprite for the setting 0..1.</summary>
        void ShowSetting(float setting);

        /// <summary>Pointer position relative to the dial center, world units on the dial plane.</summary>
        Vector2 DialPoint(Vector2 viewport);

        /// <summary>Eases the dial to its target angle; shakes and flickers the stream while grinding.</summary>
        void Tick(float dt);

        /// <summary>Dose readout, portafilter sprite, button pressed.</summary>
        void ShowDose(float dose);

        /// <summary>Result text, button released.</summary>
        void ShowResult(string text);

        /// <summary>The portafilter snaps to the holder under the spout (already locked by Claim).</summary>
        void PlacePortafilter(PointerScripts.DragItem item);

        /// <summary>Unlocks the portafilter (Home = the holder) and asks the player to carry it to the tamp mat.</summary>
        void ReleasePortafilter();

        /// <summary>Replaces the hint text.</summary>
        void ShowHint(string text);

        void Close();
    }
}
