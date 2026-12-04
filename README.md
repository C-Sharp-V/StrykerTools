# Stryker Tools

Stryker.NET mutates common checks, such as testing whether a collection is empty, whether a length is not zero, whether a search found an item, whether a timeout has elapsed, waiting for a duration, or extracting a byte from an integer, into equivalent mutants that no test can kill. This source-only package provides extensions for these operations (`IsEmpty`, `IsNonZero`, `IsFound`, `IsTimedOut`, `Sleep`, `Delay`, `ByteAt`), so that code using them needs no `// Stryker disable` comments.
