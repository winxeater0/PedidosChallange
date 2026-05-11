using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PedidosChallenge.Application.Interfaces;
using PedidosChallenge.Infrastructure.Connections;
using PedidosChallenge.Infrastructure.Persistence;
using PedidosChallenge.Infrastructure.Repositories;
using System.Data.Common;

namespace PedidosChallenge.Infrastructure;

/// <summary>
/// Configura os serviços de infraestrutura, persistência e repositórios.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra banco SQLite em memória, DbContext e repositórios.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<DbConnection>(_ =>
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            return connection;
        });

        services.AddDbContext<PedidosDbContext>((provider, options) =>
        {
            var connection = provider.GetRequiredService<DbConnection>();
            options.UseSqlite(connection);
        });

        services.AddScoped<IPedidoRepository, EfPedidoRepository>();
        services.AddScoped<IPedidoReadRepository, DapperPedidoReadRepository>();
        services.AddScoped<IReadDbConnectionFactory, SqliteReadDbConnectionFactory>();

        return services;
    }
}
