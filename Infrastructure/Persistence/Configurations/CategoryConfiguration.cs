using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class CategoryConfiguration : IEntityTypeConfiguration<Category>
	{
		public void Configure(EntityTypeBuilder<Category> entity)
		{
			entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC078CC9457B");

			entity.HasIndex(e => e.Slug, "UQ__Categori__BC7B5FB61B5AB120").IsUnique();

			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
			entity.Property(e => e.IsActive).HasDefaultValue(true);
			entity.Property(e => e.Name).HasMaxLength(100);
			entity.Property(e => e.Slug).HasMaxLength(100);

			entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
				.HasForeignKey(d => d.ParentId)
				.HasConstraintName("FK_Categories_Parent");
		}
	}
}
