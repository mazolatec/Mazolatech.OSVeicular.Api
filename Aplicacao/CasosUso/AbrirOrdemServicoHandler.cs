using Mazolatech.OSVeicular.Aplicacao.Servicos;
using Mazolatech.OSVeicular.Domain.Entidades;
using Mazolatech.OSVeicular.Domain.Enums;
using Mazolatech.OSVeicular.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Mazolatech.OSVeicular.Aplicacao;

public class AbrirOrdemServicoHandler(
    ContextoOficina db,
    ICepLookupService cepSvc,
    IPlacaLookupService placaSvc)
{
    public async Task<Guid> ExecutarAsync(
        string nomeCliente,
        string? documento,
        string cep,
        string? numeroEndereco,
        string placa,
        string observacoes,
        CancellationToken ct = default)
    {
        var cepInfo = await cepSvc.BuscarAsync(cep, ct) ?? throw new InvalidOperationException("CEP inválido ou não encontrado.");
        var placaInfo = await placaSvc.BuscarAsync(placa, ct) ?? throw new InvalidOperationException("Placa inválida ou não encontrada.");

        var cliente = await db.Clientes
            .Include(c => c.Veiculos)
            .FirstOrDefaultAsync(c => c.Documento == documento && documento != null, ct);

        if (cliente is null)
        {
            cliente = new Cliente
            {
                Id = Guid.NewGuid(),
                Nome = nomeCliente,
                Documento = documento,
                Endereco =
                {
                    Cep = cepInfo.Cep,
                    Logradouro = cepInfo.Logradouro,
                    Bairro = cepInfo.Bairro,
                    Cidade = cepInfo.Localidade,
                    Estado = cepInfo.Uf,
                    Numero = numeroEndereco
                }
            };
            db.Clientes.Add(cliente);
        }

        var veiculo = cliente.Veiculos.FirstOrDefault(v => v.Placa == placaInfo.Placa);
        if (veiculo is null)
        {
            veiculo = new Veiculo
            {
                Id = Guid.NewGuid(),
                Cliente = cliente,
                Placa = placaInfo.Placa,
                Marca = placaInfo.Marca,
                Modelo = placaInfo.Modelo,
                AnoModelo = placaInfo.AnoModelo,
                AnoFabricacao = placaInfo.AnoFabricacao,
                Cor = placaInfo.Cor,
                Chassi = placaInfo.Chassi
            };
            db.Veiculos.Add(veiculo);
        }

        var numero = $"OS-{DateTime.UtcNow:yyyy}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

        var os = new OrdemServico
        {
            Id = Guid.NewGuid(),
            Numero = numero,
            Veiculo = veiculo,
            Status = StatusOrdem.Aberta,
            Observacoes = observacoes
        };

        db.OrdensServico.Add(os);
        await db.SaveChangesAsync(ct);

        return os.Id;
    }
}
