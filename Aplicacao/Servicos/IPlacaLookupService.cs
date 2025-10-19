using Mazolatech.OSVeicular.Aplicacao.DTOs;

namespace Mazolatech.OSVeicular.Aplicacao.Servicos;

public interface IPlacaLookupService
{
    Task<PlacaDTO?> BuscarAsync(string placa, CancellationToken ct = default);
}
