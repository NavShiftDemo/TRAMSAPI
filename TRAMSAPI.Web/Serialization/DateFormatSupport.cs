using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TRAMSAPI.Application.Serialization;

namespace TRAMSAPI.Web.Serialization;

/// <summary>
/// Model binder provider for <see cref="DateOnly"/> query/route parameters using <c>dd-MM-yyyy</c>.
/// </summary>
public sealed class DateOnlyModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return context.Metadata.UnderlyingOrModelType == typeof(DateOnly)
            ? new DateOnlyModelBinder()
            : null;
    }
}

public sealed class DateOnlyModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        ArgumentNullException.ThrowIfNull(bindingContext);

        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);

        var rawValue = valueResult.FirstValue;
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return Task.CompletedTask;
        }

        if (DateOnly.TryParseExact(
                rawValue.Trim(),
                DateFormatConstants.AcceptedDateFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsed))
        {
            bindingContext.Result = ModelBindingResult.Success(parsed);
            return Task.CompletedTask;
        }

        bindingContext.ModelState.TryAddModelError(
            bindingContext.ModelName,
            $"Invalid date '{rawValue}'. Expected format: {DateFormatConstants.DateFormat}.");

        return Task.CompletedTask;
    }
}
