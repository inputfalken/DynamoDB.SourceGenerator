using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Asserters;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Generics.Sets.Asserters;

public abstract class SetAsserter<TSet, TElement>(
    IEnumerable<TElement> seed,
    Func<IEnumerable<TElement>, TSet> fn
) : MarshalAsserter<Container<TSet>>
    where TSet : IEnumerable<TElement>
{
    private static readonly bool IsStringSet = typeof(TElement) == typeof(string);


    protected override IEnumerable<(Container<TSet> element, Dictionary<string, AttributeValue> attributeValues)>
        Arguments()
    {
        // Null elements are left out when marshalling, so only a seed without them round trips losslessly.
        yield return CreateArguments(seed.Where(x => x is not null));
    }

    protected (Container<TSet> element, Dictionary<string, AttributeValue> attributeValues) CreateArguments(
        IEnumerable<TElement> arg)
    {
        var res = fn(arg);
        if (res is not IReadOnlySet<TElement> or not ISet<TElement>)
            throw new InvalidOperationException(
                $"The type '{nameof(TSet)}' must either one of  'ISet<{nameof(TElement)}>, 'IReadonlySet<{nameof(TElement)}>'.");

        // DynamoDB can store neither a null element in a set nor an empty set: nulls are left out, and an empty
        // set leaves out the whole attribute.
        var elements = res.Where(x => x is not null).Select(x => x!.ToString()!).ToList();
        var attributeValues = new Dictionary<string, AttributeValue>();
        if (elements.Count > 0)
            attributeValues[nameof(Container<TSet>.Element)] = IsStringSet
                ? new AttributeValue { SS = elements }
                : new AttributeValue { NS = elements };

        return (new Container<TSet>(res), attributeValues);
    }

    [Fact]
    public void Marshall_Empty()
    {
        var (text, attributeValues) = CreateArguments(Enumerable.Empty<TElement>());
        MarshallImplementation(text).Should().BeEquivalentTo(attributeValues);
    }

    [Fact]
    public void Unmarshall_Empty()
    {
        var (text, attributeValues) = CreateArguments(Enumerable.Empty<TElement>());
        UnmarshallImplementation(attributeValues).Should().BeEquivalentTo(text);
    }

    [Fact]
    public void Marshall_NullElements_AreLeftOut()
    {
        // The seed may contain nulls (for nullable elements); Arguments() leaves them out.
        var (element, _) = CreateArguments(seed);
        var nonNullCount = seed.Count(x => x is not null);

        var attributeValue = MarshallImplementation(element).Should().ContainKey(nameof(Container<TSet>.Element)).WhoseValue;
        var marshalled = IsStringSet ? attributeValue.SS : attributeValue.NS;
        marshalled.Should().NotContainNulls().And.HaveCount(nonNullCount);
    }

    [Fact]
    public void Unmarshall_MissingAttribute_ShouldBeEmpty()
    {
        UnmarshallImplementation(new Dictionary<string, AttributeValue>())
            .Element.Should().BeEmpty();
    }

    [Fact]
    public void Unmarshall_NullAttribute_ShouldBeEmpty()
    {
        UnmarshallImplementation(new Dictionary<string, AttributeValue>
            {
                [nameof(Container<TSet>.Element)] = new() { NULL = true }
            })
            .Element.Should().BeEmpty();
    }

    [Fact]
    public void Marshall_NoDuplicated_Elements()
    {
        Arguments().Should().AllSatisfy(x =>
        {
            var items = x.element.Element.Concat(x.element.Element).ToList();
            items.Should().HaveCountGreaterThan(0);
            var arguments = CreateArguments(items);

            MarshallImplementation(arguments.element).Should().SatisfyRespectively(x =>
            {
                x.Key.Should().Be(nameof(Container<TSet>.Element));
                if (IsStringSet)
                    x.Value.SS.Should().OnlyHaveUniqueItems();
                else
                    x.Value.NS.Should().OnlyHaveUniqueItems();
            });
        });
    }
}