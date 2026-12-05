# Stryker Tools

[![Build status](https://ci.appveyor.com/api/projects/status/vd6iuorfgr6ffqfg?svg=true)](https://ci.appveyor.com/project/dlebansais/strykertools)
[![codecov](https://codecov.io/gh/C-Sharp-V/StrykerTools/graph/badge.svg?token=B933B5Z1DF)](https://codecov.io/gh/C-Sharp-V/StrykerTools)
[![CodeFactor](https://www.codefactor.io/repository/github/c-sharp-v/strykertools/badge)](https://www.codefactor.io/repository/github/c-sharp-v/strykertools)
[![NuGet](https://img.shields.io/nuget/v/C-Sharp-V.StrykerTools.svg)](https://www.nuget.org/packages/C-Sharp-V.StrykerTools)

Stryker.NET mutates common checks, such as testing whether a collection is empty, whether a length is not zero, whether a search found an item, whether a timeout has elapsed, waiting for a duration, or extracting a byte from an integer, into equivalent mutants that no test can kill. This source-only package provides extensions for these operations (`IsEmpty`, `IsNonZero`, `IsFound`, `IsTimedOut`, `Sleep`, `Delay`, `ByteAt`), so that code using them needs no `// Stryker disable` comments.
