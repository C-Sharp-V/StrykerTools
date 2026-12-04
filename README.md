# Stryker Tools

Stryker.NET mutates common checks, such as testing whether a collection is empty, whether a search found an item, or whether a timeout has elapsed, into equivalent mutants that no test can kill. This source-only package provides extensions for these checks (`IsEmpty`, `IsFound`, `IsTimedOut`), so that code using them needs no `// Stryker disable` comments.
