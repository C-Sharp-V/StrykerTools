# Stryker Tools

Stryker.NET mutates common checks, such as testing whether a collection is empty, whether a length is not zero, whether a search found an item, whether a timeout has elapsed, waiting for a duration, extracting a byte from an integer, or clearing an `out` string, into equivalent mutants that no test can kill. This source-only package provides extensions for these operations (`IsEmpty`, `IsNonZero`, `IsFound`, `IsTimedOut`, `Sleep`, `Delay`, `ByteAt`, `string.None`), so that code using them needs no `// Stryker disable` comments.

The extensions are written as C# 14 extension members, so the package requires C# 14 or later.
