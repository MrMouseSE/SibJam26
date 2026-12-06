using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFlowScripts;
using UnityEngine;

namespace StationScripts.PantryScripts
{
    /// <summary>Frame-by-frame motion of a dropped item (view only).</summary>
    public static class ItemMotion
    {
        /// <summary>Fly to the point, tilt, call onPoured, hold, straighten. Going home is DragMechanic's.</summary>
        public static async UniTask Pour(FrameClock clock, Transform item, Vector3 point, PantrySettings s,
            Action onPoured, CancellationToken ct)
        {
            var from = item.position;
            var elapsed = 0f;
            while (elapsed < s.FlySeconds)
            {
                elapsed += await clock.NextFrame(ct);
                item.position = Vector3.Lerp(from, point, Mathf.SmoothStep(0f, 1f, elapsed / s.FlySeconds));
            }

            item.position = point;
            var startAngle = item.eulerAngles.z;
            elapsed = 0f;
            while (elapsed < s.TiltSeconds)
            {
                elapsed += await clock.NextFrame(ct);
                var k = Mathf.SmoothStep(0f, 1f, elapsed / s.TiltSeconds);
                item.rotation = Quaternion.Euler(0f, 0f, Mathf.LerpAngle(startAngle, s.PourAngle, k));
            }

            item.rotation = Quaternion.Euler(0f, 0f, s.PourAngle);
            onPoured();
            elapsed = 0f;
            while (elapsed < s.PourSeconds) elapsed += await clock.NextFrame(ct);

            elapsed = 0f;
            while (elapsed < s.TiltSeconds)
            {
                elapsed += await clock.NextFrame(ct);
                var k = Mathf.SmoothStep(0f, 1f, elapsed / s.TiltSeconds);
                item.rotation = Quaternion.Euler(0f, 0f, Mathf.LerpAngle(s.PourAngle, 0f, k));
            }

            item.rotation = Quaternion.identity;
        }
    }
}
