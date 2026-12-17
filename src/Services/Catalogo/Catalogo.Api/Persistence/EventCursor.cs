using System.Buffers.Text;
using System.Globalization;
using System.Text;

namespace Catalogo.Api.Persistence;

public sealed record EventCursor(DateTimeOffset StartsAt, Guid EventId)
{
    private const char Separator = '|';

    public string Encode() =>
        Base64Url.EncodeToString(Encoding.UTF8.GetBytes($"{StartsAt.ToString("O", CultureInfo.InvariantCulture)}{Separator}{EventId}"));

    public static bool TryParse(string? text, out EventCursor? cursor)
    {
        cursor = null;
        if (string.IsNullOrEmpty(text) || !Base64Url.IsValid(text))
            return false;

        var parts = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(text)).Split(Separator);
        if (parts.Length != 2
            || !DateTimeOffset.TryParseExact(parts[0], "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var startsAt)
            || !Guid.TryParse(parts[1], out var eventId))
            return false;

        cursor = new EventCursor(startsAt, eventId);
        return true;
    }
}