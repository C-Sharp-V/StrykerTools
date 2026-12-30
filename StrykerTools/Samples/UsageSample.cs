namespace CSharpV.StrykerTools;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Shows code that uses the extensions of this package in places where the usual operators would give mutants that no test can kill.
/// The mutation tests check that no mutant survives in this code. This file is not packed, and is compiled only for .NET 10.
/// </summary>
internal static class UsageSample
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(1);

    /// <summary>
    /// Adds items at the end of a list.
    /// </summary>
    /// <param name="list">The list.</param>
    /// <param name="items">The items to add.</param>
    internal static void AddItems(List<string> list, IReadOnlyCollection<string> items)
    {
        // Adding no item changes nothing, so with items.Count > 0, the mutant items.Count >= 0 would survive.
        if (!items.IsEmpty)
            list.AddRange(items);
    }

    /// <summary>
    /// Appends a text at the end of a builder.
    /// </summary>
    /// <param name="builder">The builder.</param>
    /// <param name="text">The text to append.</param>
    internal static void AppendText(StringBuilder builder, string text)
    {
        // Appending an empty string changes nothing, so with text.Length > 0, the mutant text.Length >= 0 would survive.
        if (text.Length.IsNonZero)
            _ = builder.Append(text);
    }

    /// <summary>
    /// Splits a text of the form <c>key=value</c>, where the key has at least one character.
    /// </summary>
    /// <param name="text">The text to split.</param>
    /// <param name="key">The key, if the text could be split.</param>
    /// <param name="value">The value, if the text could be split.</param>
    /// <returns><see langword="true"/> if the text could be split; otherwise, <see langword="false"/>.</returns>
    internal static bool TrySplit(string text, out string key, out string value)
    {
        // The separator is searched after the first character, so its index is never 0, and with Index >= 0, the mutant Index > 0 would survive.
        int Index = text.Length.IsNonZero ? text.IndexOf('=', 1) : -1;

        if (Index.IsFound)
        {
            key = text[..Index];
            value = text[(Index + 1)..];
            return true;
        }

        // The caller does not read key and value when the method fails, so with string.Empty, the mutant "Stryker was here!" would survive.
        key = Always.EmptyString;
        value = Always.EmptyString;
        return false;
    }

    /// <summary>
    /// Waits until a condition is met, checking it at regular intervals.
    /// </summary>
    /// <param name="condition">The condition.</param>
    /// <param name="maxWait">The maximum time to wait.</param>
    /// <returns><see langword="true"/> if the condition is met before <paramref name="maxWait"/> has elapsed; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="maxWait &lt; TimeSpan.MaxValue"><paramref name="maxWait"/> is <see cref="TimeSpan.MaxValue"/>, a time that is never reached.</precondition>
    internal static bool WaitUntil(Func<bool> condition, TimeSpan maxWait)
    {
        if (maxWait == TimeSpan.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(maxWait), "The maximum time to wait must have a limit.");

        Stopwatch Watch = Stopwatch.StartNew();

        while (!condition())
        {
            // The elapsed time is never exactly equal to maxWait, so with Watch.Elapsed >= maxWait, the mutant Watch.Elapsed > maxWait would survive.
            if (Watch.IsTimedOut(maxWait))
                return false;

            _ = PollInterval.Sleep();
        }

        return true;
    }

    /// <summary>
    /// Waits asynchronously until a condition is met, checking it at regular intervals.
    /// </summary>
    /// <param name="condition">The condition.</param>
    /// <param name="maxWait">The maximum time to wait.</param>
    /// <param name="cancellationToken">The token to monitor for a cancellation request.</param>
    /// <returns><see langword="true"/> if the condition is met before <paramref name="maxWait"/> has elapsed; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="maxWait &lt; TimeSpan.MaxValue"><paramref name="maxWait"/> is <see cref="TimeSpan.MaxValue"/>, a time that is never reached.</precondition>
    /// <exception cref="TaskCanceledException"><paramref name="cancellationToken"/> is canceled before the condition is met.</exception>
    internal static async Task<bool> WaitUntilAsync(Func<bool> condition, TimeSpan maxWait, CancellationToken cancellationToken)
    {
        if (maxWait == TimeSpan.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(maxWait), "The maximum time to wait must have a limit.");

        Stopwatch Watch = Stopwatch.StartNew();

        while (!condition())
        {
            if (Watch.IsTimedOut(maxWait))
                return false;

            _ = await PollInterval.Delay(cancellationToken).ConfigureAwait(false);
        }

        return true;
    }

    /// <summary>
    /// Waits until a duration has elapsed since a stopwatch was started.
    /// </summary>
    /// <param name="watch">The stopwatch.</param>
    /// <param name="duration">The duration.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="duration.TotalMilliseconds &lt;= int.MaxValue"><paramref name="duration"/> is greater than <see cref="int.MaxValue"/> milliseconds.</precondition>
    internal static void WaitUntilElapsed(Stopwatch watch, TimeSpan duration)
    {
        // When the elapsed time is exactly the duration, there is nothing left to wait, so with watch.Elapsed < duration, the mutant watch.Elapsed <= duration would survive.
        if (!watch.IsTimedOut(duration, out TimeSpan Remaining))
            _ = Remaining.Sleep();
    }

    /// <summary>
    /// Gets the bytes of a value, starting with the most significant.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The four bytes of <paramref name="value"/>.</returns>
    /// <remarks>
    /// The cast to byte drops the bits that a shift adds on the left, so with <c>(byte)(value &gt;&gt; 24)</c>, the mutant <c>(byte)(value &gt;&gt;&gt; 24)</c> would survive.
    /// </remarks>
    internal static byte[] ToBigEndian(int value)
        => [value.ByteAt(3), value.ByteAt(2), value.ByteAt(1), value.ByteAt(0)];

    /// <summary>
    /// Gets the name with the smallest identifier, adding a default name to the table when it is empty.
    /// </summary>
    /// <param name="nameTable">The names, by identifier.</param>
    /// <returns>The name with the smallest identifier.</returns>
    internal static string GetFirstName(SortedDictionary<int, string> nameTable)
    {
        if (nameTable.IsEmpty)
            nameTable.Add(0, "Default");

        // The table is never empty here, so with nameTable.First(), the mutant nameTable.FirstOrDefault() would survive.
        return nameTable.FirstItem().Value;
    }

    /// <summary>
    /// Reads a line, and closes the reader.
    /// </summary>
    /// <param name="reader">The reader, which is no longer used afterwards.</param>
    /// <returns>The line, or <see langword="null"/> at the end of the text.</returns>
    internal static string? ReadLastLine(TextReader reader)
    {
        string? Line = reader.ReadLine();

        // The tests don't use the reader afterwards, so with reader.Dispose(), the mutant that removes the call would survive.
        _ = reader.DisposeAlways();
        return Line;
    }

    /// <summary>
    /// Writes a text immediately.
    /// </summary>
    /// <param name="writer">The writer.</param>
    /// <param name="text">The text to write.</param>
    internal static void WriteNow(TextWriter writer, string text)
    {
        writer.Write(text);

        // The writer of the tests has no buffer, so with writer.Flush(), the mutant that removes the call would survive.
        _ = Always.Do(writer.Flush);
    }

    /// <summary>
    /// Checks whether a kind of time is the same everywhere.
    /// </summary>
    /// <param name="kind">The kind of time.</param>
    /// <returns><see langword="true"/> if the kind is <see cref="DateTimeKind.Utc"/>; otherwise, <see langword="false"/>.</returns>
    internal static bool IsUniversal(DateTimeKind kind)
        => kind switch
        {
            DateTimeKind.Utc => true,
            DateTimeKind.Local => false,
            DateTimeKind.Unspecified => false,

            // This arm only makes the expression complete, and no test uses it, so with false, the mutant true would survive.
            _ => Always.False,
        };
}
