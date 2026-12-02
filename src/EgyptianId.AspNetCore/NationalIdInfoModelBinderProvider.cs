using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EgyptianId.AspNetCore;

/// <summary>
/// Supplies <see cref="NationalIdInfoModelBinder"/> for action parameters and
/// model properties of type <see cref="NationalIdInfo"/>.
/// </summary>
public sealed class NationalIdInfoModelBinderProvider : IModelBinderProvider
{
    private readonly DateOnly? _today;

    /// <summary>Creates a provider using today in Egypt as the reference date.</summary>
    public NationalIdInfoModelBinderProvider()
    {
    }

    /// <summary>Creates a provider using an explicit reference date for the future-birth check.</summary>
    /// <param name="today">Reference date. Null means today in Egypt.</param>
    public NationalIdInfoModelBinderProvider(DateOnly? today)
    {
        _today = today;
    }

    /// <inheritdoc />
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return context.Metadata.ModelType == typeof(NationalIdInfo)
            ? new NationalIdInfoModelBinder(_today)
            : null;
    }
}
