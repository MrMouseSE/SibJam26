using NUnit.Framework;
using PointerScripts;
using UnityEngine;

namespace Tests.EditMode
{
    public class PointerTests
    {
        private GameObject _object;

        [TearDown]
        public void TearDown()
        {
            if (_object != null) Object.DestroyImmediate(_object);
        }

        [Test]
        public void InjectedClick_LivesOneFrame()
        {
            _object = new GameObject("target");
            var target = _object.AddComponent<ClickTarget>();
            var pointer = new PointerMechanic(new PointerComponent(), null);

            pointer.InjectClick(target);
            pointer.Tick();
            Assert.AreSame(target, pointer.Component.Clicked);

            // needs Mouse.current (exists in the editor on a desktop); no press -> no click
            pointer.Tick();
            Assert.IsNull(pointer.Component.Clicked);
        }
    }
}
