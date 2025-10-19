namespace Mazolatech.OSVeicular.Domain.Entidades;

public class Veiculo
{
    public Guid Id { get; set; }
    public string Placa { get; set; } = null!; // Validar formato Mercosul
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public int? AnoModelo { get; set; }
    public int? AnoFabricacao { get; set; }
    public string? Cor { get; set; }
    public string? Chassi { get; set; }

    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public ICollection<OrdemServico> Ordens { get; set; } = new List<OrdemServico>();
}
