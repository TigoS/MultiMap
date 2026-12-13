namespace MultiMap.Interfaces;

/// <summary>
/// Represents a read-only collection of keys, each mapped to one or more values. Provides methods to retrieve values associated with a key and to query the presence of keys or key-value pairs.
/// </summary>
/// <remarks>This interface allows enumeration of all key-value pairs and provides efficient lookup of values by key.
/// Implementations are read-only and do not support modification of the collection.
/// The <see cref="IReadOnlyMultiMap{TKey, TValue}.Get"/> method throws <see cref="KeyNotFoundException"/> if the key is not present;
/// use <see cref="IReadOnlyMultiMap{TKey, TValue}.GetOrDefault"/> for safe retrieval that returns an empty collection.
/// Thread safety and ordering of keys or values depend on the specific implementation.</remarks>
/// <typeparam name="TKey">The type of keys in the multi-map.</typeparam>
/// <typeparam name="TValue">The type of values in the multi-map.</typeparam>
public interface IReadOnlyMultiMap<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEquatable<IReadOnlyMultiMap<TKey, TValue>>
    where TKey : notnull
    where TValue : notnull
{
    /// <summary>
    /// Retrieves all values associated with the specified key.
    /// </summary>
    /// <param name="key">The key for which to retrieve the associated values. Cannot be null.</param>
    /// <returns>
    /// An enumerable collection of values associated with the specified key.
    /// Throws a <see cref="KeyNotFoundException"/> if the key is not found.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the specified key does not exist in the collection.
    /// </exception>
    public IEnumerable<TValue> Get(TKey key);

    /// <summary>
    /// Retrieves the collection of values associated with the specified key, or an empty collection if the key does not exist.
    /// </summary>
    /// <param name="key">The key whose associated values are to be returned. Cannot be null.</param>
    /// <returns>
    /// An enumerable collection of values associated with the specified key.
    /// If the key is not found, returns an empty collection.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> is <see langword="null"/>.
    /// </exception>
    public IEnumerable<TValue> GetOrDefault(TKey key);

    /// <summary>
    /// Attempts to retrieve the collection of values associated with the specified key.
    /// </summary>
    /// <remarks>The method does not throw an exception if the key is not found.
    /// The returned collection in the out parameter is empty if the key does not exist.</remarks>
    /// <param name="key">The key whose associated values are to be retrieved.</param>
    /// <param name="values">When this method returns, contains the collection of values associated with the specified key, if the key is found; otherwise, an empty collection.</param>
    /// <returns>true if the key was found and values were retrieved; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> is <see langword="null"/>.
    /// </exception>
    public bool TryGet(TKey key, out IEnumerable<TValue> values);

    /// <summary>
    /// Attempts to copy values associated with a key into a caller-provided span.
    /// </summary>
    /// <param name="key">The key whose associated values are to be retrieved.</param>
    /// <param name="buffer">The destination span for associated values.</param>
    /// <param name="count">When this method returns, the number of values copied into <paramref name="buffer"/>.</param>
    /// <returns><see langword="true"/> if the key was found; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="key"/> is <see langword="null"/>.</exception>
    public bool TryGetSpan(TKey key, Span<TValue> buffer, out int count);

    /// <summary>
    /// Determines whether the collection contains an element with the specified key.
    /// </summary>
    /// <param name="key">The key to locate in the collection. Cannot be null.</param>
    /// <returns>
    /// <see langword="true"/> if the collection contains an element with the specified key;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> is <see langword="null"/>.
    /// </exception>
    public bool ContainsKey(TKey key);

    /// <summary>
    /// Determines whether the collection contains an element with the specified key and value.
    /// </summary>
    /// <param name="key">The key to locate in the collection. Cannot be null.</param>
    /// <param name="value">The value to locate in the collection associated with the specified key. Cannot be null.</param>
    /// <returns>
    /// <see langword="true"/> if an element with the specified key and value exists in the collection;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> or <paramref name="value"/> is <see langword="null"/>.
    /// </exception>
    public bool Contains(TKey key, TValue value);

    /// <summary>
    /// Gets the number of keys contained in the collection.
    /// </summary>
    public int KeyCount { get; }

    /// <summary>
    /// Gets an enumerable collection of keys contained in the collection.
    /// </summary>
    public IEnumerable<TKey> Keys { get; }

    /// <summary>
    /// Gets a collection containing the values in the dictionary.
    /// </summary>
    public IEnumerable<TValue> Values { get; }

    /// <summary>
    /// Gets the number of values associated with the specified key.
    /// </summary>
    /// <param name="key">The key whose associated value count is to be retrieved. Cannot be null.</param>
    /// <returns>The number of values associated with the specified key. Returns 0 if the key does not exist.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> is <see langword="null"/>.
    /// </exception>
    public int GetValuesCount(TKey key);

    /// <summary>
    /// Gets the collection of values associated with the specified key.
    /// </summary>
    /// <remarks>This indexer delegates to <see cref="IReadOnlyMultiMap{TKey, TValue}.Get"/>
    /// and throws <see cref="KeyNotFoundException"/> if the key is not found.</remarks>
    /// <param name="key">The key whose associated values to retrieve.</param>
    /// <returns>An enumerable collection of values associated with the specified key.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="key"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="KeyNotFoundException">Thrown when the specified key does not exist in the collection.</exception>
    public IEnumerable<TValue> this[TKey key] { get; }
}
