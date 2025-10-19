using System.Net.Http.Json;
using Mazolatech.OSVeicular.Aplicacao.DTOs;

namespace Mazolatech.OSVeicular.Aplicacao.Servicos;

public class PlacaLookupService(HttpClient http, IConfiguration cfg) : IPlacaLookupService
{
    public async Task<PlacaDTO?> BuscarAsync(string placa, CancellationToken ct = default)
    {
        placa = NormalizarPlaca(placa);
        if (!ValidaPlacaMercosul(placa)) return null;

        var token = cfg["Integracoes:Wdapi2:Token"];
        var baseUrl = http.BaseAddress?.ToString()?.TrimEnd('/') ?? "";
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(baseUrl))
            return new PlacaDTO(placa, null, null, null, null, null, null);

        var url = $"{baseUrl}/{token}?placa={placa}";
        try
        {
            var resp = await http.GetFromJsonAsync<dynamic>(url, ct);
            if (resp is null) return new PlacaDTO(placa, null, null, null, null, null, null);

            string? marca = resp.marca?.ToString();
            string? modelo = resp.modelo?.ToString();
            int? anoModelo = ParseInt(resp.anoModelo?.ToString());
            int? anoFab = ParseInt(resp.anoFabricacao?.ToString());
            string? cor = resp.cor?.ToString();
            string? chassi = resp.chassi?.ToString();

            return new PlacaDTO(placa, marca, modelo, anoModelo, anoFab, cor, chassi);
        }
        catch
        {
            return new PlacaDTO(placa, null, null, null, null, null, null);
        }
    }

    private static int? ParseInt(string? s) => int.TryParse(s, out var v) ? v : (int?)null;

    private static string NormalizarPlaca(string placa)
        => new string((placa ?? string.Empty).ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());

    private static bool ValidaPlacaMercosul(string placa)
    {
        if (string.IsNullOrWhiteSpace(placa)) return false;
        if (placa.Length != 7) return false;
        return char.IsLetter(placa[0]) && char.IsLetter(placa[1]) && char.IsLetter(placa[2]) &&
               char.IsDigit(placa[3]) && char.IsLetter(placa[4]) &&
               char.IsDigit(placa[5]) && char.IsDigit(placa[6]);
    }
}
