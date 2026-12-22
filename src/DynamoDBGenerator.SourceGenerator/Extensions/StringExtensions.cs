using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Extensions;

public static class StringExtensions
{
    public static string ToEscapedIdentifier(this string str) =>
        SyntaxFacts.GetKeywordKind(str) is SyntaxKind.None && SyntaxFacts.GetContextualKeywordKind(str) is SyntaxKind.None ? str : $"@{str}";

    public static IEnumerable<string> ScopeTo(this IEnumerable<string> content, string header) =>
        CreateScope(header, content);

    public static IEnumerable<string> CreateScope(this string header, IEnumerable<string> content) => content
        .Select(x => $"    {x}")
        .Prepend("{")
        .Prepend(header)
        .Append("}");

    public static IEnumerable<string> CreateScope(this string header, string content)
    {
        yield return header;
        yield return "{";

        yield return $"    {content}";

        yield return "}";
    }

    public static IEnumerable<string> CreateScope(this string header, string content, string second)
    {
        yield return header;
        yield return "{";

        yield return $"    {content}";
        yield return $"    {second}";

        yield return "}";
    }

    /// <summary>
    /// Turns the full name of a type into an identifier that no other type has.
    /// </summary>
    public static string ToUniqueIdentifier(this string typeName) => string.Concat(
        typeName
            .Replace("global::", null)
            .Select(x => x is '.' ? "_" : char.IsLetterOrDigit(x) ? $"{x}" : $"_{(int)x:X}_")
    );

    public static string ToAlphaNumericMethodName(this string txt)
    {
        var index = 0;

        Span<char> arr = stackalloc char[txt.Length];
        foreach (var c in txt.AsSpan())
            if (char.IsLetter(c) || (index > 0 && char.IsNumber(c)))
                arr[index++] = c;

        return arr.Slice(0, index).ToString();
    }
}