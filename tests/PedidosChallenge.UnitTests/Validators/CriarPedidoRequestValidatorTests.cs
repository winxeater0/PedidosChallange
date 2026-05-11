using FluentAssertions;
using PedidosChallenge.Application.DTOs;
using PedidosChallenge.Application.Validators;

namespace PedidosChallenge.UnitTests.Validators;

public sealed class CriarPedidoRequestValidatorTests
{
    private readonly CriarPedidoRequestValidator _validator = new();

    [Fact]
    public void Validar_ComPedidoValido_DeveSerValido()
    {
        var request = new CriarPedidoRequest("Maria Silva", [new CriarItemPedidoRequest("Produto A", 2, 10m)]);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validar_SemCliente_DeveSerInvalido()
    {
        var request = new CriarPedidoRequest("", [new CriarItemPedidoRequest("Produto A", 2, 10m)]);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CriarPedidoRequest.ClienteNome));
    }

    [Fact]
    public void Validar_SemItens_DeveSerInvalido()
    {
        var request = new CriarPedidoRequest("Maria Silva", []);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(CriarPedidoRequest.Itens));
    }

    [Fact]
    public void Validar_ComQuantidadeInvalida_DeveSerInvalido()
    {
        var request = new CriarPedidoRequest("Maria Silva", [new CriarItemPedidoRequest("Produto A", 0, 10m)]);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains(nameof(CriarItemPedidoRequest.Quantidade)));
    }

    [Fact]
    public void Validar_ComPrecoInvalido_DeveSerInvalido()
    {
        var request = new CriarPedidoRequest("Maria Silva", [new CriarItemPedidoRequest("Produto A", 1, 0m)]);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains(nameof(CriarItemPedidoRequest.PrecoUnitario)));
    }

    [Fact]
    public void Validar_ComQuantidadeExtrema_DeveSerInvalido()
    {
        var request = new CriarPedidoRequest("Maria Silva", [new CriarItemPedidoRequest("Produto A", 10_001, 10m)]);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains(nameof(CriarItemPedidoRequest.Quantidade)));
    }

    [Fact]
    public void Validar_ComPrecoExtremo_DeveSerInvalido()
    {
        var request = new CriarPedidoRequest("Maria Silva", [new CriarItemPedidoRequest("Produto A", 1, 1_000_000.01m)]);

        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName.Contains(nameof(CriarItemPedidoRequest.PrecoUnitario)));
    }
}
