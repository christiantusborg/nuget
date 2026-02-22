namespace QuVian.SharedLibrary.Extensions.TypeExtensions.Tests;

/// <summary>
/// Test class with properties decorated with TestAttribute.
/// </summary>
public class SampleClass
{
    [Test]
    public string? DecoratedProperty { get; set; }

    public int NonDecoratedProperty { get; set; }
}