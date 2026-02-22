namespace QuVian.SharedLibrary.Basics.AssemblyMarkers;

/// <summary>
/// Marks an assembly with a custom attribute.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class AssemblyMarkerAttribute : Attribute;