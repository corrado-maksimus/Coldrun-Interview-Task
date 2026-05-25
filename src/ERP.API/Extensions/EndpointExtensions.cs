using ERP.SharedKernel.Interfaces;

namespace ERP.API.Extensions;

public static class EndpointExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var definitions = app.Services.GetServices<IEndpointDefinition>();

        foreach (var definition in definitions)
            definition.Register(app);

        return app;
    }
}
