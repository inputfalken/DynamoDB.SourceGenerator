using DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.FrameworkNames;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class FrameworkNameClashTests
{
    [Fact]
    public void Marshall_TypesNamedLikeFrameworkTypes_RoundTrips()
    {
        var element = new FrameworkNamesEntity
        {
            System = "1",
            Amazon = "2",
            Day = DayOfWeek.Friday,
            Children = [new() { Name = "3" }],
            Numbers = { ["4"] = 5 },
            Texts = { "6" }
        };
        var marshaller = FrameworkNamesEntity.FrameworkNamesEntityMarshaller;

        marshaller.Unmarshall(marshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }
}
