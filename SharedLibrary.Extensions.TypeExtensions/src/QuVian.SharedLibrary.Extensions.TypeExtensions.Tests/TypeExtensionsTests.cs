using System.Reflection;
using QuVian.SharedLibrary.Extensions.TypeExtensions;
using QuVian.SharedLibrary.Extensions.TypeExtensions.Tests;

namespace xQuVian.SharedLibrary.Extensions.TypeExtensions.Tests;

public class TypeExtensionsTests
{
    [Fact]
    public void GetPropertyWithAttribute_ShouldReturnCorrectProperty()
    {
        // Arrange
        Type type = typeof(SampleClass);

        // Act
        PropertyInfo? result = type.GetPropertyWithAttribute<TestAttribute>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(nameof(SampleClass.DecoratedProperty), result!.Name);
    }

    [Fact]
    public void GetPropertyWithAttribute_ShouldReturnNullIfNoMatchingProperty()
    {
        // Arrange
        Type type = typeof(object); // No properties with TestAttribute

        // Act
        PropertyInfo? result = type.GetPropertyWithAttribute<TestAttribute>();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetPropertyWithAttribute_ShouldThrowArgumentNullException_WhenTypeIsNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => ((Type)null!).GetPropertyWithAttribute<TestAttribute>());
    }
}