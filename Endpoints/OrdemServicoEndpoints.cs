using Microsoft.AspNetCore.OpenApi;
using Mazolatech.OSVeicular.Aplicacao;
using Mazolatech.OSVeicular.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Mazolatech.OSVeicular.Api.Endpoints;

public static class OrdemServicoEndpoints
{
    public static IEndpointRouteBuilder MapOrdemServicoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/os").WithTags("Ordem de Serviço");

        group.MapPost("/", async (AbrirOrdemServicoHandler handler, NovaOsRequest req, CancellationToken ct) =>
        {
            var id = await handler.ExecutarAsync(req.NomeCliente, req.Documento, req.Cep,
                req.NumeroEndereco, req.Placa, req.Observacoes ?? string.Empty, ct);
            return Results.Created($"/os/{id}", new { id });
        })
        .WithName("AbrirOrdemServico")
        .WithOpenApi();

        group.MapGet("/{id:guid}", async (Guid id, ContextoOficina db, CancellationToken ct) =>
        {
            var os = await db.OrdensServico
                .Include(o => o.Veiculo)
                .ThenInclude(v => v.Cliente)
                .FirstOrDefaultAsync(o => o.Id == id, ct);

            return os is null ? Results.NotFound() : Results.Ok(os);
        })
        .WithName("ObterOrdemServico")
        .WithOpenApi();

        return app;
    }
}

public record NovaOsRequest(
    string NomeCliente,
    string? Documento,
    string Cep,
    string? NumeroEndereco,
    string Placa,
    string? Observacoes
);
