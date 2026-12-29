using System.IO.Abstractions.TestingHelpers;
using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;
using Shorthand.PowerToys.SteamCommandPalette.Core.Services;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Tests.Services;

public class SteamLibraryServiceTests {
    private const string _iconName = "858961e95fbf869f136e1770d586e0caefd4cfac.jpg";

    private readonly ISteamLocator _steamLocator = A.Fake<ISteamLocator>();
    private readonly MockFileSystem _fileSystem = new();

    public SteamLibraryServiceTests() {
        A.CallTo(() => _steamLocator.GetSteamPath()).Returns("c:/steam");
    }

    [Fact]
    public void GetInstalledGames_WhenSteamIsNotInstalled_ReturnsEmpty() {
        // Arrange
        A.CallTo(() => _steamLocator.GetSteamPath()).Returns(null);

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void GetInstalledGames_MultipleLibraries_ReturnsEachGameOnce() {
        // Arrange
        AddLibraryFolders(@"C:\\Steam", @"D:\\Games", @"E:\\Disconnected");
        AddManifest(@"C:\Steam", 105600, "Terraria");
        AddManifest(@"D:\Games", 620, "Portal 2");

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.Select(game => game.Name).ShouldBe(["Portal 2", "Terraria"]);
    }

    [Fact]
    public void GetInstalledGames_WithoutLibraryFoldersFile_ReturnsGamesFromSteamPath() {
        // Arrange
        AddManifest(@"C:\Steam", 105600, "Terraria");

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        var game = result.ShouldHaveSingleItem();
        game.AppId.ShouldBe(105600u);
        game.LaunchUrl.ShouldBe("steam://rungameid/105600");
        game.LastPlayed.ShouldBeNull();
        game.SizeOnDisk.ShouldBe(1024);
        game.IconPath.ShouldBeNull();
        game.ArtworkPath.ShouldBeNull();
    }

    [Fact]
    public void GetInstalledGames_WithLastPlayed_ReturnsMostRecentFirst() {
        // Arrange
        AddManifest(@"C:\Steam", 1, "Never played");
        AddManifest(@"C:\Steam", 2, "Played long ago", lastPlayed: 1000);
        AddManifest(@"C:\Steam", 3, "Played recently", lastPlayed: 2000);

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.Select(game => game.Name).ShouldBe(["Played recently", "Played long ago", "Never played"]);
        result[0].LastPlayed.ShouldBe(DateTimeOffset.FromUnixTimeSeconds(2000));
    }

    [Theory]
    [InlineData(4, true)]
    [InlineData(6, true)]
    [InlineData(68, true)]
    [InlineData(2, false)]
    [InlineData(1026, false)]
    public void GetInstalledGames_StateFlags_OnlyReturnsInstalledGames(int stateFlags, bool expected) {
        // Arrange
        AddManifest(@"C:\Steam", 105600, "Terraria", stateFlags);

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.Any().ShouldBe(expected);
    }

    [Fact]
    public void GetInstalledGames_SteamworksRedistributables_AreExcluded() {
        // Arrange
        AddManifest(@"C:\Steam", 228980, "Steamworks Common Redistributables");

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.ShouldBeEmpty();
    }

    [Fact]
    public void GetInstalledGames_UnreadableManifests_AreSkipped() {
        // Arrange
        AddManifest(@"C:\Steam", 105600, "Terraria");
        _fileSystem.AddFile(@"C:\Steam\steamapps\appmanifest_1.acf", new MockFileData("\"AppState\" {"));
        _fileSystem.AddFile(@"C:\Steam\steamapps\appmanifest_2.acf", new MockFileData("\"AppState\" { }") { AllowedFileShare = FileShare.None });

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.ShouldHaveSingleItem().Name.ShouldBe("Terraria");
    }

    [Fact]
    public void GetInstalledGames_WithCachedArtwork_ReturnsSmallestHashedImageAsIcon() {
        // Arrange
        var cachePath = @"C:\Steam\appcache\librarycache\105600";
        AddManifest(@"C:\Steam", 105600, "Terraria");
        _fileSystem.AddFile($@"{cachePath}\logo.jpg", new MockFileData("x"));
        _fileSystem.AddFile($@"{cachePath}\{_iconName}", new MockFileData("icon"));
        _fileSystem.AddFile($@"{cachePath}\cd73dcd91afeb5b6b056b4ef2fe78656d48c5725.jpg", new MockFileData("larger artwork"));

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.ShouldHaveSingleItem().IconPath.ShouldNotBeNull().ShouldEndWith(_iconName);
    }

    [Theory]
    [InlineData("header.jpg", "library_hero.jpg", "header.jpg")]
    [InlineData("header.jpg", @"5a63944159e3d0bf21246b87faaaf87bed08ce36\library_header.jpg", "library_header.jpg")]
    [InlineData("library_600x900.jpg", "library_hero.jpg", "library_hero.jpg")]
    public void GetInstalledGames_WithCachedArtwork_ReturnsPreferredArtwork(string firstFile, string secondFile, string expected) {
        // Arrange
        var cachePath = @"C:\Steam\appcache\librarycache\105600";
        AddManifest(@"C:\Steam", 105600, "Terraria");
        _fileSystem.AddFile($@"{cachePath}\{firstFile}", new MockFileData("first"));
        _fileSystem.AddFile($@"{cachePath}\{secondFile}", new MockFileData("second"));

        // Act
        var result = CreateService().GetInstalledGames();

        // Assert
        result.ShouldHaveSingleItem().ArtworkPath.ShouldNotBeNull().ShouldEndWith($@"\{expected}");
    }

    private SteamLibraryService CreateService() {
        return new SteamLibraryService(_steamLocator, _fileSystem);
    }

    private void AddLibraryFolders(params string[] escapedPaths) {
        var folders = escapedPaths.Select((path, index) => $$"""
            "{{index}}" { "path" "{{path}}" }
            """);

        _fileSystem.AddFile(@"C:\Steam\steamapps\libraryfolders.vdf", new MockFileData($$"""
            "libraryfolders" { {{string.Join('\n', folders)}} }
            """));
    }

    private void AddManifest(string libraryPath, uint appId, string name, int stateFlags = 4, long lastPlayed = 0) {
        _fileSystem.AddFile($@"{libraryPath}\steamapps\appmanifest_{appId}.acf", new MockFileData($$"""
            "AppState"
            {
                "appid"         "{{appId}}"
                "name"          "{{name}}"
                "StateFlags"    "{{stateFlags}}"
                "LastPlayed"    "{{lastPlayed}}"
                "SizeOnDisk"    "1024"
            }
            """));
    }
}
