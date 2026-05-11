using System.Data;
using System.Data.Common;

namespace PedidosChallenge.Infrastructure.Connections;

/// <summary>
/// Fábrica de conexão de leitura baseada na conexão SQLite compartilhada da aplicação.
/// </summary>
public sealed class SqliteReadDbConnectionFactory : IReadDbConnectionFactory
{
    private readonly DbConnection _connection;

    public SqliteReadDbConnectionFactory(DbConnection connection)
    {
        _connection = connection;
    }

    /// <inheritdoc />
    public IDbConnection CreateConnection()
    {
        return _connection;
    }
}
