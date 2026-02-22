namespace QuVian.SharedLibrary.Dispatchers.Pipelines.OutboxingCommandResults;

/// <summary>
/// Represents an attribute used to specify that a method or property should be included in the Outbox feature.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public sealed class OutboxAttribute : Attribute
{
}