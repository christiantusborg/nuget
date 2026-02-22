namespace QuVian.SharedLibrary.Extensions.StringExtensions.Tests;

public class StringExtensionCapitalizeTests
{
    [Theory]
    [InlineData("hello", "Hello")]
    [InlineData("world", "World")]
    [InlineData("c#", "C#")]
    [InlineData("Hello", "Hello")] // Already capitalized
    [InlineData("a", "A")] // Single character
    [InlineData("Z", "Z")] // Single capitalized character
    [InlineData(".net", ".net")] // Non-alphabetic start
    [InlineData("123abc", "123abc")] // Number prefix
    public void Capitalize_ValidInputs_ReturnsExpected(string input, string expected)
    {
        // Act
        var result = input.Capitalize();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Capitalize_EmptyString_ReturnsEmpty()
    {
        // Arrange
        string input = "";

        // Act
        var result = input.Capitalize();

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void Capitalize_NullString_ThrowsArgumentNullException()
    {
        // Arrange
        string? input = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => input!.Capitalize());
    }
}