using System;

namespace CafeLatte.Application.Common
{
    /// <summary>
    /// Represents a standardized response for command operations.
    /// </summary>
    /// <typeparam name="T">The type of the data returned in the response.</typeparam>
    [Serializable]
    public class CommandResponse<T>
    {
        /// <summary>
        /// Gets a value indicating whether the command was successful.
        /// </summary>
        public bool IsSuccess { get; init; }

        /// <summary>
        /// Gets the data returned in the response, if any.
        /// </summary>
        public T? Data { get; init; }

        /// <summary>
        /// Gets the message providing additional information about the response.
        /// </summary>
        public string? Message { get; init; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandResponse{T}"/> class for a successful command execution.
        /// </summary>
        /// <param name="data">The data to return in the response.</param>
        /// <param name="message">An optional message providing additional information.</param>
        public CommandResponse(T data, string? message = null)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data), "Data cannot be null.");

            IsSuccess = true;
            Data = data;
            Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandResponse{T}"/> class for a failed command execution.
        /// </summary>
        /// <param name="message">The error message describing the failure.</param>
        public CommandResponse(string message)
        {
            IsSuccess = false;
            Message = message;
        }

        /// <summary>
        /// Creates a success response with optional data and message.
        /// </summary>
        /// <param name="data">The data to include in the response.</param>
        /// <param name="message">An optional message.</param>
        /// <returns>A successful <see cref="CommandResponse{T}"/>.</returns>
        public static CommandResponse<T> Success(T data, string? message = null)
        {
            return new CommandResponse<T>(data, message);
        }

        /// <summary>
        /// Creates a failure response with a message.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <returns>A failed <see cref="CommandResponse{T}"/>.</returns>
        public static CommandResponse<T> Failure(string message)
        {
            return new CommandResponse<T>(message);
        }
    }
}