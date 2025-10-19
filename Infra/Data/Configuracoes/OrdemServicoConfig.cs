using Mazolatech.OSVeicular.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mazolatech.OSVeicular.Infra.Data.Configuracoes;

public class OrdemServicoConfig : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> b)
    {
        b.ToTable("ordens_servico");
        b.HasKey(o => o.Id);

        b.HasIndex(o => o.Numero).IsUnique();
        b.Property(o => o.Numero).HasMaxLength(24).IsRequired();
        b.Property(o => o.Observacoes).HasMaxLength(2000);

        b.HasOne(o => o.Veiculo)
         .WithMany(v => v.Ordens)
         .HasForeignKey(o => o.VeiculoId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
