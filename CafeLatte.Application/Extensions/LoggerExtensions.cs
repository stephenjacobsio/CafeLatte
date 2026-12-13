using Microsoft.Extensions.Logging;

namespace CafeLatte.Application.Extensions;

/// <summary>
/// Provides extension methods for structured logging of commands.
/// </summary>
public static class LoggerExtensions
{
    /// <summary>
    /// Logs the execution of a command with its details.
    /// </summary>
    /// <typeparam name="TCommand">The type of the command.</typeparam>
    /// <param name="logger">The logger instance.</param>
    /// <param name="command">The command being executed.</param>
    public static void LogCommandExecution<TCommand>(this ILogger logger, TCommand command)
    {
        logger.LogInformation("Executing command: {CommandType} with details: {@Command}", typeof(TCommand).Name, command);
    }

    /// <summary>
    /// Logs the successful execution of a command with its details.
    /// </summary>
    /// <typeparam name="TCommand">The type of the command.</typeparam>
    /// <param name="logger">The logger instance.</param>
    /// <param name="command">The successfully executed command.</param>
    public static void LogCommandSuccess<TCommand>(this ILogger logger, TCommand command)
    {
        logger.LogInformation("Successfully executed command: {CommandType} with details: {@Command}", typeof(TCommand).Name, command);
    }

    /// <summary>
    /// Logs the failure of a command, including the exception details.
    /// </summary>
    /// <typeparam name="TCommand">The type of the command.</typeparam>
    /// <param name="logger">The logger instance.</param>
    /// <param name="command">The command that failed execution.</param>
    /// <param name="exception">The exception that occurred.</param>
    public static void LogCommandFailure<TCommand>(this ILogger logger, TCommand command, Exception exception)
    {
        logger.LogError(exception, "Failed to execute command: {CommandType} with details: {@Command}", typeof(TCommand).Name, command);
    }
}