# Choosing the Right MultiMap Implementation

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

This guide helps you quickly pick the right MultiMap type for your scenario.

## Table of Contents

- [Quick Decision Tree](#quick-decision-tree)
- [Detailed Comparison](#detailed-comparison)
- [Best Use Cases](#best-use-cases)
- [Memory Considerations](#memory-considerations-relative)
- [Initialization with Capacity](#initialization-with-capacity)

## Quick Decision Tree

| Need | Choice | Why |
|------|--------|-----|
| Single-threaded, fastest writes, allow duplicates | **MultiMapList** | O(1) append and no uniqueness checks |
| Single-threaded, unique values | **MultiMapSet** | Hash-based uniqueness with solid write/read performance |
| Single-threaded, sorted values | **SortedMultiMap** | Keeps values ordered |
| Multi-threaded, concurrent collection access | **ConcurrentMultiMap** | Nested concurrent dictionaries with no explicit application-level locking |
| Multi-threaded, reader-heavy workload | **MultiMapLock** | ReaderWriterLockSlim permits concurrent readers while serializing writes |
| Async-first workload | **MultiMapAsync** | Async API surface with cancellation support |

## Detailed Comparison

### Add Performance (5,000 pairs)

- MultiMapList: 40.22 µs
- MultiMapSet: 66.35 µs
- MultiMapLock: 127.78 µs
- ConcurrentMultiMap: 215.33 µs
- MultiMapAsync: 231.30 µs
- SortedMultiMap: 790.53 µs

These 2026-12-10 means came from the BenchmarkDotNet 0.15.8 ShortRun suite on .NET 10.0.16. See [📄 Benchmarks](https://github.com/TigoS/MultiMap/blob/master/Docs/Benchmarks.md) for the full environment, workload, and hardware-sensitive results.

## Best Use Cases

### MultiMapList

Use when:
- duplicates are acceptable
- raw write speed is critical
- ordering beyond insertion is not required

Avoid when:
- uniqueness is required

### MultiMapSet

Use when:
- values must be unique
- hash-based equality is appropriate

Avoid when:
- duplicates are expected
- sorted iteration is required

### SortedMultiMap

Use when:
- values must remain sorted
- comparer-based ordering is needed

Avoid when:
- write throughput is the highest priority

### ConcurrentMultiMap

Use when:
- multiple threads add/remove concurrently
- concurrent collections and no explicit application-level locking fit the workload

Avoid when:
- the workload is mostly reads and the concurrent-collection overhead is unnecessary

### MultiMapLock

Use when:
- many readers and fewer writers access shared state
- reader throughput matters most

Avoid when:
- writer latency dominates your SLA

### MultiMapAsync

Use when:
- your pipeline is already async/await-first
- operation cancellation is required

Avoid when:
- your usage is purely synchronous

## Memory Considerations (relative)

| Implementation | Memory Overhead | Notes |
|---|---|---|
| MultiMapList | Lower | `List<TValue>` per key |
| MultiMapSet | Medium | `HashSet<TValue>` per key |
| SortedMultiMap | Medium-high | `SortedSet<TValue>` per key |
| ConcurrentMultiMap | High | concurrent structures add overhead |
| MultiMapLock | High | lock state + set-backed storage |
| MultiMapAsync | High | async coordination primitives + set-backed storage |

## Initialization with Capacity

Pre-sizing helps avoid rehash/resizing costs when key cardinality is known:

```csharp
var map = new MultiMapSet<string, int>(
    new MultiMapOptions<string, int>
    {
        Capacity = 10_000,
    });
```

Pre-sizing trades earlier memory allocation for fewer dictionary growth operations. Measure the target workload before relying on a performance improvement; the repository does not currently publish a capacity-specific benchmark.
