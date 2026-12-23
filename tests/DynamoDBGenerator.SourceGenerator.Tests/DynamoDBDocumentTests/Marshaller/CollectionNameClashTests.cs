using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller]
public partial class CollectionNameClashTests
{
    public Dictionary<string, int>? Translation { get; set; }
    public Exercise<int>? Workout { get; set; }

    [Fact]
    public void Marshall_TypesNamedLikeCollections_RoundTrips()
    {
        var element = new CollectionNameClashTests
        {
            Translation = new Dictionary<string, int> { Word = "1", Meaning = 2 },
            Workout = new Exercise<int> { Repetitions = 3, Load = 4 }
        };

        CollectionNameClashTestsMarshaller
            .Unmarshall(CollectionNameClashTestsMarshaller.Marshall(element))
            .Should()
            .BeEquivalentTo(element);
    }

    public class Dictionary<TWord, TMeaning>
    {
        public TWord? Word { get; set; }
        public TMeaning? Meaning { get; set; }
    }

    public interface ISet
    {
        int Repetitions { get; }
    }

    public class Exercise<TLoad> : ISet
    {
        public int Repetitions { get; set; }
        public TLoad? Load { get; set; }
    }
}
