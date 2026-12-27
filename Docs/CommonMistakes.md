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

Frequent pitfalls and practical alternatives for safer MultiMap usage.

## Table of Contents

- [Common Mistakes](#common-mistakes)
  - [1. Iterating While Mutating](#1-iterating-while-mutating)
  - [2. Using SortedMultiMap with Incompatible Comparers](#2-using-sortedmultimap-with-incompatible-comparers)
  - [3. Relying on ConcurrentMultiMap Count for Control Flow](#3-relying-on-concurrentmultimap-count-for-control-flow)
  - [4. Not Disposing MultiMapLock or MultiMapAsync](#4-not-disposing-multimaplock-or-multimapasync)

## Common Mistakes

### 1. Iterating While Mutating

Wrong:

```csharp
foreach (var value in map.Get("key"))
{
    map.Add("key", 42); // may invalidate enumeration
}
```

Correct:

```csharp
var snapshot = map.Get("key").ToList();
foreach (var value in snapshot)
{
    map.Add("key", 42);
}
```

### 2. Using SortedMultiMap with Incompatible Comparers

A custom `SortedMultiMap` value comparer must implement both `IComparer<TValue>` and `IEqualityComparer<TValue>`. The ordering comparer must use the same equality semantics as the equality comparer.

Wrong:

```csharp
var orderingOnly = Comparer<int>.Create((a, b) => b.CompareTo(a));
var map = new SortedMultiMap<string, int>(null, orderingOnly);
// Throws ArgumentException because orderingOnly is not an IEqualityComparer<int>.
```

Correct:

```csharp
public sealed class DescendingIntComparer : IComparer<int>, IEqualityComparer<int>
{
    public int Compare(int x, int y) => y.CompareTo(x);
    public bool Equals(int x, int y) => x == y;
    public int GetHashCode(int obj) => obj.GetHashCode();
}

var map = new SortedMultiMap<string, int>(null, new DescendingIntComparer());
```

### 3. Treating ConcurrentMultiMap Count as an Atomic Precondition

Wrong:

```csharp
if (map.Count > 0)
{
    ProcessValue(map.Values.First()); // map may be empty by the time Values is enumerated
}
```

Correct for code that needs a stable application snapshot:

```csharp
var snapshot = map.ToArray();
if (snapshot.Length > 0)
{
    ProcessValue(snapshot[0].Value);
}
```

`ConcurrentMultiMap` does not expose an `IsEmpty` member. Concurrent enumeration and the `Count` value are weakly consistent; a snapshot may also become stale as soon as other threads mutate the map. Use external coordination when the application requires an atomic check-and-process operation.

### 4. Not Disposing MultiMapLock or MultiMapAsync

Wrong:

```csharp
var map = new MultiMapAsync<string, int>();
await map.AddAsync("key", 42);
```

Correct:

```csharp
await using var map = new MultiMapAsync<string, int>();
await map.AddAsync("key", 42);
```
