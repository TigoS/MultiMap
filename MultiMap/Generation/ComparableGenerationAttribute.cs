namespace MultiMap.Generation;

/// <summary>
/// Requests source-generated <see cref="IComparable{T}"/> and <see cref="IComparable"/>
/// implementations for a compatible sorted multi-map type.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class ComparableGenerationAttribute : Attribute
{
}
