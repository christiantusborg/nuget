using QuVian.SharedLibrary.MessageQueues.Interfaces;

namespace QuVian.SharedLibrary.Interfaces;

public class CommandSearchResult<T> : IMessageQueue
{
public required int Total { get; set; }
public required IList<T> Items { get; init; }
}