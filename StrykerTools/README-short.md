# Stryker Tools

Stryker.NET mutates some common operations into equivalent mutants that no test can kill. This source-only package provides extensions for these operations, so that code using them needs no `// Stryker disable` comments:

- `IsEmpty`: tests whether a collection or a string is empty.
- `IsNonZero`: tests whether a length is not zero.
- `IsFound`: tests whether a search found an item.
- `IsTimedOut`: tests whether a timeout has elapsed, and can also return the time remaining.
- `Sleep` and `Delay`: wait for a duration.
- `ByteAt`: extracts a byte from an integer.
- `FirstItem`: gets the first item of a collection or a dictionary.
- `DisposeAlways`: disposes of an object.
- `Always.Do`: makes a call whose effect no test can detect.
- `Always.True`, `Always.False` and `Always.EmptyString`: constants that Stryker does not mutate. `Always.EmptyString` replaces `string.None`, which will be removed.

The extensions are written as C# 14 extension members, so the package requires C# 14 or later.

## Usage

To use the tools, import the `C-Sharp-V.StrykerTools` package, with `PrivateAssets` set to `All` since it contains only source code.

```
<PackageReference Include="C-Sharp-V.StrykerTools" Version="1.7.0" PrivateAssets="All" />
```

Finally, add the `using CSharpV.StrykerTools;` directive at the top of files that use these tools.
