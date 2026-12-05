# Stryker Tools

[![Build status](https://ci.appveyor.com/api/projects/status/vd6iuorfgr6ffqfg?svg=true)](https://ci.appveyor.com/project/dlebansais/strykertools)
[![codecov](https://codecov.io/gh/C-Sharp-V/StrykerTools/graph/badge.svg?token=B933B5Z1DF)](https://codecov.io/gh/C-Sharp-V/StrykerTools)
[![CodeFactor](https://www.codefactor.io/repository/github/c-sharp-v/strykertools/badge)](https://www.codefactor.io/repository/github/c-sharp-v/strykertools)
[![NuGet](https://img.shields.io/nuget/v/C-Sharp-V.StrykerTools.svg)](https://www.nuget.org/packages/C-Sharp-V.StrykerTools)

Stryker.NET mutates common checks, such as testing whether a collection is empty, whether a length is not zero, whether a search found an item, whether a timeout has elapsed, waiting for a duration, extracting a byte from an integer, or clearing an `out` string, into equivalent mutants that no test can kill. This source-only package provides extensions for these operations (`IsEmpty`, `IsNonZero`, `IsFound`, `IsTimedOut`, `Sleep`, `Delay`, `ByteAt`, `string.None`), so that code using them needs no `// Stryker disable` comments.

The extensions are written as C# 14 extension members, so the package requires C# 14 or later.

The comparisons and operators move into the extensions. The sources of this package are compiled in your project, but Stryker leaves them out of its mutations, so the code that calls the extensions has no operator left to mutate.

The file `StrykerTools/Samples/UsageSample.cs` uses each extension in code where the usual operator would give a mutant that no test can kill, and the mutation tests of this repository check that no mutant survives in it. The sample is not packed.

## IsEmpty

`IsEmpty` is a property of collections (`IReadOnlyCollection<T>`) and strings. It is `true` when the collection has no element or the string has no character, and it replaces `Count == 0` and `Length == 0`. It throws `ArgumentNullException` when the collection or the string is `null`.

```csharp
if (!items.IsEmpty)
    Process(items);
```

Write `!items.IsEmpty` instead of `items.Count > 0`: Stryker mutates `>` into `>=`, and when `Process` also works on an empty collection, the check is only a shortcut, so that mutant gives the same result and survives.

## IsNonZero

`IsNonZero` is a property of `int`. It is `true` when the value is greater than 0, and it replaces `length > 0`, typically on a `Length` or a `Count`.

```csharp
if (text.Length.IsNonZero)
    builder.Append(text);
```

With `text.Length > 0`, Stryker mutates `>` into `>=`. Appending an empty string changes nothing, so the mutant gives the same result and survives.

## IsFound

`IsFound` is a property of `int`. It is `true` when the value is not -1, and it replaces `index != -1` or `index >= 0` on the result of a search method such as `IndexOf`.

```csharp
// A key has at least one character, so the separator is searched after the first one.
int Index = text.IndexOf('=', 1);
if (Index.IsFound)
    key = text[..Index];
```

With `Index >= 0`, Stryker mutates `>=` into `>`. When the item can never be at position 0, as here, that mutant gives the same result and survives.

## IsTimedOut

`IsTimedOut(timeout)` is a method of `Stopwatch`. It returns `true` when the elapsed time is greater than or equal to `timeout`, and it replaces `stopwatch.Elapsed >= timeout`. It throws `ArgumentNullException` when the stopwatch is `null`.

```csharp
while (!IsReady && !Watch.IsTimedOut(MaxWait))
    _ = TimeSpan.FromMilliseconds(10).Sleep();
```

With `stopwatch.Elapsed >= timeout`, Stryker mutates `>=` into `>`. The two differ only when the elapsed time is exactly equal to the timeout, which no test can arrange, so the mutant survives.

## Sleep

`Sleep()` is a method of `TimeSpan`. It suspends the current thread for that duration by calling `Thread.Sleep`, then returns the duration.

```csharp
_ = TimeSpan.FromMilliseconds(10).Sleep();
```

Stryker removes a statement such as `Thread.Sleep(duration);`. The code then only runs faster, which a test usually cannot detect, so the mutant survives. Stryker does not remove the assignment to the discard `_`, so write the call as `_ = duration.Sleep();`: this is why `Sleep` returns the duration.

The duration must be `Timeout.InfiniteTimeSpan`, or between zero and `int.MaxValue` milliseconds; otherwise `Sleep` throws `ArgumentOutOfRangeException`.

## Delay

`Delay()` and `Delay(cancellationToken)` are methods of `TimeSpan`. They wait asynchronously for that duration by calling `Task.Delay`, then return the duration.

```csharp
_ = await TimeSpan.FromMilliseconds(10).Delay(cancellationToken);
```

As with `Sleep`, Stryker removes a statement such as `await Task.Delay(duration);`, but not the assignment `_ = await duration.Delay();`.

The duration must be in the same range as for `Sleep`; otherwise `Delay` throws `ArgumentOutOfRangeException`. When `cancellationToken` is canceled before the duration has elapsed, `Delay` throws `TaskCanceledException`.

## ByteAt

`ByteAt(index)` is a method of `int` and `long`. It returns one of the bytes of the value, starting with the least significant at index 0, and it replaces `(byte)(value >> (index * 8))`. The index must be from 0 to 3 for an `int` and from 0 to 7 for a `long`; otherwise `ByteAt` throws `ArgumentOutOfRangeException`.

```csharp
byte High = value.ByteAt(3);
```

With `(byte)(value >> 24)`, Stryker mutates the signed shift `>>` into the unsigned shift `>>>`. The two shifts differ only in the bits they add on the left, which the cast to `byte` drops, so the mutant gives the same result and survives.

## string.None

`string.None` is the empty string, the same value as `string.Empty`. The only difference is that Stryker does not mutate it.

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

Stryker mutates `string.Empty` into `"Stryker was here!"`. If no caller reads `value` when the method returns `false`, no test can detect the change and the mutant survives. Writing `value = string.None;` instead leaves nothing to mutate on that line:

- Stryker's string mutation recognizes string literals and `string.Empty`, but not a property defined elsewhere, such as `string.None`.
- The `string.Empty` inside `string.None` is not mutated either: the sources of this package are compiled in your project, but Stryker leaves them out of its mutations.
- If Stryker removes the whole assignment, the `out` parameter is left unassigned, the mutant does not compile, and it is not counted in the mutation score.

Use `string.None` only where the value is never read. When a caller relies on the string being empty, keep `string.Empty` and write a test that checks it.
