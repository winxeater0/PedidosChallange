using FluentValidation;
using PedidosChallenge.Application.DTOs;

namespace PedidosChallenge.Application.Validators;

/// <summary>
/// Valida os dados de entrada para criação de pedidos.
/// </summary>
public sealed class CriarPedidoRequestValidator : AbstractValidator<CriarPedidoRequest>
{
    public CriarPedidoRequestValidator()
    {
        RuleFor(request => request.ClienteNome)
            .NotEmpty().WithMessage("O nome do cliente é obrigatório.")
            .MaximumLength(150).WithMessage("O nome do cliente deve ter no máximo 150 caracteres.");

        RuleFor(request => request.Itens)
            .NotNull().WithMessage("O pedido deve possuir ao menos um item.")
            .NotEmpty().WithMessage("O pedido deve possuir ao menos um item.");

        RuleForEach(request => request.Itens).ChildRules(item =>
        {
            item.RuleFor(x => x.ProdutoNome)
                .NotEmpty().WithMessage("O nome do produto é obrigatório.")
                .MaximumLength(150).WithMessage("O nome do produto deve ter no máximo 150 caracteres.");

            item.RuleFor(x => x.Quantidade)
                .GreaterThan(0).WithMessage("A quantidade deve ser maior que zero.")
                .LessThanOrEqualTo(10_000).WithMessage("A quantidade deve ser menor ou igual a 10000.");

            item.RuleFor(x => x.PrecoUnitario)
                .GreaterThan(0).WithMessage("O preço unitário deve ser maior que zero.")
                .LessThanOrEqualTo(1_000_000m).WithMessage("O preço unitário deve ser menor ou igual a 1000000.");
        });
    }
}
