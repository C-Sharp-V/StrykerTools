# Stryker Tools

[![Build status](https://ci.appveyor.com/api/projects/status/vd6iuorfgr6ffqfg?svg=true)](https://ci.appveyor.com/project/dlebansais/strykertools)
[![codecov](https://codecov.io/gh/C-Sharp-V/StrykerTools/graph/badge.svg?token=B933B5Z1DF)](https://codecov.io/gh/C-Sharp-V/StrykerTools)
[![CodeFactor](https://www.codefactor.io/repository/github/c-sharp-v/strykertools/badge)](https://www.codefactor.io/repository/github/c-sharp-v/strykertools)
[![Mutation testing badge](https://img.shields.io/endpoint?style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2FC-Sharp-V%2FStrykerTools%2Fmaster)](https://dashboard.stryker-mutator.io/reports/github.com/C-Sharp-V/StrykerTools/master)
[![NuGet](https://img.shields.io/nuget/v/C-Sharp-V.StrykerTools.svg)](https://www.nuget.org/packages/C-Sharp-V.StrykerTools)

Stryker.NET mutates common checks, such as testing whether a collection is empty, whether a length is not zero, whether a search found an item, whether a timeout has elapsed, waiting for a duration, extracting a byte from an integer, getting the first item of a collection, clearing an `out` string, or disposing of an object, into equivalent mutants that no test can kill. This source-only package provides extensions for these operations (`IsEmpty`, `IsNonZero`, `IsFound`, `IsTimedOut`, `Sleep`, `Delay`, `ByteAt`, `FirstItem`, `DisposeAlways`) and constants and a method in the class `Always` (`True`, `False`, `EmptyString`, `Do`), so that code using them needs no `// Stryker disable` comments.

The extensions are written as C# 14 extension members, so the package requires C# 14 or later.

The comparisons and operators move into the extensions. The sources of this package are compiled in your project, but Stryker leaves them out of its mutations, so the code that calls the extensions has no operator left to mutate.

The file `StrykerTools/Samples/UsageSample.cs` uses each extension in code where the usual operator would give a mutant that no test can kill, and the mutation tests of this repository check that no mutant survives in it. The sample is not packed.

## Usage

To use the tools, import the `C-Sharp-V.StrykerTools` package, with `PrivateAssets` set to `All` since it contains only source code.

```
<PackageReference Include="C-Sharp-V.StrykerTools" Version="1.7.0" PrivateAssets="All" />
```

Finally, add the `using CSharpV.StrykerTools;` directive at the top of files that use these tools.

## Tools

### IsEmpty

`IsEmpty` is a property of collections (`IReadOnlyCollection<T>`) and strings. It is `true` when the collection has no element or the string has no character, and it replaces `Count == 0` and `Length == 0`. It throws `ArgumentNullException` when the collection or the string is `null`.

```csharp
using CSharpV.StrykerTools;

if (!items.IsEmpty)
    Process(items);
```

Write `!items.IsEmpty` instead of `items.Count > 0`: Stryker mutates `>` into `>=`, and when `Process` also works on an empty collection, the check is only a shortcut, so that mutant gives the same result and survives.

### IsNonZero

`IsNonZero` is a property of `int`. It is `true` when the value is greater than 0, and it replaces `length > 0`, typically on a `Length` or a `Count`.

```csharp
using CSharpV.StrykerTools;

if (text.Length.IsNonZero)
    builder.Append(text);
```

With `text.Length > 0`, Stryker mutates `>` into `>=`. Appending an empty string changes nothing, so the mutant gives the same result and survives.

### IsFound

`IsFound` is a property of `int`. It is `true` when the value is not -1, and it replaces `index != -1` or `index >= 0` on the result of a search method such as `IndexOf`.

```csharp
using CSharpV.StrykerTools;

// A key has at least one character, so the separator is searched after the first one.
int Index = text.IndexOf('=', 1);
if (Index.IsFound)
    key = text[..Index];
```

With `Index >= 0`, Stryker mutates `>=` into `>`. When the item can never be at position 0, as here, that mutant gives the same result and survives.

### IsTimedOut

`IsTimedOut(timeout)` is a method of `Stopwatch`. It returns `true` when the elapsed time is greater than or equal to `timeout`, and it replaces `stopwatch.Elapsed >= timeout`. It throws `ArgumentNullException` when the stopwatch is `null`.

```csharp
using CSharpV.StrykerTools;

while (!IsReady && !Watch.IsTimedOut(MaxWait))
    _ = TimeSpan.FromMilliseconds(10).Sleep();
```

With `stopwatch.Elapsed >= timeout`, Stryker mutates `>=` into `>`. The two differ only when the elapsed time is exactly equal to the timeout, which no test can arrange, so the mutant survives.

`IsTimedOut(timeout, out remaining)` also returns the time remaining before the timeout, or `TimeSpan.Zero` when it has been reached.

```csharp
using CSharpV.StrykerTools;

if (!Watch.IsTimedOut(MinDuration, out TimeSpan Remaining))
    _ = Remaining.Sleep();
```

With `if (Watch.Elapsed < MinDuration)`, Stryker mutates `<` into `<=`. When the elapsed time is exactly `MinDuration`, the remaining time is zero and waiting for it changes nothing, so the mutant survives.

### Sleep

`Sleep()` is a method of `TimeSpan`. It suspends the current thread for that duration by calling `Thread.Sleep`, then returns the duration.

```csharp
using CSharpV.StrykerTools;

_ = TimeSpan.FromMilliseconds(10).Sleep();
```

Stryker removes a statement such as `Thread.Sleep(duration);`. The code then only runs faster, which a test usually cannot detect, so the mutant survives. Stryker does not remove the assignment to the discard `_`, so write the call as `_ = duration.Sleep();`: this is why `Sleep` returns the duration.

The duration must be `Timeout.InfiniteTimeSpan`, or between zero and `int.MaxValue` milliseconds; otherwise `Sleep` throws `ArgumentOutOfRangeException`.

### Delay

`Delay()` and `Delay(cancellationToken)` are methods of `TimeSpan`. They wait asynchronously for that duration by calling `Task.Delay`, then return the duration.

```csharp
using CSharpV.StrykerTools;

_ = await TimeSpan.FromMilliseconds(10).Delay(cancellationToken);
```

As with `Sleep`, Stryker removes a statement such as `await Task.Delay(duration);`, but not the assignment `_ = await duration.Delay();`.

The duration must be in the same range as for `Sleep`; otherwise `Delay` throws `ArgumentOutOfRangeException`. When `cancellationToken` is canceled before the duration has elapsed, `Delay` throws `TaskCanceledException`.

### ByteAt

`ByteAt(index)` is a method of `int` and `long`. It returns one of the bytes of the value, starting with the least significant at index 0, and it replaces `(byte)(value >> (index * 8))`. The index must be from 0 to 3 for an `int` and from 0 to 7 for a `long`; otherwise `ByteAt` throws `ArgumentOutOfRangeException`.

```csharp
using CSharpV.StrykerTools;

byte High = value.ByteAt(3);
```

With `(byte)(value >> 24)`, Stryker mutates the signed shift `>>` into the unsigned shift `>>>`. The two shifts differ only in the bits they add on the left, which the cast to `byte` drops, so the mutant gives the same result and survives.

### FirstItem

`FirstItem()` is a method of sequences (`IEnumerable<T>`), such as collections and dictionaries. It returns the first item, and it replaces `First()`. It throws `ArgumentException` when the sequence is empty, unlike `First()`, which throws `InvalidOperationException`. It throws `ArgumentNullException` when the sequence is `null`.

```csharp
using CSharpV.StrykerTools;

if (nameTable.IsEmpty)
    nameTable.Add(0, "Default");

string FirstName = nameTable.FirstItem().Value;
```

With `nameTable.First()`, Stryker mutates `First()` into `FirstOrDefault()`. The two differ only when the sequence is empty: when it always has at least one item, as here, the mutant gives the same result and survives. A list or an array avoids this mutation with `[0]`, but other collections have no index, and on a dictionary `[0]` looks up a key, not a position.

On a dictionary, the item is an entry, a `KeyValuePair<TKey, TValue>`. To get only the first key or the first value, call `FirstItem()` on the `Keys` or `Values` collection, or read `Key` or `Value` from the entry.

There are two versions of `FirstItem()`: one for collections with a known number of items (`IReadOnlyCollection<T>`), and one for the other sequences, such as the result of a LINQ query. The compiler selects the version from the type of the sequence. They return the same item, and differ only in their contract for the C#V verification: the precondition is `items.Count > 0` for a collection, and `items.Any()` for another sequence.

### DisposeAlways

`DisposeAlways()` is a method of `IDisposable`. It calls `Dispose`, then returns `true`. It throws `ArgumentNullException` when the object is `null`.

```csharp
using CSharpV.StrykerTools;

_ = Source.DisposeAlways();
```

Stryker removes a statement such as `Source.Dispose();`. When disposing of the object has no visible effect, no test can detect it and the mutant survives, but the .NET analyzers require the call. As with `Sleep`, Stryker does not remove the assignment to the discard `_`. The analyzers (CA2000 and CA2213) recognize that the object is disposed of.

Do not write the call in a `catch` block that contains nothing else: Stryker also empties the whole block.

### Always.Do

`Always.Do(action)` runs an action, then returns `true`. It is for the other calls that Stryker removes and whose effect no test can detect. It throws `ArgumentNullException` when the action is `null`.

```csharp
using CSharpV.StrykerTools;

_ = Always.Do(pipe.Disconnect);
```

Use `DisposeAlways` for `Dispose`: with `Always.Do(item.Dispose)`, the analyzers report that the object is not disposed of.

### Always.True and Always.False

`Always.True` and `Always.False` are constants, with the values `true` and `false`. Stryker replaces `true` with `false` and `false` with `true`, but does not mutate a constant.

```csharp
using CSharpV.StrykerTools;

return kind switch
{
    DateTimeKind.Utc => true,
    DateTimeKind.Local => false,
    DateTimeKind.Unspecified => false,
    _ => Always.False,
};
```

The last arm only makes the expression complete. No test uses it, so with `false`, the mutant survives. Write one value per arm: Stryker also replaces an `or` between values with `and`.

Use these constants only where no test can detect the change: they also hide the mutants that a test could detect.

### Always.EmptyString

`Always.EmptyString` is a constant, the same value as `string.Empty`. The only difference is that Stryker does not mutate it.

A method that returns `false` when it fails must still assign its `out` parameters, and it usually clears them:

```csharp
public static bool TryParse(string text, out string value)
{
    if (text.Length > 0)
    {
        value = text;
        return true;
    }

    value = string.Empty;
    return false;
}
```

Stryker mutates `string.Empty` into `"Stryker was here!"`. If no caller reads `value` when the method returns `false`, no test can detect the change and the mutant survives. Writing `value = Always.EmptyString;` instead leaves nothing to mutate on that line:

- Stryker's string mutation recognizes string literals and `string.Empty`, but not a constant defined elsewhere, such as `Always.EmptyString`.
- If Stryker removes the whole assignment, the `out` parameter is left unassigned, the mutant does not compile, and it is not counted in the mutation score.

Use `Always.EmptyString` only where the value is never read. When a caller relies on the string being empty, keep `string.Empty` and write a test that checks it.

### string.None

`string.None` is the earlier form of `Always.EmptyString`, a property with the same value. Use `Always.EmptyString` instead: `string.None` will be removed in a future major version. In a project that uses this package, the C#V verification knows the value of the constant, but not the value of the property.
