using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class UserConfiguration : IEntityTypeConfiguration<User>
	{
		public void Configure(EntityTypeBuilder<User> entity)
		{
			entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07E8C01110");

			entity.HasIndex(e => e.Email, "UQ__Users__A9D1053496870AA0").IsUnique();

			entity.HasIndex(e => e.UserName, "UQ__Users__C9F28456A3FDECF5").IsUnique();

			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
			entity.Property(e => e.Email).HasMaxLength(255);
			entity.Property(e => e.FullName).HasMaxLength(100);
			entity.Property(e => e.IsActive).HasDefaultValue(true);
			entity.Property(e => e.PasswordHash).HasMaxLength(255);
			entity.Property(e => e.UserName).HasMaxLength(50);

			entity.HasMany(d => d.Roles).WithMany(p => p.Users)
				.UsingEntity<Dictionary<string, object>>(
					"UserRole",
					r => r.HasOne<Role>().WithMany()
						.HasForeignKey("RoleId")
						.OnDelete(DeleteBehavior.ClientSetNull)
						.HasConstraintName("FK_UserRoles_Roles"),
					l => l.HasOne<User>().WithMany()
						.HasForeignKey("UserId")
						.OnDelete(DeleteBehavior.ClientSetNull)
						.HasConstraintName("FK_UserRoles_Users"),
					j =>
					{
						j.HasKey("UserId", "RoleId");
						j.ToTable("UserRoles");
					});
		}
	}
}
