namespace CSharpV.StrykerTools;

using System;
using System.Collections.Generic;

/// <summary>
/// Provides the <c>IsEmpty</c> property to collections and strings, and the <c>string.None</c> property.
/// </summary>
internal static class EmptinessExtensions
{
    extension<T>(IReadOnlyCollection<T> collection)
    {
        /// <summary>
        /// Gets a value indicating whether the collection has no element.
        /// </summary>
        /// <precondition cref="ArgumentNullException" condition="collection is not null"><paramref name="collection"/> is <see langword="null"/>.</precondition>
        public bool IsEmpty => (collection ?? throw new ArgumentNullException(nameof(collection))).Count == 0;
    }

    extension(string text)
    {
        /// <summary>
        /// Gets a value indicating whether the string has no character.
        /// </summary>
        /// <precondition cref="ArgumentNullException" condition="text is not null"><paramref name="text"/> is <see langword="null"/>.</precondition>
        public bool IsEmpty => (text ?? throw new ArgumentNullException(nameof(text))).Length == 0;
    }

    extension(string)
    {
        /// <summary>
        /// Gets the empty string, like <see cref="string.Empty"/>, but in a form that Stryker does not mutate.
        /// Use <see cref="Always.EmptyString"/> instead, which replaces this property: it will be removed in a future major version.
        /// </summary>
        public static string None => string.Empty;
    }
}
