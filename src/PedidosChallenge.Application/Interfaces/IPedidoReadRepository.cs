using PedidosChallenge.Application.Common;
using PedidosChallenge.Application.DTOs;
using PedidosChallenge.Domain.Enums;

namespace PedidosChallenge.Application.Interfaces;

/// <summary>
/// Define consultas otimizadas de leitura para pedidos.
/// </summary>
public interface IPedidoReadRepository
{
    /// <summary>
    /// Obtém a projeção completa de um pedido pelo identificador.
    /// </summary>
    Task<PedidoResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Lista pedidos de forma paginada, opcionalmente filtrando por status.
    /// </summary>
    Task<PagedResult<PedidoListItemResponse>> ListAsync(PedidoStatus? status, int page, int pageSize, CancellationToken cancellationToken);
}
