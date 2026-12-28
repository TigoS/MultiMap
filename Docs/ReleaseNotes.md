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

## Licensing

Beginning with this release, MultiMap is dual-licensed so downstream users may select either the MIT License or the Apache License 2.0. The NuGet package declares `MIT OR Apache-2.0`. See [LICENSE-MIT](../LICENSE-MIT) and [LICENSE-APACHE](../LICENSE-APACHE).

A **.NET** library providing various multimap implementations — collections that associate each generic key with one or more generic values.
Includes _**list-based**_, _**set-based**_, _**sorted**_, _**concurrent**_, _**reader-writer locked**_, and _**async**_ variants with set-like extension methods.
Targets **.NET 11**, **.NET 10**, **.NET 9**, and **.NET 8**.

## Table of Contents

- [Release Notes](#release-notes)
  - [4.1.0](#410)
  - [4.0.1](#401)
  - [4.0.0](#400)
  - [3.3.0](#330)
  - [3.2.0](#320)
  - [3.1.0](#310)
  - [3.0.2](#302)
  - [3.0.1](#301)
  - [3.0.0](#300)
  - [2.1.1](#211)
  - [2.1.0](#210)
  - [2.0.1](#201)
  - [1.0.12](#1012)
  - [1.0.11](#1011)
  - [1.0.10](#110)
  - [1.0.9](#109)
  - [1.0.8](#108)
  - [1.0.7](#107)
  - [1.0.6](#106)
  - [1.0.5](#105)
  - [1.0.4](#104)
  - [1.0.3](#103)
  - [1.0.2](#102)
  - [1.0.1](#101)
  - [1.0.0](#100)

## Release Notes

### 4.1.0

**Set-Algebra API**

- Added synchronous read-only set-query overloads for `IReadOnlyMultiMap`: `IsSubsetOf`, `IsSupersetOf`, `Overlaps`, and `SetEquals`.
- Added asynchronous read-only set-query overloads for `IReadOnlyMultiMapAsync`: `IsSubsetOfAsync`, `IsSupersetOfAsync`, `OverlapsAsync`, and `SetEqualsAsync`.
- Preserved existing mutable and concrete set-operation extension methods; mutating operations continue to support read-only operands where applicable.
- Set-algebra methods define snapshot/atomicity behavior according to the implementation and cancellation behavior according to the async API documentation.

**Benchmarks and Tests**

- Added 16 interface-dispatched set-algebra benchmarks (8 synchronous and 8 asynchronous).
- Added focused interface-contract and read-only-operand unit tests.
- Revalidation: **2,285 tests per TFM**, **9,140 matrix executions**, zero failures and skips.
- Coverlet: **97.46% line**, **93.10% branch**, and **90.37% method** coverage across the final reports.

**Licensing**

- MultiMap remains dual-licensed under MIT OR Apache-2.0. Downstream users may select [LICENSE-MIT](../LICENSE-MIT) or [LICENSE-APACHE](../LICENSE-APACHE).

### 4.0.1

**Licensing**

- MultiMap is now dual-licensed under MIT OR Apache-2.0. Downstream users may select either [LICENSE-MIT](../LICENSE-MIT) or [LICENSE-APACHE](../LICENSE-APACHE).


### 4.0.0

**Breaking Changes**

- Removed the obsolete `IReadOnlySimpleMultiMap<TKey, TValue>` and `ISimpleMultiMap<TKey, TValue>` interfaces.
- Removed `SimpleMultiMap<TKey, TValue>`.
- Consolidated the public synchronous hierarchy around `IReadOnlyMultiMap<TKey, TValue>` and `IMultiMap<TKey, TValue>`; all six remaining implementations and both async contracts are unchanged.

**Migration**

- Migrate simplified read-only references to `IReadOnlyMultiMap<TKey, TValue>` and simplified mutable references to `IMultiMap<TKey, TValue>`.
- Replace the removed implementation with `MultiMapSet<TKey, TValue>` for unique-value semantics or `MultiMapList<TKey, TValue>` when duplicates are required.

**Tests and Coverage**

- The 2026-12-11 Coverlet revalidation across **net11.0**, **net10.0**, **net9.0**, and **net8.0** reports **2,279 tests per TFM** and **9,116 matrix executions**, with zero failures and skips.
- Per-TFM coverage ranges from **97.00%-97.06% line** (3,528-3,530/3,637), **93.45%-93.54% branch** (1,056-1,057/1,130), and **97.71% method** (341/349).

**Documentation and Benchmarks**

- Refreshed README API inventories, selection guidance, migration guidance, review status, badges, and package metadata for the four-interface/six-implementation surface.
- Re-ran benchmark suites in separate async, lock, core, source-generation, and regression chunks; the complete results replace the previous pre-4.0 benchmark snapshot in `Docs/Benchmarks.md`.

**Independent Assessments (2026-12-11)**

- Independent security/vulnerability assessment found **no exploitable vulnerabilities** in repository code or package metadata for this scope.
- Independent critical-issue assessment identified a **documentation correctness issue** (concurrent `KeyCount` complexity/implementation claim), which is corrected in current docs.
- The same assessment flagged a **remaining medium reliability caveat**: disposing `MultiMapLock`/`MultiMapAsync` is not coordinated with in-flight operations. Callers should quiesce external operations before disposal until/if disposal synchronization changes in a future release.

### 3.3.0

**Bug Fixes**

- Fixed `MultiMapBase<TKey, TValue, TCollection>.RemoveRange(IEnumerable<KeyValuePair<TKey, TValue>>)` batching for sorted backings so grouped removals honor the backing `SortedDictionary<TKey, TCollection>` comparer instead of falling back to default key equality.

**Tests**

- Added a targeted regression test (`MultiMapBaseRemoveRangeBatchingTests.RemoveRange_SortedBackingStore_GroupsBySortedComparer`) to verify grouped removals use sorted comparer semantics for compare-equal keys.
- Added `ComparableGenerationAttribute` and a Roslyn incremental source generator that emits `IComparable<SortedMultiMap<TKey,TValue>>` and `IComparable` implementations for sorted maps.
- Preserved allocation-conscious struct enumeration for `Values`; benchmarked it against LINQ materialization and other backing types.
- Ran a fresh Coverlet multi-target run across **net11.0**, **net10.0**, **net9.0**, and **net8.0**: **97.79% line** (9,881/10,104), **94.29% branch** (4,541/4,816), **98.95% method** (1,504/1,520).
- Full test matrix now reports **2,445 tests per TFM** (**9,780 executions** total) with zero failures.

**Documentation**

- Updated `Docs/Testing.md` with refreshed coverage and test-matrix metrics.
- Updated coverage/test badges in `Docs/*.md` to the latest coverage and matrix totals.

### 3.2.0

**Performance Enhancements**

- Preserved and completed the allocation-conscious `Values` implementation as the concrete lightweight enumerator path for dictionary-backed maps as a lightweight nested collection/struct enumerator path for dictionary-backed implementations.
- Added `TryGetSpan(TKey key, Span<TValue> buffer, out int count)` to `IReadOnlySimpleMultiMap<TKey, TValue>` and implemented it across `MultiMapBase`-derived implementations, `MultiMapLock`, and `SimpleMultiMap`.
- Batched `RemoveRange` by unique key, reducing dictionary lookups and collection dispatch for repeated/interleaved key groups across base, lock, async, and concurrent implementations
- Span retrieval copies at most `buffer.Length` values, reports the copied count, returns `false` for missing keys, and performs no heap allocation in the stack-buffer use case.

**Tests**

- Added focused span retrieval and batched `RemoveRange` tests for existing, missing, truncated, and null-key scenarios across shared-base and concrete implementations.
- Added four FsCheck/NUnit property tests for add/containment, distinct counts, batched removals, and duplicate removal-input invariants.
- Fresh multi-target Coverlet run: **97.28% line**, **94.56% branch**, and **98.94% method** coverage aggregated across four TFMs.
- Full test matrix: **2,438 tests per TFM × 4 TFMs = 9,752 executions**, with zero failures.

**Benchmark Regression Coverage**

- Added `RemoveRangeRegressionBenchmarks` with item-by-item baseline and batched `RemoveRange` methods at 100 and 1000 pairs.
- ShortRun results on .NET 10.0.15: 100 pairs measured 3.523 μs baseline versus 6.184 μs batched; 1000 pairs measured 29.028 μs baseline versus 36.085 μs batched. The comparison is a repeatable regression baseline rather than a universal performance guarantee.

**TryGetSpan Benchmarks**

- Added BenchmarkDotNet coverage for `TryGetSpan` across `MultiMapSet`, `MultiMapList`, `ConcurrentMultiMap`, `SortedMultiMap`, `MultiMapLock`, and deprecated `SimpleMultiMap`.
- ShortRun results on .NET 10.0.15: `MultiMapList` 42.53 ns, `SimpleMultiMap` 50.75 ns, `MultiMapSet` 52.10 ns, `MultiMapLock` 66.35 ns, `SortedMultiMap` 382.47 ns, and `ConcurrentMultiMap` 533.86 ns.
- Benchmarks use a pre-populated key with 50 values and a 50-element stack-allocated `Span<int>`.

**Documentation**

- Updated package metadata, README, testing coverage, release notes, and Review documentation for v3.2.0.

### 3.1.0

**API Additions**

- `IMultiMap<TKey, TValue>` now includes `GetOrAdd(TKey, TValue)`, `GetOrAdd(TKey, Lazy<TValue>)`, and `CopyTo(KeyValuePair<TKey, TValue>[], int)`.
- `IMultiMapAsync<TKey, TValue>` now includes `GetOrAddAsync(TKey, TValue, CancellationToken)`, `GetOrAddAsync(TKey, Lazy<TValue>, CancellationToken)`, and `CopyToAsync(KeyValuePair<TKey, TValue>[], int, CancellationToken)`.
- `MultiMapBase<TKey, TValue, TCollection>`, `MultiMapLock<TKey, TValue>`, and `ConcurrentMultiMap<TKey, TValue>` implement the new sync APIs; `MultiMapAsync<TKey, TValue>` implements the new async APIs using the existing semaphore-based fast/slow-path pattern.

**Code Quality Improvements & Refactoring**

- Expanded `.editorconfig` with additional C# style rules for improved code consistency and developer guidance:
  - `csharp_style_prefer_simple_using_statement = true:suggestion` — Encourages simple `using` statements for better readability
  - `csharp_style_inlined_variable_declaration = true:suggestion` — Promotes inline variable declarations
  - `dotnet_diagnostic.CS1591.severity = warning` — Enforces XML documentation on public members for better API discoverability
  - `csharp_style_namespace_declarations = file_scoped:warning` — Encourages file-scoped namespaces (C# 10+) for cleaner code organization
- Added `Helpers/MultiMapEqualityHelper.cs` and migrated duplicated `Equals` logic in `MultiMapSet`, `MultiMapList`, `SortedMultiMap`, `ConcurrentMultiMap`, `MultiMapLock`, and `SimpleMultiMap` to shared key-by-key comparison helpers.
- Added `Helpers/AsyncReaderWriterLock.cs` and consolidated `MultiMapAsync` internal readers-writer semaphore protocol behind a dedicated helper while preserving existing `_writeLock`/`_readerLock` instrumentation fields.
- Added regression test coverage for comparer asymmetry behavior in `MultiMapLock` typed-interface equality.

**Tests**

- Added targeted coverage tests for the new `GetOrAdd`/`GetOrAddAsync` and `CopyTo`/`CopyToAsync` APIs across all implementations.
- Added targeted coverage tests for the new `MultiMapEqualityHelper` and `AsyncReaderWriterLock` helpers.
- Added targeted coverage tests for comparer asymmetry behavior in `MultiMapLock` typed-interface equality.
- Added **.NET 11 test target support** in `MultiMap.Tests` (`net11.0;net10.0;net9.0;net8.0`) and CI SDK setup (`11.0.x`).
- Latest Coverlet run (`net11.0`) reports **99.45% line**, **97.22% branch**, and **100% method** coverage with **2,405/2,405 tests passing**.
- Full test matrix now executes **9,620 tests** (2,405 × 4 TFMs) with zero failures.

**Documentation Improvements**

- Added `Docs/UsagePatterns.md` and moved detailed usage recipes from `README.md`.
- Added `Docs/CommonMistakes.md` and moved practical pitfalls/guidance from `README.md`.
- Added `Docs/ADRs/ADR_README.md` and `Docs/ADRs/ADR-001-MultiMapAsync-Reader-Writer-Protocol.md`.
- Simplified `README.md` to keep quick-start usage while linking to dedicated long-form documentation pages.
- These analyzer rules are non-breaking and serve as development-time guidance only; no API changes were introduced.

**Benchmark Refresh**

- Added benchmark coverage for the new API members: `GetOrAdd` / `GetOrAddAsync` and `CopyTo` / `CopyToAsync` across sync/lock/async implementations.
- Re-ran benchmark groups with BenchmarkDotNet ShortRun and updated `Docs/Benchmarks.md` with the latest environment baseline (`.NET 10.0.15`, SDK `11.0.100`) and measured `GetOrAdd`/`CopyTo` metrics.

### 3.0.2

**Bug Fixes**

- `MultiMapBase<TKey, TValue, TCollection>` — `AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` now uses the underlying dictionary's key comparer for the cursor grouping check, keeping grouping decisions consistent for custom key comparers.

**Tests**

- `MultiMapBoundaryConditions_UnitTests` — fixed a test that was incorrectly using `Assert.DoesNotThrowAsync` without awaiting the returned task. The test now correctly awaits the assertion to ensure that exceptions are properly caught and reported.
- Added targeted coverage tests for protected collection hooks and equality branches in:
  - `MultiMap.Tests/ConcurrentMultiMap_UnitTests.cs`
  - `MultiMap.Tests/MultiMapList_UnitTest.cs`
  - `MultiMap.Tests/MultiMapSet_UnitTests.cs`
- Added **.NET 11 test target support** in `MultiMap.Tests` (`net11.0;net10.0;net9.0;net8.0`) and CI SDK setup (`11.0.x`).
- Latest Coverlet run (`net11.0`) reports **99.45% line**, **97.22% branch**, and **100% method** coverage with **2,374/2,374 tests passing**.
- Full test matrix now executes **9,496 tests** (2,374 × 4 TFMs) with zero failures.

**Documentation**

- Fixed typo in `ConcurrentMultiMap` constructor XML doc: "When only `MultiMapOptions<TKey,TValue>.Capacity` is non-zero, the two-argument overload is used." (previously incorrectly referenced `ConcurrentMultiMapOptions<TKey,TValue>.Capacity`).
- Fixed typo in `MultiMapLock` constructor XML doc: "When only `MultiMapOptions<TKey,TValue>.Capacity` is non-zero, the two-argument overload is used." (previously incorrectly referenced `ConcurrentMultiMapOptions<TKey,TValue>.Capacity`).
- Fixed typo in `ConcurrentMultiMap` constructor XML doc: "When both `ConcurrentMultiMapOptions<TKey,TValue>.ConcurrencyLevel` and `MultiMapOptions<TKey,TValue>.Capacity` are non-zero, the underlying `ConcurrentDictionary<TKey,TValue>` is created with the three-argument overload that accepts `concurrencyLevel`, `capacity`, and `keyComparer`." (previously incorrectly referenced `ConcurrentMultiMapOptions<TKey,TValue>.Capacity` twice).
- Added `Docs/ImplementationGuide.md` (implementation selection guide) and linked it from `README.md`.
- Updated badges and coverage/test metrics in `README.md`, `Docs/Testing.md`, and `Docs/ReleaseNotes.md` to reflect the latest run.

**Package Updates**

- `Microsoft.NET.Test.Sdk` updated from **18.11.0** to **18.12.0**.
- `Microsoft.VisualStudio.DiagnosticsHub.BenchmarkDotNetDiagnosers` updated from **18.12.37802.2** to **18.13.37903.2**.

### 3.0.1

**Package Updates**

- `NUnit` updated from **4.6.1** to **5.0.0**. In NUnit 5, `Assert.ThrowsAsync<T>` returns `Task<T?>` instead of `T?` directly — all call sites must be `await`ed. Updated 37 occurrences across `MultiMapAsync_UnitTests.cs`, `MultiMapBoundaryConditions_UnitTests.cs`, and `MultiMapHelper_UnitTests.cs`: converted `void` test methods to `async Task` and added `await` to every `Assert.ThrowsAsync` call.
- `NUnit3TestAdapter` updated from **4.6.0** to **6.3.1**.
- `Microsoft.NET.Test.Sdk` updated from **18.6.0** to **18.11.0**.
- `coverlet.collector` updated from **6.0.4** to **10.1.0**.

**Performance Improvements**

- `MultiMapHelper.Intersect` — the three intermediate collections (`keysToRemove`, `otherLookup`, `removeByKey`) are now pre-sized at construction time using `target.KeyCount` and `other.KeyCount` respectively. This avoids incremental rehashing for multimaps with many keys, reducing allocation pressure and improving throughput on large inputs. No behavioral change.
- `MultiMapBase<TKey, TValue, TCollection>.AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` — replaced the per-item delegation to `Add()` (one `TryGetValue` + potential `CreateCollection` per item) with a batching cursor approach. The method now performs at most one `TryGetValue` and one `CreateCollection` per **unique key**, regardless of how many values that key carries in the input sequence. For sorted or key-grouped inputs the improvement is proportional to the number of repeated keys; for interleaved inputs correctness is maintained with the same per-key-switch cost. `MultiMapSet`, `MultiMapList`, `MultiMapLock`, `ConcurrentMultiMap`, and `MultiMapAsync` are unaffected — they already had optimised overrides using `CollectionsMarshal.GetValueRefOrAddDefault` or explicit grouping.
- `ConcurrentSet<T>.CopyTo` — `ConcurrentDictionary<TKey, TValue>.Keys` is a property that materialises a new snapshot `ICollection<T>` each time it is accessed. The previous implementation accessed `_inner.Keys` inside the loop body, triggering one allocation per loop iteration entry. The snapshot is now taken **once** before the loop (`ICollection<T> snapshot = _inner.Keys`) and the loop iterates over the local variable, reducing snapshot allocations from O(N) to O(1).
- `ConcurrentSet<T>.GetEnumerator()` — reverted to `_inner.Keys.GetEnumerator()`. An earlier iteration used a LINQ `Select(kv => kv.Key)` projection to avoid the `ICollection<T>` snapshot allocation produced by accessing `_inner.Keys`. In practice the LINQ path allocates a `SelectIterator` object and a cached delegate wrapper on every call, which trades one allocation type for another without a measurable net gain. `_inner.Keys.GetEnumerator()` is simpler, allocation-equivalent for typical usage, and consistent with the existing `CopyTo` implementation.

**Unit Test Enhancements**

- `MultiMapHelperTests` — added `Intersect_LargeDisjointMaps_ClearsTargetCompletely` and `Intersect_ManyKeysWithPartialValueOverlap_KeepsOnlyCommonPairs` to exercise the pre-sized collection paths at scale.
- `MultiMapBaseTests` (exercised by `MultiMapSetBaseTests`, `MultiMapListBaseTests`, `SortedMultiMapBaseTests`) — added 5 new `AddRangeKvp_*` tests covering the batch-per-key implementation: repeated-key single-entry assertion, interleaved-key correctness, duplicate-pair return-value contract, many-pairs-same-new-key registration, and existing-key-followed-by-new-key count update.
- `ConcurrentSetPublicSurfaceTests` — added 3 new tests: `GetEnumerator_Generic_IteratesAllElements`, `GetEnumerator_Generic_EmptySet_YieldsNothing` (covering the direct-enumeration path in `GetEnumerator`), and `CopyTo_UsesSnapshotOnce_DoesNotLoseElementsDuringCopy` (verifying that `CopyTo` produces a complete, non-duplicated copy from the single pre-loop snapshot).
- `MultiMapHelper_ConcurrentMultiMap_ConcurrencyTests` — new fixture (7 tests) with truly concurrent stress tests for `ConcurrentMultiMap` set operations. Covers `Union` with concurrent writers racing the helper call, idempotent concurrent `Union` from multiple threads, `Intersect` with a pair added between the read and write phases (validating the documented non-atomic survival invariant), `Intersect` with concurrent removals, `SymmetricExceptWith` with a pair injected during the classification phase, concurrent `SymmetricExceptWith` from multiple threads, and a mixed Union/ExceptWith/Intersect concurrency test asserting no zombie keys and non-negative count.
- `MultiMapHelper_MultiMapLock_ConcurrencyTests` — new fixture (7 tests) with the same concurrency coverage for `MultiMapLock`: concurrent-writer Union, idempotent concurrent Union, mid-Intersect pair injection (non-atomic edge case), multi-writer Intersect, mid-SymmetricExceptWith pair injection, concurrent SymmetricExceptWith, and mixed concurrent helper ops.

- Added `MultiMapOptions_UnitTests.cs` — 27 tests covering:
  - `MultiMapOptions<TKey,TValue>`, `ConcurrentMultiMapOptions<TKey,TValue>`, and `SortedMultiMapOptions<TKey,TValue>` default-value invariants.
  - Options constructor for each of the 6 concrete types: null-options guard (`ArgumentNullException`), instance created with default options, key comparer respected, value comparer/concurrency level/capacity applied.
  - `SortedMultiMap` options constructor propagates the `IEqualityComparer` validation (`ArgumentException` on bare `IComparer`).
  - `ConcurrentMultiMap` options constructor selects the correct `ConcurrentDictionary` overload (concurrency level + capacity, capacity-only, key-comparer-only).

- **Total: 7,107 tests** (2,369 per framework × 3 frameworks) with **zero failures**.
- **Coverage: 98.5% line, 96.6% branch, 98.3% method** (net9.0 Coverlet run, 2026-11-04).

**API Additions**

- `MultiMapOptions<TKey, TValue>` — new record (`MultiMap.Entities`) with init-only properties `Capacity` (`int`), `KeyComparer` (`IEqualityComparer<TKey>?`), `ValueComparer` (`IEqualityComparer<TValue>?`). Serves as the base for `ConcurrentMultiMapOptions<TKey,TValue>`. Additive options constructor added to `MultiMapSet`, `MultiMapList`, `MultiMapLock`, and `MultiMapAsync`.
- `ConcurrentMultiMapOptions<TKey, TValue>` — new record (inherits `MultiMapOptions<TKey, TValue>`) with the additional `ConcurrencyLevel` property. Inherits `Capacity`, `KeyComparer`, and `ValueComparer` from the base. Additive options constructor added to `ConcurrentMultiMap`; when both `ConcurrencyLevel` and `Capacity` are non-zero the three-argument `ConcurrentDictionary` overload is used, when only `Capacity` is non-zero the two-argument overload is used, otherwise the key-comparer overload is used.
- `SortedMultiMapOptions<TKey, TValue>` — new sealed record with `KeyComparer` (`IComparer<TKey>?`) and `ValueComparer` (`IComparer<TValue>?`). Additive options constructor added to `SortedMultiMap`; the existing `IEqualityComparer<TValue>` validation is applied.
- `Guard.NotNullReturn<T>` — new internal helper that validates and returns the value in a single call, enabling null-guarding in constructor-chaining expressions (`: this(...)`).
- `ConcurrentMultiMapBase<TKey, TValue, TCollection>` — new `public abstract` intermediate class between `MultiMapBase` and `ConcurrentMultiMap`. Hosts the four Interlocked/Volatile count helpers (`InterlockedIncrementCount`, `InterlockedAddCount`, `InterlockedExchangeCount`, `VolatileReadCount`) that were previously on `MultiMapBase`. `ConcurrentMultiMap` now inherits from `ConcurrentMultiMapBase` instead of `MultiMapBase` directly.

**Refactorings and Optimizations**

- `MultiMapHelper` split into three partial-class files by concern. No public API change — all extension methods, signatures, and XML docs are identical. The split improves navigability:
  - `MultiMapHelper.cs` — class-level XML doc and internal utilities (`Scramble`, `ComputeUnorderedHash`) used by entity `GetHashCode` implementations.
  - `MultiMapHelper.SetOperations.cs` — mutating set operations (`Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith`) for `IMultiMap<TKey,TValue>`, `ISimpleMultiMap<TKey,TValue>`, and `IMultiMapAsync<TKey,TValue>`.
  - `MultiMapHelper.QueryExtensions.cs` — read-only set algebra queries (`IsSubsetOf`, `IsSupersetOf`, `Overlaps`, `SetEquals`) for all three families.

- `Guard` (internal helper) — two changes:
  - `Guard.NotNull<T>(value, paramName)` (single-message, no custom text) has been **removed** and replaced at every call site with the BCL `ArgumentNullException.ThrowIfNull(value, paramName)` directly. This eliminates the indirection layer and makes the intent clearer at each use.
  - `Guard.NotNull<T>(value, paramName, message)` (three-parameter overload with a custom error message) has been **renamed** to `Guard.NotNullMessage<T>()` to distinguish it from the removed two-parameter variant and make usages unambiguous. All call sites updated.

- `SimpleMultiMap<TKey, TValue>` `[Obsolete]` attribute updated: `error: false` is now explicit (preserves warning-only behaviour) and the message names **v4.0.0** as the targeted removal version.
- `MultiMapBase<TKey, TValue, TCollection>` — changed `private int _count` to `private protected int _count`
- `MultiMapBase<TKey, TValue, TCollection>.AddRange(TKey, IEnumerable<TValue>)` and `AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` — moved the implementation rationale comments from inline `//` remarks into proper XML `<remarks>` elements on each overload. The descriptions are now visible in IntelliSense and generated documentation. No behavioral change.
- `IMultiMap<TKey, TValue>.AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` — removed the `<remarks>The order in which the elements are added is preserved.</remarks>` note from the interface definition. The remark was inaccurate for set-based implementations (`MultiMapSet`, `MultiMapLock`, `MultiMapAsync`, `ConcurrentMultiMap`) where `HashSet<T>` does not preserve insertion order. No behavioral change.
- `MultiMapLock<TKey, TValue>` and `MultiMapAsync<TKey, TValue>` — simplified the internal dictionary initialization from a redundant ternary (`capacity > 0 ? new Dictionary(..., capacity, keyComparer) : new Dictionary(..., keyComparer)`) to a single `new(capacity, keyComparer)` call. `Dictionary<TKey, TValue>(0, comparer)` is equivalent to `Dictionary<TKey, TValue>(comparer)`, so the branch was dead code. No behavioral change.
- `MultiMapLock<TKey, TValue>` — added `CancellationToken` overloads for every write method: `Add`, `AddRange(TKey, IEnumerable<TValue>)`, `AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)`, `Remove`, `RemoveRange`, `RemoveWhere`, `RemoveKey`, `Clear`, `Union`, `Intersect`, `ExceptWith`, and `SymmetricExceptWith` (12 new overloads).
- `MultiMapOptions<TKey, TValue>` — changed from `sealed record` to `record` to permit inheritance by `ConcurrentMultiMapOptions<TKey, TValue>`.
- `ConcurrentMultiMapOptions<TKey, TValue>` — now inherits from `MultiMapOptions<TKey, TValue>`. The three duplicated properties (`Capacity`, `KeyComparer`, `ValueComparer`) have been removed from `ConcurrentMultiMapOptions`; they are inherited from the base record. `ConcurrencyLevel` remains the only property declared directly on `ConcurrentMultiMapOptions`. All existing usages (positional init, `with` expressions, constructor forwarding) are unaffected because the properties are now inherited rather than declared locally. **Breaking change** only if code referenced `ConcurrentMultiMapOptions<TKey,TValue>` with explicit `sealed`-record semantics (e.g., pattern-matching that expected `sealed`); all practical usage patterns continue to work unchanged.

### 3.0.0

**Deprecations**

- `SimpleMultiMap<TKey, TValue>` — marked `[Obsolete]`. The class remains functional but will be removed in a future major version. Migrate to `MultiMapSet<TKey, TValue>`, which provides the same set-based, no-duplicate semantics under the full `IMultiMap` contract (including `AddRange`, `RemoveRange`, `RemoveWhere`, `KeyCount`, and all `IMultiMap` extension methods). The `ISimpleMultiMap` and `IReadOnlySimpleMultiMap` interfaces are not affected.

**Breaking Changes**

- Dropped **.NET Standard 2.0** support.
- Removed the `Microsoft.Bcl.AsyncInterfaces` and `Microsoft.Bcl.HashCode` package dependencies (they were netstandard2.0-only).
- All multimap interfaces (`IReadOnlySimpleMultiMap`, `ISimpleMultiMap`, `IReadOnlyMultiMap`, `IMultiMap`, `IReadOnlyMultiMapAsync`, `IMultiMapAsync`) and all entity classes (`MultiMapBase`, `MultiMapList`, `MultiMapSet`, `ConcurrentMultiMap`, `MultiMapLock`, `MultiMapAsync`, `SimpleMultiMap`, `ConcurrentSet`) no longer require `TKey : IEquatable<TKey>` or `TValue : IEquatable<TValue>`. The constraints are relaxed to `TKey : notnull` and `TValue : notnull`. `SortedMultiMap` retains its `IComparable<TKey>` and `IComparable<TValue>` constraints (needed by `SortedDictionary`/`SortedSet`). All equality is performed via `EqualityComparer<T>.Default` or an injected `IEqualityComparer<T>`, so no behavioral change occurs for existing callers — types that do not implement `IEquatable<T>` will now simply fall back to `object.Equals`. This is a breaking change only for code that explicitly constrains generic parameters to `IEquatable<T>` based on the library's former constraint.

**Bug Fixes**

- `MultiMapAsync<TKey, TValue>.Equals(IReadOnlyMultiMapAsync<TKey, TValue>?)` — fixed deadlock risk on the general (foreign-implementation) comparison path. The three `.GetAwaiter().GetResult()` calls that queried the foreign `IReadOnlyMultiMapAsync` instance are now wrapped in a single `Task.Run` lambda, ensuring all async continuations execute on a context-free thread-pool thread and cannot deadlock regardless of the caller's `SynchronizationContext` (UI thread, ASP.NET classic, custom context, etc.). The previously overly broad `SynchronizationContext.Current != null` guard — which also blocked the deadlock-safe fast path (both sides `MultiMapAsync`) — has been removed. `ConfigureAwait(false)` is applied to every `await` inside the lambda as an additional safeguard.
- `SortedMultiMap<TKey, TValue>` — fixed a potential `GetHashCode`/`Equals` contract violation when a custom `IComparer<TValue>` that does not also implement `IEqualityComparer<TValue>` was supplied. `GetHashCode` was silently falling back to `EqualityComparer<TValue>.Default` while `Equals` (via `SortedSet<TValue>.SetEquals`) continued using the custom comparer, making two equal instances produce different hash codes. Both `SortedMultiMap(IComparer<TValue>?)` and `SortedMultiMap(IComparer<TKey>?, IComparer<TValue>?)` now throw `ArgumentException` at construction time when a non-null value comparer does not implement `IEqualityComparer<TValue>`.
- `MultiMapBase<TKey, TValue, TCollection>`
  - `IncrementCount()` — non-atomic increment (used by `MultiMapList`, `MultiMapSet`, `SortedMultiMap`).
  - `DecrementCount(int by = 1)` — non-atomic decrement.
  - `ResetCount()` — sets the counter to zero (used by `Clear()`).
  - `InterlockedIncrementCount()` — atomically increments the counter.
  - `InterlockedAddCount(int by)` — atomically adds the specified value to the counter.
  - `InterlockedExchangeCount(int value)` — atomically sets the counter to the specified value.
  - `VolatileReadCount()` — reads the counter value with volatile semantics.
  All derived classes (`MultiMapList`, `MultiMapSet`, `SortedMultiMap`, `ConcurrentMultiMap`) were updated accordingly.

**Code Quality**

- Consolidated all conditional-compilation polyfills into a single `Helpers/Polyfills.cs`. Previously `#if NET6_0_OR_GREATER`, `#if NETSTANDARD2_0`, and `#if NETSTANDARD2_1_OR_GREATER || NET5_0_OR_GREATER` guards were scattered across 6+ files (`Guard.cs`, `MultiMapBase.cs`, `MultiMapList.cs`, `MultiMapSet.cs`, `SimpleMultiMap.cs`, `MultiMapLock.cs`, `MultiMapAsync.Core.cs`).
- Since all remaining targets (net8/9/10) are ≥ .NET 6, every `#if NET6_0_OR_GREATER` and `#if NETSTANDARD2_1_OR_GREATER` branch is now unconditional — the dead fallback paths have been deleted.
- The sole remaining version-gated feature (`HashSet<T>.AsReadOnly()`, available from .NET 10) is wrapped in `Polyfills.AsReadOnlyOrSnapshot<T>()`, keeping `#if NET10_0_OR_GREATER` in exactly one place.
- `Guard.NotNull<T>` — removed the `#if NETCOREAPP3_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER` preprocessor guard around the `[NotNull]` parameter attribute. `NotNullAttribute` is part of the BCL from .NET Core 3.0 / .NET Standard 2.1 onward. `[NotNull]` is now applied unconditionally across all targeted TFMs (`net10.0`, `net9.0`, `net8.0`). (Note: in v3.0.1 the two-parameter `Guard.NotNull` overload was removed in favour of inline `ArgumentNullException.ThrowIfNull`, and the three-parameter overload was renamed to `Guard.NotNullMessage`.)
- `MultiMapBase<TKey, TValue, TCollection>` — removed the `protected ref int CountRef` property and replaced it with four dedicated protected helpers: `InterlockedIncrementCount()`, `InterlockedAddCount(int by)`, `InterlockedExchangeCount(int value)`, and `VolatileReadCount()`. Exposing a `ref` field to subclasses couples them to the base class's field layout and allows any subclass to call arbitrary `Interlocked`/`Volatile` operations on the same backing field. The new helpers encapsulate the `ref` entirely inside `MultiMapBase`, preserving the same atomic semantics while making the intent explicit at each call site. `ConcurrentMultiMap` was updated to use these helpers throughout.

**API Changes**

- `MultiMapHelper` — narrowed the `other` source parameter from `IMultiMap<TKey, TValue>` to `IReadOnlyMultiMap<TKey, TValue>` on `Union`, `Intersect`, `ExceptWith`, and `SymmetricExceptWith`, and from `IMultiMapAsync<TKey, TValue>` to `IReadOnlyMultiMapAsync<TKey, TValue>` on `UnionAsync`, `IntersectAsync`, `ExceptWithAsync`, and `SymmetricExceptWithAsync`. These methods only read from `other`, so accepting a read-only interface follows the least-privilege principle, better documents intent at the API level, and allows callers to pass read-only snapshots directly without casting.

**API Additions**

- `MultiMapLock<TKey, TValue>` — added `CancellationToken` overloads for every write method: `Add`, `AddRange(TKey, IEnumerable<TValue>)`, `AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)`, `Remove`, `RemoveRange`, `RemoveWhere`, `RemoveKey`, `Clear`, `Union`, `Intersect`, `ExceptWith`, and `SymmetricExceptWith` (12 new overloads). `ReaderWriterLockSlim.EnterWriteLock()` blocks indefinitely and has no cancellation path; the new overloads use a private `EnterWriteLockCancellable` helper that polls with `TryEnterWriteLock(20 ms)` and calls `cancellationToken.ThrowIfCancellationRequested()` between attempts. Cancellation latency is at most ~20 ms. The existing no-`CancellationToken` overloads are unchanged. Also removed a duplicate `[DebuggerDisplay]` attribute that had been left on the class declaration.

**Documentation**

- `README.md` — added `### Demo Console Output` section under `## Usage` (resolving the pre-existing broken TOC anchor `#demo-console-output`). Documents how to run `MultiMap.Demo` with `dotnet run --project MultiMap.Demo` and explains the new `--wait` flag: passing `-- --wait` keeps the console window open (blocks on `Console.ReadLine()`) until Enter is pressed, which is useful when launching from an IDE or a terminal that closes immediately on exit.
- `SortedMultiMap<TKey, TValue>` XML docs — updated class-level `<remarks>`, both value-comparer constructor `<remarks>`, and the `GetHashCode()` doc comment to reflect that the comparer limitation is now **enforced** (throws `ArgumentException`) rather than merely documented as a warning.
- Added `[DebuggerDisplay("Keys={KeyCount}, Values={Count}")]` to all public collection classes (`MultiMapBase`, `MultiMapLock`, `MultiMapList`, `MultiMapSet`, `SortedMultiMap`, `ConcurrentMultiMap`, `SimpleMultiMap`), and `[DebuggerDisplay("Keys={_dictionary.Count}, Values={_count}")]` to `MultiMapAsync` (which exposes counts only via async methods). VS now shows `Keys=n, Values=m` in the debugger instead of the generic `{Count=n}` tooltip.
- `ConcurrentSet<T>.Count` — added `<remarks>` documenting that the property delegates to `ConcurrentDictionary.Count`, which acquires all internal segment locks and is effectively O(1) but **not atomic**: the returned value may be stale by the time it is observed in concurrent scenarios. Callers should prefer `IsEmpty` when testing for emptiness and avoid building control-flow logic around the count.
- `MultiMapHelper` async extension methods (`UnionAsync`, `IntersectAsync`, `ExceptWithAsync`, `SymmetricExceptWithAsync`, `IsSubsetOfAsync`, `IsSupersetOfAsync`, `OverlapsAsync`, `SetEqualsAsync`) — expanded `<remarks>` and `<param name="cancellationToken">` XML docs across all 8 overloads. Each doc now explains: (1) the token is forwarded to **every** individual `IMultiMapAsync` call the method makes, so cancellation is observed at each await boundary; (2) for mutating overloads, already-applied changes are **not rolled back** on `OperationCanceledException`; (3) read-only overloads require no rollback; (4) `OverlapsAsync` returns early on the first shared pair found, limiting async calls before cancellation is checked; (5) `ExceptWithAsync` has a direct `ClearAsync` fast-path when both arguments are the same instance.

**Tests**

- Added `MultiMapLock_CancellationTokenTests` in `MultiMapLock_UnitTests.cs` — 29 tests covering all 12 `CancellationToken` write overloads (`Add`, `AddRange` × 2, `Remove`, `RemoveRange`, `RemoveWhere`, `RemoveKey`, `Clear`, `Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith`). Each has a happy-path test and a contention-cancel test (write lock held by a background thread, token cancelled after 80 ms) exercising the polling loop in `EnterWriteLockCancellable`.
- Added `Guard_NotNullMessageTests` (previously `Guard_ThreeParamNotNullTests`) — 2 tests covering the `Guard.NotNullMessage<T>(value, paramName, message)` overload's null and non-null paths via `AddRange` with a sequence containing a `null` element.
- Added targeted tests to `AdditionalBoundaryTests.cs` for previously uncovered branches in `ConcurrentMultiMap`, `MultiMapHelper`, `MultiMapAsync`, `MultiMapBase.ValuesEnumerator`, `MultiMapList`, `MultiMapSet`, and `SortedMultiMap`.
- Added `NonEquatableConstraintTests` in `AdditionalBoundaryTests.cs` — five tests (`MultiMapSet`, `MultiMapList`, `ConcurrentMultiMap`, `MultiMapLock`, `MultiMapAsync`) that instantiate each implementation with a `NoEquatableKey` / `NoEquatableValue` class pair that overrides `Equals`/`GetHashCode` without implementing `IEquatable<T>`. These tests verify the constraint relaxation is genuine and cover all main multimap variants.
- - `SortedMultiMap_UnitTests.cs`
  - Updated `Constructor_WithValueComparer_UsesReverseValueOrder` and `Constructor_WithKeyAndValueComparer_BothApplied` to use `ReverseIntComparer` (implements both `IComparer<int>` and `IEqualityComparer<int>`) instead of bare `Comparer<int>.Create(...)`, which now correctly throws at construction.
  - Added `Constructor_WithValueComparerThatOnlyImplementsIComparer_ThrowsArgumentException` — verifies the new guard on `SortedMultiMap(IComparer<TValue>?)`.
  - Added `Constructor_WithKeyAndValueComparerThatOnlyImplementsIComparer_ThrowsArgumentException` — verifies the new guard on `SortedMultiMap(IComparer<TKey>?, IComparer<TValue>?)`.
  - Added `Constructor_WithNullValueComparer_DoesNotThrow` — confirms `null` is still accepted (uses default comparer).
  - Added `GetHashCode_WithDualInterfaceValueComparer_EqualsContract` — end-to-end proof that `a.Equals(b) → a.GetHashCode() == b.GetHashCode()` when a dual-interface comparer is supplied.
  - Added `ReverseIntComparer` helper class (implements both `IComparer<int>` and `IEqualityComparer<int>`) shared by the updated and new tests.
- `MultiMapAsync_UnitTests.cs`
  - Replaced `Equals_WithSynchronizationContextAndDifferentInstance_ThrowsInvalidOperationException` with `Equals_WithSynchronizationContextAndDifferentInstance_DoesNotThrowAndReturnsCorrectResult` — asserts that `Equals` returns `true` (both maps empty) without throwing under a `SynchronizationContext`.
  - Replaced `Equals_Object_WithSynchronizationContext_ThrowsInvalidOperationException` with `Equals_Object_WithSynchronizationContext_DoesNotThrowAndReturnsTrue` — asserts that `Equals` returns `true` (both maps with identical content) without throwing under a `SynchronizationContext`.
  - 
- **Total: 6,924 tests** (2,308 per framework on `net10.0`, `net9.0`, `net8.0`). All pass.
- **Coverage: 98.4% line, 96.1% branch, 98% method** (net10.0 Coverlet run, 2026-08-28).

### 2.1.1

**Correctness & Thread-Safety Fixes**

- `MultiMapAsync<TKey, TValue>.EqualsAsync` — fixed deadlock risk for `MultiMapAsync`-to-`MultiMapAsync` comparisons via stable dual-semaphore ordering (`RuntimeHelpers.GetHashCode`). `Equals(object?)` now throws `InvalidOperationException` under `SynchronizationContext`; use `EqualsAsync` in async contexts.
- `MultiMapAsync<TKey, TValue>.GetValuesCountAsync` — fixed to return per-key count (it previously ignored `key` in one path).
- `MultiMapLock<TKey, TValue>.TryGet` — now returns a snapshot copy instead of exposing a live `HashSet<TValue>` reference.
- `MultiMapLock<TKey, TValue>.RemoveWhere` — now runs fully under write lock for atomic predicate evaluation/removal.
- `ConcurrentMultiMap<TKey, TValue>.RemoveWhere` — fixed concurrent mutation hazard by protecting predicate/removal phase.
- `ConcurrentMultiMap<TKey, TValue>.Clear` — fixed to execute atomically.
- `ConcurrentMultiMap<TKey, TValue>.Keys` — fixed to return a snapshot, preventing live-collection enumeration issues.
- Equality fast-exit fixes:
  - `ConcurrentMultiMap<TKey, TValue>.Equals` now includes total-count check.
  - `MultiMapLock<TKey, TValue>.Equals` and `MultiMapAsync<TKey, TValue>.Equals` now short-circuit using `_count` before deep comparison.
- `GetHashCode()` across all 7 entities — replaced collision-prone XOR aggregation with scrambled hashing (Murmur-style finalization) for better distribution.
- List-backed null guards — `MultiMapList` / `SimpleMultiMap` `AddRange` now reject null elements in enumerable input.
- Equality semantics fixes:
  - `MultiMapList.Equals(object?)` no longer depends on insertion order for value equality.
  - `SimpleMultiMap.Equals(IReadOnlySimpleMultiMap<TKey, TValue>?)` now compares total pair counts correctly (`Count` vs `other.Count`).

**Performance Improvements**

- `MultiMapAsync.DisposeAsync` — removed unnecessary async state-machine allocation by returning `ValueTask` directly.
- `MultiMapList.AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` (.NET 6+) — now uses `CollectionsMarshal.GetValueRefOrAddDefault` fast path.
- `SymmetricExceptWith` for `IMultiMap` — optimized with per-key lookup caching to reduce repeated dictionary lookups and lock churn.
- Broader optimization pass across entities: reduced allocations and faster hot paths.

**Tests**

- Added **3** new `ConcurrentMultiMap` stress tests for add/remove race safety.
- Added **2** new shared `MultiMapBaseTests` for empty/lazy `AddRange` edge behavior.
- Added **28** new `AddRange` empty-enumerable tests across map types (84 executions across 3 TFMs).
- Test validation matrix expanded to **net10.0**, **net9.0**, and **net8.0** (**2,226 tests per TFM; 6,678 total executions**).
- Added set-query coverage:
  - **67** sync tests (`MultiMapHelper_UnitTests.cs`)
  - **17** async extension tests (`MultiMapHelperExtensionAsync_UnitTests.cs`)
  - **46** `MultiMapAsync` atomic set-query tests
  - **52** `MultiMapLock` atomic set-query tests
- Added **43** boundary/exception tests (`MultiMapBoundaryConditions_UnitTests.cs`).
- Added **46** comprehensive additional edge/boundary tests (`AdditionalCoverage_UnitTests.cs`).

**Benchmarks**

- Added benchmarks for previously unmeasured operations:
  - `SimpleMultiMap_Contains`
  - `SimpleMultiMap_ContainsKey`
  - `MultiMapLock_TryGet`
  - map enumeration benchmarks (`MultiMapSet_Enumerate`, `MultiMapList_Enumerate`, `ConcurrentMultiMap_Enumerate`, `SortedMultiMap_Enumerate`)
- Refreshed benchmark results with BenchmarkDotNet v0.15.8.

**Documentation & Notes**

- Added explicit package target support for **.NET 9** alongside .NET 10/.NET 8/.NET Standard 2.0 and aligned docs/test matrix to the new target set.
- Expanded `MultiMapAsync<TKey, TValue>` XML docs with detailed readers-writer locking protocol explanation (`_writeLock`, `_readerLock`, `_activeReaders`).
- Updated `ConcurrentMultiMap<TKey, TValue>` XML docs to explicitly document non-`IDisposable` design.
- Removed duplicate `<remarks>` block in `MultiMapAsync<TKey, TValue>` docs.
- Synchronized README with current API/implementation state (interfaces, constructors, helper signatures, test/coverage data, and structure).

### 2.1.0

**Added**

- **Read-only set query operations**: Added four new set algebra query methods to `MultiMapHelper` (extension methods), `MultiMapAsync` (atomic instance methods), and `MultiMapLock` (atomic instance methods):
  - `IsSubsetOf` / `IsSubsetOfAsync` — Check if the current multimap is a subset of another (all key-value pairs exist in the other)
  - `IsSupersetOf` / `IsSupersetOfAsync` — Check if the current multimap is a superset of another (contains all pairs from the other)
  - `Overlaps` / `OverlapsAsync` — Check if the current multimap shares any key-value pairs with another
  - `SetEquals` / `SetEqualsAsync` — Check if the current multimap contains exactly the same key-value pairs as another

- Benchmarks
  - Benchmark coverage for all new set query operations across `MultiMapBenchmarks`, `MultiMapAsyncBenchmarks`, and `MultiMapLockBenchmarks` (20 new benchmarks total)
  - `SimpleMultiMap.Clear` benchmarks: **166,832 ns** for a 5,000-pair map; **4.025 ns** for an empty map
  - `SimpleMultiMap.TryGet` benchmarks: **39.30 ns** (hit) and **34.29 ns** (missing key)

- Tests
  - Comprehensive unit test coverage for all new set query operations (see **Tests** section below for per-class breakdown)
  - Added helper branch-gap tests for recently identified paths:
    - `ExceptWith_SameInstance_ClearsTarget`
    - `ExceptWithAsync_SameInstance_ClearsTarget`
    - `SetEqualsAsync_SameCountsButDifferentValues_ReturnsFalse`
  - **2,120 tests** per target framework — **4,240 total executions** on `net10.0` + `net8.0`.
  - Coverlet: **98.35% line coverage**, **93.20% branch coverage**, **96.8% method coverage**.
  - Added **67 new sync set-query tests** in `MultiMapHelper_UnitTests.cs` for `IsSubsetOf`, `IsSupersetOf`, `Overlaps`, `SetEquals` (sync `IMultiMap`, `ISimpleMultiMap`, and `IMultiMap` overloads, including null guards and edge cases)
  - Added **17 new async set-query tests** in `MultiMapHelperExtensionAsync_UnitTests.cs` for `IsSubsetOfAsync`, `IsSupersetOfAsync`, `OverlapsAsync`, `SetEqualsAsync`
  - Added **46 new tests** in `MultiMapAsync_UnitTests.cs` for atomic `IsSubsetOfAsync`, `IsSupersetOfAsync`, `OverlapsAsync`, `SetEqualsAsync` (including concurrency and cancellation tests)
  - Added **52 new tests** in `MultiMapLock_UnitTests.cs` for atomic `IsSubsetOf`, `IsSupersetOf`, `Overlaps`, `SetEquals` (including concurrency and lock-ordering tests)
  - Added **43 new boundary condition and exception handling tests** in `MultiMapBoundaryConditions_UnitTests.cs` covering: empty collections, single-item operations, AddRange boundaries, MultiMapList duplicates, Clear operations, enumeration edges, capacity/resize scenarios, exception boundaries (null keys/values), ContainsKey/Contains edges, and count boundaries
  - **Added 46 comprehensive edge-case and boundary-condition tests** in `AdditionalCoverage_UnitTests.cs` covering:
    - **MultiMapSet duplicate value handling** — verify duplicate prevention and partial range removal
    - **MultiMapList duplicate handling** — confirm duplicate storage support and ordering preservation
    - **SortedMultiMap value sorting** — validate value sorting across multiple keys and correct sort order maintenance
    - **ConcurrentMultiMap concurrent safety** — concurrent add operations without value loss and thread-safety validation
    - **MultiMapAsync async completion** — async operation completion, concurrent task safety without race conditions
    - **MultiMapLock atomic operations** — atomic set operations and proper enumeration during concurrent modifications
    - **SimpleMultiMap snapshot semantics** — get snapshot isolation and duplicate prevention behavior
    - **Complex key scenarios** — strings with spaces, special characters, and large keys
    - **Boundary conditions** — operations at zero counts, single-item boundaries, large enumerable handling
    - **Enumeration consistency** — keys/values enumeration consistency and count accuracy through sequences
    - **Count consistency** — count accuracy after multiple mixed operations (add/remove sequences)
    - **Predicate-based removal** — RemoveWhere with matching/partial/non-matching conditions

**Implementation Details**

- `MultiMapHelper` extensions provide read-only query semantics for `IMultiMap<TKey, TValue>`, `ISimpleMultiMap<TKey, TValue>`, and `IMultiMapAsync<TKey, TValue>` interfaces
- `MultiMapAsync` instance methods implement atomic snapshot-based comparisons with ordered semaphore acquisition to prevent deadlocks when comparing two `MultiMapAsync` instances
- `MultiMapLock` instance methods implement atomic read-lock-based comparisons, snapshotting the other map before acquiring locks to avoid lock-ordering issues

**Performance**
- All query methods use `HashSet<TValue>` for efficient O(1) value lookups and short-circuit on the first definitive result for optimal performance
- Comprehensive performance optimizations were done across all entities

### 2.0.1

**Breaking Changes**

- `ISimpleMultiMap.Clear(TKey key)` removed — deprecated in v1.0.12 as an `[Obsolete]` alias for `RemoveKey(TKey key)`. Update all remaining call sites to `map.RemoveKey(key)`.
- `ISimpleMultiMap.Flatten()` removed — deprecated in v1.0.12. Replace all remaining usages with direct enumeration: `foreach (var kvp in map)`, `map.ToList()`, or any LINQ expression.
- `AddRange(TKey key, IEnumerable<TValue> values)` on a new key with an empty enumerable now returns `0` instead of `void`. Callers must check the return value of `AddRange` to confirm whether any pairs were actually added.
- `AddRangeAsync(TKey key, IEnumerable<TValue> values)` on a new key with an empty enumerable now returns `0` instead of `Task`. Callers must `await` the result and check the returned count.

**Bug Fixes**

- `ConcurrentMultiMap.Remove` — eliminated a TOCTOU race condition using the `TryPruneEmptySet` helper.
- `ConcurrentMultiMap.RemoveWhere` — same TOCTOU race as `Remove`; fixed with the same `TryPruneEmptySet` helper.
- `ConcurrentMultiMap.GetOrDefault(TKey)` — now returns an empty sequence instead of a snapshot of a live-but-empty inner `ConcurrentDictionary` after concurrent removals. Behavior is now consistent with `Get` and `TryGet`.
- `ConcurrentMultiMap.AddRange(TKey, IEnumerable<TValue>)` — short-circuits when the materialized collection is empty, preventing a transient orphan key registration via a no-op `GetOrAdd`.
- `MultiMapBase.AddRange(TKey, IEnumerable<TValue>)` — eliminated an unnecessary `CreateCollection()` allocation when the value sequence is empty. The method materializes the sequence first and short-circuits before allocating a collection; an empty sequence returns `0` and does not create an orphan key entry.
- `SimpleMultiMap.Get` and `SimpleMultiMap.GetOrDefault` — no longer call `.ToArray()` on the backing `HashSet<TValue>` on every read.

**Performance**

- `ConcurrentMultiMap.Count` and `KeyCount` are now **O(1)** — backed by dedicated `_count` and `_keyCount` fields updated via `Interlocked` in every mutating path (`Add`, `AddRange`, `Remove`, `RemoveWhere`, `RemoveKey`, `Clear`). BenchmarkDotNet reports both as ZeroMeasurement (< 1 ns) on .NET 10.0.8.
- `ConcurrentMultiMap.Keys` and `Values` are now **lazy iterators** (`yield return` over the live dictionary) instead of fully materialized `List<T>` snapshots. Call `.ToList()` / `.ToArray()` explicitly when a stable snapshot is needed.
- `MultiMapSet.AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` — on .NET 6+, now uses `CollectionsMarshal.GetValueRefOrAddDefault` for a single dictionary lookup per item, matching the fast path in `MultiMapSet.Add` and `MultiMapSet.AddRange(TKey, IEnumerable<TValue>)`. The `.NET Standard 2.0` path is unchanged.

**Added**

- Additional stress/concurrency coverage in `MultiMapAsyncTests`, `ConcurrentMultiMapTests`, and `MultiMapLockTests`, including mixed-operation invariants and overlapping concurrent `AddRange` scenarios.
- New benchmark coverage for previously unmeasured operations: `SimpleMultiMap_Contains`, `SimpleMultiMap_ContainsKey`, `MultiMapLock_TryGet`, and direct map enumeration (`MultiMapSet_Enumerate`, `MultiMapList_Enumerate`, `ConcurrentMultiMap_Enumerate`, `SortedMultiMap_Enumerate`).

**Changed**

- `SortedMultiMap<TKey, TValue>` type constraints documented explicitly: `IComparable<TKey>` is the additional constraint enabling sorted key ordering (note: `IEquatable<TKey>` was a library-wide constraint at the time, removed in 3.0.0).
- `ComputeUnorderedHash` now accepts optional `IEqualityComparer<TKey>?` and `IEqualityComparer<TValue>?` parameters, routing `GetHashCode` through the caller-supplied comparer. All concrete implementations forward their stored comparers to this helper.
- `Intersect` and `SymmetricExceptWith` (sync and async) build a per-key `HashSet<TValue>` lookup to avoid O(n²) inner-loop value scans; no allocation occurs when the source already implements `ISet<TValue>`.
- Benchmark suite rerun on .NET 10.0.8 / SDK 10.0.300; README benchmark tables updated to latest measured values.

**Documentation**

- `MultiMapAsync<TKey, TValue>` — added detailed XML doc comment explaining the custom readers-writer locking protocol: `_writeLock` (exclusive per write; held by the first reader for the duration of any concurrent read group) and `_readerLock` (guards the `_activeReaders` counter only). README updated with a matching **Locking protocol** callout.
- `ConcurrentMultiMap<TKey, TValue>` XML doc updated to note that the class does not implement `IDisposable` — intentional, as it owns no disposable resources.
- `MultiMapAsync<TKey, TValue>` XML doc corrected: removed a duplicate `<remarks>` block that was attached to the primary constructor declaration.
- README synchronized with current codebase: interface hierarchy, constructor matrices, `MultiMapHelper` signatures, testing/coverage metrics, and per-class coverage breakdown.

**Tests**

- **1,721 tests** per target framework — **3,442 total executions** on `net10.0` + `net8.0`.
- Coverlet: **98.6% line coverage** (2,400/2,435), **95.4% branch coverage** (1,013/1,062), **96.6% method coverage** (255/264).
- Added **3 new stress tests** in `ConcurrentMultiMapTests`:
  - `Remove_ConcurrentWithAdd_SameKey_NeverLosesValue`
  - `Remove_ConcurrentWithAdd_SameKey_DoesNotDeleteRepopulatedKey`
  - `RemoveWhere_ConcurrentWithAdd_SameKey_DoesNotDeleteRepopulatedKey`
- Added **2 new unit tests** in `MultiMapBaseTests` (shared across `MultiMapSet`, `MultiMapList`, `SortedMultiMap`):
  - `AddRange_NewKey_EmptyLazySequence_EnumeratedExactlyOnce`
  - `AddRange_ExistingKey_EmptySequence_DoesNotAlterExistingValues`
- Added **28 new unit tests** (×2 TFMs = **56 executions**) covering `AddRange`-empty-enumerable edge cases across all map types:
  - `AddRange_NewKey_EmptyCollection_DoesNotCreateOrphanEntry`
  - `AddRange_NewKey_EmptyThenNonEmpty_CreatesKeyOnSecondCall`
  - `AddRange_NewKey_EmptyCollection_DoesNotAppearInKeys`
  - `AddRange_NewKey_EmptyCollection_ReturnsZero`
  - `AddRange_EmptyCollection_ConcurrentFromManyThreads_NeverLeavesOrphanKey` (`ConcurrentMultiMap`, stress)
  - `AddRange_EmptyCollection_ConcurrentWithRemoveKey_NoOrphanAndNoException` (`ConcurrentMultiMap`, stress)
  - `AddRange_EmptyCollection_ConcurrentWithRealAdds_NeverLeavesOrphanKey` (`MultiMapLock`, stress)
  - `AddRangeAsync_EmptyCollection_ConcurrentFromManyTasks_NeverLeavesOrphanKey` (`MultiMapAsync`, stress)

### 1.0.12

**Added**

- `MultiMapBase.ValuesCollection.cs` and `MultiMapBase.ValuesEnumerator.cs` — partial class files that host the nested `ValuesCollection` and `ValuesEnumerator` struct, extracted from `MultiMapBase.cs` for better code organization
- `MultiMapAsync.Core.cs`
- `MultiMapSet(IEqualityComparer<TKey>?, IEqualityComparer<TValue>?)` constructor overload — fills the gap between the separate key-only and value-only overloads, completing `MultiMapSet` to a full 8-overload family
- `ConcurrentMultiMap(IEqualityComparer<TKey>?)` and `ConcurrentMultiMap(IEqualityComparer<TKey>?, IEqualityComparer<TValue>?)` constructor overloads — bring `ConcurrentMultiMap` to a full 8-overload family on par with the other implementations
- `SimpleMultiMap.Count` property — returns the total number of key–value pairs across all keys (sum of all per-key value set sizes)
- `SimpleMultiMap.Equals(IReadOnlySimpleMultiMap<TKey, TValue>? other)` — typed equality against the read-only interface; compares total pair count, then per-key value-set contents
- Additional benchmarks covering `Values`/`GetValuesAsync`, `KeyCount`/`GetKeyCountAsync`, `GetValuesCount`/`GetValuesCountAsync`, set operations, `SimpleMultiMap` operations, and the new `SimpleMultiMap.Count` / `SimpleMultiMap.Equals` members in `BenchmarkSuite`
- 75 `SimpleMultiMapTests` — full coverage of all `SimpleMultiMap` public members, including `Count`, typed equality, null-key guards, and `GetOrDefault` edge cases
- 217 new unit tests across all test files to close branch/line coverage gaps: null-guard paths for `MultiMapLock`, `MultiMapBase` (shared across all 3 subclass fixtures), `MultiMapHelper` (sync and async extension methods), generic-interface equality path for `MultiMapAsync`, and `ValuesEnumerator.Reset`/`Dispose` branches

**Changed**

- `ISimpleMultiMap.Flatten()` marked `[Obsolete]` — the method is redundant because `ISimpleMultiMap<TKey, TValue>` already implements `IEnumerable<KeyValuePair<TKey, TValue>>`; enumerating the map directly with `foreach`, `ToList()`, or LINQ produces the same sequence. Existing call sites continue to compile and run (soft deprecation, compiler warning `CS0618`). The method will be removed in a future version. Internal usages in `MultiMapHelper` and `MultiMap.Demo` have been updated to enumerate directly
- `ISimpleMultiMap.Clear(TKey)` renamed to `ISimpleMultiMap.RemoveKey(TKey)` — aligns naming with `IMultiMap.RemoveKey(TKey)` for API consistency. For backward compatibility, `Clear(TKey)` is retained as an `[Obsolete]` alias that forwards to `RemoveKey(TKey)` (soft deprecation, compiler warning `CS0618`). Migrate call sites to `RemoveKey(key)` before the next major version
- `ISimpleMultiMap.Remove(TKey, TValue)` now returns `bool` (previously `void`) — consistent with `IMultiMap.Remove(TKey, TValue)`.
- `ConcurrentMultiMap` is now fully lock-free: internal storage changed from `ConcurrentDictionary<TKey, HashSet<TValue>>` with per-key `lock`/`ReaderWriterLockSlim` and an `Interlocked` counter to `ConcurrentDictionary<TKey, ConcurrentDictionary<TValue, byte>>`. All per-key operations are lock-free; `Count` is O(n) (sum of inner dictionary sizes)
- `MultiMapAsync.Equals(IReadOnlyMultiMapAsync<TKey, TValue>? other)` reworked with a deadlock-safe dual-semaphore strategy: when comparing two `MultiMapAsync` instances, both semaphores are acquired in a stable `RuntimeHelpers.GetHashCode`-ordered sequence; `Equals(object?)` additionally throws `InvalidOperationException` when called under a `SynchronizationContext` — callers in `async` contexts must use `EqualsAsync` instead
- `MultiMapList.AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` overrides the base-class implementation on .NET 6+ and uses `CollectionsMarshal.GetValueRefOrAddDefault`, eliminating per-item virtual dispatch and matching the existing `Add` / `AddRange(key, values)` fast paths
- `MultiMapBase.Values`, `MultiMapLock.Values`, and `MultiMapAsync.GetValuesAsync()` now use a custom zero-allocation struct enumerator instead of `SelectMany` LINQ iterators, eliminating per-access heap allocations on read-heavy paths
- All 7 concrete implementations (`MultiMapList`, `MultiMapSet`, `SortedMultiMap`, `ConcurrentMultiMap`, `MultiMapLock`, `MultiMapAsync`, `SimpleMultiMap`) are now declared `sealed`, enabling JIT devirtualization on hot paths such as `Add` and `Remove`
- `SymmetricExceptWith` for `IMultiMap` now caches per-key lookups in a local dictionary (matching the existing `ISimpleMultiMap` strategy), eliminating redundant dictionary lookups and, for locked implementations, redundant lock acquisitions when multiple values share the same key
- Test count increased from **1,354 tests** to **1,683 tests** × 2 target frameworks = **3,366 total test executions**
- Code coverage updated: **99.51% line coverage** (2,250/2,261 lines), **96.38% branch coverage** (906/940 branches)
- README updated with corrected API descriptions (`ConcurrentMultiMap` lock-free design and full constructor set, `MultiMapSet` full constructor set, `ISimpleMultiMap.Remove` return type, `ISimpleMultiMap.RemoveKey` rename with backward-compatible `Clear(key)` alias, `ISimpleMultiMap.Flatten` deprecation, `SimpleMultiMap.Count` and `SimpleMultiMap.Equals`, project structure including partial files, package installation version)

**Fixed**

- `SimpleMultiMap.Equals(IReadOnlySimpleMultiMap<TKey, TValue>? other)` — was incorrectly comparing `_dictionary.Count` (key count) against `other.Count` (total pair count); fixed to compare `Count` (total pairs) against `other.Count` for semantically correct equality
- `MultiMapList.Equals(object?)` used `SequenceEqual`, which is order-dependent; replaced with content-based set equality so two lists with the same values in a different insertion order compare equal
- Null-value guard added to `AddRange` on list-backed collections — prevents `null` values from silently entering a `List<TValue>` and violating the `TValue: notnull` constraint at runtime

### 1.0.11

**Added**

- `MultiMapBase<TKey, TValue, TCollection>` abstract base class — shared dictionary-backed implementation for `MultiMapSet`, `MultiMapList`, and `SortedMultiMap` with `Add`, `AddRange`, `Remove`, `RemoveKey`, `RemoveRange`, `RemoveWhere`, `Get`, `GetOrDefault`, `TryGet`, `ContainsKey`, `Contains`, `Count`, `KeyCount`, `Keys`, `Values`, `GetValuesCount`, indexer, `Clear`, `GetEnumerator`, `Equals`, and `GetHashCode`
- `IEqualityComparer<TKey>` (keyComparer) constructor overloads on `MultiMapSet` (3 new), `MultiMapList` (2 new), `SortedMultiMap` (1 new), `MultiMapLock` (3 new), and `MultiMapAsync` (3 new)
- `ArgumentNullException` guards on all public methods across 7 implementation files (76 total guards) — null keys, values, predicates, and enumerables are now rejected immediately
- `<exception cref="ArgumentNullException">` XML documentation tags on all 5 mutable interface files (27 tags total)
- `IEqualityComparer<TValue>` constructor overloads on `MultiMapSet`, `MultiMapLock`, `MultiMapAsync`, `ConcurrentMultiMap`, and `SimpleMultiMap` — enables custom value comparison (e.g., case-insensitive strings)
- Initial capacity constructor overloads on all 6 entity types (`MultiMapSet`, `MultiMapList`, `SortedMultiMap`, `ConcurrentMultiMap`, `MultiMapLock`, `MultiMapAsync`) for memory pre-allocation
- Combined capacity + comparer constructor overloads where applicable
- Dispose guards (`ObjectDisposedException`) on every public member of `MultiMapLock` and `MultiMapAsync` after disposal
- 198 `MultiMapBase` unit tests verifying the shared contract across all 3 subclass fixtures (`MultiMapSet`, `MultiMapList`, `SortedMultiMap`)
- 15 `EqualsAsync` unit tests for `MultiMapAsync`
- 16 coverage gap unit tests across 6 test files
- 35 new unit tests covering constructor overloads, comparer behavior, and case-insensitive scenarios
- 25 new dispose-guard unit tests (13 for `MultiMapLock`, 12 for `MultiMapAsync`)
- Multi-target support: the NuGet package now ships assemblies for `.NET 10`, `.NET 8`, and `.NET Standard 2.0`
- Conditional `Microsoft.Bcl.AsyncInterfaces` and `Microsoft.Bcl.HashCode` package references for `netstandard2.0`
- `#if NET6_0_OR_GREATER` guards for `CollectionsMarshal` fast-path optimizations across 5 entity files
- `#if NETSTANDARD2_0` polyfill for `Task.IsCompletedSuccessfully` in `MultiMapAsync`
- Test project now multi-targets `net10.0` and `net8.0` — validates `#if NET6_0_OR_GREATER` code paths (e.g., `CollectionsMarshal` optimizations, `IsCompletedSuccessfully` polyfill) on both target frameworks

**Changed**

- **Breaking:** `AddRange` return type changed from `void` to `int` across all implementations and interfaces — now returns the count of successfully added pairs
- **Breaking:** `AddRangeAsync` return type changed from `Task` to `Task<int>` across `IMultiMapAsync` and `MultiMapAsync`
- `MultiMapList.Get` now returns zero-copy `ReadOnlyCollection<TValue>` via `AsReadOnly()` instead of `.ToArray()` allocation
- `GetHashCode()` rewritten across all 7 implementations — replaced collision-prone XOR aggregation with MurmurHash3 finalizer scramble + unchecked addition for better hash distribution
- `MultiMapBase` code deduplication: `MultiMapSet` (−48%), `MultiMapList` (−52%), `SortedMultiMap` (−68%) code reduction
- `MultiMapHelper.Intersect`, `ExceptWith`, and `SymmetricExceptWith` (sync and async) now use batch `RemoveRange`/`AddRange` instead of individual `Remove`/`Add` calls for reduced method call overhead
- `ConcurrentMultiMap.Equals` now includes `_count` fast-exit comparison for consistency with other implementations
- `SortedMultiMap` variable names standardized: `hashset` → `sortedSet` across all methods for consistency with `SortedSet<T>` usage
- `MultiMapAsync.DisposeAsync` no longer allocates an unnecessary `async` state machine — returns `ValueTask` directly
- `BenchmarkSuite.csproj` now includes `ImplicitUsings` and `Nullable` properties for consistency with other projects
- Test count increased from 1,070 to **1,354 tests** across **2 target frameworks** (net10.0, net8.0) — **2,708 total test executions**
- Code coverage improved: **99.5% line coverage** (from 94.3%), **84.8% branch coverage** (from 82.9%), **98.2% method coverage** (from 95.3%)
- README and ReleaseNotes updated to reflect multi-targeting and dispose safety features

**Fixed**

- `ConcurrentMultiMap.Keys` now returns a `.ToArray()` snapshot instead of exposing the live `ConcurrentDictionary` key collection — prevents enumeration errors under concurrent modification
- `MultiMapLock.Equals` and `MultiMapAsync.Equals` now include a `_count` fast-exit comparison before iterating keys and values — short-circuits unequal maps early
- `ConcurrentMultiMap.Equals` could return `true` for maps with different total counts but the same key count (missing `_count` comparison)
- `GetHashCode()` used collision-prone XOR aggregation that produced identical hashes for maps with different key orderings — replaced with MurmurHash3 scramble

### 1.0.10

**Fixed**

- Broken **ReleaseNotes** and **README** references for NuGet package

### 1.0.9

**Added**

- Value-based `Equals()`/`GetHashCode()` implementations across all 7 multimap entities — objects with identical key-value content are now structurally equal
- `IComparable<TKey>` and `IComparable<TValue>` generic constraints on `SortedMultiMap<TKey, TValue>` for compile-time safety
- SimpleMultiMap benchmark suite (9 benchmarks) in `SimpleMultiMapBenchmarks.cs`
- Defensive copy (snapshot) tests for `Get`, `GetOrDefault`, and `TryGet` across `MultiMapSet`, `MultiMapList`, `SortedMultiMap`, `ConcurrentMultiMap`, and `MultiMapLock` — ensure callers receive a point-in-time snapshot, not a live reference
- Equals edge-case tests (`DifferentContent`, `DifferentKeys`, `EmptyMaps`) for `MultiMapSet`, `MultiMapList`, `SortedMultiMap`, and `ConcurrentMultiMap`
- 10 new unit tests for `SimpleMultiMap` Equals/GetHashCode behavior

**Changed**

- Test count increased from 1,023 to **1,045 tests**
- Code coverage: **94.3% line coverage**, **92.6% branch coverage**, **100% method coverage**
- `Get`, `GetOrDefault`, and `TryGet` now return defensive `.ToArray()` copies across `MultiMapSet`, `MultiMapList`, `SortedMultiMap`, and `ConcurrentMultiMap` — preventing callers from observing mutations after retrieval
- `ConcurrentMultiMap.Equals` uses deterministic dual-lock ordering via `RuntimeHelpers.GetHashCode` to prevent deadlocks when comparing two instances
- `MultiMapAsync` now uses `ConfigureAwait(false)` on all `await` calls to avoid unnecessary synchronization context captures
- `MultiMapLock.AddRange` and `MultiMapLock.RemoveRange` now execute under a single write lock for atomicity
- `ConcurrentMultiMap.Clear()` now acquires a global lock to prevent count drift during concurrent clears
- `ConcurrentMultiMap.RemoveWhere` now locks the per-key set during predicate evaluation
- `MultiMapLock.RemoveWhere` now acquires a write lock for the entire operation
- `MultiMapLock.TryGet` now returns a snapshot copy instead of a live `HashSet` reference
- Optimized `RemoveWhere` across `MultiMapSet`, `MultiMapList`, and `SortedMultiMap` to use `RemoveAll`/`RemoveWhere` instead of manual iteration
- `ConcurrentMultiMap.KeyCount` simplified to use `ConcurrentDictionary.Count` directly
- `TestDataHelper` moved from `MultiMap/Helpers/` to `MultiMap.Demo/` — no longer part of the NuGet package
- Updated all benchmark data with fresh BenchmarkDotNet v0.15.0 results

**Fixed**

- `MultiMapAsync.GetValuesCountAsync` was ignoring the `key` parameter and always returning the total count instead of the per-key count
- Thread-safety issue in `MultiMapLock.TryGet` that returned a live mutable reference to the internal `HashSet`
- Thread-safety issue in `MultiMapLock.RemoveWhere` that reads without acquiring a lock
- Thread-safety issue in `ConcurrentMultiMap.RemoveWhere` that reads without a per-key lock
- Race condition in `ConcurrentMultiMap.Clear()` under concurrent access causing count drift
- Misleading test name in `MultiMapAsync` dispose test

### 1.0.8

**Added**

- `KeyCount` property to `IReadOnlyMultiMap` and all synchronous implementations — O(1) unique key count
- `Values` property to `IReadOnlyMultiMap` and all synchronous implementations — all values across all keys
- `GetValuesCount(TKey key)` method to `IReadOnlyMultiMap` — returns 0 if key doesn't exist
- `this[TKey key]` indexer to `IReadOnlyMultiMap` — convenient dictionary-style access
- `AddRange(IEnumerable<KeyValuePair<TKey, TValue>>)` overload to `IMultiMap` — bulk insert of key-value pairs
- `RemoveRange(IEnumerable<KeyValuePair<TKey, TValue>>)` method to `IMultiMap` — bulk removal returning the count of removed pairs
- `RemoveWhere(TKey key, Predicate<TValue>)` method to `IMultiMap` — conditional removal by predicate
- `GetKeyCountAsync()` method to `IReadOnlyMultiMapAsync` — async equivalent of `KeyCount`
- `GetValuesCountAsync(TKey key)` method to `IReadOnlyMultiMapAsync` — async equivalent of `GetValuesCount`
- `GetValuesAsync()` method to `IReadOnlyMultiMapAsync` — async equivalent of `Values`
- `AddRangeAsync(IEnumerable<KeyValuePair<TKey, TValue>>)` overload to `IMultiMapAsync` — async bulk insert
- `RemoveRangeAsync(IEnumerable<KeyValuePair<TKey, TValue>>)` method to `IMultiMapAsync` — async bulk removal
- `RemoveWhereAsync(TKey key, Predicate<TValue>)` method to `IMultiMapAsync` — async conditional removal
- BenchmarkDotNet benchmarks for all new members across all 6 implementations
- "New Interface Members" and "Microbenchmarks" benchmark tables in README
- 252 new unit tests covering all new interface members across all implementations

**Changed**

- Test count increased from 771 to **1,023 tests**
- Code coverage: **94.3% line coverage**, **92.6% branch coverage**, **100% method coverage**
- Updated all benchmark data with fresh BenchmarkDotNet v0.15.0 results
- Comprehensive README rewrite: expanded interface documentation, advanced usage examples, migration guide for v1.0.8+, performance comparison tables

### 1.0.7

**Added**

- `TryGet(TKey key, out IEnumerable<TValue> values)` method to `IReadOnlyMultiMap` interface and all synchronous implementations
- `TryGetAsync(TKey key)` method to `IReadOnlyMultiMapAsync` interface returning `ValueTask<(bool found, IEnumerable<TValue> values)>`
- `GetOrDefault(TKey key)` method to `IReadOnlySimpleMultiMap` interface  
- `GetOrDefaultAsync(TKey key)` method to `IReadOnlyMultiMapAsync` interface
- 57 new unit tests for `TryGet()` and `TryGetAsync()` methods across all implementations
- 18 new unit tests for `Get()` and `GetAsync()` to verify `KeyNotFoundException` behavior
- Benchmarks for `Get()`, `GetOrDefault()`, `TryGet()`, and their async variants (`GetAsync()`, `GetOrDefaultAsync()`, `TryGetAsync()`)
- Test coverage reporting now at **98.7% line coverage** and **98.4% branch coverage**

**Changed**

- Updated `Get()` and `GetAsync()` methods to throw `KeyNotFoundException` when the key is not found (breaking change from previous behavior that returned empty)
- All implementations now support three retrieval patterns:
  - `Get(key)` / `GetAsync(key)` — throws exception if key not found
  - `GetOrDefault(key)` / `GetOrDefaultAsync(key)` — returns empty if key not found
  - `TryGet(key, out values)` / `TryGetAsync(key)` — returns bool indicating success
- Updated documentation to reflect interface hierarchy: `IMultiMap` extends `IReadOnlyMultiMap`, `IMultiMapAsync` extends `IReadOnlyMultiMapAsync`
- Test count increased from 714 to **771 tests**
- Updated README with complete interface documentation, including all retrieval method variants

**Fixed**

- Misleading test names that tested `GetOrDefaultAsync` but were named `GetAsync_NonExistentKey_ReturnsEmpty`

### 1.0.6

**Added**

- `Release Notes` section in README

### 1.0.5

**Changed**

- Refactored `ConcurrentMultiMap` internals from `ConcurrentDictionary<TValue, byte>` to `HashSet<TValue>` with per-key locking
- `ConcurrentMultiMap.Count` changed from O(k) to O(1) via `Interlocked` counter
- Added verify-after-lock pattern to prevent count drift under concurrent `RemoveKey`
- Updated all benchmark data in README

**Fixed**

- Race condition in `ConcurrentMultiMap` where `Add`/`Remove` could operate on orphaned hashsets after concurrent `RemoveKey`, causing `Count` to drift from actual data

### 1.0.4

**Changed**

- Updated NuGet package icon

### 1.0.3

**Added**

- `AddRange` benchmarks
- More async and stress tests (714 total)
- Code coverage reporting via Coverlet — 91.5% line coverage
- NuGet installation instructions in README

**Changed**

- Full README rewrite with comparison tables, usage examples, and benchmark results

### 1.0.2

**Added**

- `Keys` property on `IMultiMap` and all implementations
- `IMultiMapAsync` interface with full async/cancellation support
- `MultiMapAsync` implementation using `SemaphoreSlim`
- Async extension methods: `UnionAsync`, `IntersectAsync`, `ExceptWithAsync`, `SymmetricExceptWithAsync`
- BenchmarkDotNet benchmark suite
- Concurrent and sequential stress tests
- Atomic set operations for thread-safe and async implementations
- Demo console application

**Changed**

- `Task` → `ValueTask` for async interface methods (performance)
- Optimized `MultiMapAsync`, `MultiMapHelper`, and extension methods
- Renamed set methods for consistency

**Fixed**

- Count vulnerability in `ConcurrentMultiMap`
- Count regression in `ConcurrentMultiMap` after optimization pass

### 1.0.1

**Added**

- Initial README with overview, features, and project structure

### 1.0.0

**Added**

- `IMultiMap<TKey, TValue>` synchronous interface
- `ISimpleMultiMap<TKey, TValue>` simplified interface
- `MultiMapList` — list-based, allows duplicate values
- `MultiMapSet` — HashSet-based, unique values per key
- `SortedMultiMap` — sorted keys and values
- `ConcurrentMultiMap` — thread-safe concurrent implementation
- `MultiMapLock` — `ReaderWriterLockSlim`-based
- `SimpleMultiMap` — lightweight simplified API
- Set extension methods: `Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith` for `IMultiMap` and `ISimpleMultiMap`
- Unit tests for all implementations and extension methods
- NuGet package
