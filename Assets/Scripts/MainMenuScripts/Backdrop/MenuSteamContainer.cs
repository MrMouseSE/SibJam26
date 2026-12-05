using UnityEngine;

namespace MainMenuScripts.Backdrop
{
    /// <summary>Steam over the mug: a looping frame sequence, always playing.</summary>
    public class MenuSteamContainer : MonoBehaviour
    {
        public SpriteRenderer Renderer;
        public Sprite[] Frames;
        public float Fps = 16f;

        private void Update()
        {
            Renderer.sprite = Frames[MenuBackdropMath.LoopFrame(Time.time, Fps, Frames.Length)];
        }
    }
}
