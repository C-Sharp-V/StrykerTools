namespace CSharpV.StrykerTools;

using System;

/// <summary>
/// Provides the <c>DisposeAlways</c> method to disposable objects.
/// </summary>
internal static class DisposableExtensions
{
#pragma warning disable CSL1013 // Change extension method to extension member: with an extension member, the .NET analyzers (CA2000, CA2213) don't see that the object is disposed of.
#pragma warning disable IDISP007 // Don't dispose injected: disposing of its argument is the purpose of this method.
    /// <summary>
    /// Disposes of an object, by calling <see cref="IDisposable.Dispose"/>, in a form that Stryker does not remove.
    /// </summary>
    /// <param name="disposable">The object to dispose of.</param>
    /// <returns><see langword="true"/> always, so that the result can be assigned to a discard.</returns>
    /// <precondition cref="ArgumentNullException" condition="disposable is not null"><paramref name="disposable"/> is <see langword="null"/>.</precondition>
    public static bool DisposeAlways(this IDisposable disposable)
    {
        (disposable ?? throw new ArgumentNullException(nameof(disposable))).Dispose();
        return true;
    }
#pragma warning restore IDISP007
#pragma warning restore CSL1013
}
