using NUnit.Framework;
using UnityEngine;
using WildcardForest.Events;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class GameEventTypedTests
    {
        private IntEvent _intEvent;

        [SetUp]
        public void SetUp()
        {
            _intEvent = ScriptableObject.CreateInstance<IntEvent>();
        }

        [TearDown]
        public void TearDown()
        {
            _intEvent.ClearListeners();
            Object.DestroyImmediate(_intEvent);
        }

        [Test]
        public void Raise_WithIntPayload_DeliversValueToListener()
        {
            int received = 0;
            _intEvent.AddListener(value => received = value);

            _intEvent.Raise(42);

            Assert.AreEqual(42, received,
                "IntEvent.Raise(42) should deliver 42 to the listener");
        }

        [Test]
        public void RemoveListener_AfterRemoval_DoesNotInvoke()
        {
            int received = -1;
            System.Action<int> listener = value => received = value;
            _intEvent.AddListener(listener);
            _intEvent.RemoveListener(listener);

            _intEvent.Raise(99);

            Assert.AreEqual(-1, received,
                "Removed typed listener should not receive the value");
        }

        [Test]
        public void ClearListeners_AfterClear_NoListenersInvoked()
        {
            int callCount = 0;
            _intEvent.AddListener(_ => callCount++);
            _intEvent.AddListener(_ => callCount++);
            _intEvent.ClearListeners();

            _intEvent.Raise(1);

            Assert.AreEqual(0, callCount,
                "After ClearListeners, typed Raise should invoke zero listeners");
        }

        [Test]
        public void Raise_WithMultipleListeners_AllReceivePayload()
        {
            int sum = 0;
            _intEvent.AddListener(value => sum += value);
            _intEvent.AddListener(value => sum += value);

            _intEvent.Raise(10);

            Assert.AreEqual(20, sum,
                "Both typed listeners should receive the payload value of 10");
        }
    }
}
