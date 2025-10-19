using Mazolatech.OSVeicular.Domain.Enums;

namespace Mazolatech.OSVeicular.Domain.Entidades;

public class OrdemServico
{
    public Guid Id { get; set; }
    public string Numero { get; set; } = null!; // Ex.: OS-2025-XXXXXX
    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;
    public DateTime? DataConclusao { get; set; }
    public StatusOrdem Status { get; set; } = StatusOrdem.Aberta;
    public string? Observacoes { get; set; }

    public Guid VeiculoId { get; set; }
    public Veiculo Veiculo { get; set; } = null!;

    public ICollection<ItemServico> Servicos { get; set; } = new List<ItemServico>();
    public ICollection<ItemProduto> Produtos { get; set; } = new List<ItemProduto>();

    public decimal TotalServicos => Servicos.Sum(s => s.Quantidade * s.ValorUnitario);
    public decimal TotalProdutos => Produtos.Sum(p => p.Quantidade * p.ValorUnitario);
    public decimal TotalGeral => TotalServicos + TotalProdutos;
}
