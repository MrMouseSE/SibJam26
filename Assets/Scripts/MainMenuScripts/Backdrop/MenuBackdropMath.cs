using UnityEngine;

namespace MainMenuScripts.Backdrop
{
    public static class MenuBackdropMath
    {
        /// <summary>Uniform scale for a sprite of spriteSize (units) at distance from a perspective
        /// camera so it covers the whole view (crops the excess, never leaves empty edges).</summary>
        public static float CoverScale(Vector2 spriteSize, float distance, float verticalFovDegrees, float aspect)
        {
            float viewHeight = 2f * distance * Mathf.Tan(verticalFovDegrees * 0.5f * Mathf.Deg2Rad);
            float viewWidth = viewHeight * aspect;
            return Mathf.Max(viewWidth / spriteSize.x, viewHeight / spriteSize.y);
        }

        public static int LoopFrame(float time, float fps, int frameCount)
        {
            return (int)(time * fps) % frameCount;
        }

        /// <summary>Image pixel (origin top-left, y down) to local units of a centered sprite.</summary>
        public static Vector2 PixelToLocal(Vector2 pixel, Vector2 imageSize, float pixelsPerUnit)
        {
            return new Vector2((pixel.x - imageSize.x * 0.5f) / pixelsPerUnit,
                               (imageSize.y * 0.5f - pixel.y) / pixelsPerUnit);
        }
    }
}
