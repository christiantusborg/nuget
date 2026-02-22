namespace QuVian.SharedLibrary.Endpoints.Interfaces;

public interface  IEndpointBase
{
    bool TryGet(Type classType, out string? name, Delegate handler);
}