namespace QuVian.SharedLibrary.Dispatchers.Pipelines.OutboxingCommandResults;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class OutboxingCommandResultExcludeAttribute : Attribute
{
}