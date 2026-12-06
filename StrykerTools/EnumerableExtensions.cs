namespace CSharpV.StrykerTools;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Provides the <c>FirstItem</c> method to sequences, such as collections and dictionaries.
/// </summary>
internal static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> items)
    {
        /// <summary>
        /// Gets the first item, like <see cref="Enumerable.First{TSource}(IEnumerable{TSource})"/>, but in a form that Stryker does not mutate into <c>FirstOrDefault</c>.
        /// </summary>
        /// <returns>The first item.</returns>
        /// <precondition cref="ArgumentNullException" condition="items is not null"><paramref name="items"/> is <see langword="null"/>.</precondition>
        /// <precondition cref="InvalidOperationException" condition="items.Any()"><paramref name="items"/> is empty.</precondition>
        public T FirstItem() => (items ?? throw new ArgumentNullException(nameof(items))).First();
    }
}
