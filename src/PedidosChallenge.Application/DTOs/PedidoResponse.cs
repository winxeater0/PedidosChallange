namespace PedidosChallenge.Application.DTOs;

/// <summary>
/// Representa a resposta completa de um pedido, incluindo seus itens.
/// </summary>
public sealed record PedidoResponse(
    Guid Id,
    string ClienteNome,
    DateTime DataCriacao,
    string Status,
    decimal ValorTotal,
    IReadOnlyCollection<ItemPedidoResponse> Itens);

/// <summary>
/// Representa um item na resposta detalhada de um pedido.
/// </summary>
public sealed record ItemPedidoResponse(
    Guid Id,
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario,
    decimal ValorTotal);

/// <summary>
/// Representa os dados resumidos de um pedido em listagens paginadas.
/// </summary>
public sealed record PedidoListItemResponse(
    Guid Id,
    string ClienteNome,
    DateTime DataCriacao,
    string Status,
    decimal ValorTotal);
