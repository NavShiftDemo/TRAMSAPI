using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TRAMSAPI.Application.Serialization;

public static class DateFormatConstants
{
    public const string DateFormat = "dd-MM-yyyy";
    public const string DateTimeFormat = "dd-MM-yyyy HH:mm:ss";
    public static readonly string[] AcceptedDateFormats = [DateFormat, "yyyy-MM-dd"];
    public static readonly string[] AcceptedDateTimeFormats =
    [
        DateTimeFormat,
        "dd-MM-yyyyTHH:mm:ss",
        DateFormat,
        "yyyy-MM-ddTHH:mm:ssZ",
        "yyyy-MM-ddTHH:mm:ss.FFFFFFFZ",
        "yyyy-MM-dd"
    ];
}

/// <summary>
/// Serializes and deserializes <see cref="DateOnly"/> values using <c>dd-MM-yyyy</c>.
/// </summary>
public sealed class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (!string.IsNullOrWhiteSpace(value) &&
            DateOnly.TryParseExact(value.Trim(), DateFormatConstants.AcceptedDateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return parsed;
        }

        throw new JsonException($"Invalid date '{value}'. Expected format: {DateFormatConstants.DateFormat}.");
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(DateFormatConstants.DateFormat, CultureInfo.InvariantCulture));
    }
}

/// <summary>
/// Serializes and deserializes <see cref="DateTime"/> values using <c>dd-MM-yyyy HH:mm:ss</c>.
/// </summary>
public sealed class DateTimeJsonConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (!string.IsNullOrWhiteSpace(value) &&
            DateTime.TryParseExact(
                value.Trim(),
                DateFormatConstants.AcceptedDateTimeFormats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var parsed))
        {
            return parsed;
        }

        throw new JsonException($"Invalid date/time '{value}'. Expected format: {DateFormatConstants.DateTimeFormat}.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(DateFormatConstants.DateTimeFormat, CultureInfo.InvariantCulture));
    }
}
