using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Infrastructure.Database;

namespace Otterwink.Infrastructure.Entities.Chat
{
    internal class ConversationConfiguration : BaseEntityConfiguration<Conversation>
    {
        protected override ModulePrefix Module => ModulePrefix.Chat;

        protected override void ConfigureSpecific(EntityTypeBuilder<Conversation> builder)
        {
            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.Title)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasMany(c => c.Messages)
                .WithOne(m => m.Conversation)
                .HasForeignKey(m => m.ConversationId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
