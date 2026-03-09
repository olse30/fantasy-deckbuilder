using NUnit.Framework;
using WildcardForest.Grid;

namespace WildcardForest.Tests.EditMode
{
    /// <summary>
    /// Tests for the zig-zag traversal order used by the hero to navigate grid rows.
    /// Even rows traverse left-to-right, odd rows right-to-left.
    /// </summary>
    public class HeroTraversalTests
    {
        [Test]
        public void GetTraversalOrder_EvenRow0_ReturnsLeftToRight()
        {
            int[] order = GridModel.GetTraversalOrder(0, 5);
            Assert.AreEqual(new[] { 0, 1, 2, 3, 4 }, order);
        }

        [Test]
        public void GetTraversalOrder_OddRow1_ReturnsRightToLeft()
        {
            int[] order = GridModel.GetTraversalOrder(1, 5);
            Assert.AreEqual(new[] { 4, 3, 2, 1, 0 }, order);
        }

        [Test]
        public void GetTraversalOrder_EvenRow2_ReturnsLeftToRight()
        {
            int[] order = GridModel.GetTraversalOrder(2, 5);
            Assert.AreEqual(new[] { 0, 1, 2, 3, 4 }, order);
        }

        [Test]
        public void GetTraversalOrder_OddRow99_ReturnsRightToLeft()
        {
            int[] order = GridModel.GetTraversalOrder(99, 5);
            Assert.AreEqual(new[] { 4, 3, 2, 1, 0 }, order);
        }

        [Test]
        public void GetTraversalOrder_ThreeColumns_EvenRow_ReturnsLeftToRight()
        {
            int[] order = GridModel.GetTraversalOrder(0, 3);
            Assert.AreEqual(new[] { 0, 1, 2 }, order);
        }

        [Test]
        public void GetTraversalOrder_ThreeColumns_OddRow_ReturnsRightToLeft()
        {
            int[] order = GridModel.GetTraversalOrder(1, 3);
            Assert.AreEqual(new[] { 2, 1, 0 }, order);
        }

        [Test]
        public void GetTraversalOrder_SingleColumn_AlwaysReturnsZero()
        {
            int[] even = GridModel.GetTraversalOrder(0, 1);
            int[] odd = GridModel.GetTraversalOrder(1, 1);
            Assert.AreEqual(new[] { 0 }, even);
            Assert.AreEqual(new[] { 0 }, odd);
        }
    }
}
