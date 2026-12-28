# Open API Extension Roadmap

## Scope

This document proposes additive extensions to the public surface of `IReadOnlyMultiMap<TKey, TValue>`, `IMultiMap<TKey, TValue>`, `IReadOnlyMultiMapAsync<TKey, TValue>`, and `IMultiMapAsync<TKey, TValue>`. It does not propose removing or renaming current 4.0 APIs.

## Current API shape

- Four public interfaces cover synchronous/asynchronous and read-only/mutable scenarios.
- Six concrete implementations provide list, set, sorted, concurrent, lock, and async storage strategies.
- Mutations include `Add`, `AddRange`, `GetOrAdd`, `Remove`, `RemoveKey`, `RemoveRange`, `RemoveWhere`, `Clear`, and `CopyTo`.
- Reads include key/value lookup, contains checks, counts, keys, values, enumeration, span copy for synchronous read-only maps, and async equivalents.
- Set algebra is available as `MultiMapHelper` extension methods and, in some concrete types, direct methods. Async set operations are implemented as extensions and on `MultiMapAsync` itself.
- Cancellation overloads exist on `MultiMapLock` and `MultiMapAsync`, but cancellation is not consistently exposed throughout the four public interfaces.

## Highest-value additions

| No. | Priority | Proposal | Type | Why | Compatibility | Status |
|---|---|---|---|---|---|---|
| 1 | P1 | Add synchronous and async set-algebra APIs to the read-only/mutable interfaces | Interface/default members or extensions | `Union`, `Intersect`, `ExceptWith`, `SymmetricExceptWith`, `IsSubsetOf`, `IsSupersetOf`, `Overlaps`, and `SetEquals` are currently split across extensions and concrete classes | Prefer extensions first; interface additions can break implementations unless default interface implementations are supplied | DONE |
| 2 | P1 | Add bulk lookup APIs | `TryGetRange`, `GetValues(keys)`, `ContainsAll`, `ContainsAny` | Reduces repeated per-key calls and avoids ambiguous one-by-one exception handling | Additive interface or extension methods | PENDING |
| 3 | P1 | Add snapshot and clone APIs | `ToMultiMap`, `Copy`, `Clone`, `ToReadOnly` | Callers need stable cross-thread snapshots for diagnostics and set operations; async maps already expose enumeration snapshots internally | Additive extension methods on read-only interfaces | PENDING |
| 4 | P1 | Add async factory overloads | `GetOrAddAsync(key, Func<TKey, CancellationToken, ValueTask<TValue>>)` | `Lazy<TValue>` does not support cancellation, async construction, or key-dependent factories | Add overloads; do not replace `Lazy<TValue>` | PENDING |
| 5 | P1 | Add batch mutation result types | `AddRange`/`RemoveRange` detailed outcome or dictionary summary | Counts are useful but do not identify rejected, duplicate, or removed pairs | Add overloads rather than changing existing count-returning methods | PENDING |
| 6 | P1 | Add `TryAdd`, `TryRemove`, and key-only removal overload consistency | `TryGetOrAdd`, `TryRemove`, `RemoveKey` result API | `Add` already conveys success but no operation has a documented try-family naming pattern across all variants | Additive methods or extensions; avoid renaming current APIs | PENDING |
| 7 | P1 | Add range/filter enumeration APIs | `Enumerate`, `GetKeys`, predicates | Large maps need projected and filtered enumeration instead of materializing `IEnumerable<TValue>` or `Values` snapshots | Add extensions first; benchmark allocations | PENDING |
| 8 | P2 | Add key/value collection projection APIs | `SelectKeys`, `SelectValues`, `Flatten` | LINQ already supports these use cases, but dedicated APIs can document snapshot and duplicate semantics | Extensions or LINQ-only examples, not core interface additions | PENDING |
| 9 | P2 | Add LINQ-to-MultiMap factory and conversion extensions | `ToMultiMap`, `ToMultiMapSet`, `ToMultiMapList`, `ToSortedMultiMap` | Improves ingestion for `IEnumerable<KVP>`, grouped sequences, and `IGrouping<TKey,TValue>` | Additive static extension methods | PENDING |
| 10 | P2 | Add read-only wrapper / view types | `ReadOnlyMultiMap<TKey,TValue>` | Prevents accidental mutation behind an `IReadOnlyMultiMap` reference | Add separate wrapper only after snapshot/live-view semantics are defined | PENDING |
| 11 | P2 | Expose comparer metadata | `KeyComparer`, `ValueComparer`, ordering/comparison contracts | Consumers cannot reliably infer how equality or sorting is defined | Add properties to concrete public types or a small optional interface | PENDING |
| 12 | P2 | Add capacity/reservation APIs | `EnsureCapacity`, `TrimExcess` | Useful for list/set/dictionary-backed maps in controlled ingestion scenarios | Concrete implementations first, then a capability interface | PENDING |
| 13 | P2 | Add atomic update APIs | `Update`, `AddOrUpdate`, `TryUpdate` | Current `GetOrAdd` is add-oriented; concurrent updates need pair/key-value replacement semantics | Prototype for `ConcurrentMultiMap` and `MultiMapLock`; define async semantics carefully | PENDING |
| 14 | P2 | Add partitioned/batched async APIs | `IAsyncEnumerable` consumption overloads for `AddRangeAsync`/`RemoveRangeAsync` | Async ingestion currently requires materializing or repeated per-item calls | Add overloads accepting `IAsyncEnumerable<KVP>` and value sequences | PENDING |
| 15 | P2 | Add progress/result metadata for bulk operations | Added, skipped, removed, failed counts | `int` counts conceal duplicate and missing-key behavior | Introduce immutable result records only in new overloads | PENDING |
| 16 | P3 | Add dependency-free JSON/serialization adapters | `ToJson`/`ReadJson` | Potential for practical interoperability but not core collection behavior | Do not add runtime JSON dependencies; prefer separate package or System.Text.Json helpers |
| 17 | P3 | Add OpenTelemetry instrumentation configuration | Structured tags and configurable listeners | Activity and EventSource support is already partially implemented; public behavior and versions need consolidation | Stabilize diagnostics first, then introduce configuration/options |

