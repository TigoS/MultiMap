using System.Collections.Concurrent;
using MultiMap.Entities;
using MultiMap.Interfaces;

namespace MultiMap.Tests;

[TestFixture]
public class MultiMapLockTests
{
    private MultiMapLock<string, int> _map;

    [SetUp]
    public void SetUp()
    {
        _map = new MultiMapLock<string, int>();
    }

    [TearDown]
    public void TearDown()
    {
        _map.Dispose();
    }

    [Test]
    public void Add_SingleKeyValue_CanBeRetrieved()
    {
        _map.Add("a", 1);

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    public void Add_NewValue_ReturnsTrue()
    {
        Assert.That(_map.Add("a", 1), Is.True);
    }

    [Test]
    public void Add_DuplicateValue_ReturnsFalse()
    {
        _map.Add("a", 1);

        Assert.That(_map.Add("a", 1), Is.False);
    }

    [Test]
    public void Add_DuplicateValue_DoesNotStoreSecondCopy()
    {
        _map.Add("a", 1);
        _map.Add("a", 1);

        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Add_MultipleValuesForSameKey_ReturnsAllValues()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void Add_DifferentKeys_StoresIndependently()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
        Assert.That(_map.GetOrDefault("b"), Is.EquivalentTo(new[] { 2 }));
    }

    [Test]
    public void AddRange_NewKey_StoresAllValues()
    {
        _map.AddRange("a", new[] { 1, 2, 3 });

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void AddRange_ExistingKey_AppendsValues()
    {
        _map.Add("a", 1);
        _map.AddRange("a", new[] { 2, 3 });

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void AddRange_EmptyCollection_DoesNotChangeState()
    {
        _map.Add("a", 1);
        _map.AddRange("a", Enumerable.Empty<int>());

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void AddRange_NewKey_EmptyCollection_DoesNotCreateOrphanEntry()
    {
        _map.AddRange("ghost", Enumerable.Empty<int>());

        Assert.That(_map.ContainsKey("ghost"), Is.False);
        Assert.That(_map.KeyCount, Is.EqualTo(0));
        Assert.That(_map.Count, Is.EqualTo(0));
    }

    [Test]
    public void AddRange_NewKey_EmptyThenNonEmpty_CreatesKeyOnSecondCall()
    {
        _map.AddRange("a", Enumerable.Empty<int>());
        _map.AddRange("a", new[] { 1, 2 });

        Assert.That(_map.ContainsKey("a"), Is.True);
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2 }));
        Assert.That(_map.KeyCount, Is.EqualTo(1));
    }

    [Test]
    public void AddRange_NewKey_EmptyCollection_DoesNotAppearInKeys()
    {
        _map.Add("real", 1);
        _map.AddRange("ghost", Enumerable.Empty<int>());

        Assert.That(_map.Keys, Does.Not.Contain("ghost"));
        Assert.That(_map.KeyCount, Is.EqualTo(1));
    }

    [Test]
    public void AddRange_NewKey_EmptyCollection_ReturnsZero()
    {
        int added = _map.AddRange("ghost", Enumerable.Empty<int>());

        Assert.That(added, Is.EqualTo(0));
    }

    [Test]
    [Category("Stress")]
    public void AddRange_EmptyCollection_ConcurrentWithRealAdds_NeverLeavesOrphanKey()
    {
        const int iterations = 2000;

        for (int i = 0; i < iterations; i++)
        {
            using var barrier = new Barrier(2);

            var t1 = Task.Run(() =>
            {
                barrier.SignalAndWait();
                _map.AddRange("ghost", Enumerable.Empty<int>());
            });

            var t2 = Task.Run(() =>
            {
                barrier.SignalAndWait();
                _map.Add("real", i);
            });

            Task.WaitAll(t1, t2);

            Assert.That(_map.ContainsKey("ghost"), Is.False);
            Assert.That(_map.KeyCount, Is.EqualTo(1));

            _map.RemoveKey("real");
        }
    }

    [Test]
    public void AddRange_DuplicateValues_IgnoresDuplicates()
    {
        _map.AddRange("a", new[] { 1, 1, 1 });

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void AddRange_UpdatesCount()
    {
        _map.AddRange("a", new[] { 1, 2 });
        _map.AddRange("b", new[] { 3 });

        Assert.That(_map.Count, Is.EqualTo(3));
    }

    [Test]
    public void Get_ExistingKey_ReturnsValues()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        Assert.That(_map.Get("a"), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public void Get_NonExistentKey_ThrowsKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() => _map.Get("missing"));
    }

    [Test]
    public void Get_NonExistentKey_ExceptionContainsKeyName()
    {
        var ex = Assert.Throws<KeyNotFoundException>(() => _map.Get("missing"));

        Assert.That(ex!.Message, Does.Contain("missing"));
    }

    [Test]
    public void GetOrDefault_NonExistentKey_ReturnsEmpty()
    {
        Assert.That(_map.GetOrDefault("missing"), Is.Empty);
    }

    [Test]
    public void GetOrDefault_ReturnsSnapshot_NotLiveCollection()
    {
        _map.Add("a", 1);

        var snapshot = _map.GetOrDefault("a");
        _map.Add("a", 2);

        Assert.That(snapshot, Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    public void TryGet_ExistingKey_ReturnsTrueWithValues()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        bool found = _map.TryGet("a", out var values);

        Assert.That(found, Is.True);
        Assert.That(values, Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public void TryGetSpan_ExistingKey_CopiesValuesAndReturnsCount()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        Span<int> buffer = stackalloc int[3];

        bool found = _map.TryGetSpan("a", buffer, out int count);

        Assert.That(found, Is.True);
        Assert.That(count, Is.EqualTo(2));
        Assert.That(buffer[..count].ToArray(), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public void TryGetSpan_NonExistentKey_ReturnsFalseAndZeroCount()
    {
        Span<int> buffer = stackalloc int[2];

        bool found = _map.TryGetSpan("missing", buffer, out int count);

        Assert.That(found, Is.False);
        Assert.That(count, Is.Zero);
    }

    [Test]
    public void TryGet_NonExistentKey_ReturnsFalseWithEmpty()
    {
        bool found = _map.TryGet("missing", out var values);

        Assert.That(found, Is.False);
        Assert.That(values, Is.Empty);
    }

    [Test]
    public void TryGet_AfterRemovingLastValue_ReturnsFalseWithEmpty()
    {
        _map.Add("a", 1);
        _map.Remove("a", 1);

        bool found = _map.TryGet("a", out var values);

        Assert.That(found, Is.False);
        Assert.That(values, Is.Empty);
    }

    [Test]
    public void TryGet_AfterRemoveKey_ReturnsFalseWithEmpty()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.RemoveKey("a");

        bool found = _map.TryGet("a", out var values);

        Assert.That(found, Is.False);
        Assert.That(values, Is.Empty);
    }

    [Test]
    public void TryGet_AfterClear_ReturnsFalseWithEmpty()
    {
        _map.Add("a", 1);
        _map.Clear();

        bool found = _map.TryGet("a", out var values);

        Assert.That(found, Is.False);
        Assert.That(values, Is.Empty);
    }

    [Test]
    public void TryGet_MultipleValuesForSameKey_ReturnsAllValues()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        bool found = _map.TryGet("a", out var values);

        Assert.That(found, Is.True);
        Assert.That(values, Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void GetOrAdd_MissingKey_AddsDefaultValue()
    {
        var values = _map.GetOrAdd("a", 7);

        Assert.That(values, Is.EquivalentTo(new[] { 7 }));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 7 }));
    }

    [Test]
    public void GetOrAddLazy_ExistingKey_DoesNotInvokeFactory()
    {
        _map.Add("a", 1);

        int factoryCalls = 0;
        var lazy = new Lazy<int>(() =>
        {
            factoryCalls++;
            return 10;
        });

        var values = _map.GetOrAdd("a", lazy);

        Assert.That(factoryCalls, Is.EqualTo(0));
        Assert.That(values, Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    public void CopyTo_CopiesSnapshotAtRequestedIndex()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        var snapshot = _map.ToArray();
        var destination = new KeyValuePair<string, int>[snapshot.Length + 1];

        _map.CopyTo(destination, 1);

        Assert.That(destination.Skip(1).Take(snapshot.Length), Is.EquivalentTo(snapshot));
    }

    [Test]
    public void Remove_ExistingValue_ReturnsTrue()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        Assert.That(_map.Remove("a", 1), Is.True);
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 2 }));
    }

    [Test]
    public void Remove_LastValueForKey_RemovesKey()
    {
        _map.Add("a", 1);

        _map.Remove("a", 1);

        Assert.That(_map.ContainsKey("a"), Is.False);
    }

    [Test]
    public void Remove_NonExistentValue_ReturnsFalse()
    {
        _map.Add("a", 1);

        Assert.That(_map.Remove("a", 99), Is.False);
    }

    [Test]
    public void Remove_NonExistentKey_ReturnsFalse()
    {
        Assert.That(_map.Remove("missing", 1), Is.False);
    }

    [Test]
    public void RemoveKey_ExistingKey_ReturnsTrueAndRemovesAll()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        Assert.That(_map.RemoveKey("a"), Is.True);
        Assert.That(_map.ContainsKey("a"), Is.False);
    }

    [Test]
    public void RemoveKey_NonExistentKey_ReturnsFalse()
    {
        Assert.That(_map.RemoveKey("missing"), Is.False);
    }

    [Test]
    public void ContainsKey_ExistingKey_ReturnsTrue()
    {
        _map.Add("a", 1);

        Assert.That(_map.ContainsKey("a"), Is.True);
    }

    [Test]
    public void ContainsKey_NonExistentKey_ReturnsFalse()
    {
        Assert.That(_map.ContainsKey("missing"), Is.False);
    }

    [Test]
    public void Contains_ExistingKeyAndValue_ReturnsTrue()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        Assert.That(_map.Contains("a", 1), Is.True);
        Assert.That(_map.Contains("a", 2), Is.True);
    }

    [Test]
    public void Contains_ExistingKeyWrongValue_ReturnsFalse()
    {
        _map.Add("a", 1);

        Assert.That(_map.Contains("a", 99), Is.False);
    }

    [Test]
    public void Contains_NonExistentKey_ReturnsFalse()
    {
        Assert.That(_map.Contains("missing", 1), Is.False);
    }

    [Test]
    public void Contains_AfterRemovingValue_ReturnsFalse()
    {
        _map.Add("a", 1);
        _map.Remove("a", 1);

        Assert.That(_map.Contains("a", 1), Is.False);
    }

    [Test]
    public void Count_EmptyMap_ReturnsZero()
    {
        Assert.That(_map.Count, Is.Zero);
    }

    [Test]
    public void Count_ReflectsTotalKeyValuePairs()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 3);

        Assert.That(_map.Count, Is.EqualTo(3));
    }

    [Test]
    public void Count_DecreasesAfterRemove()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Remove("a", 1);

        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Count_DecreasesAfterRemoveKey()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 3);

        _map.RemoveKey("a");

        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Count_UnchangedAfterFailedRemove_NonExistentValue()
    {
        _map.Add("a", 1);

        _map.Remove("a", 99);

        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Count_UnchangedAfterFailedRemove_NonExistentKey()
    {
        _map.Add("a", 1);

        _map.Remove("missing", 1);

        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Count_UnchangedAfterFailedRemoveKey()
    {
        _map.Add("a", 1);

        _map.RemoveKey("missing");

        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void AddRange_WithPartialDuplicates_CountsOnlyNewValues()
    {
        _map.Add("a", 1);
        _map.AddRange("a", new[] { 1, 2, 3 });

        Assert.That(_map.Count, Is.EqualTo(3));
    }

    [Test]
    public void GetEnumerator_EnumeratesAllKeyValuePairs()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 3);

        var pairs = _map.ToList();

        Assert.That(pairs, Has.Count.EqualTo(3));
        Assert.That(pairs, Does.Contain(new KeyValuePair<string, int>("a", 1)));
        Assert.That(pairs, Does.Contain(new KeyValuePair<string, int>("a", 2)));
        Assert.That(pairs, Does.Contain(new KeyValuePair<string, int>("b", 3)));
    }

    [Test]
    public void GetEnumerator_EmptyMap_YieldsNothing()
    {
        Assert.That(_map.ToList(), Is.Empty);
    }

    [Test]
    public void GetEnumerator_SingleKey_ReturnsAllValuesForKey()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        var pairs = _map.ToList();

        Assert.That(pairs, Has.Count.EqualTo(2));
        Assert.That(pairs, Has.All.Matches<KeyValuePair<string, int>>(kvp => kvp.Key == "a"));
    }

    [Test]
    public void GetEnumerator_AfterRemoval_ReflectsCurrentState()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Remove("a", 1);

        var pairs = _map.ToList();

        Assert.That(pairs, Has.Count.EqualTo(1));
        Assert.That(pairs, Does.Contain(new KeyValuePair<string, int>("a", 2)));
    }

    [Test]
    public void GetEnumerator_NonGeneric_EnumeratesAllPairs()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        var enumerable = (System.Collections.IEnumerable)_map;
        var items = new List<KeyValuePair<string, int>>();
        foreach (KeyValuePair<string, int> kvp in enumerable)
            items.Add(kvp);

        Assert.That(items, Has.Count.EqualTo(2));
        Assert.That(items, Does.Contain(new KeyValuePair<string, int>("a", 1)));
        Assert.That(items, Does.Contain(new KeyValuePair<string, int>("b", 2)));
    }

    [Test]
    public void GetEnumerator_ForEach_IteratesAllPairs()
    {
        _map.Add("x", 10);
        _map.Add("y", 20);

        var items = new List<KeyValuePair<string, int>>();
        foreach (var kvp in _map)
            items.Add(kvp);

        Assert.That(items, Has.Count.EqualTo(2));
        Assert.That(items, Does.Contain(new KeyValuePair<string, int>("x", 10)));
        Assert.That(items, Does.Contain(new KeyValuePair<string, int>("y", 20)));
    }

    [Test]
    public void GetEnumerator_ReturnsSnapshot_NotAffectedByModification()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        var enumerator = _map.GetEnumerator();
        _map.Add("a", 3);

        var items = new List<KeyValuePair<string, int>>();
        while (enumerator.MoveNext())
            items.Add(enumerator.Current);

        Assert.That(items, Has.Count.EqualTo(2));
    }

    [Test]
    public void Dispose_CanBeCalledMultipleTimes()
    {
        _map.Dispose();
        Assert.DoesNotThrow(() => _map.Dispose());
    }

    [Test]
    [Category("Stress")]
    public void Add_ConcurrentAdds_AllUniqueValuesStored()
    {
        const int count = 1000;

        Parallel.For(0, count, i =>
        {
            _map.Add("a", i);
        });

        Assert.That(_map.Count, Is.EqualTo(count));
    }

    [Test]
    [Category("Stress")]
    public void Add_ConcurrentDuplicates_OnlyOneStored()
    {
        const int threads = 100;

        Parallel.For(0, threads, _ =>
        {
            _map.Add("a", 42);
        });

        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    [Category("Stress")]
    public void Remove_ConcurrentRemoves_AllRemoved()
    {
        const int count = 1000;

        for (int i = 0; i < count; i++)
            _map.Add("a", i);

        Parallel.For(0, count, i =>
        {
            _map.Remove("a", i);
        });

        Assert.That(_map.Count, Is.Zero);
    }

    [Test]
    [Category("Stress")]
    public void Add_ConcurrentAddsToDifferentKeys_AllStored()
    {
        const int count = 1000;

        Parallel.For(0, count, i =>
        {
            _map.Add($"key{i}", i);
        });

        Assert.That(_map.Count, Is.EqualTo(count));
    }

    [Test]
    [Category("Stress")]
    public void ConcurrentReadsAndWrites_DoNotThrow()
    {
        const int count = 1000;

        Assert.DoesNotThrow(() =>
        {
            Parallel.For(0, count, i =>
            {
                if (i % 3 == 0)
                    _map.Add("a", i);
                else if (i % 3 == 1)
                    _map.GetOrDefault("a");
                else
                    _map.Contains("a", i);
            });
        });
    }

    [Test]
    [Category("Stress")]
    public void AddRange_ConcurrentOverlappingRanges_KeepsUniqueValuesPerKey()
    {
        const int workers = 400;

        Parallel.For(0, workers, i => _map.AddRange("overlap", new[] { i, i + 1 }));

        Assert.That(_map.GetValuesCount("overlap"), Is.EqualTo(workers + 1));
    }

    [Test]
    [Category("Stress")]
    public void MixedConcurrentOperations_CountMatchesPerKeyAggregation()
    {
        const int count = 1500;

        Parallel.For(0, count, i =>
        {
            string key = $"k{i % 12}";

            _map.Add(key, i);

            if (i % 4 == 0)
                _map.Remove(key, i);

            if (i % 6 == 0)
                _map.RemoveWhere(key, v => v % 13 == 0);

            if (i % 8 == 0)
                _map.GetOrDefault(key);
        });

        int aggregated = 0;
        foreach (var key in _map.Keys)
            aggregated += _map.GetValuesCount(key);

        Assert.That(_map.Count, Is.EqualTo(aggregated));
    }

    [Test]
    public void Keys_EmptyMap_ReturnsEmpty()
    {
        Assert.That(_map.Keys, Is.Empty);
    }

    [Test]
    public void Keys_MultipleKeys_ReturnsAllKeys()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);
        _map.Add("c", 3);

        Assert.That(_map.Keys, Is.EquivalentTo(new[] { "a", "b", "c" }));
    }

    [Test]
    public void Keys_MultipleValuesPerKey_ReturnsDistinctKeys()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 3);

        Assert.That(_map.Keys, Is.EquivalentTo(new[] { "a", "b" }));
    }

    [Test]
    public void Keys_AfterRemovingLastValueForKey_DoesNotContainKey()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);
        _map.Remove("a", 1);

        Assert.That(_map.Keys, Is.EquivalentTo(new[] { "b" }));
    }

    [Test]
    public void Keys_AfterRemoveKey_DoesNotContainKey()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);
        _map.RemoveKey("a");

        Assert.That(_map.Keys, Is.EquivalentTo(new[] { "b" }));
    }

    [Test]
    public void Keys_AfterClear_ReturnsEmpty()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);
        _map.Clear();

        Assert.That(_map.Keys, Is.Empty);
    }

    [Test]
    public void Keys_ReturnsSnapshot_NotLiveCollection()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        var keys = _map.Keys;
        _map.Add("c", 3);

        Assert.That(keys, Is.EquivalentTo(new[] { "a", "b" }));
    }

    [Test]
    public void Equals_SameInstance_ReturnsTrue()
    {
        Assert.That(_map.Equals(_map), Is.True);
    }

    [Test]
    public void Equals_DifferentInstanceSameContent_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 1);

        Assert.That(_map.Equals(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void Equals_Null_ReturnsFalse()
    {
        Assert.That(_map.Equals(null), Is.False);
    }

    [Test]
    public void Equals_DifferentType_ReturnsFalse()
    {
        Assert.That(_map.Equals("not a map"), Is.False);
    }

    [Test]
    public void GetHashCode_SameInstance_ReturnsSameValue()
    {
        _map.Add("a", 1);

        int hash1 = _map.GetHashCode();
        int hash2 = _map.GetHashCode();

        Assert.That(hash1, Is.EqualTo(hash2));
    }

    [Test]
    public void GetHashCode_DifferentInstancesSameContent_ReturnsSameValue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 1);

        Assert.That(_map.GetHashCode(), Is.EqualTo(other.GetHashCode()));

        other.Dispose();
    }

    // ── IsSubsetOf Instance Method ────────────────────────────

    [Test]
    public void IsSubsetOf_EmptyIsSubsetOfEmpty_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();

        Assert.That(_map.IsSubsetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSubsetOf_EmptyIsSubsetOfNonEmpty_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        other.Add("a", 1);

        Assert.That(_map.IsSubsetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSubsetOf_NonEmptyIsNotSubsetOfEmpty_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);

        Assert.That(_map.IsSubsetOf(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void IsSubsetOf_IdenticalSets_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("b", 2);
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.IsSubsetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSubsetOf_ProperSubset_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.IsSubsetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSubsetOf_DisjointSets_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.IsSubsetOf(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void IsSubsetOf_WithSameInstance_ReturnsTrue()
    {
        _map.Add("a", 1);

        Assert.That(_map.IsSubsetOf(_map), Is.True);
    }

    [Test]
    public void IsSubsetOf_NullOther_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _map.IsSubsetOf(null!));
    }

    [Test]
    public void IsSubsetOf_DisposedThis_ThrowsObjectDisposedException()
    {
        var other = new MultiMapLock<string, int>();
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.IsSubsetOf(other));

        other.Dispose();
    }

    // ── IsSupersetOf Instance Method ──────────────────────────

    [Test]
    public void IsSupersetOf_EmptyIsSupersetOfEmpty_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();

        Assert.That(_map.IsSupersetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSupersetOf_NonEmptyIsSupersetOfEmpty_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);

        Assert.That(_map.IsSupersetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSupersetOf_EmptyIsNotSupersetOfNonEmpty_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        other.Add("a", 1);

        Assert.That(_map.IsSupersetOf(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void IsSupersetOf_IdenticalSets_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("b", 2);
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.IsSupersetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSupersetOf_ProperSuperset_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("b", 2);
        other.Add("a", 1);

        Assert.That(_map.IsSupersetOf(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void IsSupersetOf_DisjointSets_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.IsSupersetOf(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void IsSupersetOf_WithSameInstance_ReturnsTrue()
    {
        _map.Add("a", 1);

        Assert.That(_map.IsSupersetOf(_map), Is.True);
    }

    [Test]
    public void IsSupersetOf_NullOther_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _map.IsSupersetOf(null!));
    }

    // ── Overlaps Instance Method ──────────────────────────────

    [Test]
    public void Overlaps_EmptySets_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();

        Assert.That(_map.Overlaps(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void Overlaps_DisjointSets_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.Overlaps(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void Overlaps_SingleCommonPair_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 1);

        Assert.That(_map.Overlaps(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void Overlaps_MultipleCommonPairs_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("b", 2);
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.Overlaps(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void Overlaps_PartialOverlap_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("b", 2);
        other.Add("a", 1);
        other.Add("c", 3);

        Assert.That(_map.Overlaps(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void Overlaps_SameKeyDifferentValues_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 2);

        Assert.That(_map.Overlaps(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void Overlaps_WithSameInstance_ReturnsTrueIfNotEmpty()
    {
        _map.Add("a", 1);

        Assert.That(_map.Overlaps(_map), Is.True);
    }

    [Test]
    public void Overlaps_WithSameInstanceEmpty_ReturnsFalse()
    {
        Assert.That(_map.Overlaps(_map), Is.False);
    }

    [Test]
    public void Overlaps_NullOther_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _map.Overlaps(null!));
    }

    // ── SetEquals Instance Method ─────────────────────────────

    [Test]
    public void SetEquals_EmptySets_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();

        Assert.That(_map.SetEquals(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void SetEquals_EmptyAndNonEmpty_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        other.Add("a", 1);

        Assert.That(_map.SetEquals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void SetEquals_NonEmptyAndEmpty_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);

        Assert.That(_map.SetEquals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void SetEquals_IdenticalSets_ReturnsTrue()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("b", 2);
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.SetEquals(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void SetEquals_DifferentCounts_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.SetEquals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void SetEquals_DifferentKeys_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("b", 1);

        Assert.That(_map.SetEquals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void SetEquals_SameKeysDifferentValues_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 2);

        Assert.That(_map.SetEquals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void SetEquals_MultipleValuesPerKey_ChecksAllValues()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 3);
        other.Add("a", 1);
        other.Add("a", 2);
        other.Add("b", 3);

        Assert.That(_map.SetEquals(other), Is.True);

        other.Dispose();
    }

    [Test]
    public void SetEquals_WithSameInstance_ReturnsTrue()
    {
        _map.Add("a", 1);

        Assert.That(_map.SetEquals(_map), Is.True);
    }

    [Test]
    public void SetEquals_NullOther_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _map.SetEquals(null!));
    }

    [Test]
    public void Clear_RemovesAllEntries()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        _map.Clear();

        Assert.That(_map.Count, Is.Zero);
        Assert.That(_map.ContainsKey("a"), Is.False);
    }

    [Test]
    public void Dispose_DoesNotThrow()
    {
        var map = new MultiMapLock<string, int>();
        Assert.DoesNotThrow(() => map.Dispose());
    }

    [Test]
    [Category("Stress")]
    public void Stress_RepeatedAddRemoveCycles_CountRemainsAccurate()
    {
        for (int cycle = 0; cycle < 50; cycle++)
        {
            for (int i = 0; i < 20; i++)
                _map.Add("key", i);

            Assert.That(_map.Count, Is.EqualTo(20), $"Count wrong after adds in cycle {cycle}");

            for (int i = 0; i < 20; i++)
                _map.Remove("key", i);

            Assert.That(_map.Count, Is.Zero, $"Count wrong after removes in cycle {cycle}");
        }
    }

    [Test]
    [Category("Stress")]
    public void Stress_ClearAndRebuild_CountResetsCorrectly()
    {
        for (int cycle = 0; cycle < 50; cycle++)
        {
            for (int i = 0; i < 10; i++)
                _map.Add($"k{i % 3}", cycle * 10 + i);

            Assert.That(_map.Count, Is.EqualTo(10), $"Count wrong before clear in cycle {cycle}");

            _map.Clear();

            Assert.That(_map.Count, Is.Zero, $"Count wrong after clear in cycle {cycle}");
            Assert.That(_map.Keys, Is.Empty);
        }
    }

    [Test]
    [Category("Stress")]
    public void Stress_MixedOperations_CountTracksCorrectly()
    {
        int expected = 0;

        for (int cycle = 0; cycle < 30; cycle++)
        {
            if (_map.Add("a", cycle))
                expected++;

            foreach (var v in new[] { cycle * 10, cycle * 10 + 1 })
            {
                if (_map.Add("b", v))
                    expected++;
            }

            if (cycle > 0 && cycle % 5 == 0)
            {
                _map.Clear();
                expected = 0;
            }

            if (cycle > 0 && cycle % 3 == 0 && _map.ContainsKey("a"))
            {
                int beforeKeys = _map.GetOrDefault("a").Count();
                _map.RemoveKey("a");
                expected -= beforeKeys;
            }

            Assert.That(_map.Count, Is.EqualTo(expected), $"Count mismatch at cycle {cycle}");
        }
    }

    [Test]
    [Category("Stress")]
    public void Stress_AddRangeAndRemoveKey_CountDecreasesCorrectly()
    {
        for (int cycle = 0; cycle < 40; cycle++)
        {
            string key = $"key{cycle % 5}";
            _map.RemoveKey(key);

            var values = Enumerable.Range(cycle * 10, 5);
            _map.AddRange(key, values);
        }

        int totalCount = 0;
        foreach (var key in _map.Keys)
            totalCount += _map.GetOrDefault(key).Count();

        Assert.That(_map.Count, Is.EqualTo(totalCount));
    }

    [Test]
    [Category("Concurrency")]
    public void IsSubsetOf_ConcurrentWithMutations_ExecutesCorrectly()
    {
        var other = new MultiMapLock<string, int>();

        // Pre-populate both maps
        for (int i = 0; i < 20; i++)
        {
            _map.Add($"key{i}", i);
            other.Add($"key{i}", i);
        }

        Parallel.For(0, 50, i =>
        {
            if (i % 2 == 0)
                _map.IsSubsetOf(other);
            else
                _map.Add($"new{i}", i * 100);
        });

        // Should complete without exception
        Assert.That(_map.Count, Is.GreaterThanOrEqualTo(20));

        other.Dispose();
    }

    [Test]
    [Category("Concurrency")]
    public void IsSupersetOf_ConcurrentWithMutations_ExecutesCorrectly()
    {
        var other = new MultiMapLock<string, int>();

        // Pre-populate maps
        for (int i = 0; i < 20; i++)
        {
            _map.Add($"key{i}", i);
        }
        for (int i = 0; i < 10; i++)
        {
            other.Add($"key{i}", i);
        }

        Parallel.For(0, 50, i =>
        {
            if (i % 2 == 0)
                _map.IsSupersetOf(other);
            else
                other.Add($"new{i}", i * 100);
        });

        // Should complete without exception
        Assert.Pass();

        other.Dispose();
    }

    [Test]
    [Category("Concurrency")]
    public void Overlaps_ConcurrentWithMutations_ExecutesCorrectly()
    {
        var other = new MultiMapLock<string, int>();

        // Pre-populate with some overlap
        for (int i = 0; i < 20; i++)
        {
            _map.Add($"key{i}", i);
        }
        for (int i = 10; i < 30; i++)
        {
            other.Add($"key{i}", i);
        }

        Parallel.For(0, 50, i =>
        {
            if (i % 3 == 0)
                _map.Overlaps(other);
            else if (i % 3 == 1)
                _map.Remove($"key{i % 20}", i % 20);
            else
                other.Remove($"key{(i % 20) + 10}", (i % 20) + 10);
        });

        // Should complete without exception
        Assert.Pass();

        other.Dispose();
    }

    [Test]
    [Category("Concurrency")]
    public void SetEquals_ConcurrentWithMutations_ExecutesCorrectly()
    {
        var other = new MultiMapLock<string, int>();

        // Pre-populate both identically
        for (int i = 0; i < 20; i++)
        {
            _map.Add($"key{i}", i);
            other.Add($"key{i}", i);
        }

        Parallel.For(0, 50, i =>
        {
            if (i % 2 == 0)
                _map.SetEquals(other);
            else
                _map.Add($"diff{i}", i * 100);
        });

        // Should complete without exception
        Assert.Pass();

        other.Dispose();
    }

    [Test]
    [Category("Stress")]
    public void SetQueryMethods_HighConcurrency_MaintainConsistency()
    {
        const int iterations = 200;
        var other = new MultiMapLock<string, int>();

        // Pre-populate
        for (int i = 0; i < 30; i++)
        {
            _map.Add($"key{i}", i);
            other.Add($"key{i % 20}", i);
        }

        Parallel.For(0, iterations, i =>
        {
            // Mix of all query methods
            switch (i % 4)
            {
                case 0:
                    _map.IsSubsetOf(other);
                    break;
                case 1:
                    _map.IsSupersetOf(other);
                    break;
                case 2:
                    _map.Overlaps(other);
                    break;
                case 3:
                    _map.SetEquals(other);
                    break;
            }
        });

        // All should complete without exception
        Assert.Pass();

        other.Dispose();
    }

    [Test]
    [Category("Stress")]
    public void Stress_ConcurrentAddRemoveClear_CountNeverNegative()
    {
        const int iterations = 500;

        Parallel.For(0, iterations, i =>
        {
            switch (i % 4)
            {
                case 0:
                    _map.Add($"key{i % 10}", i);
                    break;
                case 1:
                    _map.Remove($"key{i % 10}", i - 1);
                    break;
                case 2:
                    _map.AddRange($"key{i % 10}", new[] { i, i + 1000 });
                    break;
                case 3:
                    _map.RemoveKey($"key{i % 10}");
                    break;
            }
        });

        Assert.That(_map.Count, Is.GreaterThanOrEqualTo(0));

        int verifyCount = 0;
        foreach (var key in _map.Keys)
            verifyCount += _map.GetOrDefault(key).Count();

        Assert.That(_map.Count, Is.EqualTo(verifyCount));
    }

    [Test]
    [Category("Stress")]
    public void Stress_EnumeratorSnapshot_CountConsistency()
    {
        const int snapshotCount = 30;
        const int mutationsPerCycle = 20;
        using var cts = new CancellationTokenSource();

        var mutationTask = Task.Run(() =>
        {
            int value = 0;
            while (!cts.IsCancellationRequested)
            {
                for (int i = 0; i < mutationsPerCycle; i++)
                    _map.Add($"key{i % 5}", value++);

                for (int i = 0; i < mutationsPerCycle; i++)
                    _map.Remove($"key{i % 5}", value - mutationsPerCycle + i);

                _map.AddRange("bulk", Enumerable.Range(value, 10));
                _map.RemoveKey("bulk");
            }
        });

        for (int snapshot = 0; snapshot < snapshotCount; snapshot++)
        {
            var items = _map.ToList();

            Assert.That(items.Count, Is.GreaterThanOrEqualTo(0),
                $"Snapshot {snapshot}: negative item count");

            var distinctPairs = items.Distinct().ToList();
            Assert.That(distinctPairs.Count, Is.EqualTo(items.Count),
                $"Snapshot {snapshot}: snapshot contains duplicate pairs");
        }

        cts.Cancel();

        try { mutationTask.Wait(); }
        catch (AggregateException) { }

        int finalCount = _map.Count;
        Assert.That(finalCount, Is.GreaterThanOrEqualTo(0));

        int verifyCount = 0;
        foreach (var key in _map.Keys)
            verifyCount += _map.GetOrDefault(key).Count();

        Assert.That(finalCount, Is.EqualTo(verifyCount),
            "Final Count does not match sum of per-key values");
    }

    // ────────────────────────────────────────────────────────────────────
    // Tests for newly added interface members
    // ────────────────────────────────────────────────────────────────────

    #region KeyCount Property Tests

    [Test]
    public void KeyCount_EmptyMap_ReturnsZero()
    {
        Assert.That(_map.KeyCount, Is.EqualTo(0));
    }

    [Test]
    public void KeyCount_AfterAddingSingleKey_ReturnsOne()
    {
        _map.Add("a", 1);

        Assert.That(_map.KeyCount, Is.EqualTo(1));
    }

    [Test]
    public void KeyCount_AfterAddingMultipleKeys_ReturnsCorrectCount()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);
        _map.Add("c", 3);

        Assert.That(_map.KeyCount, Is.EqualTo(3));
    }

    [Test]
    public void KeyCount_AfterAddingMultipleValuesToSameKey_ReturnsOne()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        Assert.That(_map.KeyCount, Is.EqualTo(1));
    }

    [Test]
    public void KeyCount_AfterRemovingKey_DecreasesCorrectly()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);
        _map.Add("c", 3);

        _map.RemoveKey("b");

        Assert.That(_map.KeyCount, Is.EqualTo(2));
    }

    [Test]
    [Category("Concurrency")]
    public void KeyCount_ConcurrentAdditions_IsCorrect()
    {
        const int threadCount = 10;
        const int keysPerThread = 20;

        Parallel.For(0, threadCount, i =>
        {
            for (int k = 0; k < keysPerThread; k++)
            {
                _map.Add($"thread{i}_key{k}", i * 100 + k);
            }
        });

        Assert.That(_map.KeyCount, Is.EqualTo(threadCount * keysPerThread));
    }

    #endregion

    #region Values Property Tests

    [Test]
    public void Values_EmptyMap_ReturnsEmptyCollection()
    {
        Assert.That(_map.Values, Is.Empty);
    }

    [Test]
    public void Values_SingleKey_ReturnsAllValues()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        var values = _map.Values.ToArray();

        Assert.That(values, Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void Values_MultipleKeys_ReturnsAllValuesFromAllKeys()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 10);
        _map.Add("b", 20);

        var values = _map.Values.ToArray();

        Assert.That(values, Is.EquivalentTo(new[] { 1, 2, 10, 20 }));
    }

    [Test]
    public void Values_AfterRemoval_ReflectsChanges()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 10);

        _map.Remove("a", 1);

        var values = _map.Values.ToArray();

        Assert.That(values, Is.EquivalentTo(new[] { 2, 10 }));
    }

    [Test]
    public void Values_CountMatchesArrayLength()
    {
        // The pre-sized fill uses _count — verify array length always equals Count.
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 3);
        _map.Add("c", 4);
        _map.Add("c", 5);

        var values = _map.Values.ToArray();

        Assert.That(values.Length, Is.EqualTo(_map.Count));
    }

    [Test]
    public void Values_IsSnapshotNotLiveView()
    {
        _map.Add("a", 1);

        var snapshot = _map.Values.ToArray();
        _map.Add("a", 2);

        Assert.That(snapshot, Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    public void Values_AfterClear_ReturnsEmpty()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);
        _map.Clear();

        Assert.That(_map.Values, Is.Empty);
    }

    [Test]
    public void Values_ConcurrentReads_AllReturnConsistentResults()
    {
        const int keyCount = 10;
        const int valuesPerKey = 5;

        for (int i = 0; i < keyCount; i++)
            for (int v = 0; v < valuesPerKey; v++)
                _map.Add($"key{i}", i * 100 + v);

        int expected = keyCount * valuesPerKey;
        var errors = new System.Collections.Concurrent.ConcurrentBag<string>();

        Parallel.For(0, 20, _ =>
        {
            var values = _map.Values.ToArray();
            if (values.Length != expected)
                errors.Add($"Expected {expected} but got {values.Length}");
        });

        Assert.That(errors, Is.Empty);
    }

    #endregion

    #region GetValuesCount Method Tests

    [Test]
    public void GetValuesCount_EmptyMap_ReturnsZero()
    {
        Assert.That(_map.GetValuesCount("a"), Is.EqualTo(0));
    }

    [Test]
    public void GetValuesCount_SingleValue_ReturnsOne()
    {
        _map.Add("a", 1);

        Assert.That(_map.GetValuesCount("a"), Is.EqualTo(1));
    }

    [Test]
    public void GetValuesCount_MultipleValues_ReturnsCorrectCount()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        Assert.That(_map.GetValuesCount("a"), Is.EqualTo(3));
    }

    [Test]
    public void GetValuesCount_NonExistentKey_ReturnsZero()
    {
        _map.Add("a", 1);

        Assert.That(_map.GetValuesCount("b"), Is.EqualTo(0));
    }

    #endregion

    #region Indexer Tests

    [Test]
    public void Indexer_ExistingKey_ReturnsValues()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        var values = _map["a"];

        Assert.That(values, Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public void Indexer_NonExistentKey_ThrowsKeyNotFoundException()
    {
        Assert.Throws<KeyNotFoundException>(() =>
        {
            var _ = _map["nonexistent"];
        });
    }

    [Test]
    public void Indexer_AfterRemoval_ReflectsChanges()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        _map.Remove("a", 2);

        var values = _map["a"];

        Assert.That(values, Is.EquivalentTo(new[] { 1, 3 }));
    }

    #endregion

    #region AddRange with KeyValuePair Tests

    [Test]
    public void AddRangeKeyValuePairs_EmptyCollection_DoesNotChangeMap()
    {
        var items = Enumerable.Empty<KeyValuePair<string, int>>();

        _map.AddRange(items);

        Assert.That(_map.Count, Is.EqualTo(0));
        Assert.That(_map.KeyCount, Is.EqualTo(0));
    }

    [Test]
    public void AddRangeKeyValuePairs_SinglePair_AddsSuccessfully()
    {
        var items = new[] { new KeyValuePair<string, int>("a", 1) };

        _map.AddRange(items);

        Assert.That(_map.Contains("a", 1), Is.True);
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void AddRangeKeyValuePairs_MultiplePairs_AddsAll()
    {
        var items = new[]
        {
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("a", 2),
            new KeyValuePair<string, int>("b", 10)
        };

        _map.AddRange(items);

        Assert.That(_map.Count, Is.EqualTo(3));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2 }));
        Assert.That(_map.GetOrDefault("b"), Is.EquivalentTo(new[] { 10 }));
    }

    [Test]
    public void AddRangeKeyValuePairs_DuplicatePairs_IgnoresDuplicates()
    {
        var items = new[]
        {
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("a", 1)
        };

        _map.AddRange(items);

        Assert.That(_map.Count, Is.EqualTo(1));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    public void AddRangeKeyValuePairs_ToExistingMap_AppendsCorrectly()
    {
        _map.Add("a", 1);

        var items = new[]
        {
            new KeyValuePair<string, int>("a", 2),
            new KeyValuePair<string, int>("b", 10)
        };

        _map.AddRange(items);

        Assert.That(_map.Count, Is.EqualTo(3));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    [Category("Concurrency")]
    public void AddRangeKeyValuePairs_ConcurrentCalls_AllPairsAdded()
    {
        const int threadCount = 10;
        const int pairsPerThread = 20;

        Parallel.For(0, threadCount, i =>
        {
            var pairs = Enumerable.Range(0, pairsPerThread)
                .Select(k => new KeyValuePair<string, int>($"thread{i}_key{k}", i * 100 + k))
                .ToArray();

            _map.AddRange(pairs);
        });

        Assert.That(_map.Count, Is.EqualTo(threadCount * pairsPerThread));
    }

    #endregion

    #region RemoveRange Tests

    [Test]
    public void RemoveRange_EmptyCollection_DoesNotChangeMap()
    {
        _map.Add("a", 1);
        var items = Enumerable.Empty<KeyValuePair<string, int>>();

        int removed = _map.RemoveRange(items);

        Assert.That(removed, Is.EqualTo(0));
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void RemoveRange_SinglePair_RemovesSuccessfully()
    {
        _map.Add("a", 1);
        var items = new[] { new KeyValuePair<string, int>("a", 1) };

        int removed = _map.RemoveRange(items);

        Assert.That(removed, Is.EqualTo(1));
        Assert.That(_map.Count, Is.EqualTo(0));
    }

    [Test]
    public void RemoveRange_MultiplePairs_RemovesAll()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 10);

        var items = new[]
        {
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("b", 10)
        };

        int removed = _map.RemoveRange(items);

        Assert.That(removed, Is.EqualTo(2));
        Assert.That(_map.Count, Is.EqualTo(1));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 2 }));
    }

    [Test]
    public void RemoveRange_RepeatedAndInterleavedKeys_RemovesAllExistingPairs()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 10);

        var items = new[]
        {
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("b", 10),
            new KeyValuePair<string, int>("a", 2),
            new KeyValuePair<string, int>("missing", 99)
        };

        int removed = _map.RemoveRange(items);

        Assert.That(removed, Is.EqualTo(3));
        Assert.That(_map.Count, Is.Zero);
        Assert.That(_map.KeyCount, Is.Zero);
    }

    [Test]
    public void RemoveRange_NonExistentPairs_ReturnsZero()
    {
        _map.Add("a", 1);

        var items = new[]
        {
            new KeyValuePair<string, int>("b", 10),
            new KeyValuePair<string, int>("c", 20)
        };

        int removed = _map.RemoveRange(items);

        Assert.That(removed, Is.EqualTo(0));
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void RemoveRange_MixedExistentAndNonExistent_RemovesOnlyExistent()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        var items = new[]
        {
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("a", 999),
            new KeyValuePair<string, int>("b", 10)
        };

        int removed = _map.RemoveRange(items);

        Assert.That(removed, Is.EqualTo(1));
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void RemoveRange_RemovesLastValueForKey_RemovesKey()
    {
        _map.Add("a", 1);

        var items = new[] { new KeyValuePair<string, int>("a", 1) };

        _map.RemoveRange(items);

        Assert.That(_map.ContainsKey("a"), Is.False);
        Assert.That(_map.KeyCount, Is.EqualTo(0));
    }

    #endregion

    #region RemoveWhere Tests

    [Test]
    public void RemoveWhere_EmptyMap_ReturnsZero()
    {
        int removed = _map.RemoveWhere("a", v => v > 5);

        Assert.That(removed, Is.EqualTo(0));
    }

    [Test]
    public void RemoveWhere_NoMatchingValues_ReturnsZero()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        int removed = _map.RemoveWhere("a", v => v > 10);

        Assert.That(removed, Is.EqualTo(0));
        Assert.That(_map.Count, Is.EqualTo(3));
    }

    [Test]
    public void RemoveWhere_SomeMatchingValues_RemovesOnlyMatching()
    {
        _map.Add("a", 1);
        _map.Add("a", 5);
        _map.Add("a", 10);

        int removed = _map.RemoveWhere("a", v => v > 5);

        Assert.That(removed, Is.EqualTo(1));
        Assert.That(_map.Count, Is.EqualTo(2));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 5 }));
    }

    [Test]
    public void RemoveWhere_AllValuesMatch_RemovesAllAndKey()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);

        int removed = _map.RemoveWhere("a", v => v > 0);

        Assert.That(removed, Is.EqualTo(3));
        Assert.That(_map.Count, Is.EqualTo(0));
        Assert.That(_map.ContainsKey("a"), Is.False);
    }

    [Test]
    public void RemoveWhere_NonExistentKey_ReturnsZero()
    {
        _map.Add("a", 1);

        int removed = _map.RemoveWhere("b", v => v > 0);

        Assert.That(removed, Is.EqualTo(0));
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void RemoveWhere_ComplexPredicate_RemovesCorrectly()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("a", 3);
        _map.Add("a", 4);
        _map.Add("a", 5);

        int removed = _map.RemoveWhere("a", v => v % 2 == 0);

        Assert.That(removed, Is.EqualTo(2));
        Assert.That(_map.Count, Is.EqualTo(3));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 3, 5 }));
    }

    [Test]
    [Category("Concurrency")]
    public void RemoveWhere_ConcurrentCalls_ThreadSafe()
    {
        const int threadCount = 10;
        const int valuesPerThread = 20;

        for (int i = 0; i < threadCount; i++)
        {
            for (int k = 0; k < valuesPerThread; k++)
            {
                _map.Add($"key{i}", i * 100 + k);
            }
        }

        int totalRemoved = 0;

        Parallel.For(0, threadCount, i =>
        {
            int removed = _map.RemoveWhere($"key{i}", v => v % 2 == 0);
            Interlocked.Add(ref totalRemoved, removed);
        });

        Assert.That(totalRemoved, Is.EqualTo(threadCount * (valuesPerThread / 2)));
        Assert.That(_map.Count, Is.EqualTo(threadCount * (valuesPerThread / 2)));
    }

    #endregion

    #region Dispose Guard Tests

    [Test]
    public void Add_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.Add("a", 1));
    }

    [Test]
    public void AddRange_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.AddRange("a", new[] { 1, 2 }));
    }

    [Test]
    public void Get_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.Get("a"));
    }

    [Test]
    public void GetOrDefault_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.GetOrDefault("a"));
    }

    [Test]
    public void TryGet_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.TryGet("a", out _));
    }

    [Test]
    public void Remove_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.Remove("a", 1));
    }

    [Test]
    public void RemoveKey_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.RemoveKey("a"));
    }

    [Test]
    public void ContainsKey_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.ContainsKey("a"));
    }

    [Test]
    public void Contains_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.Contains("a", 1));
    }

    [Test]
    public void Count_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => { var _ = _map.Count; });
    }

    [Test]
    public void Keys_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => { var _ = _map.Keys; });
    }

    [Test]
    public void GetEnumerator_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.GetEnumerator());
    }

    [Test]
    public void Clear_AfterDispose_ThrowsObjectDisposedException()
    {
        _map.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _map.Clear());
    }

    #endregion

    [Test]
    public void Constructor_WithCapacity_WorksCorrectly()
    {
        using var map = new MultiMapLock<string, int>(100);
        map.Add("a", 1);

        Assert.That(map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    public void Constructor_WithValueComparer_UsesCaseInsensitiveComparison()
    {
        using var map = new MultiMapLock<string, string>(valueComparer: StringComparer.OrdinalIgnoreCase);
        map.Add("key", "Hello");
        bool added = map.Add("key", "hello");

        Assert.That(added, Is.False);
        Assert.That(map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Constructor_WithCapacityAndValueComparer_WorksCorrectly()
    {
        using var map = new MultiMapLock<string, string>(100, valueComparer: StringComparer.OrdinalIgnoreCase);
        map.Add("key", "Hello");
        bool added = map.Add("key", "hello");

        Assert.That(added, Is.False);
        Assert.That(map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Equals_DifferentValueCount_SameKeys_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        _map.Add("a", 2);
        other.Add("a", 1);

        Assert.That(_map.Equals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void Equals_DifferentKeys_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("b", 1);

        Assert.That(_map.Equals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void Equals_SameKeysDifferentValues_ReturnsFalse()
    {
        var other = new MultiMapLock<string, int>();
        _map.Add("a", 1);
        other.Add("a", 2);

        Assert.That(_map.Equals(other), Is.False);

        other.Dispose();
    }

    [Test]
    public void Add_WithCaseInsensitiveComparer_TreatsSameCaseAsDuplicate()
    {
        using var map = new MultiMapLock<string, string>(valueComparer: StringComparer.OrdinalIgnoreCase);
        map.Add("key", "ABC");
        map.Add("key", "abc");
        map.Add("key", "Abc");

        Assert.That(map.Count, Is.EqualTo(1));
        Assert.That(map.GetValuesCount("key"), Is.EqualTo(1));
    }

    [Test]
    public void Contains_WithCaseInsensitiveComparer_FindsValueIgnoringCase()
    {
        using var map = new MultiMapLock<string, string>(valueComparer: StringComparer.OrdinalIgnoreCase);
        map.Add("key", "Hello");

        Assert.That(map.Contains("key", "hello"), Is.True);
        Assert.That(map.Contains("key", "HELLO"), Is.True);
    }

    [Test]
    public void AddRange_WithValueComparer_RespectsComparer()
    {
        using var map = new MultiMapLock<string, string>(valueComparer: StringComparer.OrdinalIgnoreCase);
        map.AddRange("key", new[] { "Hello", "hello", "HELLO" });

        Assert.That(map.Count, Is.EqualTo(1));
        Assert.That(map.GetValuesCount("key"), Is.EqualTo(1));
    }

    [Test]
    public void Remove_WithCaseInsensitiveComparer_RemovesIgnoringCase()
    {
        using var map = new MultiMapLock<string, string>(valueComparer: StringComparer.OrdinalIgnoreCase);
        map.Add("key", "Hello");
        bool removed = map.Remove("key", "hello");

        Assert.That(removed, Is.True);
        Assert.That(map.Count, Is.EqualTo(0));
    }

    [Test]
    public void Constructor_WithKeyComparer_UsesCaseInsensitiveKeyComparison()
    {
        using var map = new MultiMapLock<string, int>(keyComparer: StringComparer.OrdinalIgnoreCase);
        map.Add("Key", 1);
        map.Add("key", 2);

        Assert.That(map.KeyCount, Is.EqualTo(1));
        Assert.That(map.Get("KEY"), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public void Constructor_WithCapacityAndKeyComparer_UsesCaseInsensitiveKeyComparison()
    {
        using var map = new MultiMapLock<string, int>(100, keyComparer: StringComparer.OrdinalIgnoreCase);
        map.Add("Key", 1);
        map.Add("key", 2);

        Assert.That(map.KeyCount, Is.EqualTo(1));
        Assert.That(map.Get("KEY"), Is.EquivalentTo(new[] { 1, 2 }));
    }

    [Test]
    public void Constructor_WithCapacityKeyComparerAndValueComparer_WorksCorrectly()
    {
        using var map = new MultiMapLock<string, string>(100, StringComparer.OrdinalIgnoreCase, StringComparer.OrdinalIgnoreCase);
        map.Add("Key", "Hello");
        map.Add("key", "hello");

        Assert.That(map.KeyCount, Is.EqualTo(1));
        Assert.That(map.Count, Is.EqualTo(1));
        Assert.That(map.Get("KEY"), Is.EquivalentTo(new[] { "Hello" }));
    }

    // ── Equals(object?) self-reference ─────────────────────────────────────────

    [Test]
    public void Equals_Object_SameReference_ReturnsTrue()
    {
        _map.Add("a", 1);
        Assert.That(_map.Equals((object)_map), Is.True);
    }

    [Test]
    public void Equals_Object_SameContent_DifferentInstance_ReturnsTrue()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.Equals((object)other), Is.True);
    }

    [Test]
    public void Equals_Object_DifferentValues_ReturnsFalse()
    {
        _map.Add("a", 1);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 2);

        Assert.That(_map.Equals((object)other), Is.False);
    }

    [Test]
    public void Equals_Object_DifferentKeyCount_ReturnsFalse()
    {
        _map.Add("a", 1);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.Equals((object)other), Is.False);
    }

    [Test]
    public void Equals_Object_DifferentKeys_ReturnsFalse()
    {
        _map.Add("a", 1);

        using var other = new MultiMapLock<string, int>();
        other.Add("z", 1);

        Assert.That(_map.Equals((object)other), Is.False);
    }

    // ── Equals(IReadOnlyMultiMap<TKey,TValue>?) typed-interface overload ────────

    [Test]
    public void Equals_TypedInterface_SameReference_ReturnsTrue()
    {
        _map.Add("a", 1);
        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)_map), Is.True);
    }

    [Test]
    public void Equals_TypedInterface_Null_ReturnsFalse()
    {
        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>?)null!), Is.False);
    }

    [Test]
    public void Equals_TypedInterface_SameContent_ReturnsTrue()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)other), Is.True);
    }

    [Test]
    public void Equals_TypedInterface_DifferentValues_ReturnsFalse()
    {
        _map.Add("a", 1);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 2);

        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)other), Is.False);
    }

    [Test]
    public void Equals_TypedInterface_MissingKey_ReturnsFalse()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);

        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)other), Is.False);
    }

    [Test]
    public void Equals_TypedInterface_DifferentValueCount_ReturnsFalse()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);

        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)other), Is.False);
    }

    [Test]
    public void Equals_TypedInterface_BothEmpty_ReturnsTrue()
    {
        using var other = new MultiMapLock<string, int>();
        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)other), Is.True);
    }

    [Test]
    public void Equals_TypedInterface_DifferentKeyCount_ReturnsFalse()
    {
        _map.Add("a", 1);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)other), Is.False);
    }

    [Test]
    public void Equals_TypedInterface_OtherKeyNotInThis_ReturnsFalse()
    {
        _map.Add("a", 1);

        using var other = new MultiMapLock<string, int>();
        other.Add("z", 1);

        Assert.That(_map.Equals((IReadOnlyMultiMap<string, int>)other), Is.False);
    }

    [Test]
    public void Equals_TypedInterface_ValueComparerAsymmetry_IsPreserved()
    {
        using var left = new MultiMapLock<string, string>(valueComparer: StringComparer.Ordinal);
        using var right = new MultiMapLock<string, string>(valueComparer: StringComparer.OrdinalIgnoreCase);

        left.Add("k", "A");
        right.Add("k", "a");

        Assert.That(left.Equals((IReadOnlyMultiMap<string, string>)right), Is.True);
        Assert.That(right.Equals((IReadOnlyMultiMap<string, string>)left), Is.False);
    }

    [Test]
    [Category("Stress")]
    public void Equals_TypedInterface_ConcurrentReads_Consistent()
    {
        for (int i = 0; i < 50; i++)
            _map.Add($"k{i}", i);

        using var other = new MultiMapLock<string, int>();
        for (int i = 0; i < 50; i++)
            other.Add($"k{i}", i);

        var results = Enumerable.Range(0, 20)
            .AsParallel()
            .Select(_ => _map.Equals((IReadOnlyMultiMap<string, int>)other))
            .ToArray();

        Assert.That(results, Has.All.True);
    }

    // ── Null-guard branch coverage ─────────────────────────

    [Test]
    public void Add_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.Add(null!, 1));

    [Test]
    public void Add_NullValue_ThrowsArgumentNullException()
    {
        using var map = new MultiMapLock<string, string>();
        Assert.Throws<ArgumentNullException>(() => map.Add("key", null!));
    }

    [Test]
    public void AddRange_Key_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.AddRange(null!, new[] { 1 }));

    [Test]
    public void AddRange_Key_NullValues_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.AddRange("key", (IEnumerable<int>)null!));

    [Test]
    public void AddRange_Key_NullElementInValues_ThrowsArgumentNullException()
    {
        using var map = new MultiMapLock<string, string>();
        Assert.Throws<ArgumentNullException>(() => map.AddRange("key", new string?[] { "a", null }!));
    }

    [Test]
    public void AddRange_Items_NullItems_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.AddRange((IEnumerable<KeyValuePair<string, int>>)null!));

    [Test]
    public void AddRange_Items_NullKey_ThrowsArgumentNullException()
    {
        var items = new[] { new KeyValuePair<string, int>(null!, 1) };
        Assert.Throws<ArgumentNullException>(() => _map.AddRange(items));
    }

    [Test]
    public void AddRange_Items_NullValue_ThrowsArgumentNullException()
    {
        using var map = new MultiMapLock<string, string>();
        var items = new[] { new KeyValuePair<string, string>("k", null!) };
        Assert.Throws<ArgumentNullException>(() => map.AddRange(items));
    }

    [Test]
    public void Get_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.Get(null!));

    [Test]
    public void GetOrDefault_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.GetOrDefault(null!));

    [Test]
    public void TryGet_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.TryGet(null!, out _));

    [Test]
    public void Remove_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.Remove(null!, 1));

    [Test]
    public void Remove_NullValue_ThrowsArgumentNullException()
    {
        using var map = new MultiMapLock<string, string>();
        Assert.Throws<ArgumentNullException>(() => map.Remove("key", null!));
    }

    [Test]
    public void RemoveRange_NullItems_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.RemoveRange(null!));

    [Test]
    public void RemoveWhere_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.RemoveWhere(null!, _ => true));

    [Test]
    public void RemoveWhere_NullPredicate_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.RemoveWhere("key", null!));

    [Test]
    public void RemoveKey_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.RemoveKey(null!));

    [Test]
    public void ContainsKey_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.ContainsKey(null!));

    [Test]
    public void Contains_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.Contains(null!, 1));

    [Test]
    public void Contains_NullValue_ThrowsArgumentNullException()
    {
        using var map = new MultiMapLock<string, string>();
        Assert.Throws<ArgumentNullException>(() => map.Contains("key", null!));
    }

    [Test]
    public void GetValuesCount_NullKey_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.GetValuesCount(null!));

    [Test]
    public void Union_NullOther_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.Union(null!));

    [Test]
    public void Intersect_NullOther_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.Intersect(null!));

    [Test]
    public void ExceptWith_NullOther_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.ExceptWith(null!));

    [Test]
    public void SymmetricExceptWith_NullOther_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => _map.SymmetricExceptWith(null!));
}

