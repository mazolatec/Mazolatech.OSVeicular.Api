using Mazolatech.OSVeicular.Domain.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mazolatech.OSVeicular.Infra.Data.Configuracoes;

public class ClienteConfig : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        b.ToTable("clientes");
        b.HasKey(c => c.Id);
        b.Property(c => c.Nome).HasMaxLength(200).IsRequired();
        b.Property(c => c.Documento).HasMaxLength(14);
        b.Property(c => c.Telefone).HasMaxLength(20);
        b.Property(c => c.Email).HasMaxLength(200);

        b.OwnsOne(c => c.Endereco, e =>
        {
            e.Property(p => p.Cep).HasColumnName("cep").HasMaxLength(9);
            e.Property(p => p.Logradouro).HasColumnName("logradouro").HasMaxLength(200);
            e.Property(p => p.Numero).HasColumnName("numero").HasMaxLength(20);
            e.Property(p => p.Complemento).HasColumnName("complemento").HasMaxLength(100);
            e.Property(p => p.Bairro).HasColumnName("bairro").HasMaxLength(120);
            e.Property(p => p.Cidade).HasColumnName("cidade").HasMaxLength(120);
            e.Property(p => p.Estado).HasColumnName("estado").HasMaxLength(2);
        });

        b.HasMany(c => c.Veiculos)
         .WithOne(v => v.Cliente)
         .HasForeignKey(v => v.ClienteId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
