namespace CSharpV.StrykerTools.Test;

using System;
using System.Diagnostics;
using NUnit.Framework;

[TestFixture]
internal class StopwatchExtensionsTest
{
    [Test]
    public void TestTimedOut()
    {
        Stopwatch Watch = Stopwatch.StartNew();

        Assert.That(Watch.IsTimedOut(TimeSpan.Zero), Is.True);
    }

    [Test]
    public void TestTimedOutAtBoundary()
    {
        Stopwatch Watch = new();

        Assert.That(Watch.IsTimedOut(TimeSpan.Zero), Is.True);
    }

    [Test]
    public void TestNotTimedOut()
    {
        Stopwatch Watch = Stopwatch.StartNew();

        Assert.That(Watch.IsTimedOut(TimeSpan.FromHours(1)), Is.False);
    }

    [Test]
    public void TestNullStopwatch()
    {
        Stopwatch NullWatch = Sample.CreateNull<Stopwatch>();

        Assert.That(() => NullWatch.IsTimedOut(TimeSpan.Zero), Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("stopwatch"));
    }
}
