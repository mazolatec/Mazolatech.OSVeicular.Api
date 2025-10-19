using Mazolatech.OSVeicular.Domain.ValueObjects;

namespace Mazolatech.OSVeicular.Domain.Entidades;

public class Cliente
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = null!;
    public string? Documento { get; set; } // CPF/CNPJ (somente dígitos)
    public string? Telefone { get; set; }
    public string? Email { get; set; }

    public Endereco Endereco { get; set; } = new();

    public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
}
