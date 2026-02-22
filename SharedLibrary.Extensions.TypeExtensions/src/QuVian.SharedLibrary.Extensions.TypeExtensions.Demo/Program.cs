namespace QuVian.SharedLibrary.Extensions.TypeExtensions.Demo;

class Program
{
    static void Main()
    {
        Console.WriteLine("🔍 Searching for properties with [TestAttribute]...");

        Type type = typeof(SampleClass);
        var property = type.GetPropertyWithAttribute<TestAttribute>();

        if (property != null)
        {
            Console.WriteLine($"Found: {property.Name} with value \"{property.GetValue(new SampleClass())}\"");
        }
        else
        {
            Console.WriteLine("No decorated property found.");
        }
    }
}