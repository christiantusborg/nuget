

using System.Diagnostics.CodeAnalysis;

namespace QuVian.SharedLibrary.Extensions.StringExtensions.Demo;

[SuppressMessage("ReSharper", "UnusedType.Global")]
class Program
{
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    static void Main([SuppressMessage("ReSharper", "UnusedParameter.Local")] string[] args)
    {
        Console.WriteLine("Enter a string to capitalize:");
        var input = Console.ReadLine() ?? string.Empty;

        {
            var result = input.Capitalize();

            Console.WriteLine($"Capitalized String: {result}");

            var deterministicGuid = result.AsDeterministicGuid();
            Console.WriteLine($"AsDeterministicGuid String: {deterministicGuid}");

        }
    }


}