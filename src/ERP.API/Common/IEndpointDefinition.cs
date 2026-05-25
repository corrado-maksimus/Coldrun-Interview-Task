namespace ERP.API.Common;

public interface IEndpointDefinition
{
    void Register(IEndpointRouteBuilder app);
}
