# Stryker Tools

Stryker.NET mutates common checks, such as testing whether a collection is empty, whether a length is not zero, whether a search found an item, whether a timeout has elapsed, or waiting for a duration, into equivalent mutants that no test can kill. This source-only package provides extensions for these operations (`IsEmpty`, `IsNonZero`, `IsFound`, `IsTimedOut`, `Sleep`, `Delay`), so that code using them needs no `// Stryker disable` comments.
