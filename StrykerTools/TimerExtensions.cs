namespace CSharpV.StrykerTools;

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Provides timing extensions: the <c>IsTimedOut</c> method to <see cref="Stopwatch"/>, and the <c>Sleep</c> and <c>Delay</c> methods to <see cref="TimeSpan"/>.
/// </summary>
internal static class TimerExtensions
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

        /// <summary>
        /// Checks whether the time measured by the stopwatch has reached a timeout, and gets the time remaining before it does.
        /// </summary>
        /// <param name="timeout">The timeout.</param>
        /// <param name="remaining">The time remaining before the timeout, or <see cref="TimeSpan.Zero"/> if it has been reached.</param>
        /// <returns><see langword="true"/> if the elapsed time is greater than or equal to <paramref name="timeout"/>; otherwise, <see langword="false"/>.</returns>
        /// <precondition cref="ArgumentNullException" condition="stopwatch is not null"><paramref name="stopwatch"/> is <see langword="null"/>.</precondition>
        /// <postcondition condition="result || (remaining &gt; TimeSpan.Zero &amp;&amp; remaining &lt;= timeout)"/>
        public bool IsTimedOut(TimeSpan timeout, out TimeSpan remaining)
        {
            TimeSpan Elapsed = (stopwatch ?? throw new ArgumentNullException(nameof(stopwatch))).Elapsed;

            // A single comparison decides both results: a separate Elapsed < timeout would have an equivalent mutant Elapsed <= timeout.
            bool HasTimedOut = Elapsed >= timeout;

            remaining = HasTimedOut ? TimeSpan.Zero : timeout - Elapsed;
            return HasTimedOut;
        }
#pragma warning restore CA2208
    }

    extension(TimeSpan duration)
    {
        /// <summary>
        /// Suspends the current thread for the duration, by calling <see cref="Thread.Sleep(TimeSpan)"/>.
        /// </summary>
        /// <returns>The duration.</returns>
        /// <precondition cref="ArgumentOutOfRangeException" condition="duration == Timeout.InfiniteTimeSpan || (duration &gt;= TimeSpan.Zero &amp;&amp; duration.TotalMilliseconds &lt;= int.MaxValue)"><paramref name="duration"/> is negative and not <see cref="Timeout.InfiniteTimeSpan"/>, or is greater than <see cref="int.MaxValue"/> milliseconds.</precondition>
        public TimeSpan Sleep()
        {
            Thread.Sleep(duration);
            return duration;
        }

        /// <summary>
        /// Waits asynchronously for the duration, by calling <see cref="Task.Delay(TimeSpan)"/>.
        /// </summary>
        /// <returns>The duration.</returns>
        /// <precondition cref="ArgumentOutOfRangeException" condition="duration == Timeout.InfiniteTimeSpan || (duration &gt;= TimeSpan.Zero &amp;&amp; duration.TotalMilliseconds &lt;= int.MaxValue)"><paramref name="duration"/> is negative and not <see cref="Timeout.InfiniteTimeSpan"/>, or is greater than <see cref="int.MaxValue"/> milliseconds.</precondition>
        public async Task<TimeSpan> Delay()
        {
            await Task.Delay(duration).ConfigureAwait(false);
            return duration;
        }

        /// <summary>
        /// Waits asynchronously for the duration, by calling <see cref="Task.Delay(TimeSpan, CancellationToken)"/>.
        /// </summary>
        /// <param name="cancellationToken">The token to monitor for a cancellation request.</param>
        /// <returns>The duration.</returns>
        /// <precondition cref="ArgumentOutOfRangeException" condition="duration == Timeout.InfiniteTimeSpan || (duration &gt;= TimeSpan.Zero &amp;&amp; duration.TotalMilliseconds &lt;= int.MaxValue)"><paramref name="duration"/> is negative and not <see cref="Timeout.InfiniteTimeSpan"/>, or is greater than <see cref="int.MaxValue"/> milliseconds.</precondition>
        /// <exception cref="TaskCanceledException"><paramref name="cancellationToken"/> is canceled before the duration has elapsed.</exception>
        public async Task<TimeSpan> Delay(CancellationToken cancellationToken)
        {
            await Task.Delay(duration, cancellationToken).ConfigureAwait(false);
            return duration;
        }
    }
}
