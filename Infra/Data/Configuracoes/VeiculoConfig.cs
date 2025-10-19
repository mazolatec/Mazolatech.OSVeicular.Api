using Mazolatech.OSVeicular.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mazolatech.OSVeicular.Infra.Data.Configuracoes;

public class VeiculoConfig : IEntityTypeConfiguration<Veiculo>
{
    public void Configure(EntityTypeBuilder<Veiculo> b)
    {
        b.ToTable("veiculos");
        b.HasKey(v => v.Id);

        b.HasIndex(v => v.Placa).IsUnique();
        b.Property(v => v.Placa).HasMaxLength(8).IsRequired();
        b.Property(v => v.Marca).HasMaxLength(60);
        b.Property(v => v.Modelo).HasMaxLength(120);
        b.Property(v => v.Cor).HasMaxLength(30);
        b.Property(v => v.Chassi).HasMaxLength(30);
    }
}
