using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
	public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
	{
		public void Configure(EntityTypeBuilder<RefreshToken> entity)
		{
			entity.HasKey(e => e.Id).HasName("PK__RefreshT__3214EC0726466F75");

			entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
			entity.Property(e => e.ReplacedByToken).HasMaxLength(200);
			entity.Property(e => e.Token).HasMaxLength(200);

			entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
				.HasForeignKey(d => d.UserId)
				.OnDelete(DeleteBehavior.ClientSetNull)
				.HasConstraintName("FK_RefreshTokens_Users");
		}
	}
}
