using Microsoft.EntityFrameworkCore;
using PedidosChallenge.Domain.Entities;

namespace PedidosChallenge.Infrastructure.Persistence;

/// <summary>
/// Contexto EF Core responsável pelo modelo de persistência de pedidos.
/// </summary>
public sealed class PedidosDbContext : DbContext
{
    public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Conjunto de pedidos persistidos.
    /// </summary>
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    /// <summary>
    /// Conjunto de itens de pedido persistidos.
    /// </summary>
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PedidosDbContext).Assembly);
    }
}
