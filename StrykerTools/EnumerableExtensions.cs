namespace CSharpV.StrykerTools;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Provides the <c>FirstItem</c> method to collections, dictionaries and other sequences.
/// </summary>
internal static class EnumerableExtensions
{
    // Stryker disable Linq : the items are not empty when First is called, so First() mutated to FirstOrDefault() cannot be killed.
    extension<T>(IReadOnlyCollection<T> items)
    {
        /// <summary>
        /// Gets the first item, like <see cref="Enumerable.First{TSource}(IEnumerable{TSource})"/>, but in a form that Stryker does not mutate into <c>FirstOrDefault</c>.
        /// </summary>
        /// <returns>The first item.</returns>
        /// <precondition cref="ArgumentNullException" condition="items is not null"><paramref name="items"/> is <see langword="null"/>.</precondition>
        /// <precondition cref="ArgumentException" condition="items.Count &gt; 0"><paramref name="items"/> is empty.</precondition>
        public T FirstItem()
            => (items ?? throw new ArgumentNullException(nameof(items))).Count > 0
                ? items.First()
                : throw new ArgumentException("The collection is empty.", nameof(items));
    }

    // Stryker disable Linq : the items are not empty when First is called, so First() mutated to FirstOrDefault() cannot be killed.
    extension<T>(IEnumerable<T> items)
    {
        /// <summary>
        /// Gets the first item, like <see cref="Enumerable.First{TSource}(IEnumerable{TSource})"/>, but in a form that Stryker does not mutate into <c>FirstOrDefault</c>.
        /// </summary>
        /// <returns>The first item.</returns>
        /// <precondition cref="ArgumentNullException" condition="items is not null"><paramref name="items"/> is <see langword="null"/>.</precondition>
        /// <precondition cref="ArgumentException" condition="items.Any()"><paramref name="items"/> is empty.</precondition>
        public T FirstItem()
            => (items ?? throw new ArgumentNullException(nameof(items))).Any()
                ? items.First()
                : throw new ArgumentException("The sequence is empty.", nameof(items));
    }
}
