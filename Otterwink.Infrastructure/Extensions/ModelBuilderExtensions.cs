using Microsoft.EntityFrameworkCore;
using Otterwink.Shared.Extensions;

namespace Otterwink.Infrastructure.Extensions
{
    internal static class ModelBuilderExtensions
    {
        internal static void ApplySnakeCaseUpperConvention(this ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.Name.ToSnakeCaseUpper());
                }
            }
        }
    }
}
