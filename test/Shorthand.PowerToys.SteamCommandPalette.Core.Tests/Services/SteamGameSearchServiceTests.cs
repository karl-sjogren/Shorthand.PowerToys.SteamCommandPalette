using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;
using Shorthand.PowerToys.SteamCommandPalette.Core.Services;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Tests.Services;

public class SteamGameSearchServiceTests {
    private readonly ISteamLibraryService _steamLibraryService = A.Fake<ISteamLibraryService>();
    private readonly FakeTimeProvider _timeProvider = new();

    [Theory]
    [InlineData("rim", "RimWorld")]
    [InlineData("SID MEIERS", "Sid Meier's Civilization VI")]
    [InlineData("civilization sid", "Sid Meier's Civilization VI")]
    [InlineData("amongus", "Among Us")]
    [InlineData("pokemon", "Pokémon™")]
    [InlineData("nvidia vr", "NVIDIA® VR Funhouse")]
    public void Search_MatchingQuery_ReturnsGame(string query, string expected) {
        // Arrange
        SetGames("RimWorld", "Sid Meier's Civilization VI", "Among Us", "Pokémon™", "NVIDIA® VR Funhouse");

        // Act
        var result = CreateService().Search(query);

        // Assert
        result.ShouldHaveSingleItem().Name.ShouldBe(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("r")]
    [InlineData("=")]
    [InlineData("+-*/")]
    [InlineData("rimworld notepad")]
    [InlineData("rwd")]
    public void Search_NonMatchingQuery_ReturnsEmpty(string query) {
        // Arrange
        SetGames("RimWorld");

        // Act
        var result = CreateService().Search(query);

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void Search_MultipleMatches_ReturnsBestMatchFirst() {
        // Arrange
        SetGames("Supermarket", "The Market", "Market Two", "Market One");

        // Act
        var result = CreateService().Search("market");

        // Assert
        result.Select(game => game.Name).ShouldBe(["Market Two", "Market One", "The Market", "Supermarket"]);
    }

    [Fact]
    public void Search_RepeatedWithinCacheDuration_ReadsLibraryOnce() {
        // Arrange
        SetGames("RimWorld");
        var service = CreateService();

        // Act
        service.Search("rim");
        service.Search("rimw");

        // Assert
        A.CallTo(() => _steamLibraryService.GetInstalledGames()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public void Search_AfterCacheHasExpired_ReturnsNewlyInstalledGames() {
        // Arrange
        SetGames("RimWorld");
        var service = CreateService();
        service.Search("terraria").ShouldBeEmpty();
        SetGames("RimWorld", "Terraria");
        _timeProvider.Advance(TimeSpan.FromMinutes(1));

        // Act
        var result = service.Search("terraria");

        // Assert
        result.ShouldHaveSingleItem().Name.ShouldBe("Terraria");
    }

    private SteamGameSearchService CreateService() {
        return new SteamGameSearchService(_steamLibraryService, _timeProvider);
    }

    private void SetGames(params string[] names) {
        SteamGame[] games = [.. names.Select((name, index) => new SteamGame((uint)index + 1, name, null, 0, null, null))];
        A.CallTo(() => _steamLibraryService.GetInstalledGames()).Returns(games);
    }
}
