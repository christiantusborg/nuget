namespace QuVian.SharedLibrary.Extensions.TypeExtensions.Demo;

/// <summary>
/// Sample class with properties.
/// </summary>
public class SampleClass
{
    [Test]
    public string DecoratedProperty { get; set; } = "Hello, QuVian!";

    public int NonDecoratedProperty { get; set; } = 42;
}