using Otterwink.Domain.Entities;

namespace Otterwink.Domain.Exceptions.Entities
{
    public abstract class EntityNotFoundException(string message) : Exception(message);

    public class EntityNotFoundException<TEntity>(Guid entityId) : 
        EntityNotFoundException($"Entity \"{typeof(TEntity).Name}\" ({entityId}) was not found.") 
        where TEntity : IBaseEntity;
}
