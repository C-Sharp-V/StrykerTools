namespace CSharpV.StrykerTools;

using System;

/// <summary>
/// Provides the <c>ByteAt</c> method to integers.
/// </summary>
internal static class ByteExtensions
{
    // Stryker disable Bitwise : the low byte of a signed and of an unsigned right shift is the same, so >> mutated to >>> cannot be killed.
    extension(int value)
    {
        /// <summary>
        /// Gets one of the four bytes of the value, starting with the least significant.
        /// </summary>
        /// <param name="index">The index of the byte, 0 for the least significant and 3 for the most significant.</param>
        /// <returns>The byte at <paramref name="index"/>.</returns>
        /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; index &lt;= 3"><paramref name="index"/> is negative or greater than 3.</precondition>
        public byte ByteAt(int index)
            => index is >= 0 and <= 3
                ? unchecked((byte)(value >> (index * 8)))
                : throw new ArgumentOutOfRangeException(nameof(index));
    }

    // Stryker disable Bitwise : the low byte of a signed and of an unsigned right shift is the same, so >> mutated to >>> cannot be killed.
    extension(long value)
    {
        /// <summary>
        /// Gets one of the eight bytes of the value, starting with the least significant.
        /// </summary>
        /// <param name="index">The index of the byte, 0 for the least significant and 7 for the most significant.</param>
        /// <returns>The byte at <paramref name="index"/>.</returns>
        /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; index &lt;= 7"><paramref name="index"/> is negative or greater than 7.</precondition>
        public byte ByteAt(int index)
            => index is >= 0 and <= 7
                ? unchecked((byte)(value >> (index * 8)))
                : throw new ArgumentOutOfRangeException(nameof(index));
    }
}
