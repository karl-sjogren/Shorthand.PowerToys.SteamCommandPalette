using System.Globalization;
using System.IO.Abstractions;
using System.Text.RegularExpressions;
using Shorthand.PowerToys.SteamCommandPalette.Core.Contracts;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Services;

public partial class SteamLibraryService : ISteamLibraryService {
    private const uint _steamworksRedistributablesAppId = 228980;
    private const int _fullyInstalledFlag = 4;
    private static readonly string[] _artworkFileNames = ["library_header.jpg", "header.jpg", "library_hero.jpg"];

    private readonly ISteamLocator _steamLocator;
    private readonly IFileSystem _fileSystem;

    public SteamLibraryService(ISteamLocator steamLocator, IFileSystem fileSystem) {
        _steamLocator = steamLocator;
        _fileSystem = fileSystem;
    }

    public IReadOnlyList<SteamGame> GetInstalledGames() {
        var steamPath = _steamLocator.GetSteamPath();
        if(string.IsNullOrWhiteSpace(steamPath)) {
            return [];
        }

        return [.. GetLibraryPaths(steamPath)
            .SelectMany(GetManifestPaths)
            .Select(manifestPath => ReadGame(manifestPath, steamPath))
            .OfType<SteamGame>()
            .DistinctBy(game => game.AppId)
            .OrderByDescending(game => game.LastPlayed ?? DateTimeOffset.MinValue)
            .ThenBy(game => game.Name, StringComparer.CurrentCultureIgnoreCase)];
    }

    private IEnumerable<string> GetLibraryPaths(string steamPath) {
        var libraryFolders = ReadVdf(_fileSystem.Path.Combine(steamPath, "steamapps", "libraryfolders.vdf"));
        var additionalPaths = libraryFolders?.Children.Select(folder => folder.GetValue("path")).OfType<string>() ?? [];

        // The registry and libraryfolders.vdf disagree on casing and slashes for the main library.
        return additionalPaths
            .Prepend(steamPath)
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Select(path => _fileSystem.Path.TrimEndingDirectorySeparator(_fileSystem.Path.GetFullPath(path)))
            .Distinct(StringComparer.OrdinalIgnoreCase);
    }

    private string[] GetManifestPaths(string libraryPath) {
        var appsPath = _fileSystem.Path.Combine(libraryPath, "steamapps");

        // Libraries on removable drives stay listed while the drive is disconnected.
        if(!_fileSystem.Directory.Exists(appsPath)) {
            return [];
        }

        return _fileSystem.Directory.GetFiles(appsPath, "appmanifest_*.acf");
    }

    private SteamGame? ReadGame(string manifestPath, string steamPath) {
        var manifest = ReadVdf(manifestPath);
        if(manifest is null) {
            return null;
        }

        var name = manifest.GetValue("name");
        if(!uint.TryParse(manifest.GetValue("appid"), CultureInfo.InvariantCulture, out var appId) || string.IsNullOrWhiteSpace(name)) {
            return null;
        }

        if(appId == _steamworksRedistributablesAppId) {
            return null;
        }

        if(!int.TryParse(manifest.GetValue("StateFlags"), CultureInfo.InvariantCulture, out var stateFlags) || (stateFlags & _fullyInstalledFlag) == 0) {
            return null;
        }

        _ = long.TryParse(manifest.GetValue("SizeOnDisk"), CultureInfo.InvariantCulture, out var sizeOnDisk);
        var images = GetCachedImages(steamPath, appId);

        return new SteamGame(appId, name, ParseLastPlayed(manifest.GetValue("LastPlayed")), sizeOnDisk, FindIconPath(images), FindArtworkPath(images));
    }

    private IFileInfo[] GetCachedImages(string steamPath, uint appId) {
        var cachePath = _fileSystem.Path.Combine(steamPath, "appcache", "librarycache", appId.ToString(CultureInfo.InvariantCulture));
        if(!_fileSystem.Directory.Exists(cachePath)) {
            return [];
        }

        // Newer artwork is stored in subdirectories named after its hash.
        return _fileSystem.DirectoryInfo
            .New(cachePath)
            .GetFiles("*.jpg", SearchOption.AllDirectories);
    }

    private static string? FindIconPath(IFileInfo[] images) {
        // Icons are named after their hash, but so is some of the larger artwork. The icon is always the smallest one.
        return images
            .Where(file => HashedFileNameRegex().IsMatch(file.Name))
            .MinBy(file => file.Length)
            ?.FullName;
    }

    private static string? FindArtworkPath(IFileInfo[] images) {
        return _artworkFileNames
            .Select(fileName => images.FirstOrDefault(file => file.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase)))
            .FirstOrDefault(file => file is not null)
            ?.FullName;
    }

    private VdfNode? ReadVdf(string path) {
        try {
            return VdfParser.Parse(_fileSystem.File.ReadAllText(path));
        } catch(Exception exception) when(exception is IOException or UnauthorizedAccessException) {
            // Steam rewrites these files while it is running, so a locked or missing file should only hide that entry.
            return null;
        }
    }

    private static DateTimeOffset? ParseLastPlayed(string? value) {
        if(!uint.TryParse(value, CultureInfo.InvariantCulture, out var seconds) || seconds == 0) {
            return null;
        }

        return DateTimeOffset.FromUnixTimeSeconds(seconds);
    }

    [GeneratedRegex(@"^[0-9a-f]{40}\.jpg$", RegexOptions.IgnoreCase)]
    private static partial Regex HashedFileNameRegex();
}
