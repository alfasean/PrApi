using NodaTime;
using System.Globalization;

namespace TaskApi.Application.Extensions;

public static class ZonedDateTimeExtension
{
    public static ZonedDateTime ToJakartaZone(this ZonedDateTime time)
    {
        var zone = DateTimeZoneProviders.Tzdb["Asia/Jakarta"];
        return time.WithZone(zone);
    }

    public static ZonedDateTime ToJakartaZone(this LocalDateTime time)
    {
        var zone = DateTimeZoneProviders.Tzdb["Asia/Jakarta"];
        return time.InZoneStrictly(zone);
    }

    public static string FormatWithJakartaZone(this ZonedDateTime time, string pattern = "dd-MM-uuuu HH:mm:ss")
    {
        return time.ToJakartaZone().ToString(pattern, CultureInfo.CurrentCulture);
    }
}