// ──────────────────────────────────────────────────────────────────────────────
// MultiMapLock – additional concurrent stress tests
// ──────────────────────────────────────────────────────────────────────────────

[TestFixture]
public class MultiMapLock_ExtraStressTests
{
    [Test]
    [Category("Stress")]
    public void Add_ConcurrentAdds_AllUniqueValuesStored()
    {
        using var map = new MultiMapLock<string, int>();
        const int count = 1000;

        Parallel.For(0, count, i => map.Add("k", i));

        Assert.That(map.Count, Is.EqualTo(count));
    }

    [Test]
    [Category("Stress")]
    public void RemoveKey_Concurrent_AllKeysRemoved()
    {
        using var map = new MultiMapLock<string, int>();
        const int count = 500;

        for (int i = 0; i < count; i++)
            map.Add($"k{i}", i);

        Parallel.For(0, count, i => map.RemoveKey($"k{i}"));

        Assert.That(map.Count, Is.EqualTo(0));
        Assert.That(map.KeyCount, Is.EqualTo(0));
    }

    [Test]
    [Category("Stress")]
    public void ReadWrite_Concurrent_NeverThrows()
    {
        using var map = new MultiMapLock<string, int>();
        var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        var writer = Task.Run(() =>
        {
            int i = 0;
            while (!cts.Token.IsCancellationRequested)
                map.Add($"k{i % 50}", i++);
        });

        var reader = Task.Run(() =>
        {
            while (!cts.Token.IsCancellationRequested)
                _ = map.Count;
        });

        Assert.DoesNotThrow(() => Task.WaitAll(writer, reader));
    }

