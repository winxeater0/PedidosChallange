namespace PedidosChallenge.Domain.Enums;

/// <summary>
/// Define os status possíveis de um pedido.
/// </summary>
public enum PedidoStatus
{
    /// <summary>
    /// Pedido recém-criado e ainda não pago.
    /// </summary>
    Novo = 1,

    /// <summary>
    /// Pedido pago.
    /// </summary>
    Pago = 2,

    /// <summary>
    /// Pedido cancelado.
    /// </summary>
    Cancelado = 3
}
