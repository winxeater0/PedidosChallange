using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidosChallenge.Domain.Entities;

namespace PedidosChallenge.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura o mapeamento EF Core da entidade ItemPedido.
/// </summary>
public sealed class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ItemPedido> builder)
    {
        builder.ToTable("ItensPedido");

        builder.Property(item => item.Id)
            .HasConversion<string>()
            .HasMaxLength(36);

        builder.Property(item => item.PedidoId)
            .HasConversion<string>()
            .HasMaxLength(36);

        builder.Property(item => item.ProdutoNome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(item => item.Quantidade)
            .IsRequired();

        builder.Property(item => item.PrecoUnitario)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Ignore(item => item.ValorTotal);
    }
}
