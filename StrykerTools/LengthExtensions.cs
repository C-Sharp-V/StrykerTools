namespace CSharpV.StrykerTools;

/// <summary>
/// Provides the <c>IsNonZero</c> property to lengths, such as <see cref="string.Length"/>.
/// </summary>
internal static class LengthExtensions
{
    extension(int length)
    {
        /// <summary>
        /// Gets a value indicating whether the length is not zero, that is, is greater than 0.
        /// </summary>
        public bool IsNonZero => length > 0;
    }
}
