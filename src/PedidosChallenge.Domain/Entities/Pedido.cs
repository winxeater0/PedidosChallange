using PedidosChallenge.Domain.Enums;
using PedidosChallenge.Domain.Exceptions;

namespace PedidosChallenge.Domain.Entities;

/// <summary>
/// Representa um pedido realizado por um cliente, incluindo seus itens, valor total e status atual.
/// </summary>
public sealed class Pedido
{
    private readonly List<ItemPedido> _itens = [];

    private Pedido()
    {
        ClienteNome = string.Empty;
    }

    private Pedido(string clienteNome, IEnumerable<ItemPedido> itens)
    {
        if (string.IsNullOrWhiteSpace(clienteNome))
        {
            throw new DomainException("O nome do cliente é obrigatório.");
        }

        var itensList = itens.ToList();
        if (itensList.Count == 0)
        {
            throw new DomainException("O pedido deve possuir ao menos um item.");
        }

        Id = Guid.NewGuid();
        ClienteNome = clienteNome.Trim();
        DataCriacao = DateTime.UtcNow;
        Status = PedidoStatus.Novo;
        _itens.AddRange(itensList);
        RecalcularValorTotal();
    }

    /// <summary>
    /// Identificador único do pedido.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Nome do cliente responsável pelo pedido.
    /// </summary>
    public string ClienteNome { get; private set; }

    /// <summary>
    /// Data de criação do pedido em UTC.
    /// </summary>
    public DateTime DataCriacao { get; private set; }

    /// <summary>
    /// Status atual do pedido.
    /// </summary>
    public PedidoStatus Status { get; private set; }

    /// <summary>
    /// Valor total calculado a partir dos itens do pedido.
    /// </summary>
    public decimal ValorTotal { get; private set; }

    /// <summary>
    /// Itens associados ao pedido.
    /// </summary>
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    /// <summary>
    /// Cria um novo pedido validando as regras de domínio obrigatórias.
    /// </summary>
    public static Pedido Criar(string clienteNome, IEnumerable<ItemPedido> itens)
    {
        return new Pedido(clienteNome, itens);
    }

    /// <summary>
    /// Cancela o pedido quando ele ainda não foi pago.
    /// </summary>
    public void Cancelar()
    {
        if (Status == PedidoStatus.Pago)
        {
            throw new DomainException("Pedido pago não pode ser cancelado.");
        }

        Status = PedidoStatus.Cancelado;
    }

    /// <summary>
    /// Marca o pedido como pago quando ele não está cancelado.
    /// </summary>
    public void MarcarComoPago()
    {
        if (Status == PedidoStatus.Cancelado)
        {
            throw new DomainException("Pedido cancelado não pode ser pago.");
        }

        Status = PedidoStatus.Pago;
    }

    private void RecalcularValorTotal()
    {
        ValorTotal = _itens.Sum(item => item.ValorTotal);
    }
}
