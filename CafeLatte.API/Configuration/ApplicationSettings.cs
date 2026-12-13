using System.ComponentModel.DataAnnotations;

namespace CafeLatte.API.Configuration;

/// <summary>
/// Represents application-level settings that can be configured through appsettings.json or environment variables.
/// </summary>
public class ApplicationSettings
{
    /// <summary>
    /// Gets or sets the maximum allowed page size for paginated requests.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "MaxPageSize must be greater than 0.")]
    private int MaxPageSize { get; set; } = 100;

    /// <summary>
    /// Gets or sets the default page size for paginated requests.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "DefaultPageSize must be greater than 0.")]
    private int DefaultPageSize { get; set; } = 10;

    /// <summary>
    /// Validates the application settings to ensure consistency.
    /// </summary>
    public void Validate()
    {
        if (DefaultPageSize > MaxPageSize)
        {
            throw new InvalidOperationException("DefaultPageSize cannot be greater than MaxPageSize.");
        }
    }
}