using Microsoft.EntityFrameworkCore;
using PedidosChallenge.Application.Interfaces;
using PedidosChallenge.Domain.Entities;
using PedidosChallenge.Infrastructure.Persistence;

namespace PedidosChallenge.Infrastructure.Repositories;

/// <summary>
/// Repositório de escrita de pedidos implementado com Entity Framework Core.
/// </summary>
public sealed class EfPedidoRepository : IPedidoRepository
{
    private readonly PedidosDbContext _dbContext;

    public EfPedidoRepository(PedidosDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task AddAsync(Pedido pedido, CancellationToken cancellationToken)
    {
        await _dbContext.Pedidos.AddAsync(pedido, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Pedido?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Pedidos
            .Include(pedido => pedido.Itens)
            .FirstOrDefaultAsync(pedido => pedido.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
