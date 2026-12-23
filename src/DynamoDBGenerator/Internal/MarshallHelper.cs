using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.Internal;

/// <summary>
///     This is an internal API that supports the source generator and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new version.
/// </summary>
public static class MarshallHelper
{
#pragma warning disable CS1591
    public static AttributeValue Null { get; } = new() { NULL = true };

    [return: NotNullIfNotNull(nameof(dict))]
    public static AttributeValue? ToAttributeValue(
        [NotNullIfNotNull(nameof(dict))] Dictionary<string, AttributeValue>? dict
    )
    {
        return dict is null
            ? null
            : ToMap(dict);
    }

    // The SDK sends empty collections without their type when AWSConfigs.InitializeCollections is true, unless they are marked as set.
    private static AttributeValue ToMap(Dictionary<string, AttributeValue> map) =>
        map.Count is 0 ? new AttributeValue { IsMSet = true } : new AttributeValue { M = map };

    private static AttributeValue ToElements(List<AttributeValue> elements) =>
        elements.Count is 0 ? new AttributeValue { IsLSet = true } : new AttributeValue { L = elements };

    private static TResult Convert<T, TArgument, TPosition, TResult>(
        T element,
        TArgument argument,
        string? dataMember,
        TPosition position,
        Func<T, TArgument, string?, TResult> resultSelector
    )
    {
        try
        {
            return resultSelector(element, argument, null);
        }
        // Creating the name for every element takes longer than converting it, so the position is only added to errors.
        catch (DynamoDBMarshallingException e) when (e.MemberName is "<UNKNOWN>" or ['[', ..])
        {
            throw new DynamoDBMarshallingException($"{dataMember}[{position}]{(e.MemberName is "<UNKNOWN>" ? null : e.MemberName)}", e.Reason);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static AttributeValue? GetAttributeValueOrNull(Dictionary<string, AttributeValue> dict, string key)
    {
        ref readonly var attributeValue = ref CollectionsMarshal.GetValueRefOrNullRef(dict, key);

        return Unsafe.IsNullRef(in attributeValue)
            ? null
            : attributeValue;
    }

    public static Dictionary<string, AttributeValue>? GetMapOrNull(AttributeValue? attributeValue, string? dataMember)
    {
        return IsNullOrEmpty(attributeValue)
            ? null
            : attributeValue.M is { Count: > 0 } map ? map : EmptyOrThrow(attributeValue.M, attributeValue.IsMSet, attributeValue, dataMember);
    }

    // With AWSConfigs.InitializeCollections, unset collections are empty too, and so are those that were set by hand.
    public static T EmptyOrThrow<T>(T? collection, bool isSet, AttributeValue attributeValue, string? dataMember) where T : class
    {
        return collection is null || isSet is false && attributeValue
            is { NULL: true }
            or { S: not null }
            or { N: not null }
            or { BOOL: not null }
            or { B: not null }
            or { IsMSet: true }
            or { IsLSet: true }
            or { IsSSSet: true }
            or { IsNSSet: true }
            or { IsBSSet: true }
            ? throw ExceptionHelper.NotReadable(attributeValue, dataMember)
            : collection;
    }

    public static bool IsNullOrEmpty([NotNullWhen(false)] AttributeValue? attributeValue)
    {
        return attributeValue is null
            or { NULL: true }
            or { S: null, N: null, BOOL: null, M: null, L: null, SS: null, NS: null, B: null, BS: null };
    }

    public static AttributeValue FromDictionary<T, TArgument>(
        IEnumerable<KeyValuePair<string, T>> dictionary,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, string?, AttributeValue> resultSelector)
    {
        Dictionary<string, AttributeValue> dict;
        if (dictionary.TryGetNonEnumeratedCount(out var count))
        {
            if (count is 0)
                return new AttributeValue { IsMSet = true };

            dict = new Dictionary<string, AttributeValue>(count);
        }
        else
            dict = [];

        foreach (var (key, value) in dictionary)
            dict[key] = Convert(value, argument, dataMember, key, resultSelector);

        return ToMap(dict);
    }

    public static AttributeValue FromNullableNumberSet<T>(IEnumerable<T?> numbers, string? dataMember)
        where T : struct, INumber<T>
    {
        var list = CreateSetList(numbers, dataMember);
        foreach (var number in numbers)
            list.Add(number?.ToString(null, CultureInfo.InvariantCulture) ?? throw ExceptionHelper.SetContainsNull(dataMember));

        return new AttributeValue { NS = EnsureNotEmpty(list, dataMember) };
    }

    public static AttributeValue FromNumberSet<T>(IEnumerable<T> numbers, string? dataMember)
        where T : struct, INumber<T>
    {
        var list = CreateSetList(numbers, dataMember);
        foreach (var number in numbers)
            list.Add(number.ToString(null, CultureInfo.InvariantCulture));

        return new AttributeValue { NS = EnsureNotEmpty(list, dataMember) };
    }

    public static AttributeValue FromNullableStringSet(IEnumerable<string?> strings, string? dataMember)
    {
        var list = CreateSetList(strings, dataMember);
        foreach (var @string in strings)
            list.Add(@string ?? throw ExceptionHelper.SetContainsNull(dataMember));

        return new AttributeValue { SS = EnsureNotEmpty(list, dataMember) };
    }

    public static AttributeValue FromStringSet(IEnumerable<string> strings, string? dataMember)
    {
        var list = CreateSetList(strings, dataMember);
        foreach (var @string in strings)
            list.Add(@string ?? throw ExceptionHelper.SetContainsNull(dataMember));

        return new AttributeValue { SS = EnsureNotEmpty(list, dataMember) };
    }

    // DynamoDB rejects empty sets and null set elements, so fail here rather than build a request it will reject.
    private static List<string> CreateSetList<T>(IEnumerable<T> elements, string? dataMember)
    {
        if (elements.TryGetNonEnumeratedCount(out var count) is false)
            return [];

        return count is 0
            ? throw ExceptionHelper.SetIsEmpty(dataMember)
            : new List<string>(count);
    }

    private static List<string> EnsureNotEmpty(List<string> list, string? dataMember)
    {
        return list.Count is 0
            ? throw ExceptionHelper.SetIsEmpty(dataMember)
            : list;
    }

    private static TSet ToStringSet<TSet>(
        List<string> numbers,
        Func<int, TSet> factory,
        string? dataMember
    )
        where TSet : ICollection<string>
    {
        var span = CollectionsMarshal.AsSpan(numbers);
        var set = factory(span.Length);

        foreach (var @string in span)
        {
            if (@string is null)
                throw ExceptionHelper.NotNull($"{dataMember}[UNKNOWN]");

            set.Add(@string);
        }

        return set;
    }

    private static TSet ToNullableStringSet<TSet>(
        List<string?> numbers,
        Func<int, TSet> factory,
        string? _
    )
        where TSet : ICollection<string?>
    {
        var span = CollectionsMarshal.AsSpan(numbers);
        var set = factory(span.Length);

        foreach (var @string in span)
            set.Add(@string);

        return set;
    }

    private static TSet ToNumberSet<TNumber, TSet>(
        List<string> numbers,
        Func<int, TSet> factory,
        string? dataMember
    )
        where TSet : ICollection<TNumber>
        where TNumber : struct, INumber<TNumber>
    {
        var span = CollectionsMarshal.AsSpan(numbers);
        var set = factory(span.Length);

        foreach (var number in span)
        {
            if (number is null)
                throw ExceptionHelper.NotNull($"{dataMember}[UNKNOWN]");

            set.Add(ParseNumber<TNumber>(number, dataMember));
        }

        return set;
    }

    private static TSet ToNullableNumberSet<TNumber, TSet>(
        List<string?> numbers,
        Func<int, TSet> factory,
        string? dataMember
    )
        where TSet : ICollection<TNumber?>
        where TNumber : struct, INumber<TNumber>
    {
        var span = CollectionsMarshal.AsSpan(numbers);
        var set = factory(span.Length);

        foreach (var number in span)
        {
            if (number is null)
                set.Add(null);
            else
                set.Add(ParseNumber<TNumber>(number, dataMember));
        }

        return set;
    }

    private static TNumber ParseNumber<TNumber>(string number, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return TNumber.TryParse(number, CultureInfo.InvariantCulture, out var result)
            ? result
            : throw ExceptionHelper.NotReadable($"{dataMember}[UNKNOWN]");
    }

    public static ISet<string> ToStringISet(List<string> ss, string? dataMember)
    {
        return ToStringSet<HashSet<string>>(ss, i => new HashSet<string>(i), dataMember);
    }

    public static IReadOnlySet<string> ToStringIReadOnlySet(List<string> ss, string? dataMember)
    {
        return ToStringSet<HashSet<string>>(ss, i => new HashSet<string>(i), dataMember);
    }

    public static HashSet<string> ToStringHashSet(List<string> ss, string? dataMember)
    {
        return ToStringSet<HashSet<string>>(ss, i => new HashSet<string>(i), dataMember);
    }

    public static ISet<string?> ToNullableStringISet(List<string?> ss, string? dataMember)
    {
        return ToNullableStringSet<HashSet<string?>>(ss, i => new HashSet<string?>(i), dataMember);
    }

    public static IReadOnlySet<string?> ToNullableStringIReadOnlySet(List<string?> ss, string? dataMember)
    {
        return ToNullableStringSet<HashSet<string?>>(ss, i => new HashSet<string?>(i), dataMember);
    }

    public static HashSet<string?> ToNullableStringHashSet(List<string?> ss, string? dataMember)
    {
        return ToNullableStringSet<HashSet<string?>>(ss, i => new HashSet<string?>(i), dataMember);
    }

    public static SortedSet<string?> ToNullableStringSortedSet(List<string?> ss, string? _)
    {
        var span = CollectionsMarshal.AsSpan(ss);
        var set = new SortedSet<string?>();
        foreach (var se in span)
            set.Add(se);

        return set;
    }

    public static SortedSet<string> ToStringSortedSet(List<string> ss, string? dataMember)
    {
        var span = CollectionsMarshal.AsSpan(ss);
        var set = new SortedSet<string>();
        foreach (var se in span)
        {
            if (se is null)
                throw ExceptionHelper.NotNull($"{dataMember}[UNKNOWN]");

            set.Add(se);
        }

        return set;
    }

    public static ISet<TNumber> ToNumberISet<TNumber>(List<string> ns, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNumberSet<TNumber, HashSet<TNumber>>(ns, i => new HashSet<TNumber>(i), dataMember);
    }

    public static IReadOnlySet<TNumber> ToNumberIReadOnlySet<TNumber>(List<string> ns, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNumberSet<TNumber, HashSet<TNumber>>(ns, i => new HashSet<TNumber>(i), dataMember);
    }

    public static HashSet<TNumber> ToNumberHashSet<TNumber>(List<string> ss, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNumberSet<TNumber, HashSet<TNumber>>(ss, i => new HashSet<TNumber>(i), dataMember);
    }

    public static SortedSet<TNumber> ToNumberSortedSet<TNumber>(List<string> ns, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        var span = CollectionsMarshal.AsSpan(ns);
        var set = new SortedSet<TNumber>();
        foreach (var se in span)
        {
            if (se is null)
                throw ExceptionHelper.NotNull($"{dataMember}[UNKNOWN]");

            set.Add(ParseNumber<TNumber>(se, dataMember));
        }

        return set;
    }

    public static ISet<TNumber?> ToNullableNumberISet<TNumber>(List<string?> ns, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNullableNumberSet<TNumber, HashSet<TNumber?>>(ns, i => new HashSet<TNumber?>(i), dataMember);
    }

    public static IReadOnlySet<TNumber?> ToNullableNumberIReadOnlySet<TNumber>(List<string?> ns, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNullableNumberSet<TNumber, HashSet<TNumber?>>(ns, i => new HashSet<TNumber?>(i), dataMember);
    }

    public static HashSet<TNumber?> ToNullableNumberHashSet<TNumber>(List<string?> ns, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNullableNumberSet<TNumber, HashSet<TNumber?>>(ns, i => new HashSet<TNumber?>(i), dataMember);
    }

    public static SortedSet<TNumber?> ToNullableNumberSortedSet<TNumber>(List<string?> ns, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return new SortedSet<TNumber?>(ns.Select(x => x is null ? (TNumber?)null : ParseNumber<TNumber>(x, dataMember)));
    }

    public static ILookup<string, T> ToLookup<T, TArgument>(
        Dictionary<string, AttributeValue> dictionary,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, string, T> resultSelector
    )
    {
        return Iterator(dictionary, argument, dataMember, resultSelector)
            .ToLookup(static x => x.Key, static x => x.Value);

        static IEnumerable<KeyValuePair<string, T>> Iterator(
            Dictionary<string, AttributeValue> dictionary,
            TArgument argument,
            string? dataMember,
            Func<AttributeValue, TArgument, string, T> resultSelector
        )
        {
            foreach (var (key, value) in dictionary)
            {
                var elements = value.L is { Count: > 0 } list ? list : EmptyOrThrow(value.L, value.IsLSet, value, $"{dataMember}[{key}]");
                for (var i = 0; i < elements.Count; i++)
                    yield return new KeyValuePair<string, T>(key, resultSelector(elements[i], argument, $"{dataMember}[{key}][{i}]"));
            }
        }
    }

    public static AttributeValue FromLookup<T, TArgument>(
        ILookup<string, T> lookup,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, string?, AttributeValue> resultSelector
    )
    {
        var attributeValues = new Dictionary<string, AttributeValue>(lookup.Count);

        foreach (var grouping in lookup)
            attributeValues[grouping.Key] =
                FromEnumerable(grouping, argument, $"{dataMember}[{grouping.Key}]", resultSelector);

        return ToMap(attributeValues);
    }

    public static Dictionary<string, T> ToDictionary<T, TArgument>(
        IReadOnlyDictionary<string, AttributeValue> dictionary,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, string?, T> resultSelector)
    {
        if (dictionary.Count is 0)
            return [];

        var elements = new Dictionary<string, T>(dictionary.Count);

        foreach (var (key, value) in dictionary)
            elements[key] = Convert(value, argument, dataMember, key, resultSelector);

        return elements;
    }

    public static AttributeValue FromArray<T, TArgument>(
        T[] array,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, string?, AttributeValue> resultSelector)
    {
        var span = array.AsSpan();
        if (span.Length is 0)
            return new AttributeValue { IsLSet = true };
        var attributeValues = new List<AttributeValue>(span.Length);
        for (var i = 0; i < span.Length; i++)
            attributeValues.Add(Convert(span[i], argument, dataMember, i, resultSelector));

        return ToElements(attributeValues);
    }

    public static AttributeValue FromList<T, TArgument>(
        List<T> list,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, string?, AttributeValue> resultSelector)
    {
        var span = CollectionsMarshal.AsSpan(list);
        if (span.Length is 0)
            return new AttributeValue { IsLSet = true };

        var attributeValues = new List<AttributeValue>(span.Length);
        for (var i = 0; i < span.Length; i++)
            attributeValues.Add(Convert(span[i], argument, dataMember, i, resultSelector));

        return ToElements(attributeValues);
    }

    public static AttributeValue FromEnumerable<T, TArgument>(
        IEnumerable<T> enumerable,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, string?, AttributeValue> resultSelector)
    {
        if (enumerable.TryGetNonEnumeratedCount(out var count) is false)
            return ToElements([..enumerable.Select((element, i) => Convert(element, argument, dataMember, i, resultSelector))]);

        if (count == 0)
            return new AttributeValue { IsLSet = true };

        var list = new List<AttributeValue>(count);
        foreach (var (element, i) in enumerable.Select((x, y) => (x, y)))
            list.Add(Convert(element, argument, dataMember, i, resultSelector));

        return ToElements(list);
    }

    public static List<TResult> ToList<TResult, TArgument>(
        List<AttributeValue> attributeValues,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, string?, TResult> resultSelector
    )
    {
        var span = CollectionsMarshal.AsSpan(attributeValues);
        if (span.Length is 0)
            return [];

        var elements = new List<TResult>(span.Length);
        for (var i = 0; i < span.Length; i++)
            elements.Add(Convert(span[i], argument, dataMember, i, resultSelector));

        return elements;
    }

    public static IEnumerable<TResult> ToEnumerable<TResult, TArgument>(
        List<AttributeValue> attributeValues,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, string?, TResult> resultSelector
    )
    {
        return attributeValues.Count is 0
            ? []
            : Iterator(attributeValues, argument, dataMember, resultSelector);

        static IEnumerable<TResult> Iterator(
            List<AttributeValue> list,
            TArgument argument,
            string? dataMember,
            Func<AttributeValue, TArgument, string?, TResult> resultSelector
        )
        {
            for (var i = 0; i < list.Count; i++)
                yield return Convert(list[i], argument, dataMember, i, resultSelector);
        }
    }

    public static TResult[] ToArray<TResult, TArgument>(
        List<AttributeValue> attributeValues,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, string?, TResult> resultSelector
    )
    {
        var span = CollectionsMarshal.AsSpan(attributeValues);
        if (span.Length is 0)
            return [];

        var elements = new TResult[span.Length];
        for (var i = 0; i < span.Length; i++)
            elements[i] = Convert(span[i], argument, dataMember, i, resultSelector);

        return elements;
    }
#pragma warning restore CS1591
}