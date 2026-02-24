using Microsoft.AspNetCore.Identity;
using Otterwink.Domain.Entities.Chat;

namespace Otterwink.Domain.Entities.Identity
{
    public class User : IdentityUser<Guid>, IBaseEntity
    {
        private readonly List<Conversation> _conversations = [];

        public string? FullName {  get; set; }
        public UserRole Role { get; set; }
        public IReadOnlyList<Conversation> Conversations => _conversations.AsReadOnly();

        public bool Equals(IBaseEntity? other)
        {
            if (other is null) return false;
            if (other is not User) return false;

            if (ReferenceEquals(this, other)) return true;

            return Id.Equals(other.Id);
        }
    }
}
