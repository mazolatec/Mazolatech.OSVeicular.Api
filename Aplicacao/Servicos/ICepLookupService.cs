using Mazolatech.OSVeicular.Aplicacao.DTOs;

namespace Mazolatech.OSVeicular.Aplicacao.Servicos;

public interface ICepLookupService
{
    Task<CepDTO?> BuscarAsync(string cep, CancellationToken ct = default);
}
