using System;
using UnityEngine;

namespace WildcardForest.Core
{
    /// <summary>
    /// Utility for selecting items from a collection using weighted random distribution.
    /// Higher-weight items are proportionally more likely to be selected.
    /// </summary>
    public static class WeightedRandom
    {
        /// <summary>
        /// Selects a random item from the array, weighted by the value returned by
        /// <paramref name="weightSelector"/> for each item. Items with higher weights
        /// are proportionally more likely to be chosen.
        /// </summary>
        /// <typeparam name="T">The type of items to select from.</typeparam>
        /// <param name="items">The array of items to choose from. Must not be null or empty.</param>
        /// <param name="weightSelector">A function returning the weight for each item. Weights must be positive.</param>
        /// <returns>A randomly selected item from the array.</returns>
        /// <exception cref="ArgumentException">Thrown when items array is null or empty.</exception>
        public static T Select<T>(T[] items, Func<T, float> weightSelector)
        {
            if (items == null || items.Length == 0)
                throw new ArgumentException("Items array must not be null or empty.", nameof(items));

            if (items.Length == 1)
                return items[0];

            float totalWeight = 0f;
            for (int i = 0; i < items.Length; i++)
                totalWeight += weightSelector(items[i]);

            float random = UnityEngine.Random.Range(0f, totalWeight);
            float cumulative = 0f;

            for (int i = 0; i < items.Length; i++)
            {
                cumulative += weightSelector(items[i]);
                if (random < cumulative)
                    return items[i];
            }

            // Fallback for floating-point edge cases
            return items[items.Length - 1];
        }
    }
}
