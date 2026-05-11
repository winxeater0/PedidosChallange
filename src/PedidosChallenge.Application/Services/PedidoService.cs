using PedidosChallenge.Application.Common;
using PedidosChallenge.Application.DTOs;
using PedidosChallenge.Application.Interfaces;
using PedidosChallenge.Application.Mappings;
using PedidosChallenge.Domain.Entities;
using PedidosChallenge.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace PedidosChallenge.Application.Services;

/// <summary>
/// Coordena os casos de uso de pedidos, combinando regras de domínio e persistência.
/// </summary>
public sealed class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IPedidoReadRepository _pedidoReadRepository;
    private readonly ILogger<PedidoService> _logger;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IPedidoReadRepository pedidoReadRepository,
        ILogger<PedidoService> logger)
    {
        _pedidoRepository = pedidoRepository;
        _pedidoReadRepository = pedidoReadRepository;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<PedidoResponse> CriarAsync(CriarPedidoRequest request, CancellationToken cancellationToken)
    {
        var itens = request.Itens.Select(item => new ItemPedido(
            item.ProdutoNome,
            item.Quantidade,
            item.PrecoUnitario));

        var pedido = Pedido.Criar(request.ClienteNome, itens);

        await _pedidoRepository.AddAsync(pedido, cancellationToken);
        await _pedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Pedido {PedidoId} criado para {ClienteNome} com {QuantidadeItens} itens e valor total {ValorTotal}",
            pedido.Id,
            pedido.ClienteNome,
            pedido.Itens.Count,
            pedido.ValorTotal);

        return pedido.ToResponse();
    }

    /// <inheritdoc />
    public Task<PedidoResponse?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _pedidoReadRepository.GetByIdAsync(id, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PagedResult<PedidoListItemResponse>> ListarAsync(string? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (page < 1)
        {
            throw new ArgumentException("A página deve ser maior que zero.", nameof(page));
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ArgumentException("O tamanho da página deve estar entre 1 e 100.", nameof(pageSize));
        }

        PedidoStatus? statusFiltro = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<PedidoStatus>(status, ignoreCase: true, out var statusParseado))
            {
                throw new ArgumentException("Status inválido. Use Novo, Pago ou Cancelado.", nameof(status));
            }

            statusFiltro = statusParseado;
        }

        return _pedidoReadRepository.ListAsync(statusFiltro, page, pageSize, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PedidoResponse?> CancelarAsync(Guid id, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoRepository.GetByIdWithItemsAsync(id, cancellationToken);
        if (pedido is null)
        {
            return null;
        }

        var statusAnterior = pedido.Status;
        pedido.Cancelar();
        await _pedidoRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Pedido {PedidoId} cancelado. Status anterior: {StatusAnterior}. Status atual: {StatusAtual}",
            pedido.Id,
            statusAnterior,
            pedido.Status);

        return pedido.ToResponse();
    }
}
