using MultiMap.Entities;
using MultiMap.Generation;

namespace MultiMap.Tests;

[TestFixture]
public sealed class SourceGeneratorUnitTests
{
    [Test]
    public void ComparableGenerationAttribute_IsAvailable()
    {
        var attribute = typeof(SortedMultiMap<string, int>)
            .GetCustomAttributes(typeof(ComparableGenerationAttribute), false);

        Assert.That(attribute, Has.Length.EqualTo(1));
    }

    [Test]
    public void SortedMultiMap_CompareTo_Null_ReturnsPositive()
    {
        var map = new SortedMultiMap<string, int>();

        Assert.That(map.CompareTo((object?)null), Is.EqualTo(1));
        Assert.That(((IComparable<SortedMultiMap<string, int>>)map).CompareTo(null), Is.EqualTo(1));
    }

    [Test]
    public void SortedMultiMap_CompareTo_SameInstance_ReturnsZero()
    {
        var map = new SortedMultiMap<string, int>();
        map.Add("a", 1);

        Assert.That(map.CompareTo(map), Is.Zero);
        Assert.That(map.CompareTo((object)map), Is.Zero);
    }

    [Test]
    public void SortedMultiMap_CompareTo_OrdersByKeyThenValue()
    {
        var left = new SortedMultiMap<string, int>();
        left.Add("a", 1);

        var right = new SortedMultiMap<string, int>();
        right.Add("b", 1);

        Assert.That(left.CompareTo(right), Is.LessThan(0));
        Assert.That(right.CompareTo(left), Is.GreaterThan(0));

        var rightWithTwoValues = new SortedMultiMap<string, int>();
        rightWithTwoValues.Add("a", 1);
        rightWithTwoValues.Add("a", 2);

        Assert.That(left.CompareTo(rightWithTwoValues), Is.LessThan(0));
    }

    [Test]
    public void SortedMultiMap_CompareTo_WrongObjectType_ThrowsArgumentException()
    {
        var map = new SortedMultiMap<string, int>();

        Assert.That(() => map.CompareTo(new object()), Throws.ArgumentException);
    }

    [Test]
    public void ValuesEnumeration_ProducesEveryValueWithoutDuplicates()
    {
        var map = new MultiMapSet<string, int>();
        map.AddRange("a", new[] { 1, 2, 3 });
        map.AddRange("b", new[] { 4, 5 });

        Assert.That(map.Values, Is.EquivalentTo(new[] { 1, 2, 3, 4, 5 }));
        Assert.That(map.Values.Count(), Is.EqualTo(5));
    }
}
