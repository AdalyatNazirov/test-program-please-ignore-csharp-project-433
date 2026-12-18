namespace App.Tests;

public class DifferTests
{
    private static string Fixture(string filename) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", filename);

    private static string Expected(string format) =>
        File.ReadAllText(Fixture($"result.{format}.txt")).TrimEnd();

    [Theory]
    [InlineData("json")]
    public void GeneratesStylishByDefault(string extensionInput)
    {
        var result = Differ.Generate(
            Fixture($"./packages1.{extensionInput}"),
            Fixture($"./packages2.{extensionInput}")
        );

        Assert.Equal(Expected("stylish"), result);
    }

    [Theory]
    [InlineData("json")]
    public void GeneratesStylish(string extensionInput)
    {
        var result = Differ.Generate(
            Fixture($"./packages1.{extensionInput}"),
            Fixture($"./packages2.{extensionInput}"),
            "stylish"
        );

        Assert.Equal(Expected("stylish"), result);
    }
}
