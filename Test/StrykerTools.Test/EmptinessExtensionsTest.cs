namespace CSharpV.StrykerTools.Test;

using System;
using System.Collections.Generic;
using NUnit.Framework;

[TestFixture]
internal class EmptinessExtensionsTest
{
    [Test]
    public void TestEmptyCollection()
    {
        List<int> Collection = [];

        Assert.That(Collection.IsEmpty, Is.True);
    }

    [Test]
    public void TestNonEmptyCollection()
    {
        List<int> Collection = [1, 2];

        Assert.That(Collection.IsEmpty, Is.False);
    }

    [Test]
    public void TestArray()
    {
        int[] EmptyArray = [];
        int[] NonEmptyArray = [1];

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(EmptyArray.IsEmpty, Is.True);
        Assert.That(NonEmptyArray.IsEmpty, Is.False);
    }

    [Test]
    public void TestNullCollection()
    {
        IReadOnlyCollection<int> NullCollection = Sample.CreateNull<IReadOnlyCollection<int>>();

        Assert.That(() => NullCollection.IsEmpty, Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("collection"));
    }

    [Test]
    public void TestEmptyString()
    {
        string Text = string.Empty;

        Assert.That(Text.IsEmpty, Is.True);
    }

    [Test]
    public void TestNonEmptyString()
    {
        const string Text = "text";

        Assert.That(Text.IsEmpty, Is.False);
    }

    [Test]
    public void TestNullString()
    {
        string NullText = Sample.CreateNull<string>();

        Assert.That(() => NullText.IsEmpty, Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("text"));
    }

    [Test]
    public void TestNone()
        => Assert.That(string.None, Is.EqualTo(string.Empty));
}
