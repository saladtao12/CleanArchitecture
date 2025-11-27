using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
	{
		public void Configure(EntityTypeBuilder<OrderItem> entity)
		{
			entity.HasKey(e => e.Id).HasName("PK__OrderIte__3214EC07F7B5A80C");

			entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

			entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
				.HasForeignKey(d => d.OrderId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_OrderItems_Orders");

			entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
				.HasForeignKey(d => d.ProductId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_OrderItems_Products");
		}
	}
}
