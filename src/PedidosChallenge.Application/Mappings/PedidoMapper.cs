using PedidosChallenge.Application.DTOs;
using PedidosChallenge.Domain.Entities;

namespace PedidosChallenge.Application.Mappings;

/// <summary>
/// Converte entidades de pedido em contratos de resposta da aplicação.
/// </summary>
public static class PedidoMapper
{
    /// <summary>
    /// Converte um pedido de domínio em resposta completa da API.
    /// </summary>
    public static PedidoResponse ToResponse(this Pedido pedido)
    {
        return new PedidoResponse(
            pedido.Id,
            pedido.ClienteNome,
            pedido.DataCriacao,
            pedido.Status.ToString(),
            pedido.ValorTotal,
            pedido.Itens.Select(item => new ItemPedidoResponse(
                item.Id,
                item.ProdutoNome,
                item.Quantidade,
                item.PrecoUnitario,
                item.ValorTotal)).ToArray());
    }
}
