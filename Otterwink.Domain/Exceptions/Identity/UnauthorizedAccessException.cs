namespace Otterwink.Domain.Exceptions.Identity
{
    public class UnauthorizedAccessException(string? message) : Exception(message);
}