## Recommended API contracts

### 1. Set-algebra contract

Use read-only operands for query and mutation operations whenever possible:

```text
IReadOnlyMultiMap<TKey,TValue> + IReadOnlyMultiMap<TKey,TValue>
```

For mutating set operations:

```text
IMultiMap<TKey,TValue>    target
IReadOnlyMultiMap<TKey,TValue> other
```

For async set operations:

```text
IReadOnlyMultiMapAsync<TKey,TValue> source/operand
IMultiMapAsync<TKey,TValue> target
```

Define cancellation and atomicity explicitly:

- `Union` and `UnionAsync`: no rollback claim unless atomicity is implemented by the concrete target.
- `Intersect`, `ExceptWith`, and `SymmetricExceptWith`: define snapshot or point-in-time behavior.
- Query operations: document that concurrent implementations may observe a mix of states unless they snapshot under one lock.
- Async operations: always accept `CancellationToken` and document whether cancellation leaves partial changes.

### 2. Snapshot contract

Add separate snapshot-copy semantics rather than changing existing `Get` behavior:

- `Get`/`GetAsync`: preserve existing interface contract.
- `Snapshot`/`SnapshotAsync`: return detached values and keys.
- `Clone`/`CloneAsync`: allocate an independent map of the same implementation or a documented default implementation.
- Enumeration: state whether enumeration is live or snapshot-based. Async enumeration is snapshot-based today; synchronous implementations vary and should not imply stronger guarantees than documented.

### 3. Bulk lookup contract

A bulk lookup API should return a per-key outcome, not a single `IEnumerable` ambiguity:

```text
TryGetRange(IEnumerable<TKey> keys, out IReadOnlyDictionary<TKey, IReadOnlyList<TValue>> found)
```

The exact return shape should not expose mutable backing sets. Prefer immutable snapshot collections in the public contract.

