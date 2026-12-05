using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using TweenScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class AnimationLazyObjectTests
    {
        [Test]
        public void PlayAsync_WithZeroDuration_CompletesSynchronously()
        {
            var go = new GameObject("TweenAnimationTest");
            try
            {
                var tween = go.AddComponent<TweenAnimation>();
                CancellationTokenSource cts = null;
                var animation = new UniTaskAnimationLazyObject(tween, ref cts, 0f, true);

                // Bug #7: completion is awaited, not subscribed to after Forget(), so a zero-length animation can't be missed.
                var task = animation.PlayAsync();

                Assert.AreEqual(UniTaskStatus.Succeeded, task.Status);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
