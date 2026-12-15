using RYAP.Core;

namespace RYAP.UnitTests.Core;

public sealed class TellerNamesTests
{
    private const string ThreeWords = "Anne Marie Bonny";
    private const string WithSuffix = "Edward Teach Jr.";
    private const string OneWord = "Anonymous";
    private const string Initial = "Jack S. Rackham";

    [Theory]
    [InlineData(ThreeWords, "Bonny")]
    [InlineData(WithSuffix, "Teach")]
    [InlineData(OneWord, OneWord)]
    [InlineData(Initial, "Rackham")]
    [InlineData("  ", "")]
    public void LastName_IsTheLastWordBeforeAnySuffix(string name, string expected)
    {
        TellerNames.LastName(name).ShouldBe(expected);
    }

    [Theory]
    [InlineData(ThreeWords, "Bonny, Anne Marie")]
    [InlineData(WithSuffix, "Teach, Edward Jr.")]
    [InlineData(OneWord, OneWord)]
    [InlineData(Initial, "Rackham, Jack S.")]
    public void LastNameFirst_PutsTheLastNameFirst(string name, string expected)
    {
        TellerNames.LastNameFirst(name).ShouldBe(expected);
    }

    [Fact]
    public void ByLastName_SortsByLastNameThenTheRest()
    {
        string[] names = [Initial, "mary read", ThreeWords, OneWord, "Anne Read"];

        var sorted = names.Order(TellerNames.ByLastName).ToList();

        sorted.ShouldBe([OneWord, ThreeWords, Initial, "Anne Read", "mary read"]);
    }
}
