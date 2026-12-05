using System;
using UnityEngine;

namespace MainMenuScripts.Backdrop
{
    [Serializable]
    public class LeafFrames
    {
        public Sprite[] Frames;
    }

    /// <summary>Leaves rarely falling outside the window. Positions come from FallingLeavesMechanic
    /// in backdrop image pixels and are mapped onto the backdrop sprite.</summary>
    public class MenuLeavesContainer : MonoBehaviour
    {
        public SpriteRenderer[] Pool;
        public LeafFrames[] Leaves;
        public FallingLeavesSettings Settings;
        public Vector2 ImageSize = new(2752f, 1536f);
        public float PixelsPerUnit = 100f;

        private FallingLeavesMechanic _mechanic;
        private FallingLeaf[] _leaves;
        private bool[] _busy;

        private void Start()
        {
            _mechanic = new FallingLeavesMechanic(Settings, Leaves.Length, new System.Random(), Time.time);
            _leaves = new FallingLeaf[Pool.Length];
            _busy = new bool[Pool.Length];
            foreach (var leafRenderer in Pool) leafRenderer.enabled = false;
        }

        private void Update()
        {
            float now = Time.time;
            if (_mechanic.TrySpawn(now, out var spawned))
            {
                int slot = Array.IndexOf(_busy, false);
                if (slot >= 0)
                {
                    _leaves[slot] = spawned;
                    _busy[slot] = true;
                    Pool[slot].enabled = true;
                }
            }

            for (int i = 0; i < Pool.Length; i++)
            {
                if (!_busy[i]) continue;

                ref var leaf = ref _leaves[i];
                var leafRenderer = Pool[i];
                if (_mechanic.IsFinished(leaf, now))
                {
                    _busy[i] = false;
                    leafRenderer.enabled = false;
                    continue;
                }

                var frames = Leaves[leaf.Kind].Frames;
                leafRenderer.sprite = frames[MenuBackdropMath.LoopFrame(now - leaf.StartTime, leaf.TumbleFps, frames.Length)];
                leafRenderer.transform.localPosition = MenuBackdropMath.PixelToLocal(
                    FallingLeavesMechanic.Position(leaf, now), ImageSize, PixelsPerUnit);
                var color = leafRenderer.color;
                color.a = _mechanic.Alpha(leaf, now);
                leafRenderer.color = color;
            }
        }
    }
}
