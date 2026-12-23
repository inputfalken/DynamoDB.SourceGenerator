using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Extensions;

public static class StringExtensions
{
    public static string ToEscapedIdentifier(this string str) =>
        SyntaxFacts.GetKeywordKind(str) is SyntaxKind.None && SyntaxFacts.GetContextualKeywordKind(str) is SyntaxKind.None ? str : $"@{str}";

    public static IEnumerable<string> ScopeTo(this IEnumerable<string> content, string header) =>
        CreateScope(header, content);

    public static IEnumerable<string> CreateScope(this string header, IEnumerable<string> content)
    {
        yield return header;
        yield return "{";

        foreach (var line in content)
            yield return line;

        yield return "}";
    }

    public static IEnumerable<string> CreateScope(this string header, string content) =>
        new[] { header, "{", content, "}" };

    public static IEnumerable<string> CreateScope(this string header, string content, string second) =>
        new[] { header, "{", content, second, "}" };

    public static StringBuilder AppendIndentedLines(this StringBuilder builder, IEnumerable<string> lines)
    {
        var depth = 0;

        foreach (var line in lines)
        {
            if (line is "}" or "};" or ")" or ");")
                depth--;

            builder.Append(builder.Length > 0 ? Constants.NewLine : null).Append(' ', depth * 4).Append(line);

            if (line is "{" or "(")
                depth++;
        }

        return builder;
    }

    public static string ToUniqueIdentifier(this string typeName) => typeName
        .Replace("global::", null)
        .Aggregate(new StringBuilder(), (identifier, x) => x switch
        {
            '.' or ' ' => identifier.Append('_'),
            _ when char.IsLetterOrDigit(x) => identifier.Append(x),
            _ => identifier.AppendFormat(CultureInfo.InvariantCulture, "_{0:X}_", (int)x)
        })
        .ToString();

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