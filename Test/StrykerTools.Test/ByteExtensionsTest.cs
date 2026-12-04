namespace CSharpV.StrykerTools.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class ByteExtensionsTest
{
    [TestCase(0x12345678, 0, 0x78)]
    [TestCase(0x12345678, 1, 0x56)]
    [TestCase(0x12345678, 2, 0x34)]
    [TestCase(0x12345678, 3, 0x12)]
    [TestCase(-2, 0, 0xFE)]
    [TestCase(-2, 3, 0xFF)]
    [TestCase(int.MinValue, 3, 0x80)]
    public void TestByteAt(int value, int index, int expected)
        => Assert.That(value.ByteAt(index), Is.EqualTo((byte)expected));

    [TestCase(-1)]
    [TestCase(4)]
    [TestCase(int.MinValue)]
    [TestCase(int.MaxValue)]
    public void TestByteAtOutOfRange(int index)
        => Assert.That(() => 0x12345678.ByteAt(index), Throws.InstanceOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("index"));

    [TestCase(0x123456789ABCDEF0L, 0, 0xF0)]
    [TestCase(0x123456789ABCDEF0L, 1, 0xDE)]
    [TestCase(0x123456789ABCDEF0L, 2, 0xBC)]
    [TestCase(0x123456789ABCDEF0L, 3, 0x9A)]
    [TestCase(0x123456789ABCDEF0L, 4, 0x78)]
    [TestCase(0x123456789ABCDEF0L, 5, 0x56)]
    [TestCase(0x123456789ABCDEF0L, 6, 0x34)]
    [TestCase(0x123456789ABCDEF0L, 7, 0x12)]
    [TestCase(-2L, 0, 0xFE)]
    [TestCase(-2L, 7, 0xFF)]
    [TestCase(long.MinValue, 7, 0x80)]
    public void TestLongByteAt(long value, int index, int expected)
        => Assert.That(value.ByteAt(index), Is.EqualTo((byte)expected));

    [TestCase(-1)]
    [TestCase(8)]
    [TestCase(int.MinValue)]
    [TestCase(int.MaxValue)]
    public void TestLongByteAtOutOfRange(int index)
        => Assert.That(() => 0x123456789ABCDEF0L.ByteAt(index), Throws.InstanceOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("index"));
}
