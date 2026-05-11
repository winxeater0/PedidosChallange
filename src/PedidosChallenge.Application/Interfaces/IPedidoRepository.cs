using PedidosChallenge.Domain.Entities;

namespace PedidosChallenge.Application.Interfaces;

/// <summary>
/// Define operações de escrita e carregamento transacional de pedidos.
/// </summary>
public interface IPedidoRepository
{
    /// <summary>
    /// Adiciona um pedido ao contexto de persistência.
    /// </summary>
    Task AddAsync(Pedido pedido, CancellationToken cancellationToken);

    /// <summary>
    /// Obtém um pedido com seus itens para operações de escrita.
    /// </summary>
    Task<Pedido?> GetByIdWithItemsAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Persiste as alterações pendentes.
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
