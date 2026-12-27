# MultiMap

[![License: MIT OR Apache-2.0](https://img.shields.io/badge/License-MIT%20OR%20Apache--2.0-blue.svg)](../LICENSE-MIT.md)
[![.NET](https://img.shields.io/badge/.NET-11.0%20%7C%2010.0%20%7C%209.0%20%7C%208.0-blue.svg)](https://dotnet.microsoft.com/)
[![C# 14](https://img.shields.io/badge/C%23-14.0-blue)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![NuGet](https://img.shields.io/nuget/v/MultiMap.svg)](https://www.nuget.org/packages/MultiMap/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MultiMap.svg)](https://www.nuget.org/packages/MultiMap/)
[![Coverage](https://img.shields.io/badge/coverage-97.00--97.06%25%20line%20%7C%2093.45--93.54%25%20branch%20%7C%2097.71%25%20method-brightgreen)](https://github.com/TigoS/MultiMap/blob/master/Docs/Testing.md#code-coverage-coverlet)
[![Build](https://img.shields.io/badge/tests-9116%2F9116%20passing-success)](https://github.com/TigoS/MultiMap/actions/workflows/ci.yml)

[![Roslyn](https://img.shields.io/badge/Microsoft.CodeAnalysis.CSharp-v5.12.0-blue)](https://www.nuget.org/packages/Microsoft.CodeAnalysis.CSharp)
[![BenchmarkDotNet](https://img.shields.io/badge/BenchmarkDotNet-v0.15.8-blue)](https://benchmarkdotnet.org/)
[![Benchmark Diagnostics](https://img.shields.io/badge/Microsoft.VisualStudio.DiagnosticsHub.BenchmarkDotNetDiagnosers-v18.13.37903.2-blue)](https://www.nuget.org/packages/Microsoft.VisualStudio.DiagnosticsHub.BenchmarkDotNetDiagnosers)

[![NUnit](https://img.shields.io/badge/tests-NUnit%205.0.0-green)](https://nunit.org/)
[![NUnit3 Adapter](https://img.shields.io/badge/NUnit3TestAdapter-v6.4.0-blue)](https://www.nuget.org/packages/NUnit3TestAdapter)
[![Test SDK](https://img.shields.io/badge/Microsoft.NET.Test.Sdk-v18.13.0-blue)](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk)
[![FsCheck](https://img.shields.io/badge/property%20tests-FsCheck.NUnit%203.6.0-6f42c1)](https://www.nuget.org/packages/FsCheck.NUnit)
[![Coverlet](https://img.shields.io/badge/coverlet.collector-v10.1.1-blue)](https://www.nuget.org/packages/coverlet.collector)

A **.NET** library providing various multimap implementations — collections that associate each generic key with one or more generic values.
Includes _**list-based**_, _**set-based**_, _**sorted**_, _**concurrent**_, _**reader-writer locked**_, and _**async**_ variants with set-like extension methods.
Targets **.NET 11**, **.NET 10**, **.NET 9**, and **.NET 8**.

## Table of Contents

- [Testing](#testing)
  - [Test Files and Fixtures](#test-files-and-fixtures)
  - [Code Coverage (Coverlet)](#code-coverage-coverlet)

## Testing

The library includes **9,116 unit-test executions** written with **NUnit 5**, running on **net11.0**, **net10.0**, **net9.0**, and **net8.0** (**2,279 per framework**). The 2026-12-11 revalidation completed with zero failures and zero skipped tests.

```shell
dotnet test MultiMap.Tests/MultiMap.Tests.csproj --configuration Release
```

### Test Files and Fixtures

| File | Fixture Classes | Notes |
|---|---|---|
| `ConcurrentMultiMap_UnitTests.cs` | `ConcurrentMultiMapTests`, `ConcurrentMultiMap_ConstructorAndBranchTests`, `ConcurrentMultiMap_AddRangeAndEqualsBranchTests`, `ConcurrentMultiMap_StressTests` | Concurrent-dictionary implementation, constructor/branch gaps, stress |
| `MultiMapAsync_UnitTests.cs` | `MultiMapAsyncTests`, `MultiMapAsync_GenericInterfaceEqualsTests`, `MultiMapAsync_StressTests` | Async implementation, generic-interface equality paths, stress |
| `MultiMapBase_UnitTests.cs` | `MultiMapSetBaseTests`, `MultiMapListBaseTests`, `SortedMultiMapBaseTests`, `MultiMapBase_ExtraContractTests` | Shared base-class contract for all `MultiMapBase`-derived types |
| `MultiMapBase_RemoveRangeBatching_UnitTests.cs` | `MultiMapBaseRemoveRangeBatchingTests` | Regression coverage for comparer-aware sorted-key grouping in batched `RemoveRange` |
| `MultiMapBoundaryConditions_UnitTests.cs` | `MultiMapBoundaryConditionsTests`, `AdditionalBoundaryTests`, `ConcurrentMultiMap_CoverageBoostTests`, `MultiMapHelper_CoverageBoostTests`, `MultiMapAsync_EqualsNullPathTests`, `MultiMapBase_ValuesEnumerator_ExplicitCurrentTests`, `MultiMapList_ConstructorTests`, `MultiMapSet_EqualsCoverageTests`, `SortedMultiMap_EqualsCoverageTests`, `MultiMapLock_SetOperationsSelfReferenceTests`, `MultiMapAsync_StressTests`, `MultiMapAsync_EqualsAsyncForeignTests`, `ConcurrentSetPublicSurfaceTests`, `MultiMapAsync_GeneralInterfacePathTests`, `ConcurrentMultiMap_EqualsBranchTests`, `MultiMapSet_EqualsBranchTests`, `MultiMapList_EqualsBranchTests`, `SortedMultiMap_EqualsBranchTests`, `MultiMapLock_EqualsBranchTests`, `MultiMapAsync_FastPathBranchTests`, `NonEquatableConstraintTests` | Boundary conditions, coverage-gap fills, equals-branch coverage, constraint tests |
| `MultiMapHelper_UnitTests.cs` | `MultiMapHelperTests`, `MultiMapHelperWithMultiMapSetTests`, `MultiMapHelperWithSortedMultiMapTests`, `MultiMapHelperWithConcurrentMultiMapTests`, `MultiMapHelperWithMultiMapListTests`, `MultiMapHelperWithMultiMapLockTests`, `MultiMapHelperAsyncTests`, `MultiMapHelperWithSortedMultiMapEdgeCaseTests`, `MultiMapHelperWithConcurrentMultiMapEdgeCaseTests`, `MultiMapHelperWithMultiMapListEdgeCaseTests`, `MultiMapHelperWithMultiMapLockEdgeCaseTests`, `MultiMapHelper_IMultiMapOverloadsTests`, `MultiMapHelperExtensionAsyncTests` | `MultiMapHelper` sync/async extension methods across all implementations |
| `MultiMapList_UnitTest.cs` | `MultiMapListTests`, `MultiMapList_ConstructorAndHashTests`, `MultiMapList_CoverageTests` | List-based implementation |
| `MultiMapProperty_UnitTests.cs` | `MultiMapPropertyTests` | FsCheck/NUnit property tests for add/containment, distinct counts, and batched RemoveRange invariants |
| `MultiMapOptions_UnitTests.cs` | `MultiMapOptionsTests` | Option records and constructor wiring for base, concurrent, lock, async, set, and sorted maps |
| `MultiMapLock_UnitTests.cs` | `MultiMapLockTests`, `MultiMapLock_ExtraStressTests`, `MultiMapLock_StressTests`, `MultiMapLock_CancellationTokenTests`, `Guard_NotNullMessageTests` | RW-lock implementation, cancellation-token paths, stress |
| `MultiMapSet_UnitTests.cs` | `MultiMapSetTests`, `MultiMapSet_ConstructorAndHashTests` | HashSet-based implementation |
| `SortedMultiMap_UnitTests.cs` | `SortedMultiMapTests`, `SortedMultiMap_ConstructorAndHashTests` | Sorted implementation |
| `SourceGenerator_UnitTests.cs` | `SourceGeneratorUnitTests` | Comparable source-generation metadata, generated `IComparable` behavior, and value enumeration regression coverage |

### Code Coverage (Coverlet)

Code coverage is collected with **Coverlet** (`coverlet.collector`) during `dotnet test`.

```shell
dotnet test MultiMap.Tests/MultiMap.Tests.csproj --configuration Release --collect:"XPlat Code Coverage"
```

The 2026-12-11 per-target runs produced **97.00%-97.06% line coverage** (**3,528-3,530 of 3,637 lines**), **93.45%-93.54% branch coverage** (**1,056-1,057 of 1,130 branches**), and **97.71% method coverage** (**341 of 349 methods**) across the four target frameworks. `net11.0` reported the upper end; `net10.0`, `net9.0`, and `net8.0` reported the lower end.

See [📄 Generated Testing Summary](GeneratedTestingSummary.md) for the concise measured summary. The source Cobertura files are generated artifacts and are not tracked in the repository.

#### Summary (separate TFM runs, 2026-12-11)

| Metric | Observed range | Rating |
|---|---|---|
| **Line coverage** | **97.00%-97.06%** (3,528-3,530 / 3,637) | ⭐⭐⭐⭐⭐ |
| **Branch coverage** | **93.45%-93.54%** (1,056-1,057 / 1,130) | ⭐⭐⭐⭐⭐ |
| **Method coverage** | **97.71%** (341 / 349) | ⭐⭐⭐⭐⭐ |

Coverage reports contain compiler-generated async state-machine/helper classes; the remaining uncovered methods are concentrated in slow-path async and synchronization branches.

#### Coverage Highlights (net11.0 sample run)

| Area | Current result | Coverage |
|---|---|---|
| `MultiMapList<TKey, TValue>` | 85 / 85 lines; 18 / 18 branches | ██████████ |
| `MultiMapSet<TKey, TValue>` | 102 / 102 lines; 24 / 26 branches | ██████████ |
| `Guard` | 10 / 11 lines; 2 / 2 branches | █████████░ |
| `MultiMapHelper` partials | 167 / 167 lines; 62 / 62 branches | ██████████ |
| `AsyncReaderWriterLock` | 58 / 63 lines; 11 / 12 branches | █████████░ |
| `ConcurrentMultiMap<TKey, TValue>` | 94.26% line coverage overall; concurrent iterator and key-count consistency paths covered | █████████░ |
| `MultiMapAsync<TKey, TValue>` | 98.96% line coverage on the aggregate type; misses remain in rare slow paths | █████████░ |
| `MultiMapLock<TKey, TValue>` | 96.38% line coverage on the aggregate type; synchronization branches remain the primary misses | █████████░ |

> **Notes:**
> - The 2026-12-11 Coverlet runs cover **3,528-3,530 of 3,637 lines**, **1,056-1,057 of 1,130 branches**, and **341 of 349 methods**, depending on TFM.
> - The matrix reports **2,279/2,279 tests** passing on each TFM and **9,116 executions** total.
> - Remaining misses are concentrated in slow-path async implementations and defensive/concurrency branches; no functional gap is indicated by the current suite.

Targeted regression groups cover constructor/comparer overloads, hash and equality branches, `ConcurrentSet` public surfaces, async general-interface paths, disposed-state guards, count/key/value mismatch branches, and concurrent remove/add stress.

### Test Coverage by Extension Methods

| Test Class | Tests | Category |
|---|---|---|
| `MultiMapHelperTests` | 38 | `IMultiMap` extensions (primary) |
| `MultiMapHelperWithMultiMapSetTests` | 38 | Extensions with `MultiMapSet` + stress tests |
| `MultiMapHelperAsyncTests` | 73 | Async extension methods (`UnionAsync`, `IntersectAsync`, etc.) |
| `MultiMapHelperExtensionAsyncTests` | 42 | Async helper extension edge cases |
| `MultiMapHelperWithSortedMultiMapEdgeCaseTests` | 24 | Edge cases with `SortedMultiMap` |
| `MultiMapHelperWithConcurrentMultiMapEdgeCaseTests` | 24 | Edge cases with `ConcurrentMultiMap` |
| `MultiMapHelperWithMultiMapLockEdgeCaseTests` | 24 | Edge cases with `MultiMapLock` |
| `MultiMapHelperWithMultiMapListEdgeCaseTests` | 23 | Edge cases with `MultiMapList` |
| `MultiMapHelperWithMultiMapLockTests` | 12 | Extensions + concurrent stress tests with `MultiMapLock` |
| `MultiMapHelperWithConcurrentMultiMapTests` | 12 | Extensions + concurrent stress tests with `ConcurrentMultiMap` |
| `MultiMapHelperWithMultiMapListTests` | 10 | Extensions with `MultiMapList` + stress tests |
| `MultiMapHelperWithSortedMultiMapTests` | 14 | Extensions with `SortedMultiMap` + stress tests |
| **Helper subtotal** | **334** | |

| | |
|---|---|
| **Total** | **2,279 tests × 4 TFMs = 9,116 executions** |

### Test Categories

Each implementation is tested across the following categories:

| Category | Description | Examples |
|---|---|---|
| **CRUD Operations** | Add, Get, Remove, RemoveKey, Clear | Single/bulk add, remove existing/non-existing keys |
| **Containment** | ContainsKey, Contains | Positive/negative lookups, after removal |
| **Enumeration** | Keys, Count, `foreach` | Key enumeration, count accuracy, enumerator behavior |
| **Edge Cases** | Null keys, empty collections, boundary conditions | Null key handling, operations on empty maps |
| **Duplicate Handling** | Adding existing key-value pairs | Returns `false` on duplicate (or `true` for `MultiMapList`) |
| **Concurrency** | Thread-safety under parallel access | Stress tests with `Parallel.For` (concurrent & lock variants) |
| **Equality & Hashing** | Custom equality comparers, hash collisions | Value type and reference type behavior |
| **Set Operations** | Union, Intersect, ExceptWith, SymmetricExceptWith, IsSubsetOf, IsSupersetOf, Overlaps, SetEquals | Overlapping/disjoint maps, self-operations, empty inputs, read-only queries |
| **Property-Based Testing** | FsCheck/NUnit generated invariants | Add/containment, distinct counts, RemoveRange duplicates, and remaining-pair behavior |

The separate `BenchmarkSuite` project retains an item-by-item versus batched `RemoveRange` benchmark for 100 and 1,000 pairs. It is performance-regression evidence, not part of the NUnit test matrix.

### Current Coverage Distribution

The 2,279-test per-framework suite is organized by implementation, shared base contract, helper extensions, property tests, source generation, concurrency, cancellation, constructors, equality, and defensive branches. The removal of the legacy simplified API also removed its dedicated fixtures; the suite now tests only the six shipped implementations and four public interfaces.

Primary execution groups:

- Core synchronous implementations: `MultiMapList`, `MultiMapSet`, `SortedMultiMap`, `ConcurrentMultiMap`
- Synchronized implementations: `MultiMapLock`, `MultiMapAsync`
- Shared contracts and batching: `MultiMapBase`, sorted comparer-aware `RemoveRange`
- Sync/async set helpers and algebra queries
- Boundary conditions, equality/hash semantics, cancellation, disposal, stress, and concurrency
- FsCheck property invariants and Roslyn source-generator behavior

**Matrix total:** 2,279 tests × 4 TFMs = **9,116 passing executions**.

The coverage baseline is strong, but the remaining misses identify future-value tests rather than known functional defects: generated async slow-path methods, async copy/get-or-add slow paths, and selected concurrency/guard branches.
