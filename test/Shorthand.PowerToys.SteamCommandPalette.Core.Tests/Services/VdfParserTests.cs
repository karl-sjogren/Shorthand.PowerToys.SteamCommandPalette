using Shorthand.PowerToys.SteamCommandPalette.Core.Services;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Tests.Services;

public class VdfParserTests {
    [Fact]
    public void Parse_NestedSections_ReturnsTree() {
        // Arrange
        var content = """
            "root"
            {
                "first"    "1"
                "section"
                {
                    "second"    "2"
                }
            }
            """;

        // Act
        var result = VdfParser.Parse(content);

        // Assert
        result.ShouldNotBeNull();
        result.Name.ShouldBe("root");
        result.GetValue("FIRST").ShouldBe("1");
        result.Children[1].GetValue("second").ShouldBe("2");
    }

    [Theory]
    [InlineData("""G:\\Steam""", """G:\Steam""")]
    [InlineData("""The \"Best\" Game""", """The "Best" Game""")]
    [InlineData("""C:\\new\\temp""", """C:\new\temp""")]
    [InlineData("Curly {braces}", "Curly {braces}")]
    [InlineData("", "")]
    public void Parse_SpecialCharacters_ReturnsUnescapedValue(string raw, string expected) {
        // Act
        var result = VdfParser.Parse($$"""
            "root" { "value" "{{raw}}" }
            """);

        // Assert
        result.ShouldNotBeNull();
        result.GetValue("value").ShouldBe(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not a vdf file")]
    [InlineData("""{ "a" "b" }""")]
    [InlineData(""" "root" { "a" "b" """)]
    [InlineData(""" "root" { "a" } """)]
    [InlineData(""" "root" { } } """)]
    public void Parse_MalformedContent_ReturnsNull(string content) {
        // Act
        var result = VdfParser.Parse(content);

        // Assert
        result.ShouldBeNull();
    }
}
