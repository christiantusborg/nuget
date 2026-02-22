namespace QuVian.SharedLibrary.Extensions.ArrayExtensions.Tests;

/// <summary>
/// Unit tests for the <see cref="ArrayGetCircularNextExtensions"/> class.
/// Ensures correct behavior for normal cases, edge cases, and invalid scenarios.
/// </summary>
public class ArrayGetCircularNextExtensionsTests
{
    /// <summary>
    /// Tests that the method correctly returns the next element in a non-empty array.
    /// </summary>
    [Fact]
    public void GetCircularNext_ShouldReturnNextElement_WhenIndexIsWithinBounds()
    {
        // Arrange
        int[] array = [1, 2, 3, 4, 5];
        const int currentIndex = 2; // array[2] = 3

        // Act
        int result = array.GetCircularNext(currentIndex);

        // Assert
        Assert.Equal(4, result); // Next element should be 4
    }

    /// <summary>
    /// Tests that the method correctly wraps around to the first element when 
    /// the current index is at the last position of the array.
    /// </summary>
    [Fact]
    public void GetCircularNext_ShouldWrapAround_WhenIndexIsLastElement()
    {
        // Arrange
        string[] array = ["A", "B", "C"];
        int currentIndex = 2; // array[2] = "C"

        // Act
        string result = array.GetCircularNext(currentIndex);

        // Assert
        Assert.Equal("A", result); // Should wrap around to first element
    }

    /// <summary>
    /// Tests that when an array contains a single element, 
    /// calling the method should return the same element.
    /// </summary>
    [Fact]
    public void GetCircularNext_ShouldReturnFirstElement_WhenArrayHasSingleElement()
    {
        // Arrange
        char[] array = ['X'];
        const int currentIndex = 0;

        // Act
        var result = array.GetCircularNext(currentIndex);

        // Assert
        Assert.Equal('X', result); // Should return the only element
    }

    /// <summary>
    /// Tests that calling the method on a null array throws an <see cref="ArgumentNullException"/>.
    /// This ensures that invalid input is correctly handled.
    /// </summary>
    [Fact]
    public void GetCircularNext_ShouldThrowArgumentNullException_WhenArrayIsNull()
    {
        // Arrange
        int[] array = null!;
        const int currentIndex = 0;

        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => array.GetCircularNext(currentIndex));
        Assert.Equal("array", exception.ParamName);
        Assert.Contains("The array cannot be null", exception.Message);
    }

    /// <summary>
    /// Tests that calling the method on an empty array throws an <see cref="InvalidOperationException"/>.
    /// This prevents undefined behavior when an array has no elements.
    /// </summary>
    [Fact]
    public void GetCircularNext_ShouldThrowInvalidOperationException_WhenArrayIsEmpty()
    {
        // Arrange
        var array = Array.Empty<int>();
        const int currentIndex = 0;

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => array.GetCircularNext(currentIndex));
        Assert.Contains("The array must contain at least one element", exception.Message);
    }

    /// <summary>
    /// Tests that an <see cref="ArgumentOutOfRangeException"/> is thrown 
    /// when the current index is out of valid range (either negative or greater than the last index).
    /// </summary>
    /// <param name="invalidIndex">The invalid index value.</param>
    [Theory]
    [InlineData(-1)]  // Negative index
    [InlineData(5)]   // Out of bounds index for array of length 5
    public void GetCircularNext_ShouldThrowArgumentOutOfRangeException_WhenIndexIsInvalid(int invalidIndex)
    {
        // Arrange
        int[] array = [10, 20, 30, 40, 50];

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => array.GetCircularNext(invalidIndex));
        Assert.Equal("currentIndex", exception.ParamName);
        Assert.Contains($"The index {invalidIndex} is out of range", exception.Message);
    }
}