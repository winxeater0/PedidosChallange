using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedidosChallenge.Domain.Entities;

namespace PedidosChallenge.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura o mapeamento EF Core da entidade Pedido.
/// </summary>
public sealed class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");

        builder.Property(pedido => pedido.Id)
            .HasConversion<string>()
            .HasMaxLength(36);

        builder.Property(pedido => pedido.ClienteNome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(pedido => pedido.DataCriacao)
            .IsRequired();

        builder.Property(pedido => pedido.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(pedido => pedido.ValorTotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasMany(pedido => pedido.Itens)
            .WithOne()
            .HasForeignKey(item => item.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata.FindNavigation(nameof(Pedido.Itens))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(pedido => pedido.Status);
        builder.HasIndex(pedido => pedido.DataCriacao);
    }
}
