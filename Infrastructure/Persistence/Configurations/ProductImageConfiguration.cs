using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
	{
		public void Configure(EntityTypeBuilder<ProductImage> entity)
		{
			entity.HasKey(e => e.Id).HasName("PK__ProductI__3214EC0710C71978");

			entity.Property(e => e.ContentType).HasMaxLength(100);
			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
			entity.Property(e => e.FileName).HasMaxLength(255);
			entity.Property(e => e.FilePath).HasMaxLength(500);

			entity.HasOne(d => d.Product).WithMany(p => p.ProductImages)
				.HasForeignKey(d => d.ProductId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_ProductImages_Products");
		}
	}
}
