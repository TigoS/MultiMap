# MultiMap

[![License: MIT OR Apache-2.0](https://img.shields.io/badge/License-MIT%20OR%20Apache--2.0-blue.svg)](../../wiki/License)
[![.NET](https://img.shields.io/badge/.NET-11.0%20%7C%2010.0%20%7C%209.0%20%7C%208.0-blue.svg)](https://dotnet.microsoft.com/)
[![C# 14](https://img.shields.io/badge/C%23-14.0-blue)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![NuGet](https://img.shields.io/nuget/v/MultiMap.svg)](https://www.nuget.org/packages/MultiMap/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MultiMap.svg)](https://www.nuget.org/packages/MultiMap/)
[![Coverage](https://img.shields.io/badge/coverage-97.46%25%20line%20%7C%2093.10%25%20branch%20%7C%2090.37%25%20method-brightgreen)](Testing.md#code-coverage-coverlet)
[![Build](https://img.shields.io/badge/tests-9140%2F9140%20passing-success)](https://github.com/TigoS/MultiMap/actions/workflows/ci.yml)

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

- [Benchmark Environment](#benchmark-environment)
- [Suite Structure](#suite-structure)
- [Core Operations](#core-operations)
- [Extended API Operations](#extended-api-operations)
- [Set Operations and Queries](#set-operations-and-queries)
- [Microbenchmarks](#microbenchmarks)
- [Source Generation and Enumeration](#source-generation-and-enumeration)
- [RemoveRange Regression Baseline](#removerange-regression-baseline)
- [Interpretation](#interpretation)

## Benchmark Environment

All **237 historical benchmark cases** were run on 2026-12-10 in separate chunks with BenchmarkDotNet **v0.15.8**, `ShortRun` (3 warmups, 3 iterations), on Windows 11, a 13th Gen Intel Core i9-13900H (20 logical / 14 physical cores), .NET SDK **11.0.101**, and .NET runtime **10.0.16** with RyuJIT x86-64-v3. Timing values are hardware-sensitive means, not performance guarantees.

## Suite Structure

| Suite | Cases | Coverage |
|---|---:|---|
| `MultiMapBenchmarks` | 161 | CRUD, lookup, range operations, `Values`, indexing, set operations, queries, interface-dispatched set algebra, enumeration, and edge cases across the four base-derived implementations |
| `MultiMapAsyncBenchmarks` | 45 | Async mutations, retrieval, set operations, read-only/asynchronous set algebra, queries, cancellation-compatible APIs, and edge cases |
| `MultiMapLockBenchmarks` | 38 | Reader-writer locked operations, set operations, retrieval, enumeration, and edge cases |
| `SourceGeneratorBenchmarks` | 5 | LINQ versus struct value enumeration and generated comparable behavior |
| `RemoveRangeRegressionBenchmarks` | 4 | Item-by-item and batched removals at 100 and 1,000 pairs |

Bulk methods operate on 100 keys with 50 values per key (5,000 pairs), while set-operation methods use 50 keys with 20 values per key (1,000 pairs).

## Core Operations

| Operation | MultiMapSet | MultiMapList | ConcurrentMultiMap | SortedMultiMap | MultiMapLock | MultiMapAsync |
|---|---:|---:|---:|---:|---:|---:|
| **Add** (5,000 pairs) | 66.35 µs | 40.22 µs | 215.33 µs | 790.53 µs | 127.78 µs | 231.30 µs |
| **AddRange(key, values)** | 48.97 µs | 16.86 µs | 145.50 µs | 119.26 µs | 47.93 µs | 50.57 µs |
| **Get** (100 keys) | 9.11 µs | 8.46 µs | 65.79 µs | 36.46 µs | 13.05 µs | 20.15 µs |
| **GetOrDefault** (100 keys) | 9.85 µs | 8.66 µs | 67.23 µs | 37.63 µs | 12.85 µs | 18.65 µs |
| **TryGet** | 60.97 ns | 53.79 ns | 681.75 ns | 60.30 ns | 54.57 ns | 135.72 ns |
| **TryGetSpan** | 77.66 ns | 58.57 ns | 786.56 ns | 584.52 ns | 60.88 ns | — |
| **Remove** (5,000 pairs) | 112.88 µs | 112.19 µs | 412.41 µs | 1.43 ms | 228.20 µs | 425.18 µs |
| **Clear** | 153.41 µs | 114.81 µs | 294.55 µs | 912.11 µs | 204.85 µs | 279.14 µs |
| **Contains** | 44.28 ns | 37.01 ns | 201.92 ns | 31.63 ns | 14.90 ns | 95.51 ns |
| **ContainsKey** | 43.22 ns | 36.27 ns | 203.22 ns | 32.46 ns | 13.79 ns | 92.75 ns |
| **Count / GetCount** | 0.03 ns | 0.01 ns | 0.02 ns | 0.01 ns | 10.89 ns | 88.84 ns |
| **GetKeys** | 43.31 ns | 38.18 ns | 274.33 ns | 35.62 ns | 160.57 ns | 247.27 ns |

## Extended API Operations

| Operation | MultiMapSet | MultiMapList | ConcurrentMultiMap | SortedMultiMap | MultiMapLock | MultiMapAsync |
|---|---:|---:|---:|---:|---:|---:|
| **KeyCount / GetKeyCountAsync** | 0.10 ns | 0.08 ns | 3.10 µs | 0.32 ns | 12.06 ns | 98.25 ns |
| **Values / GetValuesAsync** | 15.25 µs | 14.07 µs | 84.48 µs | 50.49 µs | 5.65 µs | 6.46 µs |
| **GetValuesCount** | 11.10 ns | 10.81 ns | 607.11 ns | 189.13 ns | 14.35 ns | 89.89 ns |
| **Indexer** | 11.03 ns | 10.97 ns | 871.57 ns | 532.09 ns | 59.78 ns | — |
| **GetOrAdd** | 14.77 ns | 15.11 ns | 877.35 ns | 413.97 ns | 57.50 ns | 79.62 ns |
| **CopyTo** | 56.31 µs | 53.30 µs | 229.13 µs | 100.66 µs | 11.05 µs | 11.22 µs |
| **AddRange(items)** | 355.09 µs | 291.50 µs | 566.55 µs | 419.77 µs | 239.79 µs | 229.64 µs |
| **RemoveRange** | 394.08 µs | 354.27 µs | 786.12 µs | 2.30 ms | 288.37 µs | 399.89 µs |
| **RemoveWhere** | 2.82 µs | 1.41 µs | 9.69 µs | 5.19 µs | 2.48 µs | 4.40 µs |

`TryGetSpan` remains synchronous-only. The 50-value benchmark measured 77.66 ns for `MultiMapSet`, 58.57 ns for `MultiMapList`, 786.56 ns for `ConcurrentMultiMap`, 584.52 ns for `SortedMultiMap`, and 60.88 ns for `MultiMapLock`. The async API exposes `TryGetAsync` instead.

## Set Operations and Queries

Representative means for the 1,000-pair set workloads:

| Operation | MultiMapList helper | ConcurrentMultiMap | SortedMultiMap | MultiMapLock | MultiMapAsync |
|---|---:|---:|---:|---:|---:|
| **Union** | 107.24 µs | 279.83 µs | 631.08 µs | 89.77 µs | 129.32 µs |
| **Intersect** | 127.93 µs | 292.28 µs | 823.52 µs | 94.90 µs | 133.19 µs |
| **ExceptWith** | 96.89 µs | 229.35 µs | 788.88 µs | 85.48 µs | 126.58 µs |
| **SymmetricExceptWith** | 152.20 µs | 335.24 µs | 762.38 µs | 92.74 µs | 134.71 µs |
| **IsSubsetOf** | 100.73 µs* | 173.24 µs | 557.73 µs | 94.40 µs | 128.48 µs |
| **IsSupersetOf** | 104.66 µs* | 172.73 µs | 562.49 µs | 85.86 µs | 128.33 µs |
| **Overlaps** | 118.15 µs* | 167.46 µs | 590.69 µs | 85.29 µs | 131.37 µs |
| **SetEquals** | 103.61 µs* | 173.37 µs | 558.26 µs | 83.18 µs | 127.86 µs |

\* The four starred values use the shared `MultiMapHelper` benchmark as representative sync extension timings.

### 4.1.0 Interface Set-Algebra Benchmarks

The 16 interface-dispatched benchmarks were run on 2026-12-27 with BenchmarkDotNet 0.15.8 `ShortRun` (3 iterations) on .NET 10.0.16 / .NET SDK 11.0.101.

| Synchronous interface operation | Mean |
|---|---:|
| `Union` | 145.79 µs |
| `Intersect` | 158.15 µs |
| `ExceptWith` | 149.80 µs |
| `SymmetricExceptWith` | 187.31 µs |
| `IsSubsetOf` | 100.86 µs |
| `IsSupersetOf` | 112.38 µs |
| `Overlaps` | 82.10 µs |
| `SetEquals` | 104.77 µs |

| Asynchronous interface operation | Mean |
|---|---:|
| `UnionAsync` | 142.6 µs |
| `IntersectAsync` | 202.0 µs |
| `ExceptWithAsync` | 164.5 µs |
| `SymmetricExceptWithAsync` | 173.0 µs |
| `IsSubsetOfAsync` | 393.3 µs |
| `IsSupersetOfAsync` | 441.8 µs |
| `OverlapsAsync` | 195.7 µs |
| `SetEqualsAsync` | 368.8 µs |

These values measure interface-dispatched/read-only-operand set algebra over the documented 1,000-pair benchmark shape. They complement, rather than replace, the 237-case historical baseline above.

## Microbenchmarks

| Operation | MultiMapSet | MultiMapList | ConcurrentMultiMap | SortedMultiMap |
|---|---:|---:|---:|---:|
| **Add duplicate** | 74.77 ns | 69.81 ns | 345.84 ns | 56.43 ns |
| **Remove missing key/pair** | 20.14 ns | 20.09 ns | 136.37 ns | 22.60 ns |
| **ContainsKey missing** | 16.01 ns | 16.02 ns | 140.49 ns | 16.68 ns |
| **Count after add** | 65.47 ns | 52.94 ns | 315.83 ns | 47.37 ns |
| **Count after remove** | 85.84 ns | 69.48 ns | 989.31 ns | 63.60 ns |
| **Clear empty** | 12.48 ns | 13.25 ns | 428.47 ns | 15.01 ns |
| **RemoveKey** | 81.36 ns | 69.59 ns | 637.60 ns | 59.12 ns |
| **Keys enumeration** | 7.36 µs | 5.72 µs | 30.06 µs | 85.49 µs |

## Source Generation and Enumeration

| Benchmark | Mean | Allocated | Ratio |
|---|---:|---:|---:|
| `SetValues_LinqEnumeration` | 8.324 µs | 7.94 KB | 1.00 |
| `SetValues_StructEnumeration` | 2.771 µs | 3.98 KB | 0.33 |
| `ListValues_StructEnumeration` | 2.610 µs | 3.98 KB | 0.31 |
| `SortedValues_StructEnumeration` | 9.031 µs | 15.09 KB | 1.09 |
| `SortedMultiMap_CompareTo` | 45.258 µs | 58.22 KB | 5.44 |

The set-backed struct path was about 3.00x faster and allocated 50% less than LINQ materialization in this run.

## RemoveRange Regression Baseline

| Pair Count | Item-by-item baseline | Batched `RemoveRange` | Time ratio | Baseline allocation | Batched allocation |
|---:|---:|---:|---:|---:|---:|
| 100 | 6.860 µs | 12.883 µs | 1.88x | 19.50 KB | 36.57 KB |
| 1,000 | 59.630 µs | 65.528 µs | 1.10x | 95.17 KB | 126.30 KB |

This benchmark is intentionally retained as a regression baseline; the current batched path was not faster in this run.

## Interpretation

- `MultiMapList` remained the fastest baseline for bulk adds; `MultiMapSet` provides uniqueness with a modest extra cost.
- `AddRange(key, values)` was faster than repeated `Add` calls for every implementation tested.
- `Count`, `KeyCount`, and simple lookups are near-zero-cost for non-synchronized maps; `MultiMapLock` and `MultiMapAsync` pay synchronization overhead.
- `ConcurrentMultiMap` favors safe concurrent access, but its per-key `ConcurrentSet` operations are materially slower than non-concurrent collections.
- `SortedMultiMap` trades write and traversal speed for ordered keys and values.
- `MultiMapLock` was faster than `MultiMapAsync` for most synchronous micro-operations, while `MultiMapAsync` is the appropriate contract when callers need asynchronous coordination and cancellation.

The complete raw reports are stored under `BenchmarkResults/<chunk>/results/` after the benchmark run.
