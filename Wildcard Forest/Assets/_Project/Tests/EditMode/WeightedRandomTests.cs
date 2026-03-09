using System;
using System.Collections.Generic;
using NUnit.Framework;
using WildcardForest.Core;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class WeightedRandomTests
    {
        [Test]
        public void Select_SingleItem_ReturnsThatItem()
        {
            var items = new[] { "only" };
            var result = WeightedRandom.Select(items, _ => 1f);

            Assert.AreEqual("only", result, "Single-item selection should always return that item");
        }

        [Test]
        public void Select_NullArray_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                WeightedRandom.Select<string>(null, _ => 1f));
        }

        [Test]
        public void Select_EmptyArray_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                WeightedRandom.Select(Array.Empty<string>(), _ => 1f));
        }

        [Test]
        public void Select_WeightedItems_DistributionMatchesWeights()
        {
            // Items with weights [10, 5, 1] => expected ~62.5%, ~31.25%, ~6.25%
            var items = new[] { "A", "B", "C" };
            float[] weights = { 10f, 5f, 1f };
            float totalWeight = 16f;

            var counts = new Dictionary<string, int> { { "A", 0 }, { "B", 0 }, { "C", 0 } };
            const int samples = 10000;

            for (int i = 0; i < samples; i++)
            {
                var result = WeightedRandom.Select(items, item =>
                    item == "A" ? weights[0] : item == "B" ? weights[1] : weights[2]);
                counts[result]++;
            }

            float aPercent = counts["A"] / (float)samples;
            float bPercent = counts["B"] / (float)samples;
            float cPercent = counts["C"] / (float)samples;

            // Tolerance: 10% of total (0.10)
            Assert.AreEqual(weights[0] / totalWeight, aPercent, 0.10f,
                $"Item A appeared {aPercent:P1}, expected ~{weights[0] / totalWeight:P1}");
            Assert.AreEqual(weights[1] / totalWeight, bPercent, 0.10f,
                $"Item B appeared {bPercent:P1}, expected ~{weights[1] / totalWeight:P1}");
            Assert.AreEqual(weights[2] / totalWeight, cPercent, 0.10f,
                $"Item C appeared {cPercent:P1}, expected ~{weights[2] / totalWeight:P1}");
        }

        [Test]
        public void Select_AllSameWeight_EvenDistribution()
        {
            var items = new[] { "X", "Y", "Z" };
            var counts = new Dictionary<string, int> { { "X", 0 }, { "Y", 0 }, { "Z", 0 } };
            const int samples = 9000;

            for (int i = 0; i < samples; i++)
            {
                var result = WeightedRandom.Select(items, _ => 1f);
                counts[result]++;
            }

            float expected = 1f / 3f;
            foreach (var kvp in counts)
            {
                float actual = kvp.Value / (float)samples;
                Assert.AreEqual(expected, actual, 0.10f,
                    $"Item {kvp.Key} appeared {actual:P1}, expected ~{expected:P1}");
            }
        }
    }
}
