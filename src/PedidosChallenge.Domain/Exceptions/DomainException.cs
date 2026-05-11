namespace PedidosChallenge.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando uma regra de negócio do domínio é violada.
/// </summary>
public sealed class DomainException : Exception
{
    /// <summary>
    /// Inicializa a exceção com a mensagem da regra violada.
    /// </summary>
    public DomainException(string message) : base(message)
    {
    }
}
