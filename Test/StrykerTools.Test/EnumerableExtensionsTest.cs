namespace CSharpV.StrykerTools.Test;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NUnit.Framework;

[TestFixture]
internal class EnumerableExtensionsTest
{
    [Test]
    public void TestSingleItem()
    {
        const string Item = "item";

        HashSet<string> ItemSet = [Item];

        Assert.That(ItemSet.FirstItem(), Is.EqualTo(Item));
    }

    [Test]
    public void TestSeveralItems()
    {
        Queue<int> ItemQueue = new([2, 1, 3]);

        Assert.That(ItemQueue.FirstItem(), Is.EqualTo(2));
    }

    [Test]
    public void TestDictionary()
    {
        SortedDictionary<int, string> Table = new() { [2] = "b", [1] = "a", [3] = "c" };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Table.FirstItem(), Is.EqualTo(new KeyValuePair<int, string>(1, "a")));
        Assert.That(Table.Keys.FirstItem(), Is.EqualTo(1));
        Assert.That(Table.Values.FirstItem(), Is.EqualTo("a"));
    }

    [Test]
    public void TestImmutableArray()
    {
        ImmutableArray<int> Items = [2, 1, 3];

        Assert.That(Items.FirstItem(), Is.EqualTo(2));
    }

    [Test]
    public void TestQuery()
    {
        List<int> ItemList = [2, 1, 3];

        Assert.That(ItemList.Where(item => item < 3).FirstItem(), Is.EqualTo(2));
    }

    [Test]
    public void TestEmptyCollection()
    {
        List<int> ItemList = [];

        Assert.That(ItemList.FirstItem, Throws.ArgumentException.With.Message.StartsWith("The collection is empty.").And.Property(nameof(ArgumentException.ParamName)).EqualTo("items"));
    }

    // The message shows that the call on a query uses the version for sequences.
    [Test]
    public void TestEmptyQuery()
    {
        List<int> ItemList = [2, 1, 3];

        Assert.That(ItemList.Where(item => item > 3).FirstItem, Throws.ArgumentException.With.Message.StartsWith("The sequence is empty.").And.Property(nameof(ArgumentException.ParamName)).EqualTo("items"));
    }

    [Test]
    public void TestNullCollection()
    {
        IReadOnlyCollection<int> NullItems = Sample.CreateNull<IReadOnlyCollection<int>>();

        Assert.That(NullItems.FirstItem, Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("items"));
    }

    [Test]
    public void TestNullSequence()
    {
        IEnumerable<int> NullItems = Sample.CreateNull<IEnumerable<int>>();

        Assert.That(NullItems.FirstItem, Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("items"));
    }
}
