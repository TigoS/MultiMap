using BenchmarkDotNet.Attributes;
using MultiMap.Entities;

namespace BenchmarkSuite;

[MemoryDiagnoser]
public class SourceGeneratorBenchmarks
{
    private MultiMapSet<string, int> _set = null!;
    private MultiMapList<string, int> _list = null!;
    private SortedMultiMap<string, int> _sorted = null!;
    private SortedMultiMap<string, int> _sortedOther = null!;

    [GlobalSetup]
    public void Setup()
    {
        _set = new MultiMapSet<string, int>();
        _list = new MultiMapList<string, int>();
        _sorted = new SortedMultiMap<string, int>();
        _sortedOther = new SortedMultiMap<string, int>();

        for (int key = 0; key < 100; key++)
        {
            var keyText = $"key-{key:D3}";
            for (int value = 0; value < 10; value++)
            {
                _set.Add(keyText, value);
                _list.Add(keyText, value);
                _sorted.Add(keyText, value);
                _sortedOther.Add(keyText, value);
            }
        }
    }

    [Benchmark(Baseline = true)]
    public int SetValues_LinqEnumeration()
    {
        int sum = 0;
        foreach (var value in _set.Values.ToArray()) sum += value;
        return sum;
    }

    [Benchmark]
    public int SetValues_StructEnumeration()
    {
        int sum = 0;
        foreach (var value in _set.Values) sum += value;
        return sum;
    }

    [Benchmark]
    public int ListValues_StructEnumeration()
    {
        int sum = 0;
        foreach (var value in _list.Values) sum += value;
        return sum;
    }

    [Benchmark]
    public int SortedValues_StructEnumeration()
    {
        int sum = 0;
        foreach (var value in _sorted.Values) sum += value;
        return sum;
    }

    [Benchmark]
    public int SortedMultiMap_CompareTo()
        => _sorted.CompareTo(_sortedOther);
}
