using FluentAssertions;
using PedidosChallenge.Domain.Entities;
using PedidosChallenge.Domain.Enums;
using PedidosChallenge.Domain.Exceptions;

namespace PedidosChallenge.UnitTests.Domain;

public sealed class PedidoTests
{
    [Fact]
    public void Criar_DeveCalcularValorTotalEStatusNovo()
    {
        var itens = new[]
        {
            new ItemPedido("Produto A", 2, 10.5m),
            new ItemPedido("Produto B", 1, 5m)
        };

        var pedido = Pedido.Criar("Maria Silva", itens);

        pedido.Status.Should().Be(PedidoStatus.Novo);
        pedido.ValorTotal.Should().Be(26m);
        pedido.Itens.Should().HaveCount(2);
        pedido.DataCriacao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Criar_SemItens_DeveFalhar()
    {
        var act = () => Pedido.Criar("Maria Silva", []);

        act.Should().Throw<DomainException>()
            .WithMessage("O pedido deve possuir ao menos um item.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CriarItem_ComQuantidadeInvalida_DeveFalhar(int quantidade)
    {
        var act = () => new ItemPedido("Produto A", quantidade, 10m);

        act.Should().Throw<DomainException>()
            .WithMessage("A quantidade deve ser maior que zero.");
    }

    [Fact]
    public void Cancelar_PedidoNovo_DeveAlterarStatusParaCancelado()
    {
        var pedido = Pedido.Criar("Maria Silva", [new ItemPedido("Produto A", 1, 10m)]);

        pedido.Cancelar();

        pedido.Status.Should().Be(PedidoStatus.Cancelado);
    }

    [Fact]
    public void Cancelar_PedidoPago_DeveFalhar()
    {
        var pedido = Pedido.Criar("Maria Silva", [new ItemPedido("Produto A", 1, 10m)]);
        pedido.MarcarComoPago();

        var act = pedido.Cancelar;

        act.Should().Throw<DomainException>()
            .WithMessage("Pedido pago não pode ser cancelado.");
    }
}
