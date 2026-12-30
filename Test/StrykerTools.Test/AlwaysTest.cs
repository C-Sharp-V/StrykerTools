namespace CSharpV.StrykerTools.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class AlwaysTest
{
    [Test]
    public void TestConstants()
    {
        const bool TrueValue = Always.True;
        const bool FalseValue = Always.False;
        const string EmptyValue = Always.EmptyString;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(TrueValue, Is.True);
        Assert.That(FalseValue, Is.False);
        Assert.That(EmptyValue, Is.EqualTo(string.Empty));
    }

    [Test]
    public void TestDo()
    {
        int Count = 0;

        bool Result = Always.Do(() => Count++);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Result, Is.True);
        Assert.That(Count, Is.EqualTo(1));
    }

    [Test]
    public void TestDoNull()
    {
        Action NullAction = Sample.CreateNull<Action>();

        Assert.That(() => Always.Do(NullAction), Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("action"));
    }
}
