namespace CSharpV.StrykerTools.Test;

using System;
using System.IO;
using NUnit.Framework;

[TestFixture]
internal class DisposableExtensionsTest
{
    [Test]
    public void TestDisposeAlways()
    {
        using MemoryStream Stream = new();

        bool Result = Stream.DisposeAlways();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Result, Is.True);
        Assert.That(Stream.CanRead, Is.False);
    }

    [Test]
    public void TestDisposeNull()
    {
        using IDisposable NullDisposable = Sample.CreateNull<IDisposable>();

        Assert.That(NullDisposable.DisposeAlways, Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("disposable"));
    }
}
