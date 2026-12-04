namespace CSharpV.StrykerTools;

using System;
using System.Diagnostics;

/// <summary>
/// Provides the <c>IsTimedOut</c> method to <see cref="Stopwatch"/>.
/// </summary>
internal static class StopwatchExtensions
{
    extension(Stopwatch stopwatch)
    {
#pragma warning disable CA2208 // Instantiate argument exceptions correctly: the analyzer does not recognize the receiver of an extension block as a parameter.
        /// <summary>
        /// Checks whether the time measured by the stopwatch has reached a timeout.
        /// </summary>
        /// <param name="timeout">The timeout.</param>
        /// <returns><see langword="true"/> if the elapsed time is greater than or equal to <paramref name="timeout"/>; otherwise, <see langword="false"/>.</returns>
        /// <precondition cref="ArgumentNullException" condition="stopwatch is not null"><paramref name="stopwatch"/> is <see langword="null"/>.</precondition>
        public bool IsTimedOut(TimeSpan timeout) => (stopwatch ?? throw new ArgumentNullException(nameof(stopwatch))).Elapsed >= timeout;
#pragma warning restore CA2208
    }
}
