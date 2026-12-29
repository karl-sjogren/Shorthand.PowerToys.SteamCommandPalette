namespace Shorthand.PowerToys.SteamCommandPalette.Core.Models;

public record SteamGame(uint AppId, string Name, DateTimeOffset? LastPlayed, long SizeOnDisk, string? IconPath, string? ArtworkPath) {
    public string LaunchUrl =>
        $"steam://rungameid/{AppId}";
}
