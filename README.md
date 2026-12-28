# MultiMap

[![License: MIT OR Apache-2.0](https://img.shields.io/badge/License-MIT%20OR%20Apache--2.0-blue.svg)](../../wiki/License)
[![.NET](https://img.shields.io/badge/.NET-11.0%20%7C%2010.0%20%7C%209.0%20%7C%208.0-blue.svg)](https://dotnet.microsoft.com/)
[![C# 14](https://img.shields.io/badge/C%23-14.0-blue)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![NuGet](https://img.shields.io/nuget/v/MultiMap.svg)](https://www.nuget.org/packages/MultiMap/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/MultiMap.svg)](https://www.nuget.org/packages/MultiMap/)
[![Coverage](https://img.shields.io/badge/coverage-97.46%25%20line%20%7C%2093.10%25%20branch%20%7C%2090.37%25%20method-brightgreen)](Docs/Testing.md#code-coverage-coverlet)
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

- [Overview](#overview)
- [Features](#features)
- [Assessment Snapshot (2026-12-11)](#assessment-snapshot-2026-12-11)
- [Known Limitations](#known-limitations)
- [Project Structure](#project-structure)
- [Interfaces](#interfaces)
- [Implementations](#implementations)
- [Comparison Table](#comparison-table)
  - [Internal Data Structures](#internal-data-structures)
  - [API Behavior Differences](#api-behavior-differences)
  - [Choosing the Right Implementation](#choosing-the-right-implementation)
  - [Performance Comparison](#performance-comparison-5000-pairs)
- [Implementation Selection Guide](#implementation-selection-guide)
- [Extension Methods](#extension-methods)
- [Installation](#installation)
- [Usage](#usage)
  - [Basic Usage](#basic-usage)
  - [Async Usage](#async-usage)
  - [Demo Console Output](#demo-console-output)
- [Usage Patterns](#usage-patterns)
- [Common Mistakes](#common-mistakes)
- [Architecture Decision Records (ADRs)](#architecture-decision-records-adrs)
- [Testing](#testing)
- [Benchmarks](#benchmarks)
- [Release Notes](#release-notes)
- [License](#license)

## Overview

A **multimap** maps each key to one or more values, unlike a standard `Dictionary<TKey, TValue>`. The 4.1.0 library provides **6 ready-to-use implementations** behind **4 interfaces** (2 mutable + 2 read-only), so you can choose the appropriate trade-off between uniqueness, ordering, thread-safety, and async support. It also provides set-like mutation and query extension methods for both mutable and read-only synchronous and asynchronous contracts.

## Features

- **6 multimap implementations** covering list-, set-, sorted-, concurrent-, lock-, and async-based scenarios
- **4 interfaces**: `IReadOnlyMultiMap`, `IMultiMap`, `IReadOnlyMultiMapAsync`, and `IMultiMapAsync`
- **Multi-target**: .NET 11, .NET 10, .NET 9, and .NET 8
- **Set-like extension methods**: `Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith`
- **Set algebra query methods**: `IsSubsetOf`, `IsSupersetOf`, `Overlaps`, `SetEquals`
- **Read-only set algebra overloads**: synchronous and asynchronous query/mutation operands can use `IReadOnlyMultiMap` and `IReadOnlyMultiMapAsync` without requiring mutable interfaces
- **Span-based retrieval**: `TryGetSpan` copies matching values into a caller-provided `Span<TValue>` with no result-array allocation
- **Thread-safe variants**: `ConcurrentMultiMap` (concurrent dictionary/set storage with no application-level locks), `MultiMapLock` (reader-writer locking), and `MultiMapAsync` (async coordination)
- **Dispose safety**: `MultiMapLock` and `MultiMapAsync` throw `ObjectDisposedException` after disposal
- **Custom value comparers**: `IEqualityComparer<TValue>` constructor overloads on all `HashSet`-based implementations
- **Value-based equality** (`Equals`/`GetHashCode`) across all 6 implementations
- **Initial capacity constructors**: Pre-size internal dictionaries to reduce re-allocations
- **Full XML documentation** for IntelliSense support
- **Source-generator support**:
  - Opt-in `ComparableGenerationAttribute` for generated `IComparable<SortedMultiMap<TKey,TValue>>` and `IComparable` implementations
  - Incremental Roslyn analyzer packaged with the NuGet library
  - Allocation-conscious `Values` struct enumeration
- **Comprehensive NUnit 5 test suite**:
  - **9,140 total test executions** (2,285 per framework) running on **net11.0**, **net10.0**, **net9.0**, and **net8.0**
  - **97.46% line coverage**, **93.10% branch coverage**, and **90.37% method coverage** (Coverlet revalidation for 4.1.0)
  - Covers all implementations, interfaces, edge cases, boundary conditions, concurrent stress tests, cancellation-token scenarios, exception handling, and FsCheck property invariants
  - Includes BenchmarkDotNet baseline-vs-batched RemoveRange regression benchmarks for 100 and 1000 pairs
  - **High code coverage** measured with Coverlet (see [📄 Testing](#testing) for the latest report)

## Assessment Snapshot (2026-12-11)

- Independent repository-scope security/vulnerability assessment: **no exploitable vulnerabilities found**.
- Independent critical-issue assessment: **no critical issues found**; two medium findings (one corrected documentation claim and one disposal coordination caveat).
- Assessment scope covers repository code/package metadata and documentation consistency, not deployment/runtime environment hardening.

## Known Limitations

For practical pitfalls and safe usage guidance, see:

- [📄 Common Mistakes](https://github.com/TigoS/MultiMap/blob/master/Docs/CommonMistakes.md)
- [📄 ADRs](https://github.com/TigoS/MultiMap/blob/master/Docs/ADRs/ADR_README.md)

Notable constraints to keep in mind:

- `SortedMultiMap<TKey, TValue>` value comparer must implement both `IComparer<TValue>` and `IEqualityComparer<TValue>`.
- `ComparableGenerationAttribute` is opt-in source-generator metadata; consuming projects receive generated `IComparable` methods when the attribute-annotated library is referenced.
- Concurrent count reads can be stale under active mutation.
- `ConcurrentMultiMap.KeyCount` is computed by scanning active key buckets (`O(n)`), unlike the `Count` pair counter (`O(1)`).
- Dispose operations on `MultiMapLock` and `MultiMapAsync` are not coordinated with in-flight callers; quiesce external operations before disposing.

## Project Structure

```
MultiMap/
├── MultiMap/                                 # Core library (NuGet package)
│   ├── Interfaces/
│   │   ├── IReadOnlyMultiMap.cs              # Synchronous read-only contract
│   │   ├── IReadOnlyMultiMapAsync.cs         # Async read-only contract with cancellation
│   │   ├── IMultiMap.cs                      # Synchronous mutable contract
│   │   └── IMultiMapAsync.cs                 # Async mutable contract
│   ├── Entities/
│   │   ├── MultiMapBase.cs                   # Shared dictionary-backed base for list/set/sorted implementations
│   │   ├── MultiMapBase.ValuesCollection.cs  # Allocation-conscious nested value enumerable (partial)
│   │   ├── MultiMapBase.ValuesEnumerator.cs  # Nested value enumerator struct (partial)
│   │   ├── MultiMapOptions.cs                # Base, concurrent, and sorted construction options
│   │   ├── ConcurrentMultiMapBase.cs         # Concurrent count coordination base
│   │   ├── MultiMapList.cs                   # List-based; allows duplicates
│   │   ├── MultiMapSet.cs                    # HashSet-based; unique values
│   │   ├── SortedMultiMap.cs                 # SortedDictionary + SortedSet
│   │   ├── ConcurrentSet.cs                  # Concurrent set used by ConcurrentMultiMap
│   │   ├── ConcurrentMultiMap.cs             # ConcurrentDictionary-based implementation
│   │   ├── MultiMapLock.cs                   # ReaderWriterLockSlim core
│   │   ├── MultiMapLock.Constructors.cs      # Lock constructors and options
│   │   ├── MultiMapLock.Read.cs              # Lock-based reads
│   │   ├── MultiMapLock.Write.cs             # Lock-based mutations and cancellation
│   │   ├── MultiMapLock.Enumeration.cs      # Enumeration, equality, copy, disposal
│   │   ├── MultiMapLock.SetOperations.cs     # Set operations and queries
│   │   ├── MultiMapAsync.cs                  # Async core
│   │   ├── MultiMapAsync.Constructors.cs     # Async constructors and options
│   │   ├── MultiMapAsync.Read.cs             # Async reads
│   │   ├── MultiMapAsync.Write.cs            # Async mutations and set operations
│   │   ├── MultiMapAsync.Enumeration.cs     # Async enumeration, equality, disposal
│   │   └── MultiMapAsync.SetOperations.cs    # Async set queries
│   ├── Generation/
│   │   └── ComparableGenerationAttribute.cs  # Opt-in source-generator marker
│   └── Helpers/
│       ├── Guard.cs                          # Internal argument-validation helpers
│       ├── Polyfills.cs                      # Multi-target framework polyfills
│       ├── AsyncReaderWriterLock.cs          # Async reader-writer protocol helper
│       ├── MultiMapEqualityHelper.cs         # Shared content-equality helper
│       ├── MultiMapHelper.cs                 # Set-operation helper shell and hashing utilities
│       ├── MultiMapHelper.SetOperations.cs   # Sync/async mutation helpers
│       └── MultiMapHelper.QueryExtensions.cs # Sync/async set-query helpers
├── MultiMap.SourceGenerator/                 # Roslyn incremental source generator packaged as an analyzer
│   ├── ComparableGenerationGenerator.cs      # Generated comparison implementation
│   └── MultiMap.SourceGenerator.csproj
├── MultiMap.Tests/                           # NUnit 5 tests, multi-targeted to net11.0/net10.0/net9.0/net8.0
├── MultiMap.Demo/                            # Console demo application
│   ├── Program.cs                            # Demo entry point
│   └── TestDataHelper.cs                     # Sample data factory for demos
└── BenchmarkSuite/                           # BenchmarkDotNet performance benchmarks
    ├── MultiMapBenchmarks.cs                 # Core synchronous benchmarks
    ├── MultiMapLockBenchmarks.cs             # Lock-based benchmarks
    ├── MultiMapAsyncBenchmarks.cs            # Async benchmarks
    ├── SourceGeneratorBenchmarks.cs          # Enumeration and generated comparison benchmarks
    └── RemoveRangeRegressionBenchmarks.cs    # Baseline-versus-batched removal regression suite
```

## Interfaces

### Interface Hierarchy

The synchronous pair is `IReadOnlyMultiMap<TKey, TValue> → IMultiMap<TKey, TValue>`; the asynchronous pair is `IReadOnlyMultiMapAsync<TKey, TValue> → IMultiMapAsync<TKey, TValue>`. The read-only interfaces define retrieval, enumeration, counts, containment, and equality contracts; the mutable interfaces add add/remove, range, and clear operations. Set algebra is supplied by `MultiMapHelper` extension methods.

### `IReadOnlyMultiMap<TKey, TValue>`

The synchronous read-only contract extends `IEnumerable<KeyValuePair<TKey, TValue>>`, `IReadOnlyCollection<KeyValuePair<TKey, TValue>>`, and typed equality.

| Member | Returns | Description |
|---|---|---|
| `Get(key)` | `IEnumerable<TValue>` | Returns values or throws `KeyNotFoundException` |
| `GetOrDefault(key)` | `IEnumerable<TValue>` | Returns values or an empty collection |
| `TryGet(key, out values)` | `bool` | Attempts to retrieve values |
| `TryGetSpan(key, buffer, out count)` | `bool` | Copies values into a caller-provided span |
| `ContainsKey(key)` / `Contains(key, value)` | `bool` | Tests key or pair membership |
| `Count` / `KeyCount` | `int` | Gets pair and unique-key counts |
| `Keys` / `Values` | `IEnumerable<T>` | Enumerates keys or all values |
| `GetValuesCount(key)` | `int` | Gets the number of values for a key |
| `this[key]` | `IEnumerable<TValue>` | Provides indexed retrieval |
| `Equals(other)` | `bool` | Compares map contents using configured comparer semantics |

### `IMultiMap<TKey, TValue>`

The standard synchronous multimap interface. Extends `IReadOnlyMultiMap<TKey, TValue>`.

| Method | Returns | Description |
|---|---|---|
| `Add(key, value)` | `bool` | Adds a key-value pair; returns `false` if already present |
| `AddRange(key, values)` | `int` | Adds multiple values for a key; returns count added |
| `AddRange(items)` | `int` | Adds multiple key-value pairs; returns count added |
| `GetOrAdd(key, defaultValue)` | `IEnumerable<TValue>` | Returns existing values or inserts `defaultValue` when key is missing |
| `GetOrAdd(key, lazyValueFactory)` | `IEnumerable<TValue>` | Returns existing values or lazily creates/insert a default value when key is missing |
| `CopyTo(array, arrayIndex)` | `void` | Copies all key-value pairs into a destination array |
| `Remove(key, value)` | `bool` | Removes a specific key-value pair |
| `RemoveRange(items)` | `int` | Removes multiple key-value pairs; returns count removed |
| `RemoveWhere(key, predicate)` | `int` | Removes values matching predicate; returns count removed |
| `RemoveKey(key)` | `bool` | Removes a key and all its values |
| `Clear()` | `void` | Removes all entries |

**Inherited from `IReadOnlyMultiMap`:** `Get`, `GetOrDefault`, `TryGet`, `TryGetSpan`, `ContainsKey`, `Contains`, `KeyCount`, `Count`, `Keys`, `Values`, `GetValuesCount`, `this[key]`

### `IReadOnlyMultiMapAsync<TKey, TValue>`

Asynchronous read-only multimap interface. Extends `IAsyncEnumerable<KeyValuePair<TKey, TValue>>`, `IDisposable`, and `IAsyncDisposable`. All methods support `CancellationToken`.

| Method | Returns | Description |
|---|---|---|
| `GetAsync(key)` | `ValueTask<IEnumerable<TValue>>` | Retrieves values; throws `KeyNotFoundException` if not found |
| `GetOrDefaultAsync(key)` | `ValueTask<IEnumerable<TValue>>` | Retrieves values or empty if not found |
| `TryGetAsync(key)` | `ValueTask<(bool, IEnumerable<TValue>)>` | Attempts to retrieve values; returns tuple with found status and values |
| `ContainsKeyAsync(key)` | `ValueTask<bool>` | Checks for a key |
| `ContainsAsync(key, value)` | `ValueTask<bool>` | Checks for a pair |
| `GetCountAsync()` | `ValueTask<int>` | Gets total count of key-value pairs |
| `GetKeyCountAsync()` | `ValueTask<int>` | Gets number of keys |
| `GetKeysAsync()` | `ValueTask<IEnumerable<TKey>>` | Gets all keys |
| `GetValuesCountAsync(key)` | `ValueTask<int>` | Gets count of values for a key |
| `GetValuesAsync()` | `ValueTask<IEnumerable<TValue>>` | Gets all values across all keys |
| `Equals(other)` | `bool` | Compares map contents through the `IEquatable` read-only contract |

### `IMultiMapAsync<TKey, TValue>`

Asynchronous multimap interface. Extends `IReadOnlyMultiMapAsync<TKey, TValue>`. All methods support `CancellationToken` and return `ValueTask` or `Task`.

| Method | Returns | Description |
|---|---|---|
| `AddAsync(key, value)` | `ValueTask<bool>` | Asynchronously adds a key-value pair |
| `AddRangeAsync(key, values)` | `ValueTask<int>` | Asynchronously adds multiple values; returns count added |
| `AddRangeAsync(items)` | `ValueTask<int>` | Asynchronously adds multiple key-value pairs; returns count added |
| `GetOrAddAsync(key, defaultValue)` | `ValueTask<IEnumerable<TValue>>` | Returns existing values or inserts `defaultValue` when key is missing |
| `GetOrAddAsync(key, lazyValueFactory)` | `ValueTask<IEnumerable<TValue>>` | Returns existing values or lazily creates/inserts a default value when key is missing |
| `CopyToAsync(array, arrayIndex)` | `ValueTask` | Asynchronously copies all key-value pairs into a destination array |
| `RemoveAsync(key, value)` | `ValueTask<bool>` | Asynchronously removes a pair |
| `RemoveRangeAsync(items)` | `ValueTask<int>` | Asynchronously removes multiple pairs; returns count removed |
| `RemoveWhereAsync(key, predicate)` | `ValueTask<int>` | Asynchronously removes values matching predicate; returns count removed |
| `RemoveKeyAsync(key)` | `ValueTask<bool>` | Asynchronously removes a key |
| `ClearAsync()` | `Task` | Asynchronously clears all entries |
| `EqualsAsync(obj)` / `EqualsAsync(other, token)` | `ValueTask<bool>` | Compares map contents asynchronously |

**Inherited from `IReadOnlyMultiMapAsync`:** `GetAsync`, `GetOrDefaultAsync`, `TryGetAsync`, `ContainsKeyAsync`, `ContainsAsync`, `GetCountAsync`, `GetKeyCountAsync`, `GetKeysAsync`, `GetValuesCountAsync`, `GetValuesAsync`

## Implementations

### `MultiMapBase<TKey, TValue, TCollection>` — Abstract Base Class

Provides the shared dictionary-backed implementation inherited by `MultiMapList`, `MultiMapSet`, `SortedMultiMap`, and `ConcurrentMultiMap`. Implements `IMultiMap<TKey, TValue>` with `Add`, `AddRange`, `Remove`, `RemoveKey`, `RemoveRange`, `RemoveWhere`, `Get`, `GetOrDefault`, `TryGet`, `TryGetSpan`, `ContainsKey`, `Contains`, `Count`, `KeyCount`, `Keys`, `Values`, `GetValuesCount`, indexer, `Clear`, and `GetEnumerator`. Subclasses override `protected` `CreateCollection()`, `TryGetCollection`, `AddToCollection()`, `ToReadOnly`, and `RemoveWhereFromCollection()` to plug in their specific collection type.
`MultiMapList` and `MultiMapSet` also override `Add`/`AddRange` to use `CollectionsMarshal.GetValueRefOrAddDefault` for a single dictionary lookup per operation.

**Encapsulation:** The underlying `_dictionary` field is `protected`. The value counter `_count` is `private protected`; non-concurrent subclasses mutate it via `IncrementCount()`, `DecrementCount(int by = 1)`, and `ResetCount()`. Atomic variants (`InterlockedIncrementCount`, `InterlockedAddCount`, `InterlockedExchangeCount`, `VolatileReadCount`) live in the intermediate `ConcurrentMultiMapBase` class to keep concurrent concerns out of the shared base.

### `MultiMapList<TKey, TValue>` — List-Based

Extends `MultiMapBase<TKey, TValue, List<TValue>>`. Uses `Dictionary<TKey, List<TValue>>` internally. **Allows duplicate values** per key. Fastest for add operations due to `List<T>.Add` being O(1) amortized. Uses `CollectionsMarshal` for a single dictionary lookup per `Add`/`AddRange` operation. Returns a zero-copy `ReadOnlyCollection<TValue>` from `Get`.

**Constructors:** `()`, `(int capacity)`, `(IEqualityComparer<TKey>? keyComparer)`, `(int capacity, IEqualityComparer<TKey>? keyComparer)`, `(MultiMapOptions<TKey, TValue> options)`

### `MultiMapSet<TKey, TValue>` — HashSet-Based

Extends `MultiMapBase<TKey, TValue, HashSet<TValue>>`. Uses `Dictionary<TKey, HashSet<TValue>>` internally. **Ensures unique values** per key. Best for scenarios that require fast lookups and unique-value semantics. Uses `CollectionsMarshal` for a single dictionary lookup per `Add`/`AddRange` operation. On .NET 10+, `Get`/`GetOrDefault`/`TryGet` return a zero-copy `ReadOnlySet<TValue>` view instead of an array snapshot.

**Constructors:** `()`, `(IEqualityComparer<TKey>? keyComparer)`, `(IEqualityComparer<TValue>? valueComparer)`, `(int capacity)`, `(int capacity, IEqualityComparer<TKey>? keyComparer)`, `(int capacity, IEqualityComparer<TValue>? valueComparer)`, `(int capacity, IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)`

### `SortedMultiMap<TKey, TValue>` — Sorted

Extends `MultiMapBase<TKey, TValue, SortedSet<TValue>>`. Uses `SortedDictionary<TKey, SortedSet<TValue>>`. Keys and values are maintained in sorted order. Ideal for ordered enumeration and range queries.

**Type constraints:** `TKey` must implement `IComparable<TKey>` (required by `SortedMultiMap` for sorted key ordering). The actual sorted operations rely on `IComparer<TKey>` — either the default comparer or a custom one supplied via a constructor overload. `TValue` similarly requires `IComparable<TValue>` (for `SortedSet<TValue>` ordering). Unlike all other multimap types, `SortedMultiMap` does not accept a custom equality comparer because `SortedSet<T>` derives equality from the comparer.

**Constructors:** `()`, `(IComparer<TKey>? keyComparer)`, `(IComparer<TValue>? valueComparer)`, `(IComparer<TKey>? keyComparer, IComparer<TValue>? valueComparer)`, `(SortedMultiMapOptions<TKey, TValue> options)`

### `ConcurrentMultiMap<TKey, TValue>` — Concurrent Collections

Extends `ConcurrentMultiMapBase<TKey, TValue, ConcurrentSet<TValue>>` (which in turn extends `MultiMapBase`). It uses nested `ConcurrentDictionary`-backed storage and does not introduce application-level per-key locks. The framework's concurrent collections may still coordinate internally. `Count` is **O(1)** via the `_count` field maintained through `Interlocked`; `KeyCount` is computed by scanning dictionary entries and is therefore **O(n)**. `Keys` and `Values` are lazy iterators over the live dictionary; call `.ToList()` / `.ToArray()` when a point-in-time snapshot is needed for application logic.

> **Note:** `ConcurrentMultiMap` does **not** implement `IDisposable`. Unlike `MultiMapLock` (which disposes a `ReaderWriterLockSlim`) and `MultiMapAsync` (which disposes two `SemaphoreSlim` instances), `ConcurrentMultiMap` owns no disposable resources — the underlying `ConcurrentDictionary` requires no explicit cleanup.

> **Note:** `ConcurrentSet<T>.Count` (used internally per key) delegates to `ConcurrentDictionary.Count`, which acquires internal synchronization. The value may be stale by the time it is read in concurrent scenarios. `ConcurrentMultiMap` does not expose a public `IsEmpty` property.

**Constructors:** `()`, `(IEqualityComparer<TKey>? keyComparer)`, `(IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)`, `(IEqualityComparer<TValue>? valueComparer)`, `(int concurrencyLevel, int capacity)`, `(int concurrencyLevel, int capacity, IEqualityComparer<TKey>? keyComparer)`, `(int concurrencyLevel, int capacity, IEqualityComparer<TValue>? valueComparer)`, `(int concurrencyLevel, int capacity, IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)`, `(ConcurrentMultiMapOptions<TKey, TValue> options)` — `ConcurrentMultiMapOptions` inherits `Capacity`, `KeyComparer`, `ValueComparer` from `MultiMapOptions<TKey,TValue>` and adds `ConcurrencyLevel`.

### `MultiMapLock<TKey, TValue>` — Reader-Writer Locked

Implements `IMultiMap` and `IDisposable`. Uses `ReaderWriterLockSlim` to allow concurrent reads with exclusive writes. Good for read-heavy workloads with occasional writes.

> **Cancellable write operations:** `ReaderWriterLockSlim.EnterWriteLock()` blocks indefinitely with no cancellation path. Every write method (`Add`, `AddRange`, `Remove`, `RemoveRange`, `RemoveWhere`, `RemoveKey`, `Clear`, `Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith`) has a `CancellationToken` overload that polls with `TryEnterWriteLock(20 ms)` in a loop and calls `cancellationToken.ThrowIfCancellationRequested()` between attempts. Cancellation latency is at most ~20 ms; if the token fires after the lock is acquired, the mutation completes normally (the token is only checked **while waiting**).

**Constructors:** `()`, `(IEqualityComparer<TKey>? keyComparer)`, `(IEqualityComparer<TValue>? valueComparer)`, `(int capacity)`, `(int capacity, IEqualityComparer<TKey>? keyComparer)`, `(int capacity, IEqualityComparer<TValue>? valueComparer)`, `(int capacity, IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)`, `(MultiMapOptions<TKey, TValue> options)`

### `MultiMapAsync<TKey, TValue>` — Async-Safe

Implements `IMultiMapAsync`, `IDisposable`, and `IAsyncDisposable`.

> **Locking protocol:** Two `SemaphoreSlim(1,1)` instances implement a custom readers-writer protocol with **reader preference** (writers can starve under sustained reader pressure; see 📄 [ADR-001](https://github.com/TigoS/MultiMap/blob/master/Docs/ADRs/ADR-001-MultiMapAsync-Reader-Writer-Protocol.md)). `_writeLock` is held exclusively by every mutating operation **and** by the *first* reader for as long as any reader is active. `_readerLock` guards the `_activeReaders` counter and is held only for the brief increment/decrement critical section. Key invariants: (1) a writer blocks until `_activeReaders` reaches 0 and `_writeLock` is released by the last reader; (2) the first reader blocks if a writer currently holds `_writeLock`; (3) every operation has a non-blocking fast path (`Wait(0)`) that avoids a heap-allocated continuation when there is no contention.

> **Note:** The primary constructor is `MultiMapAsync(int capacity, IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)`; all other constructor overloads delegate to it.

**Constructors:** `()`, `(IEqualityComparer<TKey>? keyComparer)`, `(IEqualityComparer<TValue>? valueComparer)`, `(int capacity)`, `(int capacity, IEqualityComparer<TKey>? keyComparer)`, `(int capacity, IEqualityComparer<TValue>? valueComparer)`, `(int capacity, IEqualityComparer<TKey>? keyComparer, IEqualityComparer<TValue>? valueComparer)`, `(MultiMapOptions<TKey, TValue> options)`

## Comparison Table

| Implementation | Interface | Thread-Safe | Duplicates | Ordered | Count Complexity |
|---|---|---|---|---|---|
| `MultiMapList` | `IMultiMap` | ❌ No | ✅ Yes | ❌ No | O(1) |
| `MultiMapSet` | `IMultiMap` | ❌ No | ❌ No | ❌ No | O(1) |
| `SortedMultiMap` | `IMultiMap` | ❌ No | ❌ No | ✅ Yes | O(1) |
| `ConcurrentMultiMap` | `IMultiMap` | ✅ ConcurrentDictionary-based | ❌ No | ❌ No | `Count`: O(1), `KeyCount`: O(n) |
| `MultiMapLock` | `IMultiMap` | ✅ RW Lock | ❌ No | ❌ No | O(1) |
| `MultiMapAsync` | `IMultiMapAsync` | ✅ Semaphore | ❌ No | ❌ No | O(1) |

### Internal Data Structures

| Implementation | Outer Structure | Inner Structure | Notes |
|---|---|---|---|
| `MultiMapList` | `Dictionary<TKey, List<TValue>>` | `List<TValue>` | O(1) amortized add; allows duplicate values |
| `MultiMapSet` | `Dictionary<TKey, HashSet<TValue>>` | `HashSet<TValue>` | O(1) add/contains; enforces unique values |
| `SortedMultiMap` | `SortedDictionary<TKey, SortedSet<TValue>>` | `SortedSet<TValue>` | O(log n) operations; keys & values sorted |
| `ConcurrentMultiMap` | `ConcurrentDictionary<TKey, ConcurrentSet<TValue>>` | `ConcurrentSet<TValue>` | Nested concurrent storage with no application-level locks; `Count` uses an `Interlocked`-maintained counter, while `KeyCount` scans active buckets |
| `MultiMapLock` | `Dictionary<TKey, HashSet<TValue>>` | `HashSet<TValue>` | Protected by `ReaderWriterLockSlim` |
| `MultiMapAsync` | `Dictionary<TKey, HashSet<TValue>>` | `HashSet<TValue>` | Protected by an internal `AsyncReaderWriterLock` built on two `SemaphoreSlim(1,1)` instances (`_writeLock` + `_readerLock`) |

### API Behavior Differences

| Behavior | `IMultiMap` | `IMultiMapAsync` |
|---|---|---|
| **Read-only parent** | ✅ `IReadOnlyMultiMap` | ✅ `IReadOnlyMultiMapAsync` |
| **Missing key** | ✅ `Get` throws; `GetOrDefault` returns empty | ✅ `GetAsync` throws; `GetOrDefaultAsync` returns empty |
| **TryGet** | ✅ `bool` plus `out` values | ✅ `(bool found, IEnumerable<TValue> values)` |
| **TryGetSpan** | ✅ Available | ❌ Not applicable; use `TryGetAsync` |
| **Counts** | ✅ `Count`, `KeyCount`, `GetValuesCount` | ✅ Async count and key/value-count methods |
| **Bulk operations** | ✅ `AddRange`, `RemoveRange`, `RemoveWhere` | ✅ Async equivalents returning `ValueTask<int>` |
| **Enumeration** | ✅ `IEnumerable<KeyValuePair<TKey,TValue>>` | ✅ `IAsyncEnumerable<KeyValuePair<TKey,TValue>>` |
| **CancellationToken** | ⚠️ Only `MultiMapLock` cancellable overloads | ✅ All operations |
| **Disposal** | ⚠️ `MultiMapLock` only | ✅ `IDisposable` and `IAsyncDisposable` |

### Choosing the Right Implementation

| Scenario | Recommended Implementation | Use Case | Reason |
|---|---|---|---|
| Single-threaded + unique values | `MultiMapSet` | General purpose, unique values | Fast O(1) lookups with uniqueness guarantee |
| Single-threaded + duplicates OK | `MultiMapList` (fastest) | Duplicate values needed | Only implementation allowing duplicate values per key |
| Single-threaded + sorted values | `SortedMultiMap` | Sorted enumeration / range queries | Maintains key and value ordering |
| Multi-threaded + concurrent collections | `ConcurrentMultiMap` | High-concurrency, many threads | Nested concurrent storage; no explicit application-level locking |
| Multi-threaded + reader-heavy | `MultiMapLock` | Read-heavy, occasional writes | RW lock allows concurrent readers |
| Async workloads | `MultiMapAsync` | Async / I/O-bound code | `SemaphoreSlim` works with `async`/`await` |

### Performance Comparison (5,000 pairs)

| Implementation | Add | Get (100 keys) | Contains | Count | Relative Add Speed | Overall Performance |
|---|---:|---:|---:|---:|---:|:---|
| `MultiMapList` | 40.22 µs | 8.46 µs | 37.01 ns | 0.01 ns | **1.0x** (baseline) | ⚡⚡⚡⚡⚡ |
| `MultiMapSet` | 66.35 µs | 9.11 µs | 44.28 ns | 0.03 ns | 1.65x | ⚡⚡⚡⚡ |
| `MultiMapLock` | 127.78 µs | 13.05 µs | 14.90 ns | 10.89 ns | 3.18x | ⚡⚡⚡ |
| `ConcurrentMultiMap` | 215.33 µs | 65.79 µs | 201.92 ns | 0.02 ns | 5.35x | ⚡⚡ |
| `MultiMapAsync` | 231.30 µs | 20.15 µs | 95.51 ns | 88.84 ns | 5.75x | ⚡⚡ |
| `SortedMultiMap` | 790.53 µs | 36.46 µs | 31.63 ns | 0.01 ns | 19.65x | ⚡ |

> **Note:** Fresh BenchmarkDotNet ShortRun data from .NET 10.0.16. See [📄 Benchmarks](https://github.com/TigoS/MultiMap/blob/master/Docs/Benchmarks.md) for the full structure and metrics.

## Extension Methods

`MultiMapHelper` provides two extension families for the synchronous and asynchronous contracts:

1. **Set-like operations:**

| Contract | Methods |
|---|---|
| `IMultiMap<TKey, TValue>` | `Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith` |
| `IMultiMapAsync<TKey, TValue>` | `UnionAsync`, `IntersectAsync`, `ExceptWithAsync`, `SymmetricExceptWithAsync` |

2. **Set algebra queries:**

| Contract | Methods |
|---|---|
| `IMultiMap<TKey, TValue>` | `IsSubsetOf`, `IsSupersetOf`, `Overlaps`, `SetEquals` |
| `IMultiMapAsync<TKey, TValue>` | `IsSubsetOfAsync`, `IsSupersetOfAsync`, `OverlapsAsync`, `SetEqualsAsync` |

> **Note:** When used with concurrent implementations, these methods are **not atomic**. Individual operations are thread-safe, but the overall result may reflect interleaved concurrent modifications. No structural corruption or count drift will occur.

> **Async cancellation behaviour:** Every `IMultiMapAsync` overload accepts a `CancellationToken` that is forwarded to **each individual** `IMultiMapAsync` call it makes (`GetKeysAsync`, `GetOrDefaultAsync`, `AddRangeAsync`, etc.). Cancellation is therefore observed at **every await boundary**, not only between top-level iterations. For mutating operations (`UnionAsync`, `IntersectAsync`, `ExceptWithAsync`, `SymmetricExceptWithAsync`) already-applied changes are **not rolled back** on cancellation — the method throws `OperationCanceledException` and leaves `target` in a partially modified state. Read-only operations (`IsSubsetOfAsync`, `IsSupersetOfAsync`, `OverlapsAsync`, `SetEqualsAsync`) require no rollback. `OverlapsAsync` returns early as soon as a shared pair is found, limiting the number of async calls made before a potential cancellation check.

> **Performance notes for set-like helpers:** `Intersect` and `SymmetricExceptWith` build a per-key `HashSet<TValue>` lookup to avoid O(n²) inner-loop scans. When the per-key value collection already implements `ISet<TValue>` (for example, when the underlying map is a `MultiMapSet`), the existing set is used directly, and no allocation occurs. `ExceptWith` and `Union` iterate directly without any temporary collection. `GetHashCode()` on all concrete implementations uses the key and value equality comparers stored by that instance, so hash codes remain consistent with the equality semantics used by the map — custom comparers are fully respected.

## Installation

### NuGet

```shell
dotnet add package MultiMap
```

### Package Reference

```xml
<PackageReference Include="MultiMap" Version="4.1.0" />
```

## Usage

Use this page for quick-start examples, and see [📄 Usage Patterns](https://github.com/TigoS/MultiMap/blob/master/Docs/UsagePatterns.md) for full scenario-driven samples.

### Basic Usage with `IMultiMap`

```csharp
using MultiMap.Entities;

var map = new MultiMapSet<string, int>();
map.Add("fruits", 1);
map.Add("fruits", 2);

var values = map.GetOrDefault("fruits");
int count = map.Count;

Span<int> buffer = stackalloc int[2];
if (map.TryGetSpan("fruits", buffer, out int copied))
{
    // The first `copied` span entries contain the retrieved values.
}
```

### Async Usage

```csharp
using MultiMap.Entities;

await using var map = new MultiMapAsync<string, int>();
await map.AddAsync("key", 1);

var values = await map.GetOrDefaultAsync("key");
```

### Demo Console Output

The `MultiMap.Demo` console project demonstrates set operations (`Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith`, `IsSubsetOf`, `IsSupersetOf`, `Overlaps`, `SetEquals`) on `IMultiMap` instances and prints their results to the console.

Run it with:

```shell
dotnet run --project MultiMap.Demo
```

#### `--wait` flag

Pass `--wait` to keep the console window open after all output has been printed — useful when launching from an IDE or a terminal that closes immediately on exit:

```shell
dotnet run --project MultiMap.Demo -- --wait
```

The process blocks on `Console.ReadLine()` until you press **Enter**.

## Usage Patterns

See [📄 Usage Patterns](https://github.com/TigoS/MultiMap/blob/master/Docs/UsagePatterns.md) for full sync/async usage recipes, retrieval patterns, bulk operations, set operations, and `GetOrAdd`/`CopyTo` examples.

## Common Mistakes

See [📄 Common Mistakes](https://github.com/TigoS/MultiMap/blob/master/Docs/CommonMistakes.md) for frequent pitfalls and safe alternatives.

## Architecture Decision Records (ADRs)

See [📄 ADRs](https://github.com/TigoS/MultiMap/blob/master/Docs/ADRs/ADR_README.md) for design rationale and trade-off records.

## Testing

See [📄 Testing](https://github.com/TigoS/MultiMap/blob/master/Docs/Testing.md) for the full unit test details.

## Benchmarks

See [📄 Benchmarks](https://github.com/TigoS/MultiMap/blob/master/Docs/Benchmarks.md) for the full 237-case suite recorded on 2026-12-10. Set-backed struct `Values` enumeration measured **2.771 μs / 3.98 KB**, versus **8.324 μs / 7.94 KB** for LINQ materialization. List-backed enumeration measured **2.610 μs / 3.98 KB**, and sorted-backed enumeration **9.031 μs / 15.09 KB**.

## Implementation Selection Guide

See [📄 Implementation Selection Guide](https://github.com/TigoS/MultiMap/blob/master/Docs/ImplementationGuide.md) for implementation choice recommendations and trade-offs.

## Migration Guide

See [📄 Migration Guide](https://github.com/TigoS/MultiMap/blob/master/Docs/MigrationGuide.md) for the full migration guide.

## Release Notes

**Current release: 4.1.0** extends set algebra to read-only synchronous and asynchronous operands, adds interface-focused benchmarks and tests, refreshes Coverlet evidence, and retains the 4.0.0 API removals and dual-license choices.

See [📄 Release Notes](https://github.com/TigoS/MultiMap/blob/master/Docs/ReleaseNotes.md) for the full version history.

## License

This project is dual-licensed so downstream users can choose the license that best fits their compliance requirements:

- [MIT License](LICENSE-MIT)
- [Apache License 2.0](LICENSE-APACHE)

You may use, modify, and distribute MultiMap under either the MIT License or the Apache License 2.0. The NuGet package declares `MIT OR Apache-2.0` in `PackageLicenseExpression`.

## Author

**TigoS** — [GitHub](https://github.com/TigoS/MultiMap)
