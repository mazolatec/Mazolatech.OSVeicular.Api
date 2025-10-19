using Microsoft.AspNetCore.OpenApi;
using Mazolatech.OSVeicular.Aplicacao.Servicos;

namespace Mazolatech.OSVeicular.Api.Endpoints;

public static class ConsultaEndpoints
{
    public static IEndpointRouteBuilder MapConsultaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/consultas").WithTags("Consultas");

        group.MapGet("/cep/{cep}", async (string cep, ICepLookupService svc, CancellationToken ct)
            => await svc.BuscarAsync(cep, ct) is { } dto ? Results.Ok(dto) : Results.NotFound())
            .WithName("ConsultarCEP").WithOpenApi();

        group.MapGet("/placa/{placa}", async (string placa, IPlacaLookupService svc, CancellationToken ct)
            => await svc.BuscarAsync(placa, ct) is { } dto ? Results.Ok(dto) : Results.NotFound())
            .WithName("ConsultarPlaca").WithOpenApi();

        return app;
    }
}
