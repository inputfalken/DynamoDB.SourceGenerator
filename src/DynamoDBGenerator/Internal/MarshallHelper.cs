using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Converters;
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
    public static AttributeValue Null => new() { NULL = true };

    // The SDK sends empty collections without their type when AWSConfigs.InitializeCollections is true, unless they are marked as set.
    [return: NotNullIfNotNull(nameof(dict))]
    public static AttributeValue? ToAttributeValue(Dictionary<string, AttributeValue>? dict) => dict switch
    {
        null => null,
        { Count: 0 } => new AttributeValue { IsMSet = true },
        _ => new AttributeValue { M = dict }
    };

    public static void SetIfNotNull(Dictionary<string, AttributeValue> attributeValues, string attributeName, AttributeValue? attributeValue)
    {
        if (attributeValue is not null)
            attributeValues[attributeName] = attributeValue;
    }

    private static TResult Convert<T, TArgument, TPosition, TResult>(
        T element,
        TArgument argument,
        string? dataMember,
        TPosition position,
        Func<T, TArgument, TResult> resultSelector
    )
    {
        try
        {
            return resultSelector(element, argument);
        }
        // Creating the name for every element takes longer than converting it, so the position is only added to errors.
        catch (DynamoDBMarshallingException e) when (IsWithoutDataMember(e))
        {
            throw AtPosition(e, dataMember, position);
        }
    }

    private static bool IsWithoutDataMember(DynamoDBMarshallingException e) => e.MemberName is ExceptionHelper.UnknownMember or ['[', ..];

    private static DynamoDBMarshallingException AtPosition<TPosition>(DynamoDBMarshallingException e, string? dataMember, TPosition position) =>
        new($"{dataMember}[{position}]{(e.MemberName is ExceptionHelper.UnknownMember ? null : e.MemberName)}", e.Reason);

    public static AttributeValue Write<TConverter, T>(TConverter converter, T element, string? dataMember)
        where TConverter : IValueTypeConverter<T>
        where T : struct
    {
        try
        {
            return converter.Write(element);
        }
        catch (DynamoDBMarshallingException e) when (dataMember is not null && e.MemberName is ExceptionHelper.UnknownMember)
        {
            throw new DynamoDBMarshallingException(dataMember, e.Reason);
        }
    }

    public static AttributeValue FromNumber<T>(T number) where T : struct, IBinaryInteger<T> => new() { N = number.ToString(null, CultureInfo.InvariantCulture) };

    public static TEnum? ToEnumFromNumber<TEnum, TNumber>(AttributeValue attributeValue)
        where TEnum : struct, Enum
        where TNumber : struct, IBinaryInteger<TNumber>
    {
        if (TNumber.TryParse(attributeValue.N, CultureInfo.InvariantCulture, out var number))
            return Unsafe.BitCast<TNumber, TEnum>(number);

        // Earlier versions saved large `uint` values as negative numbers.
        return typeof(TNumber) == typeof(uint) && int.TryParse(attributeValue.N, CultureInfo.InvariantCulture, out var negative)
            ? Unsafe.BitCast<int, TEnum>(negative)
            : null;
    }

    public static AttributeValue FromLowerCaseEnum<T>(T value) where T : struct, Enum =>
        new() { S = LowerCaseNames<T>.Values.TryGetValue(value, out var name) ? name : value.ToString().ToLowerInvariant() };

    public static AttributeValue FromUpperCaseEnum<T>(T value) where T : struct, Enum =>
        new() { S = UpperCaseNames<T>.Values.TryGetValue(value, out var name) ? name : value.ToString().ToUpperInvariant() };

    public static T? ToEnumFromName<T>(AttributeValue attributeValue, bool ignoreCase) where T : struct, Enum =>
        Enum.TryParse<T>(attributeValue.S, ignoreCase, out var value) ? value : null;

    private static class LowerCaseNames<T> where T : struct, Enum
    {
        internal static readonly Dictionary<T, string> Values = Enum.GetValues<T>().Distinct().ToDictionary(static x => x, static x => x.ToString().ToLowerInvariant());
    }

    private static class UpperCaseNames<T> where T : struct, Enum
    {
        internal static readonly Dictionary<T, string> Values = Enum.GetValues<T>().Distinct().ToDictionary(static x => x, static x => x.ToString().ToUpperInvariant());
    }

    public static IEnumerable<KeyValuePair<string, string>> UsedNames(string?[] placeholders, KeyValuePair<string, string>[] names)
    {
        for (var i = 0; i < names.Length; i++)
            if (placeholders[i] is not null)
                yield return names[i];
    }

    // The last placeholder is for the object itself, and those of members with their own tracker are never set.
    public static IEnumerable<KeyValuePair<string, AttributeValue>> ValuesOfNull(string?[] placeholders, bool usesNestedMembers, string dataMember)
    {
        if (usesNestedMembers || placeholders.AsSpan(..^1).ContainsAnyExcept((string?)null))
            throw ExceptionHelper.MembersOfNull(dataMember);

        if (placeholders[^1] is { } placeholder)
            yield return new KeyValuePair<string, AttributeValue>(placeholder, Null);
    }

    internal static string? ToNumberOrNull<T>(T number)
        where T : struct, INumber<T>
    {
        var isStorable = number switch
        {
            double x => IsStorable(x),
            float x => IsStorable(x),
            _ => true
        };

        return isStorable ? number.ToString(null, CultureInfo.InvariantCulture) : null;

        // https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/Constraints.html#limits-data-types-numbers
        static bool IsStorable(double number) => double.Abs(number) is 0 or (>= 1E-130 and < 1E+126);
    }

    public static AttributeValue? GetAttributeValueOrNull(Dictionary<string, AttributeValue> dict, string key)
    {
        return dict.TryGetValue(key, out var attributeValue) ? attributeValue : null;
    }

    public static Dictionary<string, AttributeValue>? GetMapOrNull(AttributeValue? attributeValue, string? dataMember)
    {
        return IsNullOrEmpty(attributeValue) ? null : MapOrThrow(attributeValue, dataMember);
    }

    public static Dictionary<string, AttributeValue> GetMap(AttributeValue? attributeValue, string? dataMember)
    {
        return GetMapOrNull(attributeValue, dataMember) ?? throw ExceptionHelper.NotNull(dataMember);
    }

    private static Dictionary<string, AttributeValue> MapOrThrow(AttributeValue? attributeValue, string? dataMember) =>
        attributeValue?.M is { Count: > 0 } map ? map : EmptyOrThrow(attributeValue?.M, attributeValue?.IsMSet is true, attributeValue, dataMember);

    private static List<AttributeValue> ListOrThrow(AttributeValue? attributeValue, string? dataMember) =>
        attributeValue?.L is { Count: > 0 } list ? list : EmptyOrThrow(attributeValue?.L, attributeValue?.IsLSet is true, attributeValue, dataMember);

    private static List<string> StringSetOrThrow(AttributeValue? attributeValue, string? dataMember) =>
        attributeValue?.SS is { Count: > 0 } strings ? strings : EmptyOrThrow(attributeValue?.SS, attributeValue?.IsSSSet is true, attributeValue, dataMember);

    private static List<string> NumberSetOrThrow(AttributeValue? attributeValue, string? dataMember) =>
        attributeValue?.NS is { Count: > 0 } numbers ? numbers : EmptyOrThrow(attributeValue?.NS, attributeValue?.IsNSSet is true, attributeValue, dataMember);

    // With AWSConfigs.InitializeCollections, unset collections are empty too, and so are those that were set by hand.
    private static T EmptyOrThrow<T>(T? collection, bool isSet, AttributeValue? attributeValue, string? dataMember) where T : class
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
        Func<T, TArgument, AttributeValue> resultSelector)
    {
        if (dictionary.TryGetNonEnumeratedCount(out var count) && count is 0)
            return new AttributeValue { IsMSet = true };

        // The enumerator of the most common type is a struct, which is slower when it is used through the interface.
        return dictionary.GetType() == typeof(Dictionary<string, T>)
            ? FromEntries<T, TArgument, Dictionary<string, T>.Enumerator>(((Dictionary<string, T>)dictionary).GetEnumerator(), count, argument, dataMember, resultSelector)
            : FromEntries<T, TArgument, IEnumerator<KeyValuePair<string, T>>>(dictionary.GetEnumerator(), count, argument, dataMember, resultSelector);
    }

    private static AttributeValue FromEntries<T, TArgument, TEnumerator>(
        TEnumerator entries,
        int count,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, AttributeValue> resultSelector)
        where TEnumerator : IEnumerator<KeyValuePair<string, T>>
    {
        var attributeValues = new Dictionary<string, AttributeValue>(count);
        using (entries)
        {
            while (entries.MoveNext())
            {
                var (key, value) = entries.Current;
                attributeValues[key] = Convert(value, argument, dataMember, key, resultSelector);
            }
        }

        return ToAttributeValue(attributeValues);
    }

    public static AttributeValue FromNullableNumberSet<T>(IEnumerable<T?> numbers, string? dataMember)
        where T : struct, INumber<T>
    {
        var list = CreateSetList(numbers);
        foreach (var number in numbers)
        {
            var value = number ?? throw ExceptionHelper.SetContainsNull(dataMember);
            list.Add(ToNumberOrNull(value) ?? throw ExceptionHelper.NumberOutOfRange(ExceptionHelper.UnknownElementOf(dataMember), value));
        }

        return new AttributeValue { NS = EnsureNotEmpty(list, dataMember) };
    }

    public static AttributeValue FromNumberSet<T>(IEnumerable<T> numbers, string? dataMember)
        where T : struct, INumber<T>
    {
        var list = CreateSetList(numbers);
        if (numbers.GetType() == typeof(HashSet<T>))
            AddNumbers<T, HashSet<T>.Enumerator>(list, ((HashSet<T>)numbers).GetEnumerator(), dataMember);
        else
            AddNumbers<T, IEnumerator<T>>(list, numbers.GetEnumerator(), dataMember);

        return new AttributeValue { NS = EnsureNotEmpty(list, dataMember) };
    }

    private static void AddNumbers<T, TEnumerator>(List<string> list, TEnumerator numbers, string? dataMember)
        where T : struct, INumber<T>
        where TEnumerator : IEnumerator<T>
    {
        using (numbers)
        {
            while (numbers.MoveNext())
                list.Add(ToNumberOrNull(numbers.Current) ?? throw ExceptionHelper.NumberOutOfRange(ExceptionHelper.UnknownElementOf(dataMember), numbers.Current));
        }
    }

    public static AttributeValue FromStringSet(IEnumerable<string?> strings, string? dataMember)
    {
        var list = CreateSetList(strings);
        foreach (var @string in strings)
            list.Add(@string ?? throw ExceptionHelper.SetContainsNull(dataMember));

        return new AttributeValue { SS = EnsureNotEmpty(list, dataMember) };
    }

    private static List<string> CreateSetList<T>(IEnumerable<T> elements) => elements.TryGetNonEnumeratedCount(out var count) ? new List<string>(count) : [];

    private static List<string> EnsureNotEmpty(List<string> list, string? dataMember)
    {
        return list.Count is 0
            ? throw ExceptionHelper.SetIsEmpty(dataMember)
            : list;
    }

    private static TSet ToStringSet<TSet>(
        List<string> numbers,
        TSet set,
        string? dataMember
    )
        where TSet : ICollection<string>
    {
        var span = CollectionsMarshal.AsSpan(numbers);

        foreach (var @string in span)
        {
            if (@string is null)
                throw ExceptionHelper.NotNull(ExceptionHelper.UnknownElementOf(dataMember));

            set.Add(@string);
        }

        return set;
    }

    private static TSet ToNumberSet<TNumber, TSet>(
        List<string> numbers,
        TSet set,
        string? dataMember
    )
        where TSet : ICollection<TNumber>
        where TNumber : struct, INumber<TNumber>
    {
        var span = CollectionsMarshal.AsSpan(numbers);

        foreach (var number in span)
        {
            if (number is null)
                throw ExceptionHelper.NotNull(ExceptionHelper.UnknownElementOf(dataMember));

            set.Add(ParseNumber<TNumber>(number, dataMember));
        }

        return set;
    }

    private static TSet ToNullableNumberSet<TNumber, TSet>(
        List<string> numbers,
        TSet set,
        string? dataMember
    )
        where TSet : ICollection<TNumber?>
        where TNumber : struct, INumber<TNumber>
    {
        var span = CollectionsMarshal.AsSpan(numbers);

        foreach (string? number in span)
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
        return TNumber.TryParse(number, CultureInfo.InvariantCulture, out var result) && TNumber.IsFinite(result)
            ? result
            : throw ExceptionHelper.NotReadable(ExceptionHelper.UnknownElementOf(dataMember));
    }

    public static HashSet<string> ToStringHashSet(AttributeValue? attributeValue, string? dataMember)
    {
        var ss = StringSetOrThrow(attributeValue, dataMember);
        return ToStringSet(ss, new HashSet<string>(ss.Count), dataMember);
    }

    public static HashSet<string?> ToNullableStringHashSet(AttributeValue? attributeValue, string? dataMember)
    {
        return new HashSet<string?>(StringSetOrThrow(attributeValue, dataMember));
    }

    public static SortedSet<string?> ToNullableStringSortedSet(AttributeValue? attributeValue, string? dataMember)
    {
        return new SortedSet<string?>(StringSetOrThrow(attributeValue, dataMember), StringComparer.Ordinal);
    }

    public static SortedSet<string> ToStringSortedSet(AttributeValue? attributeValue, string? dataMember)
    {
        return ToStringSet(StringSetOrThrow(attributeValue, dataMember), new SortedSet<string>(StringComparer.Ordinal), dataMember);
    }

    public static HashSet<TNumber> ToNumberHashSet<TNumber>(AttributeValue? attributeValue, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        var ns = NumberSetOrThrow(attributeValue, dataMember);
        return ToNumberSet<TNumber, HashSet<TNumber>>(ns, new HashSet<TNumber>(ns.Count), dataMember);
    }

    public static SortedSet<TNumber> ToNumberSortedSet<TNumber>(AttributeValue? attributeValue, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNumberSet<TNumber, SortedSet<TNumber>>(NumberSetOrThrow(attributeValue, dataMember), [], dataMember);
    }

    public static HashSet<TNumber?> ToNullableNumberHashSet<TNumber>(AttributeValue? attributeValue, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        var ns = NumberSetOrThrow(attributeValue, dataMember);
        return ToNullableNumberSet<TNumber, HashSet<TNumber?>>(ns, new HashSet<TNumber?>(ns.Count), dataMember);
    }

    public static SortedSet<TNumber?> ToNullableNumberSortedSet<TNumber>(AttributeValue? attributeValue, string? dataMember)
        where TNumber : struct, INumber<TNumber>
    {
        return ToNullableNumberSet<TNumber, SortedSet<TNumber?>>(NumberSetOrThrow(attributeValue, dataMember), [], dataMember);
    }

    public static ILookup<string, T> ToLookup<T, TArgument>(
        AttributeValue? attributeValue,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, T> resultSelector
    )
    {
        return Iterator(MapOrThrow(attributeValue, dataMember), argument, dataMember, resultSelector)
            .ToLookup(static x => x.Key, static x => x.Value);

        static IEnumerable<KeyValuePair<string, T>> Iterator(
            Dictionary<string, AttributeValue> dictionary,
            TArgument argument,
            string? dataMember,
            Func<AttributeValue, TArgument, T> resultSelector
        )
        {
            foreach (var (key, value) in dictionary)
            {
                var elementsMember = $"{dataMember}[{key}]";
                var elements = ListOrThrow(value, elementsMember);
                for (var i = 0; i < elements.Count; i++)
                    yield return new KeyValuePair<string, T>(key, Convert(elements[i], argument, elementsMember, i, resultSelector));
            }
        }
    }

    public static AttributeValue FromLookup<T, TArgument>(
        ILookup<string, T> lookup,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, AttributeValue> resultSelector
    )
    {
        var attributeValues = new Dictionary<string, AttributeValue>(lookup.Count);

        foreach (var grouping in lookup)
            attributeValues[grouping.Key ?? throw ExceptionHelper.KeyIsNull(dataMember)] =
                Convert(grouping, (argument, resultSelector), dataMember, grouping.Key, static (elements, x) => FromSequence(elements, x.argument, null, x.resultSelector));

        return ToAttributeValue(attributeValues);
    }

    public static Dictionary<string, T> ToDictionary<T, TArgument>(
        AttributeValue? attributeValue,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, T> resultSelector)
    {
        var dictionary = MapOrThrow(attributeValue, dataMember);
        var elements = new Dictionary<string, T>(dictionary.Count);

        foreach (var (key, value) in dictionary)
            elements[key] = Convert(value, argument, dataMember, key, resultSelector);

        return elements;
    }

    public static AttributeValue FromList<T, TArgument>(
        List<T> list,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, AttributeValue> resultSelector)
    {
        return FromSpan(CollectionsMarshal.AsSpan(list), argument, dataMember, resultSelector);
    }

    private static AttributeValue FromSpan<T, TArgument>(
        ReadOnlySpan<T> span,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, AttributeValue> resultSelector)
    {
        if (span.Length is 0)
            return new AttributeValue { IsLSet = true };

        var attributeValues = new List<AttributeValue>(span.Length);
        var i = 0;
        try
        {
            for (; i < span.Length; i++)
                attributeValues.Add(resultSelector(span[i], argument));
        }
        catch (DynamoDBMarshallingException e) when (IsWithoutDataMember(e))
        {
            throw AtPosition(e, dataMember, i);
        }

        return new AttributeValue { L = attributeValues };
    }

    public static AttributeValue FromEnumerable<T, TArgument>(
        IEnumerable<T> enumerable,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, AttributeValue> resultSelector)
    {
        // `AsSpan` does not allow an array of a derived type.
        if (enumerable is T[] array)
            return FromSpan(array, argument, dataMember, resultSelector);

        // A type that inherits the list can enumerate other elements.
        if (enumerable.GetType() == typeof(List<T>))
            return FromList((List<T>)enumerable, argument, dataMember, resultSelector);

        return FromSequence(enumerable, argument, dataMember, resultSelector);
    }

    private static AttributeValue FromSequence<T, TArgument>(
        IEnumerable<T> enumerable,
        TArgument argument,
        string? dataMember,
        Func<T, TArgument, AttributeValue> resultSelector)
    {
        if (enumerable.TryGetNonEnumeratedCount(out var count) && count is 0)
            return new AttributeValue { IsLSet = true };

        var list = new List<AttributeValue>(count);
        foreach (var element in enumerable)
            list.Add(Convert(element, argument, dataMember, list.Count, resultSelector));

        return list.Count is 0 ? new AttributeValue { IsLSet = true } : new AttributeValue { L = list };
    }

    public static List<TResult> ToList<TResult, TArgument>(
        AttributeValue? attributeValue,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, TResult> resultSelector
    )
    {
        var span = CollectionsMarshal.AsSpan(ListOrThrow(attributeValue, dataMember));
        var elements = new List<TResult>(span.Length);
        var i = 0;
        try
        {
            for (; i < span.Length; i++)
                elements.Add(resultSelector(span[i], argument));
        }
        catch (DynamoDBMarshallingException e) when (IsWithoutDataMember(e))
        {
            throw AtPosition(e, dataMember, i);
        }

        return elements;
    }

    public static TResult[] ToArray<TResult, TArgument>(
        AttributeValue? attributeValue,
        TArgument argument,
        string? dataMember,
        Func<AttributeValue, TArgument, TResult> resultSelector
    )
    {
        var span = CollectionsMarshal.AsSpan(ListOrThrow(attributeValue, dataMember));
        if (span.Length is 0)
            return [];

        var elements = new TResult[span.Length];
        var i = 0;
        try
        {
            for (; i < span.Length; i++)
                elements[i] = resultSelector(span[i], argument);
        }
        catch (DynamoDBMarshallingException e) when (IsWithoutDataMember(e))
        {
            throw AtPosition(e, dataMember, i);
        }

        return elements;
    }
#pragma warning restore CS1591
}