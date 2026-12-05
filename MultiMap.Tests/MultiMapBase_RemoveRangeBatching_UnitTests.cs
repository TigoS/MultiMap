using MultiMap.Entities;
using MultiMap.Interfaces;

namespace MultiMap.Tests;

[TestFixture]
public class MultiMapBaseRemoveRangeBatchingTests
{
    [Test]
    public void RemoveRange_SortedBackingStore_GroupsBySortedComparer()
    {
        var map = new ProbeSortedMap(Comparer<string>.Create(static (a, b) => string.Compare(a, b, StringComparison.OrdinalIgnoreCase)));
        map.Add("Alpha", 1);
        map.Add("Alpha", 2);

        int removed = map.RemoveRange([
            new KeyValuePair<string, int>("ALPHA", 1),
            new KeyValuePair<string, int>("alpha", 2)
        ]);

        Assert.That(removed, Is.EqualTo(2));
        Assert.That(map.TryGetCollectionCalls, Is.EqualTo(1));
        Assert.That(map.Count, Is.EqualTo(0));
    }

    private sealed class ProbeSortedMap(IComparer<string> keyComparer)
        : MultiMapBase<string, int, HashSet<int>>(new SortedDictionary<string, HashSet<int>>(keyComparer))
    {
        public int TryGetCollectionCalls { get; private set; }

        protected override HashSet<int> CreateCollection() => [];

        protected override bool AddToCollection(HashSet<int> collection, int value) => collection.Add(value);

        protected override int RemoveWhereFromCollection(HashSet<int> collection, Predicate<int> predicate)
        {
            var toRemove = new List<int>();
            foreach (var value in collection)
            {
                if (predicate(value))
                {
                    toRemove.Add(value);
                }
            }

            foreach (var value in toRemove)
            {
                collection.Remove(value);
            }

            return toRemove.Count;
        }

        protected override bool TryGetCollection(string key, out HashSet<int> collection)
        {
            TryGetCollectionCalls++;
            return base.TryGetCollection(key, out collection);
        }

        public override bool Equals(IReadOnlyMultiMap<string, int>? other)
            => ReferenceEquals(this, other);
    }
}
