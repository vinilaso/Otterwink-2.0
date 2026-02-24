using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Otterwink.Domain.Entities.Identity;
using Otterwink.Infrastructure.Database;

namespace Otterwink.Infrastructure.Entities.Identity
{
    internal class UserConfiguration : BaseEntityConfiguration<User>
    {
        protected override ModulePrefix Module => ModulePrefix.Identity;

        protected override void ConfigureSpecific(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(u => u.FullName)
                .HasMaxLength(255)
                .IsRequired();

            builder.HasMany(u => u.Conversations)
                .WithOne(c => c.Owner)
                .HasForeignKey(c => c.OwnerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