    [Test]
    [Category("Stress")]
    public void AddAndRemoveWhere_Concurrent_NoExceptions()
    {
        using var map = new MultiMapLock<string, int>();
        const int iterations = 500;

        Parallel.For(0, iterations, i =>
        {
            map.Add("k", i);
            map.RemoveWhere("k", v => v == i);
        });

        Assert.That(map.Count, Is.GreaterThanOrEqualTo(0));
    }

    [Test]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        var map = new MultiMapLock<string, int>();
        map.Dispose();
        Assert.DoesNotThrow(() => map.Dispose());
    }

    [Test]
    public void Add_AfterDispose_ThrowsObjectDisposedException()
    {
        var map = new MultiMapLock<string, int>();
        map.Dispose();
        Assert.Throws<ObjectDisposedException>(() => map.Add("k", 1));
    }

    [Test]
    [Category("Stress")]
    [Category("Concurrent")]
    public void Dispose_RacingWithOperations_OnlyExpectedExceptionsOccur()
    {
        var map = new MultiMapLock<string, int>();
        var unexpected = new ConcurrentQueue<Exception>();
        using var started = new ManualResetEventSlim(false);

        var worker = Task.Run(() =>
        {
            started.Set();
            for (int i = 0; i < 300; i++)
            {
                try
                {
                    map.Add($"k{i % 10}", i);
                    map.Remove($"k{i % 10}", i);
                    map.RemoveKey($"k{i % 10}");
                }
                catch (ObjectDisposedException)
                {
                }
                catch (Exception ex)
                {
                    unexpected.Enqueue(ex);
                    return;
                }
            }
        });

        Assert.That(started.Wait(TimeSpan.FromSeconds(5)), Is.True, "Worker did not start in time");

        var disposer = Task.Run(() =>
        {
            Thread.Sleep(5);
            map.Dispose();
        });

        Assert.DoesNotThrow(() => Task.WaitAll(worker, disposer));
        Assert.That(unexpected, Is.Empty);
        map.Dispose();
    }
}

