using Catalogo.Api.Persistence;

namespace Catalogo.Tests;

public class EventCursorTests
{
    [Fact]
    public void Encoded_cursor_can_be_parsed_back()
    {
        var cursor = new EventCursor(new DateTimeOffset(2027, 1, 15, 21, 0, 0, TimeSpan.Zero), Guid.NewGuid());

        var parsed = EventCursor.TryParse(cursor.Encode(), out var parsedCursor);

        Assert.True(parsed);
        Assert.Equal(cursor, parsedCursor);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a cursor")]
    [InlineData("bm90LWEtY3Vyc29y")]
    public void Rejects_text_that_is_not_a_cursor(string? text)
    {
        Assert.False(EventCursor.TryParse(text, out var cursor));
        Assert.Null(cursor);
    }
}