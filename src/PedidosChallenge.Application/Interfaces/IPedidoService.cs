using PedidosChallenge.Application.Common;
using PedidosChallenge.Application.DTOs;

namespace PedidosChallenge.Application.Interfaces;

/// <summary>
/// Define as operações de aplicação disponíveis para gerenciamento de pedidos.
/// </summary>
public interface IPedidoService
{
    /// <summary>
    /// Cria um pedido a partir dos dados informados.
    /// </summary>
    Task<PedidoResponse> CriarAsync(CriarPedidoRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Obtém um pedido pelo identificador.
    /// </summary>
    Task<PedidoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Lista pedidos de forma paginada, opcionalmente filtrando por status.
    /// </summary>
    Task<PagedResult<PedidoListItemResponse>> ListarAsync(string? status, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>
    /// Cancela um pedido existente quando a regra de domínio permite.
    /// </summary>
    Task<PedidoResponse?> CancelarAsync(Guid id, CancellationToken cancellationToken);
}
