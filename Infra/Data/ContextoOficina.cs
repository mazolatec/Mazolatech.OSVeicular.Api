using Microsoft.EntityFrameworkCore;
using Mazolatech.OSVeicular.Domain.Entidades;

namespace Mazolatech.OSVeicular.Infra.Data;

public class ContextoOficina(DbContextOptions<ContextoOficina> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<OrdemServico> OrdensServico => Set<OrdemServico>();
    public DbSet<ItemServico> ItensServico => Set<ItemServico>();
    public DbSet<ItemProduto> ItensProduto => Set<ItemProduto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoOficina).Assembly);
    }
}
