namespace CSharpV.StrykerTools;

/// <summary>
/// Provides the <c>IsFound</c> property to indexes returned by search methods such as <see cref="string.IndexOf(char)"/>.
/// </summary>
internal static class IndexExtensions
{
    extension(int index)
    {
        /// <summary>
        /// Gets a value indicating whether the index designates a found item, that is, is not -1.
        /// </summary>
        public bool IsFound => index != -1;
    }
}
