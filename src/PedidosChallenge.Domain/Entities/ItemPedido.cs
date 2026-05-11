using PedidosChallenge.Domain.Exceptions;

namespace PedidosChallenge.Domain.Entities;

/// <summary>
/// Representa um item de pedido com produto, quantidade, preço unitário e valor total calculado.
/// </summary>
public sealed class ItemPedido
{
    private ItemPedido()
    {
        ProdutoNome = string.Empty;
    }

    /// <summary>
    /// Inicializa um item de pedido validando produto, quantidade e preço unitário.
    /// </summary>
    public ItemPedido(string produtoNome, int quantidade, decimal precoUnitario)
    {
        if (string.IsNullOrWhiteSpace(produtoNome))
        {
            throw new DomainException("O nome do produto é obrigatório.");
        }

        if (quantidade <= 0)
        {
            throw new DomainException("A quantidade deve ser maior que zero.");
        }

        if (quantidade > 10_000)
        {
            throw new DomainException("A quantidade deve ser menor ou igual a 10000.");
        }

        if (precoUnitario <= 0)
        {
            throw new DomainException("O preço unitário deve ser maior que zero.");
        }

        if (precoUnitario > 1_000_000m)
        {
            throw new DomainException("O preço unitário deve ser menor ou igual a 1000000.");
        }

        Id = Guid.NewGuid();
        ProdutoNome = produtoNome.Trim();
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
    }

    /// <summary>
    /// Identificador único do item.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Identificador do pedido ao qual o item pertence.
    /// </summary>
    public Guid PedidoId { get; private set; }

    /// <summary>
    /// Nome do produto solicitado.
    /// </summary>
    public string ProdutoNome { get; private set; }

    /// <summary>
    /// Quantidade solicitada do produto.
    /// </summary>
    public int Quantidade { get; private set; }

    /// <summary>
    /// Preço unitário do produto.
    /// </summary>
    public decimal PrecoUnitario { get; private set; }

    /// <summary>
    /// Valor total do item calculado pela quantidade e preço unitário.
    /// </summary>
    public decimal ValorTotal => Quantidade * PrecoUnitario;
}
