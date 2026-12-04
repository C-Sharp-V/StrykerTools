namespace CSharpV.StrykerTools.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class LengthExtensionsTest
{
    [TestCase(0, false)]
    [TestCase(1, true)]
    [TestCase(5, true)]
    [TestCase(-1, false)]
    public void TestIsNonZero(int length, bool expected)
        => Assert.That(length.IsNonZero, Is.EqualTo(expected));

    [Test]
    public void TestStringLength()
    {
        const string Text = "text";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Text.Length.IsNonZero, Is.True);
        Assert.That(string.Empty.Length.IsNonZero, Is.False);
    }
}
