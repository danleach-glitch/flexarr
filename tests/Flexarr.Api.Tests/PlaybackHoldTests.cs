using Flexarr.Api.Books;
using Flexarr.Api.Playback;
using Flexarr.Streaming;

namespace Flexarr.Api.Tests;

/// <summary>A book's or podcast episode's place is held until it's been heard from (see <see cref="PlaybackSession.Held"/>).</summary>
public class PlaybackHoldTests
{
    private static readonly DateTime Start = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void APodcastSkippedToItsLastSeconds_EndsAsItSays()
    {
        var session = Podcast(3600);
        Assert.False(session.Held(new ProgressRequest(1800), 1795, Start));
        Assert.True(session.Held(new ProgressRequest(3580), null, Start.AddSeconds(10))); // scrubbed to the outro

        Assert.False(session.Held(new ProgressRequest(3600, Ended: true), null, Start.AddSeconds(30)));
    }

    [Fact]
    public void SkippingTheLastFewMinutes_EndsABookToo()
    {
        var session = Book(36000);
        Assert.False(session.Held(new ProgressRequest(35500), 35495, Start));
        Assert.True(session.Held(new ProgressRequest(35970), null, Start.AddSeconds(10)));

        Assert.False(session.Held(new ProgressRequest(36000, Ended: true), null, Start.AddSeconds(20)));
    }

    [Fact]
    public void AScrubFromTheMiddleToTheEnd_DoesntEndABookOrAPodcast()
    {
        foreach (var session in new[] { Book(36000), Podcast(36000) })
        {
            Assert.False(session.Held(new ProgressRequest(5000), 4995, Start));
            Assert.True(session.Held(new ProgressRequest(30000), null, Start.AddSeconds(10)));

            Assert.True(session.Held(new ProgressRequest(36000, Ended: true), null, Start.AddSeconds(20)));
        }
    }

    [Fact]
    public void AShortEpisodeHeardFromTheStart_Ends()
    {
        var session = Podcast(25);
        Assert.True(session.Held(new ProgressRequest(10), null, Start)); // nothing saved: held until heard for a while

        Assert.False(session.Held(new ProgressRequest(25, Ended: true), null, Start.AddSeconds(15)));
    }

    [Fact]
    public void APlaybackGotReadyAheadOfPlay_IsJudgedFromWhenPlayStarted()
    {
        var session = Book(36000);
        session.TakenUpAt = Start.AddMinutes(20); // got ready when the book's page opened, played 20 minutes later

        Assert.True(session.Held(new ProgressRequest(9000), 5000, Start.AddMinutes(20).AddSeconds(5)));
    }

    [Fact]
    public void ResumingAtSpeed_AfterAPause_IsntAJump()
    {
        var session = Book(36000);
        Assert.False(session.Held(new ProgressRequest(5000), 4995, Start));
        Assert.False(session.Held(new ProgressRequest(5010, Paused: true), null, Start.AddSeconds(5)));

        // Resumed some time later at 3.5×, with no report on resuming: 15 seconds on, 52 seconds of the book.
        Assert.False(session.Held(new ProgressRequest(5062), null, Start.AddMinutes(10)));
    }

    private static PlaybackSession Podcast(double duration) => Session(duration, book: false);

    private static PlaybackSession Book(double duration) => Session(duration, book: true);

    private static PlaybackSession Session(double duration, bool book) => new()
    {
        Id = "s",
        ItemId = Guid.NewGuid(),
        ProfileId = "owner",
        FileId = Guid.Empty,
        FilePath = "",
        Container = null,
        DurationSeconds = duration,
        Method = PlaybackMethod.DirectPlay,
        Subtitles = [],
        CreditsStart = null,
        BookParts = book ? [new BookPart(0, Guid.Empty, "", 0, duration, "mp4", "aac", 0, false)] : null,
        HoldsPlace = true,
        Created = Start,
    };
}
