namespace Shorthand.PowerToys.SteamCommandPalette.Core.Models;

public record SteamGame(uint AppId, string Name, DateTimeOffset? LastPlayed, string? IconPath) {
    public string LaunchUrl =>
        $"steam://rungameid/{AppId}";
}
