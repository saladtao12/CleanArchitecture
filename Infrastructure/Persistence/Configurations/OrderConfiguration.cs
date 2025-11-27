using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class OrderConfiguration : IEntityTypeConfiguration<Order>
	{
		public void Configure(EntityTypeBuilder<Order> entity)
		{
			entity.HasKey(e => e.Id).HasName("PK__Orders__3214EC07C1605FD3");

			entity.Property(e => e.Notes).HasMaxLength(500);
			entity.Property(e => e.OrderDate).HasDefaultValueSql("(sysdatetime())");
			entity.Property(e => e.ShippingAddress).HasMaxLength(500);
			entity.Property(e => e.Status).HasMaxLength(50);
			entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

			entity.HasOne(d => d.User).WithMany(p => p.Orders)
				.HasForeignKey(d => d.UserId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_Orders_Users");
		}
	}
}
