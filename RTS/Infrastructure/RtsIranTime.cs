using System.Globalization;

namespace RTS.Infrastructure;

public static class RtsIranTime
{
    private static readonly TimeZoneInfo TehranTimeZone = ResolveTimeZone();

    public static bool TryParseInput(string? value, out DateTime utc)
    {
        utc = default;
        if (!DateTime.TryParseExact(value, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
            return false;
        local = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        if (TehranTimeZone.IsInvalidTime(local))
            return false;

        utc = TimeZoneInfo.ConvertTimeToUtc(local, TehranTimeZone);
        return true;
    }

    public static string ToInput(DateTime? utc)
    {
        if (utc is null)
            return string.Empty;
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc), TehranTimeZone)
            .ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
    }

    public static DateTime ToTehran(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), TehranTimeZone);

    public static DateTimeOffset ToTehranOffset(DateTime utc) =>
        TimeZoneInfo.ConvertTime(new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)), TehranTimeZone);

    private static TimeZoneInfo ResolveTimeZone()
    {
        foreach (var id in new[] { "Asia/Tehran", "Iran Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        throw new InvalidOperationException("Iran time zone is not available on this server.");
    }
}
