using System;
using NUnit.Framework;
using WildcardForest.Hero;

namespace WildcardForest.Tests.EditMode
{
    /// <summary>
    /// Tests that the HeroState enum is correctly defined with all expected values.
    /// </summary>
    public class HeroStateTests
    {
        [Test]
        public void HeroState_HasExactlyFourValues()
        {
            var values = Enum.GetValues(typeof(HeroState));
            Assert.AreEqual(4, values.Length);
        }

        [Test]
        public void HeroState_ContainsIdle()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(HeroState), HeroState.Idle));
        }

        [Test]
        public void HeroState_ContainsWalking()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(HeroState), HeroState.Walking));
        }

        [Test]
        public void HeroState_ContainsAttacking()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(HeroState), HeroState.Attacking));
        }

        [Test]
        public void HeroState_ContainsCollecting()
        {
            Assert.IsTrue(Enum.IsDefined(typeof(HeroState), HeroState.Collecting));
        }
    }
}
