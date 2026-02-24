using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Otterwink.Domain.Entities;
using Otterwink.Infrastructure.Database;
using Otterwink.Shared.Extensions;

namespace Otterwink.Infrastructure.Entities
{
    internal abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : class, IBaseEntity
    {
        protected abstract ModulePrefix Module { get; }

        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.ToTable(GetTableName());

            builder.HasKey(entity => entity.Id);

            builder.Property(entity => entity.Id)
                .ValueGeneratedNever()
                .IsRequired();

            ConfigureSpecific(builder);
        }

        private string GetTableName()
        {
            string className = typeof(T).Name;
            return $"{Module.Value}_{className.ToSnakeCaseUpper()}";
        }

        protected abstract void ConfigureSpecific(EntityTypeBuilder<T> builder);
    }
}
