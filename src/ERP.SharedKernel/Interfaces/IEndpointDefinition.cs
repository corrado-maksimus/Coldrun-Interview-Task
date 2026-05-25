using Microsoft.AspNetCore.Routing;

namespace ERP.SharedKernel.Interfaces;

public interface IEndpointDefinition
{
    void Register(IEndpointRouteBuilder app);
}
