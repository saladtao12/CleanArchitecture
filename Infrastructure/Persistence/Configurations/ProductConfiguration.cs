
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Infrastructure.Persistence.Configurations
{
	public class ProductConfiguration : IEntityTypeConfiguration<Product>
	{
		public void Configure(EntityTypeBuilder<Product> builder)
		{
			builder.HasKey(e => e.Id).HasName("PK__Products__3214EC07AB5C0A83");

			builder.HasIndex(e => e.Slug, "UQ__Products__BC7B5FB67E95504A").IsUnique();

			builder.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
			builder.Property(e => e.IsActive).HasDefaultValue(true);
			builder.Property(e => e.Name).HasMaxLength(200);
			builder.Property(e => e.Price).HasColumnType("decimal(18, 2)");
			builder.Property(e => e.Slug).HasMaxLength(200);

			builder.HasOne(d => d.Category).WithMany(p => p.Products)
				.HasForeignKey(d => d.CategoryId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_Products_Categories");
		}
	}
}

