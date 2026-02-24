using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Infrastructure.Database;

namespace Otterwink.Infrastructure.Entities.Chat
{
    internal class MessageConfiguration : BaseEntityConfiguration<Message>
    {
        protected override ModulePrefix Module => ModulePrefix.Chat;

        protected override void ConfigureSpecific(EntityTypeBuilder<Message> builder)
        {
            builder.Property(m => m.SentAt)
                .IsRequired();

            builder.Property(m => m.Content)
                .HasColumnType("NVARCHAR(MAX)")
                .IsRequired();

            builder.Property(m => m.Role)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
        }
    }
}
