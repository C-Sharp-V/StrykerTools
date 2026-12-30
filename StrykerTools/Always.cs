namespace CSharpV.StrykerTools;

using System;

/// <summary>
/// Provides constants that Stryker does not mutate, and a method to make calls that Stryker does not remove.
/// </summary>
internal static class Always
{
    /// <summary>
    /// The value <see langword="true"/>, in a form that Stryker does not mutate.
    /// </summary>
    public const bool True = true;

    /// <summary>
    /// The value <see langword="false"/>, in a form that Stryker does not mutate.
    /// </summary>
    public const bool False = false;

    /// <summary>
    /// The empty string, like <see cref="string.Empty"/>, but in a form that Stryker does not mutate.
    /// </summary>
    public const string EmptyString = "";

    /// <summary>
    /// Runs an action, in a form that Stryker does not remove.
    /// </summary>
    /// <param name="action">The action to run.</param>
    /// <returns><see langword="true"/> always, so that the result can be assigned to a discard.</returns>
    /// <precondition cref="ArgumentNullException" condition="action is not null"><paramref name="action"/> is <see langword="null"/>.</precondition>
    public static bool Do(Action action)
    {
#if NET6_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(action);
#else
        if (action is null)
            throw new ArgumentNullException(nameof(action));
#endif

        action();
        return true;
    }
}
