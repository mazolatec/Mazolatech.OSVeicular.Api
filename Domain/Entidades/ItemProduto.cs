namespace Mazolatech.OSVeicular.Domain.Entidades;

public class ItemProduto
{
    public Guid Id { get; set; }
    public Guid OrdemServicoId { get; set; }
    public OrdemServico OrdemServico { get; set; } = null!;

    public string Codigo { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public decimal Quantidade { get; set; } = 1m;
    public decimal ValorUnitario { get; set; }
}
