namespace PedidosChallenge.Application.Common;

/// <summary>
/// Representa uma página de resultados com metadados de paginação.
/// </summary>
public sealed record PagedResult<T>(
    IReadOnlyCollection<T> Items,
    int Page,
    int PageSize,
    int TotalItems)
{
    /// <summary>
    /// Quantidade total de páginas disponíveis para o tamanho de página informado.
    /// </summary>
    public int TotalPages => TotalItems == 0 ? 0 : (int)Math.Ceiling(TotalItems / (double)PageSize);
}
