namespace CSharpV.StrykerTools.Test;

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

[TestFixture]
internal class TimerExtensionsTest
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

    [Test]
    public void TestTimedOutWithRemaining()
    {
        Stopwatch Watch = Stopwatch.StartNew();

        bool Result = Watch.IsTimedOut(TimeSpan.Zero, out TimeSpan Remaining);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Result, Is.True);
        Assert.That(Remaining, Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public void TestTimedOutAtBoundaryWithRemaining()
    {
        Stopwatch Watch = new();

        bool Result = Watch.IsTimedOut(TimeSpan.Zero, out TimeSpan Remaining);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Result, Is.True);
        Assert.That(Remaining, Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public void TestNotTimedOutWithRemaining()
    {
        TimeSpan Timeout = TimeSpan.FromHours(1);
        Stopwatch Watch = Stopwatch.StartNew();

        _ = TimeSpan.FromMilliseconds(1).Sleep();
        Watch.Stop();

        bool Result = Watch.IsTimedOut(Timeout, out TimeSpan Remaining);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Result, Is.False);
        Assert.That(Remaining, Is.EqualTo(Timeout - Watch.Elapsed));
    }

    [Test]
    public void TestNullStopwatchWithRemaining()
    {
        Stopwatch NullWatch = Sample.CreateNull<Stopwatch>();

        Assert.That(() => NullWatch.IsTimedOut(TimeSpan.Zero, out _), Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("stopwatch"));
    }

    [Test]
    public void TestSleep()
    {
        TimeSpan Duration = TimeSpan.FromMilliseconds(1);

        Assert.That(Duration.Sleep(), Is.EqualTo(Duration));
    }

    [Test]
    public void TestSleepWithInvalidDuration()
    {
        TimeSpan Duration = TimeSpan.FromMilliseconds(-2);

        Assert.That(() => Duration.Sleep(), Throws.InstanceOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public async Task TestDelay()
    {
        TimeSpan Duration = TimeSpan.FromMilliseconds(1);

        TimeSpan Result = await Duration.Delay().ConfigureAwait(false);

        Assert.That(Result, Is.EqualTo(Duration));
    }

    [Test]
    public async Task TestDelayWithInvalidDuration()
    {
        TimeSpan Duration = TimeSpan.FromMilliseconds(-2);

        await Assert.ThatAsync(() => Duration.Delay(), Throws.InstanceOf<ArgumentOutOfRangeException>()).ConfigureAwait(false);
    }

    [Test]
    public async Task TestDelayWithCancellationToken()
    {
        TimeSpan Duration = TimeSpan.FromMilliseconds(1);

        TimeSpan Result = await Duration.Delay(CancellationToken.None).ConfigureAwait(false);

        Assert.That(Result, Is.EqualTo(Duration));
    }

    [Test]
    public async Task TestDelayCanceled()
    {
        TimeSpan Duration = TimeSpan.FromHours(1);
        using CancellationTokenSource Source = new();

        await Source.CancelAsync().ConfigureAwait(false);

        await Assert.ThatAsync(() => Duration.Delay(Source.Token), Throws.InstanceOf<TaskCanceledException>()).ConfigureAwait(false);
    }

    [Test]
    public async Task TestDelayWithCancellationTokenAndInvalidDuration()
    {
        TimeSpan Duration = TimeSpan.FromMilliseconds(-2);

        await Assert.ThatAsync(() => Duration.Delay(CancellationToken.None), Throws.InstanceOf<ArgumentOutOfRangeException>()).ConfigureAwait(false);
    }
}
