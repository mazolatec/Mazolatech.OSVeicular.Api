using Mazolatech.OSVeicular.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mazolatech.OSVeicular.Infra.Data.Configuracoes;

public class ItemServicoConfig : IEntityTypeConfiguration<ItemServico>
{
    public void Configure(EntityTypeBuilder<ItemServico> b)
    {
        b.ToTable("itens_servico");
        b.HasKey(i => i.Id);

        b.Property(i => i.Descricao).HasMaxLength(300).IsRequired();
        b.Property(i => i.Quantidade).HasColumnType("numeric(10,2)");
        b.Property(i => i.ValorUnitario).HasColumnType("numeric(12,2)");

        b.HasOne(i => i.OrdemServico)
         .WithMany(o => o.Servicos)
         .HasForeignKey(i => i.OrdemServicoId);
    }
}
