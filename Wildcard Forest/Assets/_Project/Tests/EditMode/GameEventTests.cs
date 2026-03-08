using NUnit.Framework;
using UnityEngine;
using WildcardForest.Events;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class GameEventTests
    {
        private GameEvent _event;

        [SetUp]
        public void SetUp()
        {
            _event = ScriptableObject.CreateInstance<GameEvent>();
        }

        [TearDown]
        public void TearDown()
        {
            _event.ClearListeners();
            Object.DestroyImmediate(_event);
        }

        [Test]
        public void Raise_WithListener_InvokesListener()
        {
            int callCount = 0;
            _event.AddListener(() => callCount++);

            _event.Raise();

            Assert.AreEqual(1, callCount,
                "Raise should invoke the registered listener exactly once");
        }

        [Test]
        public void Raise_WithMultipleListeners_InvokesAll()
        {
            int callCount = 0;
            _event.AddListener(() => callCount++);
            _event.AddListener(() => callCount++);
            _event.AddListener(() => callCount++);

            _event.Raise();

            Assert.AreEqual(3, callCount,
                "Raise should invoke all 3 registered listeners");
        }

        [Test]
        public void RemoveListener_AfterRemoval_DoesNotInvoke()
        {
            int callCount = 0;
            System.Action listener = () => callCount++;
            _event.AddListener(listener);
            _event.RemoveListener(listener);

            _event.Raise();

            Assert.AreEqual(0, callCount,
                "Removed listener should not be invoked on Raise");
        }

        [Test]
        public void ClearListeners_AfterClear_NoListenersInvoked()
        {
            int callCount = 0;
            _event.AddListener(() => callCount++);
            _event.AddListener(() => callCount++);
            _event.ClearListeners();

            _event.Raise();

            Assert.AreEqual(0, callCount,
                "After ClearListeners, Raise should invoke zero listeners");
        }

        [Test]
        public void Raise_WithNoListeners_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _event.Raise(),
                "Raise with no listeners should not throw an exception");
        }

        [Test]
        public void Raise_ListenerRemovesSelf_DoesNotThrow()
        {
            // Reverse iteration in Raise should handle removal during iteration
            int callCount = 0;
            System.Action selfRemover = null;
            selfRemover = () =>
            {
                callCount++;
                _event.RemoveListener(selfRemover);
            };
            _event.AddListener(selfRemover);

            Assert.DoesNotThrow(() => _event.Raise(),
                "Listener removing itself during Raise should not cause issues");
            Assert.AreEqual(1, callCount,
                "Self-removing listener should have been invoked once");
        }
    }
}
