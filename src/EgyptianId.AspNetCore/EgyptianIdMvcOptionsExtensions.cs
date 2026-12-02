using Microsoft.AspNetCore.Mvc;

namespace EgyptianId.AspNetCore;

/// <summary>Registration helpers for the EgyptianId ASP.NET Core integration.</summary>
public static class EgyptianIdMvcOptionsExtensions
{
    /// <summary>
    /// Registers the <see cref="NationalIdInfo"/> model binder ahead of the built-in binders.
    /// After this, controller actions can take <c>NationalIdInfo</c> parameters directly:
    /// <c>public IActionResult Get(NationalIdInfo id)</c>.
    /// </summary>
    /// <param name="options">The MVC options to configure.</param>
    /// <param name="today">
    /// Reference date for the future-birth check. Null means today in Egypt
    /// (Africa/Cairo). Pass an explicit date in tests or when the caller's
    /// "today" is defined in another time zone.
    /// </param>
    public static MvcOptions AddEgyptianId(this MvcOptions options, DateOnly? today = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.ModelBinderProviders.Insert(0, new NationalIdInfoModelBinderProvider(today));
        return options;
    }
}
