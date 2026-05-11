using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PedidosChallenge.Application.Interfaces;
using PedidosChallenge.Application.Services;

namespace PedidosChallenge.Application;

/// <summary>
/// Configura os serviços da camada de aplicação no contêiner de dependências.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra validadores e serviços de aplicação.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IPedidoService, PedidoService>();

        return services;
    }
}
