using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PedidosChallenge.Application.DTOs;
using PedidosChallenge.Application.Interfaces;

namespace PedidosChallenge.Api.Controllers;

/// <summary>
/// Endpoints para criação, consulta, listagem e cancelamento de pedidos.
/// </summary>
[ApiController]
[Route("pedidos")]
public sealed class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;
    private readonly IValidator<CriarPedidoRequest> _criarPedidoValidator;

    public PedidosController(
        IPedidoService pedidoService,
        IValidator<CriarPedidoRequest> criarPedidoValidator)
    {
        _pedidoService = pedidoService;
        _criarPedidoValidator = criarPedidoValidator;
    }

    /// <summary>
    /// Cria um novo pedido.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar(CriarPedidoRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await _criarPedidoValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.ToDictionary());
        }

        var pedido = await _pedidoService.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, pedido);
    }

    /// <summary>
    /// Obtém um pedido pelo identificador.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoService.ObterPorIdAsync(id, cancellationToken);
        return pedido is null ? NotFound() : Ok(pedido);
    }

    /// <summary>
    /// Lista pedidos de forma paginada, com filtro opcional por status.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Listar([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await _pedidoService.ListarAsync(status, page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Cancela um pedido existente.
    /// </summary>
    [HttpPut("{id:guid}/cancelar")]
    [ProducesResponseType(typeof(PedidoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken cancellationToken)
    {
        var pedido = await _pedidoService.CancelarAsync(id, cancellationToken);
        return pedido is null ? NotFound() : Ok(pedido);
    }
}