### 4. Async factory contract

Add overloads based on `Func<TValue>`-style intent while supporting cancellation:

```text
GetOrAddAsync(TKey key, Func<CancellationToken, ValueTask<TValue>> valueFactory, CancellationToken cancellationToken)
GetOrAddAsync(TKey key, Func<TKey, CancellationToken, ValueTask<TValue>> valueFactory, CancellationToken cancellationToken)
```

State whether the factory may execute concurrently and whether exactly one successful invocation is guaranteed. For `ConcurrentMultiMap`-style implementations, a factory is not currently an interface-native operation and can remain outside the core interface unless its semantics are well-defined.

### 5. Atomic update contract

Do not add `AddOrUpdate` to `IMultiMap` merely to mirror `ConcurrentDictionary`. A multimap update should specify:

- whether the key is removed when no values remain;
- whether values are replaced or removed one-at-a-time;
- whether the update predicate sees a snapshot or live collection;
- which comparer and duplicate policy apply;
- whether cancellation or partial updates are allowed.

## Good non-breaking extensions

These are low-risk candidates and do not require interface widening:

1. `ToMultiMap<TKey,TValue>(IEnumerable<KeyValuePair<TKey,TValue>>, ...)`
2. `ToMultiMap<TKey,TValue>(IEnumerable<IGrouping<TKey,TValue>>, ...)`
3. `ToMultiMapList`, `ToMultiMapSet`, and `ToSortedMultiMap` overloads
4. `AsReadOnly` or `ToReadOnly` projection helpers
5. `GetDistinctValues`, `GetKeysContaining`, and `GetValuesCount` convenience queries
6. `Where`, `Select` LINQ helpers with explicit snapshot rules
7. Bulk dictionary conversion helpers
8. Async `IAsyncEnumerable<KeyValuePair<TKey,TValue>>` ingestion overloads

## API additions that should wait

Do not add these until a compatibility and semantics review is complete:

- A generic interface for `Comparer`/`EqualityComparer` metadata.
- Capacity APIs across implementations with different storage models.
- A serializable/wire-format contract.
- Automatic change tracking or observable collection events.
- A `ReadOnlySpan` async retrieval API if it cannot return a stable snapshot.
- Interface-level set mutation with no default implementation for third-party implementations.

## Interface implementation compatibility

Adding abstract members to existing interfaces is source/binary incompatible for external implementers. On the supported .NET runtimes, carefully designed default interface implementations can preserve compatibility by supplying behavior through existing members, but they still require runtime and implementation testing. Prefer:

1. extension methods that work through existing read-only/mutable interfaces;
2. default interface implementations only when behavior can be expressed entirely through existing members and compatibility is validated for all target frameworks;
3. a new capability interface for optional advanced behavior;
4. a major or minor release with an explicit public API baseline for true required abstract members.

## Implementation sequence

### Phase 1: low-risk extensions

- Add `ToMultiMap` and `ToMultiMapSet` conversion helpers.
- Add read-only snapshot/clone helpers.
- Add bulk lookup and key/value projection extensions.
- Add async `IAsyncEnumerable` batch overloads.

### Phase 2: contract-strengthening

- Unify set-operation operand types around read-only interfaces.
- Document atomicity and snapshot guarantees for sync and async set operations.
- Add async factory overloads.
- Add public API baseline validation to CI.

### Phase 3: advanced capabilities

- Optional comparer metadata interface.
- Atomic update APIs.
- Capacity management interface.
- Diagnostics/version stabilization and optional observability configuration.

## Acceptance criteria for a new API

A public API proposal should include:

- an XML contract for null, duplicate, ordering, snapshot, and cancellation behavior;
- sync/async parity when mutation or lookup behavior is comparable;
- tests for missing keys, empty maps, custom comparers, duplicates, and cancellation;
- implementation tests for all applicable concrete types;
- a benchmark only when allocation or hot-path behavior is expected to change;
- a PublicApi baseline update and a migration note for breaking additions.
