using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Otterwink.Domain.Entities.Chat;
using Otterwink.Domain.Entities.Identity;
using Otterwink.Infrastructure.Extensions;

namespace Otterwink.Infrastructure
{
    /// <inheritdoc/>
    public class ApplicationContext(DbContextOptions<ApplicationContext> options) : IdentityDbContext<User, IdentityRole<Guid>, Guid> (options)
    {
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
            modelBuilder.ApplySnakeCaseUpperConvention();

            modelBuilder.Entity<IdentityRole<Guid>>().ToTable("IDENTITY_ROLE");
            modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("IDENTITY_USER_ROLE");
            modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("IDENTITY_USER_CLAIM");
            modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("IDENTITY_USER_LOGIN");
            modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("IDENTITY_ROLE_CLAIM");
            modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("IDENTITY_USER_TOKEN");
        }
    }
}
