using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using PedidosChallenge.Application.Common;
using PedidosChallenge.Application.DTOs;
using PedidosChallenge.Domain.Entities;
using PedidosChallenge.Infrastructure.Persistence;

namespace PedidosChallenge.IntegrationTests.Endpoints;

public sealed class PedidosEndpointsTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public PedidosEndpointsTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostPedidos_ComDadosValidos_DeveRetornarCreated()
    {
        var request = new CriarPedidoRequest("Maria Silva", [new CriarItemPedidoRequest("Produto A", 2, 10.5m)]);

        var response = await _client.PostAsJsonAsync("/pedidos", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var pedido = await response.Content.ReadFromJsonAsync<PedidoResponse>();
        pedido.Should().NotBeNull();
        pedido!.Status.Should().Be("Novo");
        pedido.ValorTotal.Should().Be(21m);
        pedido.Itens.Should().HaveCount(1);
    }

    [Fact]
    public async Task PostPedidos_SemItens_DeveRetornarBadRequest()
    {
        var request = new CriarPedidoRequest("Maria Silva", []);

        var response = await _client.PostAsJsonAsync("/pedidos", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPedidos_ComQuantidadeZero_DeveRetornarBadRequest()
    {
        var request = new CriarPedidoRequest("Maria Silva", [new CriarItemPedidoRequest("Produto A", 0, 10m)]);

        var response = await _client.PostAsJsonAsync("/pedidos", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostPedidos_ComValoresExtremos_DeveRetornarBadRequest()
    {
        var request = new CriarPedidoRequest("Valores Extremos", [new CriarItemPedidoRequest("Produto", int.MaxValue, 999_999_999_999_999_999_999m)]);

        var response = await _client.PostAsJsonAsync("/pedidos", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetPedidosPorId_DeveRetornarPedidoComItens()
    {
        var pedidoCriado = await CriarPedidoAsync("Cliente GET", "Produto GET");

        var pedido = await _client.GetFromJsonAsync<PedidoResponse>($"/pedidos/{pedidoCriado.Id}");

        pedido.Should().NotBeNull();
        pedido!.Id.Should().Be(pedidoCriado.Id);
        pedido.Itens.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetPedidos_ComStatus_DeveFiltrarPedidos()
    {
        await CriarPedidoAsync("Cliente Filtro", "Produto Filtro");

        var result = await _client.GetFromJsonAsync<PagedResult<PedidoListItemResponse>>("/pedidos?status=Novo&page=1&pageSize=20");

        result.Should().NotBeNull();
        result!.Items.Should().OnlyContain(item => item.Status == "Novo");
    }

    [Fact]
    public async Task PutCancelarPedidoNovo_DeveCancelarPedido()
    {
        var pedidoCriado = await CriarPedidoAsync("Cliente Cancelar", "Produto Cancelar");

        var response = await _client.PutAsync($"/pedidos/{pedidoCriado.Id}/cancelar", null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var pedido = await response.Content.ReadFromJsonAsync<PedidoResponse>();
        pedido!.Status.Should().Be("Cancelado");
    }

    [Fact]
    public async Task PutCancelarPedidoPago_DeveRetornarConflict()
    {
        var pedido = Pedido.Criar("Cliente Pago", [new ItemPedido("Produto Pago", 1, 10m)]);
        pedido.MarcarComoPago();

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PedidosDbContext>();
        await dbContext.Pedidos.AddAsync(pedido);
        await dbContext.SaveChangesAsync();

        var response = await _client.PutAsync($"/pedidos/{pedido.Id}/cancelar", null);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    private async Task<PedidoResponse> CriarPedidoAsync(string clienteNome, string produtoNome)
    {
        var request = new CriarPedidoRequest(clienteNome, [new CriarItemPedidoRequest(produtoNome, 1, 10m)]);
        var response = await _client.PostAsJsonAsync("/pedidos", request);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<PedidoResponse>())!;
    }
}
