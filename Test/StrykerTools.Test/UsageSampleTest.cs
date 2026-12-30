namespace CSharpV.StrykerTools.Test;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

[TestFixture]
internal class UsageSampleTest
{
    [Test]
    public void TestAddItems()
    {
        List<string> List = ["a"];

        UsageSample.AddItems(List, ["b", "c"]);

        Assert.That(List, Is.EqualTo(["a", "b", "c"]));
    }

    [Test]
    public void TestAddNoItem()
    {
        List<string> List = ["a"];

        UsageSample.AddItems(List, []);

        Assert.That(List, Is.EqualTo(["a"]));
    }

    [Test]
    public void TestAppendText()
    {
        StringBuilder Builder = new("a");

        UsageSample.AppendText(Builder, "b");

        Assert.That(Builder.ToString(), Is.EqualTo("ab"));
    }

    [Test]
    public void TestAppendEmptyText()
    {
        StringBuilder Builder = new("a");

        UsageSample.AppendText(Builder, string.Empty);

        Assert.That(Builder.ToString(), Is.EqualTo("a"));
    }

    [TestCase("key=value", "key", "value")]
    [TestCase("ab=c", "ab", "c")]
    [TestCase("a=b=c", "a", "b=c")]
    public void TestTrySplit(string text, string expectedKey, string expectedValue)
    {
        bool IsSplit = UsageSample.TrySplit(text, out string Key, out string Value);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsSplit, Is.True);
        Assert.That(Key, Is.EqualTo(expectedKey));
        Assert.That(Value, Is.EqualTo(expectedValue));
    }

    [TestCase("")]
    [TestCase("key")]
    [TestCase("=value")]
    public void TestTrySplitFails(string text)
        => Assert.That(UsageSample.TrySplit(text, out _, out _), Is.False);

    [Test]
    public void TestWaitUntilMet()
    {
        int Count = 0;

        Assert.That(UsageSample.WaitUntil(() => ++Count > 2, TimeSpan.FromHours(1)), Is.True);
    }

    [Test]
    public void TestWaitUntilTimedOut()
        => Assert.That(UsageSample.WaitUntil(() => false, TimeSpan.Zero), Is.False);

    [Test]
    public void TestWaitUntilNoTimeout()
        => Assert.That(() => UsageSample.WaitUntil(() => true, TimeSpan.MaxValue), Throws.InstanceOf<ArgumentOutOfRangeException>().With.Message.StartsWith("The maximum time to wait must have a limit.").And.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("maxWait"));

    [Test]
    public async Task TestWaitUntilAsyncMet()
    {
        int Count = 0;

        Assert.That(await UsageSample.WaitUntilAsync(() => ++Count > 2, TimeSpan.FromHours(1), CancellationToken.None).ConfigureAwait(false), Is.True);
    }

    [Test]
    public async Task TestWaitUntilAsyncTimedOut()
        => Assert.That(await UsageSample.WaitUntilAsync(() => false, TimeSpan.Zero, CancellationToken.None).ConfigureAwait(false), Is.False);

    [Test]
    public void TestWaitUntilAsyncNoTimeout()
        => Assert.That(async () => await UsageSample.WaitUntilAsync(() => true, TimeSpan.MaxValue, CancellationToken.None).ConfigureAwait(false), Throws.InstanceOf<ArgumentOutOfRangeException>().With.Message.StartsWith("The maximum time to wait must have a limit.").And.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("maxWait"));

    [Test]
    public void TestWaitUntilElapsed()
    {
        TimeSpan Duration = TimeSpan.FromMilliseconds(50);
        Stopwatch Watch = Stopwatch.StartNew();

        UsageSample.WaitUntilElapsed(Watch, Duration);

        // Thread.Sleep may wake up slightly early, so the test only checks that the method waited.
        Assert.That(Watch.Elapsed, Is.GreaterThan(Duration / 2));
    }

    [Test]
    public void TestWaitUntilElapsedAlreadyElapsed()
    {
        Stopwatch Watch = new();

        UsageSample.WaitUntilElapsed(Watch, TimeSpan.Zero);

        Assert.That(Watch.Elapsed, Is.EqualTo(TimeSpan.Zero));
    }

    [Test]
    public void TestToBigEndian()
    {
        byte[] Expected = [1, 2, 3, 4];

        Assert.That(UsageSample.ToBigEndian(0x01020304), Is.EqualTo(Expected));
    }

    [Test]
    public void TestToBigEndianNegative()
    {
        byte[] Expected = [0xFF, 0xFF, 0xFF, 0xFE];

        Assert.That(UsageSample.ToBigEndian(-2), Is.EqualTo(Expected));
    }

    [Test]
    public void TestGetFirstName()
    {
        const string FirstName = "a";

        SortedDictionary<int, string> NameTable = new() { [2] = "b", [1] = FirstName };

        Assert.That(UsageSample.GetFirstName(NameTable), Is.EqualTo(FirstName));
    }

    [Test]
    public void TestGetFirstNameEmpty()
    {
        SortedDictionary<int, string> NameTable = [];

        Assert.That(UsageSample.GetFirstName(NameTable), Is.EqualTo("Default"));
    }

    [TestCase("first", "first")]
    [TestCase("first\nsecond", "first")]
    [TestCase("", null)]
    public void TestReadLastLine(string text, string? expected)
    {
        using StringReader Reader = new(text);

        Assert.That(UsageSample.ReadLastLine(Reader), Is.EqualTo(expected));
    }

    [Test]
    public void TestWriteNow()
    {
        const string Text = "text";

        using StringWriter Writer = new();

        UsageSample.WriteNow(Writer, Text);

        Assert.That(Writer.ToString(), Is.EqualTo(Text));
    }

    [TestCase(DateTimeKind.Utc, true)]
    [TestCase(DateTimeKind.Local, false)]
    [TestCase(DateTimeKind.Unspecified, false)]
    public void TestIsUniversal(DateTimeKind kind, bool expected)
        => Assert.That(UsageSample.IsUniversal(kind), Is.EqualTo(expected));
}