// ──────────────────────────────────────────────────────────────────────────────
// MultiMapLock – atomic set operation tests (IsSubsetOf, IsSupersetOf, Overlaps, SetEquals)
// ──────────────────────────────────────────────────────────────────────────────

public class MultiMapLock_AtomicSetOperationTests
{
    // line 766: IsSubsetOf — value in target that is absent from other
    [Test]
    public void IsSubsetOf_IMultiMap_MissingValueInOther_ReturnsFalse()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);
        target.Add("a", 99); // 99 is not in other

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(target.IsSubsetOf(other), Is.False);
    }

    [Test]
    public void IsSubsetOf_IMultiMap_AllValuesPresent_ReturnsTrue()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1);
        other.Add("a", 2);

        Assert.That(target.IsSubsetOf(other), Is.True);
    }

    [Test]
    public void IsSubsetOf_IMultiMap_KeyMissingInOther_ReturnsFalse()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("missing", 1);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1);

        Assert.That(target.IsSubsetOf(other), Is.False);
    }

    // line 898: IsSupersetOf — key from other not in _dictionary
    [Test]
    public void IsSupersetOf_IMultiMap_OtherHasMissingKey_ReturnsFalse()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1);
        other.Add("z", 99); // "z" not in target

        Assert.That(target.IsSupersetOf(other), Is.False);
    }

    // line 906: IsSupersetOf — key present but value absent
    [Test]
    public void IsSupersetOf_IMultiMap_OtherHasMissingValue_ReturnsFalse()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 99); // value 99 not in target

        Assert.That(target.IsSupersetOf(other), Is.False);
    }

    [Test]
    public void IsSupersetOf_IMultiMap_TargetIsSuperset_ReturnsTrue()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);
        target.Add("a", 2);
        target.Add("b", 3);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1);

        Assert.That(target.IsSupersetOf(other), Is.True);
    }

    // Overlaps — already indirectly hit; explicit false path
    [Test]
    public void Overlaps_IMultiMap_DisjointSets_ReturnsFalse()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);

        var other = new MultiMapSet<string, int>();
        other.Add("b", 2);

        Assert.That(target.Overlaps(other), Is.False);
    }

    [Test]
    public void Overlaps_IMultiMap_SharedPair_ReturnsTrue()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(target.Overlaps(other), Is.True);
    }

    // line 954: SetEquals — snapshot count mismatch inside lock
    [Test]
    public void SetEquals_IMultiMap_DifferentKeyCount_ReturnsFalse()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);
        target.Add("b", 2);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1); // only one key vs two

        Assert.That(target.SetEquals(other), Is.False);
    }

    [Test]
    public void SetEquals_IMultiMap_SameContent_ReturnsTrue()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);
        target.Add("b", 2);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 1);
        other.Add("b", 2);

        Assert.That(target.SetEquals(other), Is.True);
    }

    [Test]
    public void SetEquals_IMultiMap_DifferentValues_ReturnsFalse()
    {
        using var target = new MultiMapLock<string, int>();
        target.Add("a", 1);

        var other = new MultiMapSet<string, int>();
        other.Add("a", 2);

        Assert.That(target.SetEquals(other), Is.False);
    }
}

