using System.Threading;
using NUnit.Framework;
using TweenScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class AnimationLazyObjectTests
    {
        [Test]
        public void PlayAsync_WithZeroDuration_CompletesAndInvokesAnimationCompleted()
        {
            var go = new GameObject("TweenAnimationTest");
            try
            {
                var tween = go.AddComponent<TweenAnimation>();
                CancellationTokenSource cts = null;
                var animation = new UniTaskAnimationLazyObject(tween, ref cts, 0f, true);
                var completedCount = 0;
                animation.AnimationCompleted += _ => completedCount++;

                var task = animation.PlayAsync();

                Assert.IsTrue(task.Status == Cysharp.Threading.Tasks.UniTaskStatus.Succeeded, "Zero duration completes synchronously");
                Assert.AreEqual(1, completedCount);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
