namespace PedidosChallenge.Application.DTOs;

/// <summary>
/// Dados necessários para criar um pedido.
/// </summary>
public sealed record CriarPedidoRequest(
    string ClienteNome,
    IReadOnlyCollection<CriarItemPedidoRequest> Itens);

/// <summary>
/// Dados necessários para criar um item dentro de um pedido.
/// </summary>
public sealed record CriarItemPedidoRequest(
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario);
