using QuVian.SharedLibrary.Endpoints.Interfaces;

namespace QuVian.SharedLibrary.Endpoints.Essentials.EndpointsAdjunctsUri;

public class EndpointFileUri : IEndpointUri
{
    public bool TryGet(Type classType, out string? name, Delegate handler)
    {
        var className = $"{classType}Uri";

        return EndpointHasFileOverwrite.Get(out name, className, handler);

    }
}