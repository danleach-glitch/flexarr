using Flexarr.Api.Endpoints;
using Flexarr.Core.Media;

namespace Flexarr.Api.Tests;

public class UpcomingRowTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

    private static UpcomingDto Episode(string series, int season, int episode, DateTime date, bool available = false) =>
        new($"sonarr-a-{series}-{season}-{episode}", MediaKind.Episode, $"Episode {episode}", series, season, episode, date, "Airs", null, null, null, null, available, null);

    private static UpcomingDto Film(string title, DateTime date) =>
        new($"radarr-a-{title}", MediaKind.Movie, title, null, null, null, date, "Digital release", null, null, null, null, false, null);

    [Fact]
    public void AShowsEpisodesOnTheSameDay_TakeOnePlace_SayingHowMany()
    {
        var drop = Now.AddDays(1);
        var upcoming = Enumerable.Range(1, 7).Select(e => Episode("Trinity", 1, e, drop)).Append(Film("Dune", drop.AddHours(1))).ToList();

        var row = upcoming.ForRow(Now);

        Assert.Equal(2, row.Count);
        var trinity = row[0];
        Assert.Equal((1, 1, 7, 1, 7), (trinity.SeasonNumber, trinity.EpisodeNumber, trinity.EpisodeCount, trinity.LastSeasonNumber, trinity.LastEpisodeNumber));
        Assert.Null(row[1].EpisodeCount);
    }

    [Fact]
    public void AWeeklyShow_KeepsACardEachWeek()
    {
        var row = new[] { Episode("Slow Horses", 5, 1, Now.AddDays(1)), Episode("Slow Horses", 5, 2, Now.AddDays(8)) }.ForRow(Now);

        Assert.Equal(2, row.Count);
        Assert.All(row, u => Assert.Null(u.EpisodeCount));
    }

    [Fact]
    public void TheSixteenPlaces_GoToDifferentTitles_AfterGrouping()
    {
        var upcoming = Enumerable.Range(1, 10).Select(e => Episode("Trinity", 1, e, Now.AddHours(2)))
            .Concat(Enumerable.Range(1, 20).Select(i => Film($"Film {i}", Now.AddDays(2).AddMinutes(i))));

        var row = upcoming.ForRow(Now);

        Assert.Equal(16, row.Count);
        Assert.Equal(10, row[0].EpisodeCount);
        Assert.Equal(15, row.Count(u => u.Kind == MediaKind.Movie));
    }

    [Fact]
    public void WhatsAlreadyIn_OrLongGone_IsLeftOut()
    {
        var row = new[]
        {
            Episode("Trinity", 1, 1, Now.AddHours(-1), available: true),
            Episode("Trinity", 1, 2, Now.AddHours(-1)),
            Episode("Old", 1, 1, Now.AddDays(-1)),
        }.ForRow(Now);

        var only = Assert.Single(row);
        Assert.Equal(2, only.EpisodeNumber);
        Assert.Null(only.EpisodeCount);
    }

    [Fact]
    public void AGroupsDownload_IsHowFarTheWholeGroupHasGot()
    {
        var drop = Now.AddDays(1);
        var upcoming = Enumerable.Range(1, 4).Select(e => Episode("Trinity", 1, e, drop)).ToList();
        upcoming[2] = upcoming[2] with { Download = new DownloadStateDto(0.8, "10m", "downloading") };

        var trinity = Assert.Single(upcoming.ForRow(Now));

        Assert.Equal(0.2, trinity.Download?.Progress);
        Assert.Null(Assert.Single(new[] { Episode("Quiet", 1, 1, drop), Episode("Quiet", 1, 2, drop) }.ForRow(Now)).Download);
    }

    [Fact]
    public void EpisodesEitherSideOfMidnight_StayTogether_ButADailyShowGetsACardADay()
    {
        var late = new DateTime(2026, 12, 1, 23, 30, 0, DateTimeKind.Utc);
        var pair = new[] { Episode("Trinity", 1, 1, late), Episode("Trinity", 1, 2, late.AddHours(1)) }.ForRow(Now);
        Assert.Equal(2, Assert.Single(pair).EpisodeCount);

        var daily = Enumerable.Range(0, 3).Select(d => Episode("Tonight Show", 12, d + 1, late.AddDays(d))).ForRow(Now);
        Assert.Equal(3, daily.Count);
    }

    [Fact]
    public void TwoShowsWithOneTitle_StayApart()
    {
        var drop = Now.AddDays(1);
        var row = new[] { Episode("Ghosts", 1, 1, drop) with { Poster = "us.jpg" }, Episode("Ghosts", 3, 4, drop) with { Poster = "uk.jpg" } }.ForRow(Now);

        Assert.Equal(2, row.Count);
        Assert.All(row, u => Assert.Null(u.EpisodeCount));
    }

    [Fact]
    public void AGroupShowsTheShowsArt_NotTheFirstEpisodesStill()
    {
        var drop = Now.AddDays(1);
        var episodes = Enumerable.Range(1, 3).Select(e => Episode("Trinity", 1, e, drop) with { Still = $"still-{e}.jpg", ShowArt = "fanart.jpg" });

        Assert.Equal("fanart.jpg", Assert.Single(episodes.ForRow(Now)).Still);
        Assert.Equal("still-1.jpg", Assert.Single(new[] { Episode("Solo", 1, 1, drop) with { Still = "still-1.jpg", ShowArt = "fanart.jpg" } }.ForRow(Now)).Still);
    }

    [Fact]
    public void ShowArt_IsNeverSent()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(Episode("Trinity", 1, 1, Now) with { ShowArt = "fanart.jpg" });
        Assert.DoesNotContain("fanart.jpg", json, StringComparison.Ordinal);
    }
}
