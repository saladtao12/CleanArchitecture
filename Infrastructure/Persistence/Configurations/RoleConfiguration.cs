using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class RoleConfiguration : IEntityTypeConfiguration<Role>
	{
		public void Configure(EntityTypeBuilder<Role> entity)
		{
			entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC0784A1FD02");

			entity.HasIndex(e => e.Name, "UQ__Roles__737584F63653547B").IsUnique();

			entity.Property(e => e.Name).HasMaxLength(50);
		}
	}
}
