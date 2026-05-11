using System.Data;

namespace PedidosChallenge.Infrastructure.Connections;

/// <summary>
/// Cria conexões usadas pelas consultas de leitura.
/// </summary>
public interface IReadDbConnectionFactory
{
    /// <summary>
    /// Retorna uma conexão pronta para executar consultas.
    /// </summary>
    IDbConnection CreateConnection();
}