// ──────────────────────────────────────────────────────────────────────────────
// MultiMapLock – concurrent stress tests
// ──────────────────────────────────────────────────────────────────────────────

[TestFixture]
[Category("Stress")]
public class MultiMapLock_StressTests
{
    [Test]
    public void AddAndRemoveKey_HighConcurrency_NeverThrows()
    {
        using var map = new MultiMapLock<string, int>();
        const int threads = 8;
        const int perThread = 250;

        Parallel.For(0, threads, t =>
        {
            for (int i = 0; i < perThread; i++)
            {
                map.Add($"k{i % 20}", i + t * perThread);
                if (i % 5 == 0) map.RemoveKey($"k{i % 20}");
            }
        });

        Assert.That(map.Count, Is.GreaterThanOrEqualTo(0));
    }

    [Test]
    public void IsSubsetOf_UnderConcurrentMutation_NeverThrows()
    {
        using var target = new MultiMapLock<string, int>();
        using var other = new MultiMapLock<string, int>();
        var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));

        var mutator = Task.Run(() =>
        {
            int i = 0;
            while (!cts.Token.IsCancellationRequested)
            {
                target.Add($"k{i % 10}", i % 50);
                other.Add($"k{i % 10}", i % 50);
                i++;
            }
        });

        var checker = Task.Run(() =>
        {
            while (!cts.Token.IsCancellationRequested)
                _ = target.IsSubsetOf(other);
        });

        Assert.DoesNotThrow(() => Task.WaitAll(mutator, checker));
    }

    [Test]
    public void RemoveKey_ConcurrentWithAddRange_SameKey_DoesNotLeaveEmptyKey()
    {
        using var map = new MultiMapLock<string, int>();
        const int iterations = 2000;

        for (int i = 0; i < iterations; i++)
        {
            map.Add("race", 1);

            using var barrier = new Barrier(2);

            var remover = Task.Run(() =>
            {
                barrier.SignalAndWait();
                map.RemoveKey("race");
            });

            var adder = Task.Run(() =>
            {
                barrier.SignalAndWait();
                map.AddRange("race", new[] { 2, 3 });
            });

            Assert.DoesNotThrow(() => Task.WaitAll(remover, adder));

            if (map.ContainsKey("race"))
            {
                var values = map.GetOrDefault("race").ToArray();
                Assert.That(values, Is.Not.Empty);
                Assert.That(values, Does.Not.Contain(1));
            }

            map.Clear();
        }
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// MultiMapLock — CancellationToken overloads
//
// EnterWriteLockCancellable only checks the token INSIDE the retry loop, after
// a failed TryEnterWriteLock(20ms).  A pre-cancelled token on an uncontested
// lock still acquires immediately.  The "cancels while waiting" tests therefore
// HOLD the write lock from a background thread and then cancel, which forces
// the caller into the polling loop where the check fires.
// ─────────────────────────────────────────────────────────────────────────────

[TestFixture]
public class MultiMapLock_CancellationTokenTests
{
    private MultiMapLock<string, int> _map = null!;

    [SetUp]
    public void SetUp() => _map = new MultiMapLock<string, int>();

    [TearDown]
    public void TearDown() => _map.Dispose();

    // ── helpers ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Occupies the write lock for ~500ms via a slow AddRange enumerable,
    /// signals when the lock is actually held, then runs <paramref name="action"/>
    /// with a token that cancels after 80ms — verifying OperationCanceledException.
    /// </summary>
    private void AssertCancelsWhileWaiting(Action<CancellationToken> action)
    {
        var lockHeld = new ManualResetEventSlim(false);
        var releaseLock = new ManualResetEventSlim(false);

        // Background thread: enter write lock via AddRange with a blocking enumerable.
        var bgTask = Task.Run(() =>
        {
            _map.AddRange(BlockingSequence(lockHeld, releaseLock));
        });

        // Wait until the background thread holds the write lock.
        Assert.That(lockHeld.Wait(TimeSpan.FromSeconds(5)), Is.True, "Background thread never acquired lock");

        try
        {
            using var cts = new CancellationTokenSource(80);
            Assert.Throws<OperationCanceledException>(() => action(cts.Token));
        }
        finally
        {
            releaseLock.Set();
            bgTask.Wait(TimeSpan.FromSeconds(5));
        }
    }

    private static IEnumerable<KeyValuePair<string, int>> BlockingSequence(
        ManualResetEventSlim lockHeld, ManualResetEventSlim releaseLock)
    {
        // Signal that we are now inside AddRange (i.e., write lock is held).
        lockHeld.Set();
        // Block until the test tells us to release.
        releaseLock.Wait(TimeSpan.FromSeconds(10));
        yield return new KeyValuePair<string, int>("__hold__", 0);
    }

    // ── Add(key, value, ct) ──────────────────────────────────────────────────

    [Test]
    public void Add_WithToken_AddsValue()
    {
        bool added = _map.Add("a", 1, CancellationToken.None);

        Assert.That(added, Is.True);
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
    }

    [Test]
    public void Add_WithToken_DuplicateValue_ReturnsFalse()
    {
        _map.Add("a", 1);

        bool added = _map.Add("a", 1, CancellationToken.None);

        Assert.That(added, Is.False);
        Assert.That(_map.Count, Is.EqualTo(1));
    }

    [Test]
    public void Add_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        AssertCancelsWhileWaiting(ct => _map.Add("z", 99, ct));
    }

    // ── AddRange(key, values, ct) ────────────────────────────────────────────

    [Test]
    public void AddRange_KeyValues_WithToken_AddsAllValues()
    {
        int count = _map.AddRange("a", new[] { 1, 2, 3 }, CancellationToken.None);

        Assert.That(count, Is.EqualTo(3));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2, 3 }));
    }

    [Test]
    public void AddRange_KeyValues_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        AssertCancelsWhileWaiting(ct => _map.AddRange("z", new[] { 1, 2 }, ct));
    }

    // ── AddRange(items, ct) ──────────────────────────────────────────────────

    [Test]
    public void AddRange_Items_WithToken_AddsAllPairs()
    {
        var items = new[]
        {
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("b", 2),
        };

        int count = _map.AddRange(items, CancellationToken.None);

        Assert.That(count, Is.EqualTo(2));
        Assert.That(_map.Count, Is.EqualTo(2));
    }

    [Test]
    public void AddRange_Items_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        var items = new[] { new KeyValuePair<string, int>("z", 99) };
        AssertCancelsWhileWaiting(ct => _map.AddRange(items, ct));
    }

    // ── Remove(key, value, ct) ───────────────────────────────────────────────

    [Test]
    public void Remove_WithToken_ExistingPair_ReturnsTrue()
    {
        _map.Add("a", 1);

        bool removed = _map.Remove("a", 1, CancellationToken.None);

        Assert.That(removed, Is.True);
        Assert.That(_map.Count, Is.EqualTo(0));
    }

    [Test]
    public void Remove_WithToken_AbsentPair_ReturnsFalse()
    {
        bool removed = _map.Remove("z", 99, CancellationToken.None);

        Assert.That(removed, Is.False);
    }

    [Test]
    public void Remove_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.Add("a", 1);
        AssertCancelsWhileWaiting(ct => _map.Remove("a", 1, ct));
    }

    // ── RemoveRange(items, ct) ───────────────────────────────────────────────

    [Test]
    public void RemoveRange_WithToken_RemovesMatchingPairs()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        var items = new[] { new KeyValuePair<string, int>("a", 1) };
        int removed = _map.RemoveRange(items, CancellationToken.None);

        Assert.That(removed, Is.EqualTo(1));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 2 }));
    }

    [Test]
    public void RemoveRange_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.Add("a", 1);
        var items = new[] { new KeyValuePair<string, int>("a", 1) };
        AssertCancelsWhileWaiting(ct => _map.RemoveRange(items, ct));
    }

    // ── RemoveWhere(key, predicate, ct) ──────────────────────────────────────

    [Test]
    public void RemoveWhere_WithToken_RemovesMatching()
    {
        _map.AddRange("a", new[] { 1, 2, 3, 4 });

        int removed = _map.RemoveWhere("a", v => v % 2 == 0, CancellationToken.None);

        Assert.That(removed, Is.EqualTo(2));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 3 }));
    }

    [Test]
    public void RemoveWhere_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.AddRange("a", new[] { 1, 2 });
        AssertCancelsWhileWaiting(ct => _map.RemoveWhere("a", _ => true, ct));
    }

    // ── RemoveKey(key, ct) ───────────────────────────────────────────────────

    [Test]
    public void RemoveKey_WithToken_ExistingKey_ReturnsTrue()
    {
        _map.Add("a", 1);

        bool removed = _map.RemoveKey("a", CancellationToken.None);

        Assert.That(removed, Is.True);
        Assert.That(_map.ContainsKey("a"), Is.False);
    }

    [Test]
    public void RemoveKey_WithToken_AbsentKey_ReturnsFalse()
    {
        bool removed = _map.RemoveKey("missing", CancellationToken.None);

        Assert.That(removed, Is.False);
    }

    [Test]
    public void RemoveKey_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.Add("a", 1);
        AssertCancelsWhileWaiting(ct => _map.RemoveKey("a", ct));
    }

    // ── Clear(ct) ────────────────────────────────────────────────────────────

    [Test]
    public void Clear_WithToken_RemovesAll()
    {
        _map.Add("a", 1);
        _map.Add("b", 2);

        _map.Clear(CancellationToken.None);

        Assert.That(_map.Count, Is.EqualTo(0));
        Assert.That(_map.KeyCount, Is.EqualTo(0));
    }

    [Test]
    public void Clear_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.Add("a", 1);
        AssertCancelsWhileWaiting(ct => _map.Clear(ct));
    }

    // ── Union(other, ct) ─────────────────────────────────────────────────────

    [Test]
    public void Union_WithToken_MergesOther()
    {
        _map.Add("a", 1);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 2);
        other.Add("b", 3);

        _map.Union(other, CancellationToken.None);

        Assert.That(_map.Count, Is.EqualTo(3));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1, 2 }));
        Assert.That(_map.GetOrDefault("b"), Is.EquivalentTo(new[] { 3 }));
    }

    [Test]
    public void Union_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        using var other = new MultiMapLock<string, int>();
        other.Add("x", 10);
        AssertCancelsWhileWaiting(ct => _map.Union(other, ct));
    }

    // ── Intersect(other, ct) ─────────────────────────────────────────────────

    [Test]
    public void Intersect_WithToken_KeepsOnlyCommonPairs()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);
        _map.Add("b", 3);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);

        _map.Intersect(other, CancellationToken.None);

        Assert.That(_map.Count, Is.EqualTo(1));
        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
        Assert.That(_map.ContainsKey("b"), Is.False);
    }

    [Test]
    public void Intersect_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.Add("a", 1);
        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);
        AssertCancelsWhileWaiting(ct => _map.Intersect(other, ct));
    }

    // ── ExceptWith(other, ct) ────────────────────────────────────────────────

    [Test]
    public void ExceptWith_WithToken_RemovesCommonPairs()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);

        _map.ExceptWith(other, CancellationToken.None);

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 2 }));
    }

    [Test]
    public void ExceptWith_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.Add("a", 1);
        using var other = new MultiMapLock<string, int>();
        other.Add("a", 1);
        AssertCancelsWhileWaiting(ct => _map.ExceptWith(other, ct));
    }

    // ── SymmetricExceptWith(other, ct) ───────────────────────────────────────

    [Test]
    public void SymmetricExceptWith_WithToken_KeepsSymmetricDifference()
    {
        _map.Add("a", 1);
        _map.Add("a", 2);

        using var other = new MultiMapLock<string, int>();
        other.Add("a", 2);
        other.Add("b", 3);

        _map.SymmetricExceptWith(other, CancellationToken.None);

        Assert.That(_map.GetOrDefault("a"), Is.EquivalentTo(new[] { 1 }));
        Assert.That(_map.GetOrDefault("b"), Is.EquivalentTo(new[] { 3 }));
    }

    [Test]
    public void SymmetricExceptWith_WithToken_CancelsWhileWaiting_ThrowsOperationCanceledException()
    {
        _map.Add("a", 1);
        using var other = new MultiMapLock<string, int>();
        other.Add("b", 2);
        AssertCancelsWhileWaiting(ct => _map.SymmetricExceptWith(other, ct));
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Guard.NotNullMessage — 3-parameter overload (with custom message) — null path
// ─────────────────────────────────────────────────────────────────────────────

[TestFixture]
public class Guard_NotNullMessageTests
{
    [Test]
    public void NotNullMessage_NullValue_ThrowsWithCustomMessage()
    {
        // AddRange(key, values) calls Guard.NotNullMessage with a custom error message.
        var map = new MultiMapSet<string, string>();

        var ex = Assert.Throws<ArgumentNullException>(
            () => map.AddRange("k", new string?[] { "a", null }!));

        Assert.That(ex!.Message, Does.Contain("Sequence contains a null value."));
    }

    [Test]
    public void NotNullMessage_NonNullValue_DoesNotThrow()
    {
        var map = new MultiMapSet<string, string>();

        Assert.DoesNotThrow(() => map.AddRange("k", new[] { "a", "b" }));
        Assert.That(map.Count, Is.EqualTo(2));
    }
}
