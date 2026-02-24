using Otterwink.Domain.Interfaces;

namespace Otterwink.Infrastructure.Database
{
    public sealed class UnitOfWork(ApplicationContext context) : IUnitOfWork
    {
        public async Task<bool> CommitAsync(CancellationToken cancellationToken = default)
        {
            int rowsAffected = await context.SaveChangesAsync(cancellationToken);
            return rowsAffected > 0;
        }
    }
}
