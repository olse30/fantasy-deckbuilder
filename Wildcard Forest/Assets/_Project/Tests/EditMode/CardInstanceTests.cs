using NUnit.Framework;
using UnityEngine;
using WildcardForest.Cards;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class CardInstanceTests
    {
        private CardData _cardData;

        [SetUp]
        public void SetUp()
        {
            _cardData = ScriptableObject.CreateInstance<CardData>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_cardData);
        }

        [Test]
        public void Constructor_WithCardData_AssignsDataProperty()
        {
            var instance = new CardInstance(_cardData);

            Assert.AreSame(_cardData, instance.Data,
                "CardInstance.Data should be the exact same CardData reference passed to constructor");
        }

        [Test]
        public void InstanceId_TwoInstances_SecondIsGreaterThanFirst()
        {
            var instance1 = new CardInstance(_cardData);
            var instance2 = new CardInstance(_cardData);

            Assert.Greater(instance2.InstanceId, instance1.InstanceId,
                "Second instance should have a higher InstanceId than the first");
        }

        [Test]
        public void InstanceId_ThreeInstances_AllUnique()
        {
            var instance1 = new CardInstance(_cardData);
            var instance2 = new CardInstance(_cardData);
            var instance3 = new CardInstance(_cardData);

            Assert.AreNotEqual(instance1.InstanceId, instance2.InstanceId,
                "Instance 1 and 2 should have different IDs");
            Assert.AreNotEqual(instance2.InstanceId, instance3.InstanceId,
                "Instance 2 and 3 should have different IDs");
            Assert.AreNotEqual(instance1.InstanceId, instance3.InstanceId,
                "Instance 1 and 3 should have different IDs");
        }

        [Test]
        public void Data_Property_ReturnsSameReferenceAsConstructorArg()
        {
            var otherData = ScriptableObject.CreateInstance<CardData>();

            try
            {
                var instance1 = new CardInstance(_cardData);
                var instance2 = new CardInstance(otherData);

                Assert.AreSame(_cardData, instance1.Data,
                    "Instance1.Data should reference the first CardData");
                Assert.AreSame(otherData, instance2.Data,
                    "Instance2.Data should reference the second CardData");
                Assert.AreNotSame(instance1.Data, instance2.Data,
                    "Different instances with different data should not share Data references");
            }
            finally
            {
                Object.DestroyImmediate(otherData);
            }
        }
    }
}
