using System.Net.Http.Json;
using Mazolatech.OSVeicular.Aplicacao.DTOs;

namespace Mazolatech.OSVeicular.Aplicacao.Servicos;

public class CepLookupService(HttpClient http) : ICepLookupService
{
    public async Task<CepDTO?> BuscarAsync(string cep, CancellationToken ct = default)
    {
        cep = new string((cep ?? string.Empty).Where(char.IsDigit).ToArray());
        if (cep.Length != 8) return null;

        var resp = await http.GetFromJsonAsync<ViaCepResp>($"https://viacep.com.br/ws/{cep}/json/", ct);
        if (resp is null || resp.Erro == true) return null;

        return new CepDTO(
            resp.Cep ?? $"{cep[..5]}-{cep[5..]}",
            resp.Logradouro ?? "",
            resp.Bairro ?? "",
            resp.Localidade ?? "",
            resp.Uf ?? ""
        );
    }

    private sealed class ViaCepResp
    {
        public bool? Erro { get; set; }
        public string? Cep { get; set; }
        public string? Logradouro { get; set; }
        public string? Bairro { get; set; }
        public string? Localidade { get; set; }
        public string? Uf { get; set; }
    }
}
