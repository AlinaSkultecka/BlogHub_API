namespace BlogHub_API.Infrastructure.Logging;

public interface IBlobLoggingService
{
    Task LogAsync(string message);
}