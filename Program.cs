using Mazolatech.OSVeicular.Api.Endpoints;
using Mazolatech.OSVeicular.Aplicacao;
using Mazolatech.OSVeicular.Aplicacao.Servicos;
using Mazolatech.OSVeicular.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// EF Core + PostgreSQL
builder.Services.AddDbContext<ContextoOficina>(opt =>
{
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"),
        npg => npg.MigrationsHistoryTable("__ef_migrations", "public"));
});

// HttpClients de Integração
builder.Services.AddHttpClient<ICepLookupService, CepLookupService>();

builder.Services.AddHttpClient<IPlacaLookupService, PlacaLookupService>(client =>
{
    var baseUrl = builder.Configuration["Integracoes:Wdapi2:BaseUrl"] ?? "";
    if (!string.IsNullOrWhiteSpace(baseUrl))
        client.BaseAddress = new Uri(baseUrl);
});

// DI dos casos de uso
builder.Services.AddScoped<AbrirOrdemServicoHandler>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Endpoints
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapOrdemServicoEndpoints();
app.MapConsultaEndpoints();

app.Run();
