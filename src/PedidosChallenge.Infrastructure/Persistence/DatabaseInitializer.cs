using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace PedidosChallenge.Infrastructure.Persistence;

/// <summary>
/// Inicializa o banco de dados da aplicação.
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Garante que o schema do banco esteja criado antes de atender requisições.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PedidosDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
    }
}
