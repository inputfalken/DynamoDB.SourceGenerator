namespace DynamoDBGenerator.SourceGenerator.Types;

public readonly struct CodeFactory
{
    public CodeFactory(IEnumerable<string> lines, IEnumerable<TypeIdentifier> dependantTypes)
    {
        _lines = lines;
        _dependantTypes = dependantTypes;
    }

    public CodeFactory(IEnumerable<string> lines)
    {
        _lines = lines;
        _dependantTypes = Enumerable.Empty<TypeIdentifier>();
    }

    /// <summary>
    ///     The code lines.
    /// </summary>
    private readonly IEnumerable<string> _lines;

    /// <summary>
    ///     The types that are <see cref="_lines"/> are dependant on.
    /// </summary>
    private readonly IEnumerable<TypeIdentifier> _dependantTypes;

    public static IEnumerable<string> Create(
        IEnumerable<TypeIdentifier> types,
        Func<TypeIdentifier, string> keySelector,
        Func<TypeIdentifier, CodeFactory> codeSelector
    )
    {
        var handledTypes = new HashSet<string>();

        return types.SelectMany(CreateCode);

        IEnumerable<string> CreateCode(TypeIdentifier type)
        {
            // We already support the type.
            if (handledTypes.Add(keySelector(type)) is false)
                yield break;

            var code = codeSelector(type);

            foreach (var line in code._lines.Concat(code._dependantTypes.SelectMany(CreateCode)))
                yield return line;
        }
    }
}