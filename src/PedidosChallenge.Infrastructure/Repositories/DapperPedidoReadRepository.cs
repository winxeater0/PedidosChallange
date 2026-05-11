using System.Globalization;
using Dapper;
using PedidosChallenge.Application.Common;
using PedidosChallenge.Application.DTOs;
using PedidosChallenge.Application.Interfaces;
using PedidosChallenge.Domain.Enums;
using PedidosChallenge.Infrastructure.Connections;

namespace PedidosChallenge.Infrastructure.Repositories;

/// <summary>
/// Repositório de leitura de pedidos implementado com Dapper.
/// </summary>
public sealed class DapperPedidoReadRepository : IPedidoReadRepository
{
    private readonly IReadDbConnectionFactory _connectionFactory;

    public DapperPedidoReadRepository(IReadDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc />
    public async Task<PedidoResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string pedidoSql = """
            SELECT Id, ClienteNome, DataCriacao, Status, ValorTotal
            FROM Pedidos
            WHERE Id = @Id
            """;

        const string itensSql = """
            SELECT Id, ProdutoNome, Quantidade, PrecoUnitario, Quantidade * PrecoUnitario AS ValorTotal
            FROM ItensPedido
            WHERE PedidoId = @PedidoId
            ORDER BY ProdutoNome
            """;

        var command = new CommandDefinition(pedidoSql, new { Id = id.ToString() }, cancellationToken: cancellationToken);
        var connection = _connectionFactory.CreateConnection();
        var pedido = await connection.QuerySingleOrDefaultAsync<dynamic>(command);

        if (pedido is null)
        {
            return null;
        }

        var itensCommand = new CommandDefinition(itensSql, new { PedidoId = id.ToString() }, cancellationToken: cancellationToken);
        var itens = (await connection.QueryAsync<dynamic>(itensCommand))
            .Select(item => new ItemPedidoResponse(
                Guid.Parse((string)item.Id),
                (string)item.ProdutoNome,
                Convert.ToInt32(item.Quantidade, CultureInfo.InvariantCulture),
                decimal.Parse((string)item.PrecoUnitario, CultureInfo.InvariantCulture),
                Convert.ToDecimal(item.ValorTotal, CultureInfo.InvariantCulture)))
            .ToArray();

        return new PedidoResponse(
            Guid.Parse((string)pedido.Id),
            (string)pedido.ClienteNome,
            DateTime.Parse((string)pedido.DataCriacao, CultureInfo.InvariantCulture),
            (string)pedido.Status,
            decimal.Parse((string)pedido.ValorTotal, CultureInfo.InvariantCulture),
            itens);
    }

    /// <inheritdoc />
    public async Task<PagedResult<PedidoListItemResponse>> ListAsync(PedidoStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        var offset = (page - 1) * pageSize;
        var statusValue = status?.ToString();

        const string countSql = """
            SELECT COUNT(1)
            FROM Pedidos
            WHERE @Status IS NULL OR Status = @Status
            """;

        const string listSql = """
            SELECT Id, ClienteNome, DataCriacao, Status, ValorTotal
            FROM Pedidos
            WHERE @Status IS NULL OR Status = @Status
            ORDER BY DataCriacao DESC
            LIMIT @PageSize OFFSET @Offset
            """;

        var parameters = new { Status = statusValue, PageSize = pageSize, Offset = offset };
        var connection = _connectionFactory.CreateConnection();

        var totalItems = await connection.ExecuteScalarAsync<int>(new CommandDefinition(countSql, parameters, cancellationToken: cancellationToken));
        var rows = await connection.QueryAsync<dynamic>(new CommandDefinition(listSql, parameters, cancellationToken: cancellationToken));

        var items = rows
            .Select(row => new PedidoListItemResponse(
                Guid.Parse((string)row.Id),
                (string)row.ClienteNome,
                DateTime.Parse((string)row.DataCriacao, CultureInfo.InvariantCulture),
                (string)row.Status,
                decimal.Parse((string)row.ValorTotal, CultureInfo.InvariantCulture)))
            .ToArray();

        return new PagedResult<PedidoListItemResponse>(items, page, pageSize, totalItems);
    }
}
