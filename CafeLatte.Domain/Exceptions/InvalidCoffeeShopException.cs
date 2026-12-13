namespace CafeLatte.Domain.Exceptions;

/// <summary>
/// Represents an exception that occurs when a coffee shop entity is invalid.
/// </summary>
public class InvalidCoffeeShopException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidCoffeeShopException"/> class.
    /// </summary>
    public InvalidCoffeeShopException() : base("Invalid coffee shop details.") { }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidCoffeeShopException"/> class with a specified error message.
    /// </summary>
    public InvalidCoffeeShopException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidCoffeeShopException"/> class with a specified error message and a reference to the inner exception.
    /// </summary>
    public InvalidCoffeeShopException(string message, Exception innerException) : base(message, innerException) { }
}