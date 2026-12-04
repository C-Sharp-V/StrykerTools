namespace CSharpV.StrykerTools.Test;

using NUnit.Framework;

[TestFixture]
internal class IndexExtensionsTest
{
    [TestCase(-1, false)]
    [TestCase(0, true)]
    [TestCase(5, true)]
    [TestCase(-2, true)]
    public void TestIsFound(int index, bool expected)
        => Assert.That(index.IsFound, Is.EqualTo(expected));
}
